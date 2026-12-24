#!/usr/bin/env bash
# Obscura Bank dev commands - called as `obscura <cmd>` (see README)
# Minimal version: run, stop, status, logs, db shell, test
set -euo pipefail

# Project root = the folder above this script, wherever the repo lives
# No home paths: the repo is public
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

# State for run --bg: logs and PIDs (git-ignored)
STATE="$ROOT/.dev"

# Dev logins for obscura users: email<TAB>password per line (git-ignored, inside .dev/)
USERS_FILE="$STATE/users.tsv"

# Ports: API from launchSettings.json, web from vite.config.ts
API_PORT=5203
WEB_PORT=5173

# DB container and user from docker-compose.yml
DB_CONTAINER=obscura-db
DB_USER=obscura

usage() {
  cat <<'EOF'
Usage: obscura <command> [options]

  run [--bg]               DB, then API + Vite in new tabs (--bg: in the background)
  stop                     stop API + Vite, then the DB container
  status                   DB, API, Vite and the health check through the proxy
  logs api|web             follow a log file (after run --bg)
  db shell [--test]        psql into obscura (--test: obscura_test)
  db reset                 wipe the dev database obscura (asks first; the next API start rebuilds it)
  test [--server|--client] [--findings] [--filter <expr>]
                           dotnet test (starts the DB) + client lint and tsc -b; both by default
                           server runs leave out E6 finding tests; --findings runs only them
  users                    pick a dev user: copies email, then password (.dev/users.tsv)
EOF
}

# Error message on stderr, then exit with failure
die() {
  echo "obscura: $*" >&2
  exit 1
}

# PID listening on a TCP port, or empty if the port is free
# ss -p only shows our own processes - enough for API and Vite
port_pid() {
  local port="$1"
  ss -ltnpH "sport = :$port" | grep -oP 'pid=\K[0-9]+' | head -n 1 || true
}

# Command name of a PID, e.g. Obscura.Api or node
pid_name() {
  ps -p "$1" -o comm= || echo "?"
}

# Ends the process on a port and waits until the port is free
# SIGTERM first (clean shutdown), SIGKILL after ~5 s
kill_port_owner() {
  local port="$1" pid="$2"
  kill "$pid" 2>/dev/null || true

  for _ in {1..20}; do
    [ -z "$(port_pid "$port")" ] && return 0
    sleep 0.25
  done

  echo "obscura: PID $pid ignored SIGTERM - sending SIGKILL" >&2
  kill -9 "$pid" 2>/dev/null || true
  sleep 0.5
  [ -z "$(port_pid "$port")" ] || die "port $port is still in use"
}

# Before starting something on a port: if it's taken, offer to kill the owner
# Default N -> Enter by accident kills nothing
ensure_port_free() {
  local port="$1" what="$2"
  local pid
  pid="$(port_pid "$port")"
  [ -z "$pid" ] && return 0

  local answer=""
  read -r -p "Port $port ($what) is used by $(pid_name "$pid") (PID $pid) - kill it? [y/N] " answer || true
  case "$answer" in
    y | Y) kill_port_owner "$port" "$pid" ;;
    *) die "port $port is taken - not starting $what" ;;
  esac
}

# docker compose for this project, from any folder
compose() {
  docker compose --project-directory "$ROOT" "$@"
}

# Starts the DB container (if needed) and waits until it's healthy
# --wait uses the pg_isready healthcheck from docker-compose.yml
db_up() {
  compose up -d --wait db
}

# obscura db <sub> - only "shell" in the minimal version
cmd_db() {
  local sub="${1:-}"
  shift || true

  case "$sub" in
    shell) db_shell "$@" ;;
    reset) db_reset "$@" ;;
    *) die "usage: obscura db shell [--test] | obscura db reset" ;;
  esac
}

# psql inside the container - no psql needed on the host
# Default: obscura (dev), --test: obscura_test
db_shell() {
  local db=obscura
  case "${1:-}" in
    "") ;;
    --test) db=obscura_test ;;
    *) die "unknown option for db shell: $1" ;;
  esac

  db_up
  exec docker exec -it "$DB_CONTAINER" psql -U "$DB_USER" -d "$db"
}

