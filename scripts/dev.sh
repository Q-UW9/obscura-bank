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

  doctor                   is this machine ready? checks tools, Docker access, packages, ports (changes nothing)
  run [--bg]               DB, then API + Vite in new tabs (--bg: in the background)
  serve                    like production: build the client into wwwroot, the API serves it with the real CSP
                           (this terminal, Ctrl+C stops it; no Vite, so rerun it after a client change)
  stop                     stop API + Vite, then the DB container
  status                   DB, API, Vite and the health check through the proxy
  logs api|web             follow a log file (after run --bg)
  db shell [--test]        psql into obscura (--test: obscura_test)
  db reset                 wipe the dev database obscura (asks first; the next API start rebuilds it)
  test [--server|--client] [--findings] [--filter <expr>]
                           dotnet test (starts the DB) + client lint and tsc -b; both by default
                           server runs leave out E6 finding tests; --findings runs only them
  users                    pick a dev user: copies email, then password (.dev/users.tsv)
  redact [<file>]          replace repo/home paths with <repo>/<path> (stdin → stdout, or a file in place)
  finding run <id>         run one finding's tests (red or fixed), log to docs/notes/<feature>-tests.md
                           and .dev/audit/<id>.json (e.g. E6-F11, or F11 with a single inventory)
  finding check [--json] [<feature>]
                           tags in code vs the inventory status: active = confirmed, commented = fixed
  precommit                tests + lint + tsc, finding check, no *.bak, no home path or conflict
                           marker in staged lines: one pass/fail

  test, finding run, precommit and db reset take a lock (.dev/test.lock): a second one waits
  until the first has finished, because all test runs share the database obscura_test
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

  take_lock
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