# obscura db reset: drop and recreate the dev database obscura - data AND schema
# The next API start runs every migration and the seed again
# obscura_test is never touched: every test run rebuilds it anyway
db_reset() {
  [ $# -eq 0 ] || die "usage: obscura db reset"

  # A running API holds pooled connections and ran its migrations at startup
  # It has to restart after a reset anyway -> refuse instead of pulling the DB from under it
  local pid
  pid="$(port_pid "$API_PORT")"
  [ -z "$pid" ] || die "the API is running (PID $pid) - stop it first (obscura stop, or Ctrl+C in its tab)"

  # Wipes data -> ask, name what goes, default N
  local answer=""
  read -r -p "Delete ALL data in the dev database 'obscura' (users, accounts, ledger, sessions)? obscura_test is not touched. [y/N] " answer || true
  case "$answer" in
    y | Y) ;;
    *) die "reset cancelled - nothing deleted" ;;
  esac

  db_up
  # Connected to the maintenance db "postgres": a database cannot be dropped while you are connected to it
  # WITH (FORCE) ends leftover connections, e.g. an open db shell (PostgreSQL 13+)
  # Two -c = two separate commands: DROP DATABASE cannot run inside a transaction block
  docker exec "$DB_CONTAINER" psql -U "$DB_USER" -d postgres -v ON_ERROR_STOP=1 \
    -c 'DROP DATABASE IF EXISTS obscura WITH (FORCE)' \
    -c 'CREATE DATABASE obscura'

  echo "dev database reset - start the API to run the migrations and the seed (obscura run)"
}

# Starts a command in the background, in its own process group
# Output -> .dev/logs/<name>.log, PID (= group id) -> .dev/<name>.pid
start_bg() {
  local name="$1" dir="$2"
  shift 2
  mkdir -p "$STATE/logs"

  # Keep colours although the output goes to a file
  (
    cd "$dir"
    export FORCE_COLOR=1 DOTNET_SYSTEM_CONSOLE_ALLOW_ANSI_COLOR_REDIRECTION=1
    exec setsid "$@"
  ) >"$STATE/logs/$name.log" 2>&1 &

  echo $! >"$STATE/$name.pid"
  echo "$name: started in the background (PID $!) - obscura logs $name"
}

# Opens a new xfce4-terminal tab that runs a command in an interactive shell
# The command also goes into the tab's history: Ctrl+C, then ↑ Enter restarts it
open_tab() {
  local name="$1" dir="$2" cmd="$3"
  local rc="$STATE/$name.rc"
  mkdir -p "$STATE"

  # Start file for the tab's bash: your own settings, then the command
  {
    echo '[ -f ~/.bashrc ] && source ~/.bashrc'
    printf 'cd %q\n' "$dir"
    printf 'history -s %q\n' "$cmd"
    echo "$cmd"
  } >"$rc"

  xfce4-terminal --tab --title "Obscura $name" -x bash --rcfile "$rc" -i
  echo "$name: opened in a new tab"
}

# obscura run [--bg]: DB, then API + Vite (tabs by default)
cmd_run() {
  local mode=tabs
  case "${1:-}" in
    "") ;;
    --bg) mode=bg ;;
    *) die "usage: obscura run [--bg]" ;;
  esac

  # Tabs need xfce4-terminal and a desktop -> otherwise fall back to --bg
  if [ "$mode" = tabs ] && { ! command -v xfce4-terminal >/dev/null || [ -z "${DISPLAY:-}" ]; }; then
    echo "obscura: no xfce4-terminal or no desktop - using --bg" >&2
    mode=bg
  fi

  db_up
  ensure_port_free "$API_PORT" API
  ensure_port_free "$WEB_PORT" Vite

  if [ "$mode" = tabs ]; then
    open_tab api "$ROOT/server" "dotnet run --project Obscura.Api"
    open_tab web "$ROOT/client" "npm run dev"
  else
    start_bg api "$ROOT/server" dotnet run --project Obscura.Api
    start_bg web "$ROOT/client" npm run dev
  fi

  echo "App: http://localhost:$WEB_PORT  (API: http://localhost:$API_PORT)"
}

# Ends a whole process group (from start_bg), waits up to ~5 s, then SIGKILL
stop_group() {
  local pgid="$1"
  kill -TERM -- "-$pgid" 2>/dev/null || return 0

  for _ in {1..20}; do
    kill -0 -- "-$pgid" 2>/dev/null || return 0
    sleep 0.25
  done

  echo "obscura: group $pgid ignored SIGTERM - sending SIGKILL" >&2
  kill -KILL -- "-$pgid" 2>/dev/null || true
}