# obscura serve: the built client, served by the API on one origin with the real headers (E7)
# Vite's dev server sends no CSP, so only this shows whether the client runs under it
cmd_serve() {
  [ $# -eq 0 ] || die "usage: obscura serve"

  # Without this outDir the build lands in client/dist and the API would serve an old client or none
  grep -q 'Obscura.Api/wwwroot' "$ROOT/client/vite.config.ts" \
    || die "client/vite.config.ts doesn't build into server/Obscura.Api/wwwroot (build.outDir)"

  db_up
  ensure_port_free "$API_PORT" API

  # Build first: the API looks for wwwroot only once, at startup
  (cd "$ROOT/client" && npm run build) || die "client build failed - not starting the API"

  echo "App: http://localhost:$API_PORT  (built client, real CSP - Ctrl+C stops it)"
  cd "$ROOT/server"
  exec dotnet run --project Obscura.Api --launch-profile http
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

# One line per check of `obscura doctor`; a failed one also prints how to fix it
# failed is the caller's local (bash scoping is dynamic)
doc_ok() { echo "  ok    $1"; }
doc_warn() { printf '  warn  %s\n        -> %s\n' "$1" "$2"; }
doc_fail() {
  printf '  FAIL  %s\n        -> %s\n' "$1" "$2"
  failed=1
}

# Docker: installed, Compose plugin, and may this user talk to the daemon?
doctor_docker() {
  if ! command -v docker >/dev/null; then
    doc_fail "docker: not installed" "install Docker Engine: https://docs.docker.com/engine/install/"
    return 0
  fi

  if docker compose version >/dev/null 2>&1; then
    doc_ok "docker compose: $(docker compose version --short)"
  else
    doc_fail "docker compose: plugin missing" "install the package docker-compose-plugin (or docker-compose-v2)"
  fi

  # LC_ALL=C: the two error cases are told apart by their English text
  local out user
  user="$(id -un)"
  if out="$(LC_ALL=C docker info --format '{{.ServerVersion}}' 2>&1)"; then
    doc_ok "docker daemon: $out"
  elif [[ "$out" != *"permission denied"* ]]; then
    doc_fail "docker daemon: not reachable" "sudo systemctl enable --now docker"
  elif id -nG "$user" | tr ' ' '\n' | grep -qx docker; then
    # id with a name reads the group database, not this session's groups
    doc_fail "docker daemon: permission denied, but $user is in the group docker" \
      "log out of the desktop and back in (groups are read at login)"
  else
    doc_fail "docker daemon: permission denied, $user is not in the group docker" \
      "sudo usermod -aG docker $user, then log out and back in (the group is root-equivalent)"
  fi
}

# obscura doctor: is this machine ready for the project? For a fresh clone
# Read-only: installs, starts and changes nothing. Exit code 0 only without a FAIL
cmd_doctor() {
  [ $# -eq 0 ] || die "usage: obscura doctor"
  local failed=0 tool v major minor

  echo "Tools"
  # What this script itself calls
  for tool in git curl ss flock setsid python3; do
    command -v "$tool" >/dev/null || doc_fail "$tool: not found" "install it with your package manager"
  done

  # net10.0 in the .csproj files needs an SDK 10.x; a runtime alone can't build
  if ! command -v dotnet >/dev/null; then
    doc_fail ".NET SDK: not installed" "install the .NET 10 SDK: https://dotnet.microsoft.com/download"
  elif v="$(dotnet --list-sdks | grep -oP '^10\.\S+' | tail -n 1)"; then
    doc_ok ".NET SDK: $v"
  else
    doc_fail ".NET SDK: no 10.x found" "install the .NET 10 SDK: https://dotnet.microsoft.com/download"
  fi

  # Lowest version all client packages accept: react-router >= 22.22, eslint not 23
  if ! command -v node >/dev/null || ! command -v npm >/dev/null; then
    doc_fail "node/npm: not found" "install Node.js 24"
  else
    v="$(node --version)"
    IFS=. read -r major minor _ <<<"${v#v}"
    if [ "$major" -ge 24 ] || { [ "$major" -eq 22 ] && [ "$minor" -ge 22 ]; }; then
      doc_ok "node: $v"
    else
      doc_fail "node: $v is not supported" "install Node.js 24 (or 22.22 and later 22.x)"
    fi
  fi

  doctor_docker

  command -v xfce4-terminal >/dev/null ||
    doc_warn "xfce4-terminal: not found" "optional: obscura run then starts everything in the background"

  echo "Project"
  if [ -f "$ROOT/client/node_modules/.package-lock.json" ]; then
    doc_ok "client packages: installed"
  else
    doc_fail "client packages: missing" "(cd \"$ROOT/client\" && npm ci)"
  fi

  echo "Ports"
  local port
  for port in "$API_PORT" "$WEB_PORT"; do
    if [ -z "$(ss -ltnH "sport = :$port")" ]; then
      doc_ok "$port: free"
    else
      doc_warn "$port: in use" "fine if obscura is running; otherwise obscura run asks before stopping the owner"
    fi
  done

  # 5432 is only fine when our own container holds it: a host PostgreSQL would block it
  if [ -z "$(ss -ltnH "sport = :5432")" ]; then
    doc_ok "5432: free"
  elif [ "$(docker inspect -f '{{.State.Status}}' "$DB_CONTAINER" 2>/dev/null)" = running ]; then
    doc_ok "5432: used by $DB_CONTAINER"
  else
    doc_fail "5432: used by another program" "stop it, often a local PostgreSQL: sudo systemctl stop postgresql"
  fi

  echo
  if [ "$failed" -eq 0 ]; then
    echo "Ready. Next: obscura test"
  else
    echo "Not ready: fix the FAIL lines, then run obscura doctor again"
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

# One test run or db reset at a time: all DB tests share obscura_test and truncate it per test,
# so two runs at once break each other (FK errors, deadlocks). A second run waits here instead
# flock on fd 9 = an exclusive lock that lasts until this script exits (the kernel drops it with the fd)
# OBSCURA_LOCK_HELD: precommit -> test takes it once; a second flock on a new fd would wait on itself
LOCK_FILE="$STATE/test.lock"

# Who holds the lock: every other process with the lock file open (we have it open on fd 9 too)
# Only our own processes are visible in /proc/<pid>/fd - enough, the lock is per user anyway
lock_holders() {
  local link pid
  # find, not a readlink per fd: a desktop has thousands of open fds, one fork each took seconds
  # Only fd 9: a holder inherits the lock on that number. 9>&- below closes it for find, the loop's
  # subshell and sort; bash parks its own copy on a higher fd meanwhile, which -name 9 skips
  {
    find /proc/[0-9]*/fd -maxdepth 1 -name 9 -lname "$LOCK_FILE" 2>/dev/null |
      while read -r link; do
        pid="${link#/proc/}"
        pid="${pid%%/*}"
        # Ourselves: we opened the file on fd 9 a moment ago
        [ "$pid" = "$$" ] && continue
        echo "  held by PID $pid: $(tr '\0' ' ' <"/proc/$pid/cmdline" 2>/dev/null | cut -c1-100)"
      done | sort -u
  } 9>&- || true
  # || true: find exits 1 on other users' /proc entries (permission denied); with pipefail and set -e
  # that ended the waiting run. Who holds the lock is only information, never a reason to stop
}

take_lock() {
  [ -z "${OBSCURA_LOCK_HELD:-}" ] || return 0
  mkdir -p "$STATE"
  exec 9>"$LOCK_FILE"
  # Any long-lived child started outside step() must close fd 9 too (9>&-), or it keeps the lock
  if ! flock -n 9; then
    echo "obscura: another test run or db reset is running - waiting for it to finish (Ctrl+C to give up)" >&2
    lock_holders >&2
    flock 9
  fi
  export OBSCURA_LOCK_HELD=1
}

# Runs one step of `obscura test` from a folder, records "name: ok/FAILED" for the summary
# Never stops the script: the next step still runs
# results / failed are the caller's locals (bash scoping is dynamic)
step() {
  local name="$1" dir="$2"
  shift 2

  echo "== $name"
  # 9>&-: the step's programs don't get the lock's fd. dotnet leaves MSBuild worker nodes running
  # after the build (node reuse); with fd 9 inherited they held the lock forever. This script keeps it
  if (cd "$dir" && "$@") 9>&-; then
    results+=("$name: ok")
  else
    results+=("$name: FAILED")
    failed=1
  fi
}

# obscura test [--server|--client] [--findings] [--filter <expr>]
# No flag: both sides - server = dotnet test (DB up), client = lint + tsc -b
# --filter only selects xUnit tests, so it implies --server
# Server runs leave out the E6 finding tests ([Trait("Finding", "E6-Fnn")]): the commit gate
# --findings runs only them instead (red until fixed), so it implies --server too
cmd_test() {
  local usage="usage: obscura test [--server|--client] [--findings] [--filter <expr>]"
  local server=0 client=0 findings=0
  local filter=""

  while [ $# -gt 0 ]; do
    case "$1" in
      --server) server=1 ;;
      --client) client=1 ;;
      --findings)
        findings=1
        server=1
        ;;
      --filter)
        [ $# -ge 2 ] || die "$usage"
        filter="$2"
        server=1
        # The value is consumed too
        shift
        ;;
      *) die "$usage" ;;
    esac
    shift
  done

  if [ "$client" -eq 1 ] && { [ -n "$filter" ] || [ "$findings" -eq 1 ]; }; then
    die "--filter and --findings only apply to the server tests"
  fi

  # Neither flag: everything
  if [ "$server" -eq 0 ] && [ "$client" -eq 0 ]; then
    server=1
    client=1
  fi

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
    take_lock
    db_up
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

# obscura redact [<file>]
# Replaces machine paths in test logs before they go into the public repo
# No file: filters stdin to stdout (for pipes); with a file: edits it in place
# The paths come from $ROOT and $HOME, so nothing personal is written in this script
cmd_redact() {
  [ $# -le 1 ] || die "usage: obscura redact [<file>]"

  # No file and no pipe: stdin is the keyboard, perl would wait for typing and look stuck
  if [ $# -eq 0 ] && [ -t 0 ]; then
    die "nothing to redact - give a file (obscura redact docs/notes/E7-tests.md) or pipe into it"
  fi

  # Pipe: line by line, no terminal wrapping to worry about
  # \Q…\E: the paths are matched literally, not as regex
  # Repo first: it lies inside $HOME, so the longer path must win
  # Other home paths keep their file name: <path>/Microsoft.TestPlatform.targets
  # Last: a bare home path with nothing after it
  if [ $# -eq 0 ]; then
    R="$ROOT" perl -pe 's{\Q$ENV{R}\E}{<repo>}g; s{\Q$ENV{HOME}\E/(?:[^\s"\x27:]*/)?}{<path>/}g; s{\Q$ENV{HOME}\E}{<path>}g'
    return
  fi

  [ -f "$1" ] || die "no such file: $1"
  # File: pasted from a terminal, so a path may be wrapped onto the next line
  # -0777 reads the whole file at once; $w allows "newline + indent" between any two characters
  # $br keeps one line break after the placeholder, so the line count stays the same
  R="$ROOT" perl -0777 -i -pe '
    my $w  = sub { join "(?:\n[ \t]*)?", map { quotemeta } split //, $_[0] };
    my $br = sub { $_[0] =~ /(\n[ \t]*)/ ? $1 : "" };
    my ($r, $h) = ($w->($ENV{R}), $w->($ENV{HOME}));
    s{$r}{"<repo>" . $br->($&)}ge;
    s{$h/(?:[^\s"\x27:]*/)?}{"<path>/" . $br->($&)}ge;
    s{$h}{"<path>" . $br->($&)}ge;
  ' "$1"
  # Anything left is a path the rules missed
  if grep -n -F -- "$HOME" "$1"; then
    die "home path still in $1 (lines above)"
  fi
}

# Audit helpers for obscura finding / precommit, in Python (XML and JSON are easier there)
# One program, the first argument picks the job: filter | record | check
# -I: isolated mode, nothing from the current folder or the environment is imported
audit_py() {
  OBSCURA_ROOT="$ROOT" python3 -I - "$@" <<'PY'
import glob, hashlib, json, os, re, subprocess, sys
import xml.etree.ElementTree as ET
from datetime import datetime

ROOT = os.environ["OBSCURA_ROOT"]
TESTS = os.path.join(ROOT, "server", "Obscura.Api.Tests")
NOTES = os.path.join(ROOT, "docs", "notes")
AUDIT = os.path.join(ROOT, ".dev", "audit")

# Active tag = red test still open; "// " in front = fixed, kept as an archive
TAG = re.compile(r'^\s*(//\s*)?\[Trait\("Finding",\s*"(E\d+-F\d+)"\)\]')
NAMESPACE = re.compile(r'^\s*namespace\s+([\w.]+)')
CLASS = re.compile(r'^\s*(?:public\s+|internal\s+|sealed\s+|static\s+|partial\s+)*class\s+(\w+)')
METHOD = re.compile(r'\bpublic\s+(?:async\s+)?(?:Task|void)\s+(\w+)\s*\(')


def scan():
    """Every tagged test: the tag sits between [Fact]/[Theory] and the method"""
    found = []
    for path in sorted(glob.glob(os.path.join(TESTS, "**", "*.cs"), recursive=True)):
        parts = path.split(os.sep)
        if "bin" in parts or "obj" in parts:
            continue
        namespace = cls = None
        pending = []
        with open(path, encoding="utf-8") as f:
            for line in f:
                if m := NAMESPACE.match(line):
                    namespace = m.group(1)
                if m := CLASS.match(line):
                    cls = m.group(1)
                if m := TAG.match(line):
                    pending.append((m.group(2), m.group(1) is None))
                    continue
                if pending and (m := METHOD.search(line)):
                    for fid, active in pending:
                        found.append({
                            "id": fid,
                            "active": active,
                            "test": f"{cls}.{m.group(1)}",
                            "fqn": f"{namespace}.{cls}.{m.group(1)}",
                            "file": os.path.relpath(path, ROOT),
                        })
                    pending = []
    return found


def git(*args):
    return subprocess.run(["git", "-C", ROOT, *args], capture_output=True, text=True).stdout.strip()


def last_run(fid):
    path = os.path.join(AUDIT, f"{fid}.json")
    if not os.path.exists(path):
        return None
    with open(path, encoding="utf-8") as f:
        run = json.load(f)
    return {k: run[k] for k in ("time", "outcome", "passed", "failed", "total")}


def cmd_filter(fid):
    """VSTest filter for every test tagged fid, active or commented"""
    tests = [t for t in scan() if t["id"] == fid]
    if not tests:
        return 1
    for t in tests:
        print(f"  {t['test']} ({'active' if t['active'] else 'fixed'})", file=sys.stderr)
    # ~ = contains: theory rows carry their arguments after the method name
    print("|".join(f"FullyQualifiedName~{t['fqn']}" for t in tests))
    return 0


def cmd_record(fid, trx, test_filter):
    """TRX -> .dev/audit/<id>.json; prints the Markdown header for the log"""
    run = {
        "id": fid,
        "feature": fid.split("-")[0],
        "time": datetime.now().isoformat(timespec="seconds"),
        "commit": git("rev-parse", "--short", "HEAD"),
        "uncommitted": bool(git("status", "--porcelain")),
        "filter": test_filter,
        "total": 0, "passed": 0, "failed": 0,
        "tests": [],
    }
    if os.path.exists(trx):
        ns = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
        tree = ET.parse(trx).getroot()
        for r in tree.iterfind(".//t:Results/t:UnitTestResult", ns):
            # First line of the assertion message, for the summary (the full text is in the log)
            msg = r.find("t:Output/t:ErrorInfo/t:Message", ns)
            first = (msg.text or "").strip().splitlines()[0] if msg is not None and msg.text else None
            run["tests"].append({"name": r.get("testName"), "outcome": r.get("outcome"),
                                 "duration": r.get("duration"), "message": first})
        c = tree.find(".//t:ResultSummary/t:Counters", ns)
        if c is not None:
            for k in ("total", "passed", "failed"):
                run[k] = int(c.get(k, 0))
        run["outcome"] = "failed" if run["failed"] else ("passed" if run["passed"] else "no tests")
    else:
        # No TRX: the build failed or dotnet stopped before running anything
        run["outcome"] = "error"
    when = datetime.now().strftime("%d.%m.%Y %H:%M")
    counts = f"{run['failed']} failed, {run['passed']} passed of {run['total']}"
    commit = run["commit"] + (" + uncommitted changes" if run["uncommitted"] else "")
    header = f"## {fid} · {when} · {run['outcome']}: {counts} · commit {commit}"

    # Same result = same outcome and the same tests with the same outcomes (times and durations ignored)
    results = sorted((t["name"], t["outcome"]) for t in run["tests"])
    run["fingerprint"] = hashlib.sha256(json.dumps([run["outcome"], results]).encode()).hexdigest()[:16]

    # Skip only if the last logged run had that result AND its section is still in the log
    # (deleting a section by hand makes the next run log again)
    path = os.path.join(AUDIT, f"{fid}.json")
    previous = {}
    if os.path.exists(path):
        with open(path, encoding="utf-8") as f:
            previous = json.load(f)
    log = os.path.join(NOTES, f"{run['feature']}-tests.md")
    logged = previous.get("loggedHeader")
    if previous and not logged and os.path.exists(log):
        # Results from before this check: every run was logged, so the last header of this id is the previous run
        headers = [l.rstrip("\n") for l in open(log, encoding="utf-8") if l.startswith(f"## {fid} · ")]
        old_results = sorted((t["name"], t["outcome"]) for t in previous.get("tests", []))
        old_outcome = previous.get("outcome")
        if headers:
            logged = headers[-1]
            previous["loggedFingerprint"] = hashlib.sha256(
                json.dumps([old_outcome, old_results]).encode()).hexdigest()[:16]
    still_there = bool(logged) and os.path.exists(log) and logged in open(log, encoding="utf-8").read()
    skip = still_there and previous.get("loggedFingerprint") == run["fingerprint"]

    run["loggedFingerprint"] = previous.get("loggedFingerprint") if skip else run["fingerprint"]
    run["loggedHeader"] = logged if skip else header
    os.makedirs(AUDIT, exist_ok=True)
    with open(path, "w", encoding="utf-8") as f:
        json.dump(run, f, indent=2, ensure_ascii=False)
        f.write("\n")

    # First line tells the caller what to do: LOG <header> or SKIP <header already in the log>
    print(("SKIP " + logged) if skip else ("LOG " + header))
    return 0


def status_word(cell):
    m = re.match(r'\W*(\w+)', cell)
    return m.group(1).lower() if m else ""


def inventory(feature):
    """Findings table of docs/notes/<feature>-inventory.md: id -> status word"""
    path = os.path.join(NOTES, f"{feature}-inventory.md")
    rows = {}
    with open(path, encoding="utf-8") as f:
        for line in f:
            cells = [c.strip() for c in line.strip().strip("|").split("|")]
            if len(cells) >= 5 and re.fullmatch(r"F\d+", cells[0]):
                rows[cells[0]] = status_word(cells[4])
    return rows


def check_feature(feature):
    rows = inventory(feature)
    tagged = [t for t in scan() if t["id"].startswith(feature + "-")]
    ids = sorted(set(rows) | {t["id"].split("-")[1] for t in tagged}, key=lambda s: int(s[1:]))
    findings = []
    for short in ids:
        fid = f"{feature}-{short}"
        status = rows.get(short)
        active = [t["test"] for t in tagged if t["id"] == fid and t["active"]]
        fixed = [t["test"] for t in tagged if t["id"] == fid and not t["active"]]
        problems = []
        if status is None:
            problems.append("tagged in code but missing from the inventory")
        elif active and status != "confirmed":
            problems.append(f"active tag (red test) but the inventory says '{status}', expected 'confirmed'")
        elif not active and fixed and status != "fixed":
            problems.append(f"only commented tags (fixed) but the inventory says '{status}', expected 'fixed'")
        elif status == "confirmed" and not active:
            problems.append("the inventory says 'confirmed' but no test carries an active tag")
        elif status == "fixed" and not fixed:
            problems.append("the inventory says 'fixed' but no test carries the (commented) tag")
        findings.append({"id": fid, "status": status, "activeTests": active, "fixedTests": fixed,
                         "lastRun": last_run(fid), "problems": problems})
    return {"feature": feature, "ok": not any(f["problems"] for f in findings), "findings": findings}


def features():
    return sorted(os.path.basename(p)[:-len("-inventory.md")]
                  for p in glob.glob(os.path.join(NOTES, "*-inventory.md")))


def cmd_check(args):
    as_json = "--json" in args
    rest = [a for a in args if a != "--json"]
    chosen = rest or features()
    if not chosen:
        print("obscura: no docs/notes/*-inventory.md", file=sys.stderr)
        return 1
    for feature in chosen:
        if not os.path.exists(os.path.join(NOTES, f"{feature}-inventory.md")):
            print(f"obscura: no docs/notes/{feature}-inventory.md", file=sys.stderr)
            return 1
    if as_json and len(chosen) != 1:
        print("obscura: --json takes one feature: obscura finding check --json <feature>", file=sys.stderr)
        return 1

    results = [check_feature(f) for f in chosen]
    if as_json:
        print(json.dumps(results[0], indent=2, ensure_ascii=False))
        return 0 if results[0]["ok"] else 1

    for r in results:
        print(f"{r['feature']} findings (docs/notes/{r['feature']}-inventory.md)")
        for f in r["findings"]:
            run = f["lastRun"]
            last = f"last run {run['outcome']} {run['time'][:16].replace('T', ' ')}" if run else "never run"
            tests = f"{len(f['activeTests'])} active, {len(f['fixedTests'])} fixed"
            print(f"  {f['id']:<8} {(f['status'] or '-'):<10} tests: {tests:<18} {last}")
        for f in r["findings"]:
            for p in f["problems"]:
                print(f"  ! {f['id']}: {p}")
        print("  ok" if r["ok"] else f"  {sum(len(f['problems']) for f in r['findings'])} problem(s)")
    return 0 if all(r["ok"] for r in results) else 1


def cmd_summary(fid, logged="logged"):
    """Plain-language synthesis of the last run, for the terminal only (never logged)"""
    with open(os.path.join(AUDIT, f"{fid}.json"), encoding="utf-8") as f:
        run = json.load(f)
    feature = fid.split("-")[0]
    finding = next((x for x in check_feature(feature)["findings"] if x["id"] == fid), None)
    active = finding["activeTests"] if finding else []
    fixed = finding["fixedTests"] if finding else []
    status = (finding or {}).get("status") or "missing"
    total, passed, failed = run["total"], run["passed"], run["failed"]

    if run["outcome"] == "error":
        verdict = "NO RESULT: the build failed or dotnet stopped before running any test."
        todo = "read the output above, fix the build error, run again"
    elif run["outcome"] == "no tests":
        verdict = "NO TESTS RAN: the filter matched nothing in the built test project."
        todo = "check that the test file is saved and the method names match, run again"
    elif active and failed == total:
        verdict = "RED as expected: every test reproduces the finding."
        todo = "write the fix, comment out the tag, set the inventory row to 'fixed', run again"
    elif active and failed:
        verdict = f"PARTLY RED: {failed} of {total} reproduce the finding; the passing ones show no problem yet."
        todo = "look at the passing cases: wrong input, or already safe? Then fix the red ones"
    elif active:
        verdict = "GREEN, but the tag is still active."
        todo = ("if the fix is written: comment out the tag and set the inventory row to 'fixed'; "
                "if not: the test does not reproduce the attack yet, rework it")
    elif failed:
        verdict = f"REGRESSION: the finding is marked fixed, but {failed} of {total} test(s) fail."
        todo = "find what broke the fix (recent changes), repair it, run again"
    else:
        verdict = "FIX HOLDS: every test of the fixed finding passes."
        todo = "obscura finding check, then obscura precommit before the session commit"

    def short(name):
        # Namespace off: Class.Method(args)
        head, paren, tail = name.partition("(")
        return ".".join(head.split(".")[-2:]) + paren + tail

    line = "-" * 60
    print(f"\n{line}\n{fid} summary (only on screen, not logged)\n{line}")
    print(f"Tests      {total} run: {passed} passed, {failed} failed "
          f"(tags: {len(active)} active, {len(fixed)} fixed)")
    for t in run["tests"]:
        mark = {"Passed": "ok  ", "Failed": "FAIL"}.get(t["outcome"], t["outcome"])
        print(f"  {mark} {short(t['name'])}")
        if t.get("message") and t["outcome"] == "Failed":
            print(f"         {t['message']}")
    print(f"Inventory  {status}")
    for p in (finding or {}).get("problems", []):
        print(f"  ! {p}")
    print(f"Verdict    {verdict}")
    print(f"Next       {todo}")
    if logged == "skipped":
        print(f"Log        not appended: same result as the logged run \"{run['loggedHeader'][3:]}\"")
        print(f"Saved      .dev/audit/{fid}.json (result)")
    else:
        print(f"Saved      docs/notes/{feature}-tests.md (log), .dev/audit/{fid}.json (result)")
    return 0


job, args = sys.argv[1], sys.argv[2:]
if job == "filter":
    sys.exit(cmd_filter(*args))
if job == "record":
    sys.exit(cmd_record(*args))
if job == "summary":
    sys.exit(cmd_summary(*args))
if job == "check":
    sys.exit(cmd_check(args))
sys.exit(f"audit_py: unknown job {job}")
PY
}

# E6-F11 stays as it is; F11 / f11 / F3 work while only one feature has an inventory
finding_id() {
  local id="${1^^}"
  if [[ "$id" =~ ^E[0-9]+-F([0-9]+)$ ]]; then
    printf '%s-F%02d\n' "${id%%-*}" "$((10#${BASH_REMATCH[1]}))"
    return
  fi
  [[ "$id" =~ ^F([0-9]+)$ ]] || die "not a finding id: $1 (e.g. E6-F11)"
  local inventories=("$ROOT"/docs/notes/*-inventory.md)
  [ ${#inventories[@]} -eq 1 ] && [ -f "${inventories[0]}" ] ||
    die "$1 is ambiguous - write the feature too (e.g. E6-F11)"
  local feature
  feature="$(basename "${inventories[0]}" -inventory.md)"
  printf '%s-F%02d\n' "$feature" "$((10#${BASH_REMATCH[1]}))"
}

# obscura finding run <id>
# Runs every test tagged with the id, active (red) or commented (fixed), so it works before and after the fix
# The redacted output goes under a generated header into docs/notes/<feature>-tests.md
# The structured result (from VSTest's TRX file) goes to .dev/audit/<id>.json
cmd_finding_run() {
  [ $# -eq 1 ] || die "usage: obscura finding run <id>   (e.g. E6-F11)"
  local id feature log filter
  id="$(finding_id "$1")"
  feature="${id%%-*}"
  log="$ROOT/docs/notes/$feature-tests.md"

  echo "== $id"
  filter="$(audit_py filter "$id")" ||
    die "no test carries the tag $id (active or commented) in server/Obscura.Api.Tests"

  mkdir -p "$STATE/audit/trx"
  local trx="$STATE/audit/trx/$id.trx"
  local out
  out="$(mktemp)"
  rm -f "$trx"

  take_lock
  db_up
  # pipefail: status = dotnet's exit code, not tee's
  local status=0
  # 9>&-: see step() - MSBuild worker nodes must not inherit the lock
  (cd "$ROOT/server" && dotnet test --filter "$filter" --logger "trx;LogFileName=$trx") 9>&- 2>&1 |
    cmd_redact | tee "$out" || status=$?

  local decision logged=logged
  decision="$(audit_py record "$id" "$trx" "$filter")"
  # Same result as the last logged run of this finding: nothing new for the log
  if [[ "$decision" == SKIP\ * ]]; then
    logged=skipped
  else
    [ -f "$log" ] || printf '# Tests done during %s\n' "$feature" >"$log"
    # Fenced: <repo> would be read as an HTML tag in plain Markdown and disappear
    {
      printf '\n%s\n\n```text\n' "${decision#LOG }"
      cat "$out"
      printf '```\n'
    } >>"$log"
  fi
  rm -f "$out"

  # Only on screen: the log above is the record, this is the reading aid
  audit_py summary "$id" "$logged"
  return "$status"
}

# obscura finding run <id> | obscura finding check [--json] [<feature>]
cmd_finding() {
  local sub="${1:-}"
  shift || true
  case "$sub" in
    run) cmd_finding_run "$@" ;;
    check) audit_py check "$@" ;;
    *) die "usage: obscura finding run <id> | obscura finding check [--json] [<feature>]" ;;
  esac
}

# Fails on any *.bak in the working tree (build output and dependencies left out)
no_bak_files() {
  local found
  found="$(find "$ROOT" \( -name node_modules -o -name .git -o -name bin -o -name obj \) -prune -o -name '*.bak' -print)"
  [ -z "$found" ] && return 0
  echo "${found//"$ROOT"/<repo>}"
  return 1
}

# Fails when an added line in the staged changes contains the home path (public repo)
no_home_in_staged() {
  if git -C "$ROOT" diff --cached -U0 | grep '^+' | grep -n -F -- "$HOME"; then
    return 1
  fi
  return 0
}

# Fails when a staged line is a leftover merge/rebase conflict marker
# git add marks a conflict as resolved without looking inside the file (seen 27.12.2026 after a rebase)
# Exactly git's shapes: "<<<<<<< x", ">>>>>>> x", a line of only "=======" (and "||||||| x" from diff3)
no_conflict_markers_staged() {
  if git -C "$ROOT" diff --cached -U0 | grep -n -E '^\+(<{7} |>{7} |\|{7} |={7}$)'; then
    return 1
  fi
  return 0
}

# obscura precommit: everything a session commit needs, one pass/fail
# The git pre-commit hook can call it
cmd_precommit() {
  [ $# -eq 0 ] || die "usage: obscura precommit"
  take_lock
  local results=()
  local failed=0

  step "tests (findings excluded) + lint + tsc" "$ROOT" cmd_test
  step "finding check" "$ROOT" audit_py check
  step "no *.bak files" "$ROOT" no_bak_files
  step "no home path in staged lines" "$ROOT" no_home_in_staged
  step "no conflict markers in staged lines" "$ROOT" no_conflict_markers_staged

  echo
  printf '%s\n' "${results[@]}"
  if [ "$failed" -eq 0 ]; then
    echo "commit-ready"
  else
    echo "NOT commit-ready"
  fi
  return "$failed"
}

main() {
  local cmd="${1:-}"
  # Drop the command name: "$@" is now only its arguments
  shift || true

  case "$cmd" in
    doctor) cmd_doctor "$@" ;;
    run)    cmd_run "$@" ;;
    serve)  cmd_serve "$@" ;;
    stop)   cmd_stop "$@" ;;
    status) cmd_status "$@" ;;
    logs)   cmd_logs "$@" ;;
    db)     cmd_db "$@" ;;
    users)  cmd_users "$@" ;;
    redact) cmd_redact "$@" ;;
    finding) cmd_finding "$@" ;;
    precommit) cmd_precommit "$@" ;;
    test)   cmd_test "$@" ;;
    help | -h | --help | "") usage ;;
    *) usage >&2; die "unknown command: $cmd" ;;
  esac
}

main "$@"