# Stops one part, however it was started:
# 1. --bg -> process group from the PID file (also catches a build that hasn't opened the port yet)
# 2. tab (or anything else) -> the process on the port
stop_part() {
  local name="$1" port="$2"
  local pidfile="$STATE/$name.pid"
  local stopped=no

  if [ -f "$pidfile" ]; then
    local pgid
    pgid="$(cat "$pidfile")"
    if kill -0 -- "-$pgid" 2>/dev/null; then
      stop_group "$pgid"
      stopped=yes
    fi
    rm -f "$pidfile"
  fi

  local pid
  pid="$(port_pid "$port")"
  if [ -n "$pid" ]; then
    kill_port_owner "$port" "$pid"
    stopped=yes
  fi

  if [ "$stopped" = yes ]; then
    echo "$name: stopped"
  else
    echo "$name: not running"
  fi
}

# obscura stop: Vite, API, then the DB container (data stays)
cmd_stop() {
  [ $# -eq 0 ] || die "usage: obscura stop"
  stop_part web "$WEB_PORT"
  stop_part api "$API_PORT"
  compose stop db
}

# State of one part: running (port open), starting (--bg group alive, port not open yet) or stopped
part_status() {
  local name="$1" port="$2"
  local pid
  pid="$(port_pid "$port")"

  if [ -n "$pid" ]; then
    echo "$name: running on :$port ($(pid_name "$pid"), PID $pid)"
  elif [ -f "$STATE/$name.pid" ] && kill -0 -- "-$(cat "$STATE/$name.pid")" 2>/dev/null; then
    echo "$name: starting (--bg, port :$port not open yet) - obscura logs $name"
  else
    echo "$name: stopped"
  fi
}

# DB container state; health only while running (a stopped container keeps its last health)
db_status() {
  local state
  state="$(docker inspect -f '{{.State.Status}}' "$DB_CONTAINER" 2>/dev/null)" || state="missing"

  if [ "$state" = running ]; then
    echo "db: running ($(docker inspect -f '{{.State.Health.Status}}' "$DB_CONTAINER"))"
  else
    echo "db: $state"
  fi
}

# obscura status: each part, then the whole chain browser -> Vite -> API -> PostgreSQL
# Exit code 0 only if the health check passes
cmd_status() {
  [ $# -eq 0 ] || die "usage: obscura status"
  db_status
  part_status api "$API_PORT"
  part_status web "$WEB_PORT"

  local url="http://localhost:$WEB_PORT/api/health/db"
  local body
  if body="$(curl -fsS --max-time 3 "$url" 2>&1)"; then
    echo "health: ok through the Vite proxy -> $body"
  else
    echo "health: FAILED ($url) - $body"
    return 1
  fi
}

# obscura logs api|web: follow a log file from run --bg
cmd_logs() {
  local name="${1:-}"
  case "$name" in
    api | web) ;;
    *) die "usage: obscura logs api|web" ;;
  esac
  [ $# -eq 1 ] || die "usage: obscura logs api|web"

  local log="$STATE/logs/$name.log"
  [ -f "$log" ] || die "no log for $name - logs exist only after obscura run --bg"

  # Tab mode writes no log: the file is then from an earlier --bg run
  if [ ! -f "$STATE/$name.pid" ]; then
    echo "obscura: $name was not started with --bg - this log is from an earlier run" >&2
  fi

  exec tail -n 50 -F "$log"
}

# Runs one step of `obscura test` from a folder, records "name: ok/FAILED" for the summary
# Never stops the script: the next step still runs
# results / failed are the caller's locals (bash scoping is dynamic)
step() {
  local name="$1" dir="$2"
  shift 2

  echo "== $name"
  if (cd "$dir" && "$@"); then
    results+=("$name: ok")
  else
    results+=("$name: FAILED")
    failed=1
  fi
}

# CHANGED: --findings in the synopsis
# obscura test [--server|--client] [--findings] [--filter <expr>]
# No flag: both sides - server = dotnet test (DB up), client = lint + tsc -b
# --filter only selects xUnit tests, so it implies --server
# CHANGED: the finding rule
# Server runs leave out the E6 finding tests ([Trait("Finding", "E6-Fnn")]): the commit gate
# --findings runs only them instead (red until fixed), so it implies --server too
cmd_test() {
  # CHANGED: --findings in the usage
  local usage="usage: obscura test [--server|--client] [--findings] [--filter <expr>]"
  # CHANGED: findings flag; the user's filter kept as a string, not as args
  local server=0 client=0 findings=0
  local filter=""

  while [ $# -gt 0 ]; do
    case "$1" in
      --server) server=1 ;;
      --client) client=1 ;;
      # CHANGED: new flag
      --findings)
        findings=1
        server=1
        ;;
      --filter)
        [ $# -ge 2 ] || die "$usage"
        # CHANGED: keep only the expression; the trait part is added below
        filter="$2"
        server=1
        # The value is consumed too
        shift
        ;;
      *) die "$usage" ;;
    esac
    shift
  done

  # CHANGED: --findings is server-only as well
  if [ "$client" -eq 1 ] && { [ -n "$filter" ] || [ "$findings" -eq 1 ]; }; then
    die "--filter and --findings only apply to the server tests"
  fi

  # Neither flag: everything
  if [ "$server" -eq 0 ] && [ "$client" -eq 0 ]; then
    server=1
    client=1
  fi

  # CHANGED: build the VSTest filter
  # !~ = "does not contain": a test without any Finding trait must still match (checked by count)
  local vstest="Finding!~E6" name="server tests (E6 findings excluded)"
  if [ "$findings" -eq 1 ]; then
    vstest="Finding~E6"
    name="E6 finding tests (red until fixed)"
  fi
  # & = and; the parentheses keep a | inside the user's expression together
  if [ -n "$filter" ]; then
    vstest="($filter)&$vstest"
  fi

  local results=()
  local failed=0

  if [ "$server" -eq 1 ]; then
    db_up
    # CHANGED: always filtered now
    step "$name" "$ROOT/server" dotnet test --filter "$vstest"
  fi
  if [ "$client" -eq 1 ]; then
    step "client lint" "$ROOT/client" npm run lint
    step "client types" "$ROOT/client" npx tsc -b
  fi

  echo
  printf '%s\n' "${results[@]}"
  return "$failed"
}

# Text -> system clipboard (Ctrl+V), not the middle-click selection
clip() {
  printf '%s' "$1" | xclip -selection clipboard
}

# obscura users: pick a dev user, then email and password go to the clipboard one after the other
# The password is never printed - nothing in the scrollback
cmd_users() {
  [ $# -eq 0 ] || die "usage: obscura users"
  command -v xclip >/dev/null || die "xclip not found (sudo apt install xclip)"
  [ -f "$USERS_FILE" ] || die "no $USERS_FILE - one line per user: email<TAB>password"

  # Two parallel arrays: index i = one user
  local emails=() passwords=()
  local email password
  while IFS=$'\t' read -r email password; do
    # Skip empty lines and # comments
    case "$email" in "" | \#*) continue ;; esac
    emails+=("$email")
    passwords+=("$password")
  done <"$USERS_FILE"
  [ ${#emails[@]} -gt 0 ] || die "$USERS_FILE has no users"

  # select prints a numbered menu and asks with PS3
  # Ctrl+D ends it with choice empty
  local PS3="User (number, Ctrl+D to cancel): "
  local choice=""
  select choice in "${emails[@]}"; do
    [ -n "$choice" ] && break
    echo "pick a number from the list"
  done
  [ -n "$choice" ] || die "cancelled"

  # REPLY = the number typed (1-based), arrays are 0-based
  local i=$((REPLY - 1))

  clip "${emails[$i]}"
  read -r -p "1/2 email copied - paste it, then press Enter for the password " _ || true
  clip "${passwords[$i]}"
  read -r -p "2/2 password copied - paste it, then press Enter to clear the clipboard " _ || true
  clip ""
  echo "clipboard cleared"
}

main() {
  local cmd="${1:-}"
  # Drop the command name: "$@" is now only its arguments
  shift || true

  case "$cmd" in
    run)    cmd_run "$@" ;;
    stop)   cmd_stop "$@" ;;
    status) cmd_status "$@" ;;
    logs)   cmd_logs "$@" ;;
    db)     cmd_db "$@" ;;
    users)  cmd_users "$@" ;;
    test)   cmd_test "$@" ;;
    help | -h | --help | "") usage ;;
    *) usage >&2; die "unknown command: $cmd" ;;
  esac
}

main "$@"
