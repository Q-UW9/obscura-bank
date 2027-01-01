# AI usage in Obscura Bank

This project is built with help from Claude (Anthropic), used as a tutor and pair programmer in Claude Code. This file says openly how it is used, and lists every project file that the AI writes **directly**, as opposed to code I type or paste myself after reading it.

## Why this split

Obscura Bank is a Web Technologies course project, and it has two learning goals. They are ranked:

1. **C# / .NET first.** The API (ASP.NET Core minimal APIs, Npgsql + Dapper, xUnit) is the main thing I am here to learn, together with the web security behind each feature.
2. **TypeScript / React second.** I already know them, but the client still carries security logic (session handling, redirects, validation feedback), so I need to understand every line.
3. **CSS last.** The styling serves no learning goal and carries no security logic. Having the AI write it ("vibecoding" it) saves time for the first two goals.

## Who writes what

| Area | Written by | How |
|---|---|---|
| C# (`server/`) | Me | The AI explains the concept and proposes code in the chat. I type or paste it myself, reading every line, and the AI reviews what I wrote. |
| TypeScript / TSX (`client/src/**/*.ts(x)`) | Me | Same as C#. |
| SQL migrations (`db/migrations/`) | Me | Same as C#. |
| Setup and config (Docker, `dotnet`, `npm`, `appsettings`, `vite.config.ts`, git) | Me | The AI guides me step by step. I run every command myself. |
| **CSS** (`client/src/**/*.css`) | **AI, directly** | Written into the files by the AI. I review the result in the browser. |
| **Concept notes** (`docs/notes/E4.md` onwards) | **Me, on paper; AI transcribes** | E4–E5: I write each concept out by hand in my own words. From E6 on: the AI writes the concept text, already in my note format, and I copy it out by hand ("deep-reading", see below). In both cases the AI turns photos of my pages into Markdown without changing or adding content, and lists any mistakes it notices separately for me to fix myself. **Correction 26.12.2026:** none of the E notes is in my own words; see "Deep-reading". |
| **Docs** (this file, handoff notes, earlier concept notes `E1`–`E3`) | **AI, on request** | Drafted by the AI when I ask, then read and corrected by me. |
| **Dev script** (`scripts/dev.sh`) | Me until 24.12.2026; **AI, directly** since 25.12.2026 | Bash tooling (start/stop, tests, DB reset, log redaction), no application or security logic. Up to 24.12 I wrote it in paste mode; since 25.12 the AI edits it directly at my request, checks it (`bash -n`, test runs on temporary files) and shows me the diff. |

The architecture decisions (stack, data model, scope) are made by me in a separate chat and recorded before any code is written.

### Deep-reading (since 06.12.2026)

From E4 on, after the AI has explained a feature's concept, I copy it out by hand on paper. Writing it myself takes longer than typing a Markdown file, but I learn and remember it much better. The AI then only transcribes the photos of my pages into `docs/notes/`: the content, wording and structure stay mine. Mistakes it notices are not fixed in the note; it lists them for me, and I correct the note myself when I revisit the concept.

**Since 24.12.2026 (from E6 on):** concept, note and practice alternate in short rounds of one or two sections. For each round, the AI writes the concept text in the shape of my notes, and I copy it out by hand before practising exactly those sections. For these notes the wording and structure come from the AI; copying them by hand is how I learn them. The transcription rule is unchanged: no changes or additions, and mistakes are listed separately. The E4 and E5 notes keep the description above.

**Correction (26.12.2026):** "the content, wording and structure stay mine" (06.12.2026) was not accurate. The E4 and E5 notes are handwritten copies of the AI's explanations from the chat, reshaped into note form. Copying by hand is the learning step; the content comes from the AI in every E note.

## Files written directly by the AI

Newest first. "Rewritten" means the AI replaced the whole file.

| Date | File | What |
|---|---|---|
| 01.01.2027 | `scripts/dev.sh` | Added: `serve`, also in the README command table (builds the client into `wwwroot` and lets the API serve it, to check the client under the real security headers) |
| 01.01.2027 | `docs/notes/E7.md`, `docs/notes/E7-steps.md` | Transcribed: sections VII–VIII and their I.Q. from my handwritten E7 notes, copied from AI-drafted text (no content changes); the burst IV note step now says "transcribed, to be checked" |
| 01.01.2027 | `scripts/dev.sh` | Changed: `redact` without a file or a pipe stops with a usage message instead of waiting for input |
| 31.12.2026 | `docs/notes/E7.md`, `docs/notes/E7-steps.md` | Transcribed: sections V–VI and their I.Q. from my handwritten E7 notes, copied from AI-drafted text (no content changes); the burst III note step now says "transcribed, to be checked" |
| 31.12.2026 | `scripts/dev.sh`, `README.md` | Added: `doctor` (read-only check of tools, Docker access, client packages and ports, with a fix per problem). README: setup steps and command table updated |
| 29.12.2026 | `docs/notes/E7.md`, `docs/notes/E7-steps.md` | Transcribed: sections III–IV and their I.Q. from my handwritten E7 notes, copied from AI-drafted text (no content changes); the burst II note step now says "transcribed, to be checked" |
| 29.12.2026 | `docs/notes/STEPS-FORMAT.md`, `docs/notes/E7-steps.md` | Created: the format of the per-feature steps files (one section per burst, checklists), read by the progress pane. Converted: the E7 step table to that format (same steps and statuses; inventory and browser check now listed under burst V) |
| 29.12.2026 | `docs/notes/E7-steps.md` | Created: E7 step list (5 bursts: concept, note and practice per burst, status, decision covered and proof per step), from the E7 start handoff and the burst plan |
| 29.12.2026 | `docs/notes/E7-tests.md` | Edited: appended the lint-rule table (line → rule → what it catches) under Burst 1, marked "AI-generated"; added one line under "Purpose" defining that marker; replaced the home paths in the pasted lint log with `<repo>` |
| 29.12.2026 | `docs/notes/E7.md` | Transcribed: the rest of section II and the I.Q. from my handwritten E7 notes, copied from AI-drafted text (no content changes) |
| 28.12.2026 | `docs/notes/E7.md` | Transcribed from my handwritten E7 notes, sections I–II (part), copied from AI-drafted text (no content changes) |
| 27.12.2026 | `scripts/dev.sh` | Edited: `precommit` also fails on leftover merge/rebase conflict markers in staged lines (`<<<<<<<`, `=======`, `>>>>>>>`, `\|\|\|\|\|\|\|`) |
| 27.12.2026 | `docs/notes/E6-tests.md` | Reordered at my request: F13 moved before M1–M3 as description → red run → Fix → green run, the integer-rule entry moved under M2; blocks moved whole, no wording changed; added the F13 `### Fix` paragraph the AI had drafted earlier |
| 27.12.2026 | `docs/notes/E6.md` | Appended section X (After the Audit: one parser per kind, errors per audience, flag tests), transcribed from my handwritten pages copied from AI-drafted text (no content changes) |
| 26.12.2026 | `README.md` | Edited: new opening with a "Status (December 2026)" section (features done, test counts, E6 audit summary, stack, AI use); removed the outdated "pending the instructor's approval" note; "How I will work" renamed "How I work" |
| 26.12.2026 | `AI-USAGE.md`, `README.md` | Edited: dated corrections on note provenance (every E note is based on AI explanations; none in my own words) |
| 25.12.2026 | `scripts/dev.sh` | Edited: `test`, `finding run`, `precommit` and `db reset` take an exclusive lock (`flock` on `.dev/test.lock`), so a second run waits instead of colliding on the shared test database, and names the process holding the lock; programs started by the script (e.g. MSBuild worker nodes) don't inherit the lock; noted in the help text |
| 25.12.2026 | `docs/notes/E6-tests.md` | Restructured at my request: findings in number order (F01–F12, then M1–M3), each as description → red run(s) → Fix → green run(s); blocks moved whole, no wording changed; one added heading `## F10` (that finding had no description) |
| 25.12.2026 | `scripts/dev.sh` | Edited: audit commands `finding run <id>` (runs one finding's tests, red or fixed; redacted log under a generated header in `docs/notes/<feature>-tests.md`, TRX result as JSON in `.dev/audit/`; ends with a screen-only summary: per-test result, inventory status, verdict and next step; a rerun with the same result as the last logged run is not appended again), `finding check [--json]` (finding tags in the tests vs the inventory's status column) and `precommit` (tests + lint + tsc, finding check, no `*.bak`, no home path in staged lines) |
| 25.12.2026 | `scripts/dev.sh` | Edited: new `redact [<file>]` command (replaces repo/home paths in pasted test logs with `<repo>` / `<path>`, incl. terminal-wrapped ones); removed the leftover `# CHANGED:` paste markers in `cmd_test` |
| 24.12.2026 | `docs/notes/E6-steps.md` | Created: E6 step list (status, decision covered and proof per step), kept up to date during the audit |
| 24.12.2026 | `docs/notes/E6.md` | Transcribed from my handwritten E6 notes, Part 1 (I–VI), copied from AI-drafted text (no content changes) |
| 24.12.2026 | `docs/notes/E6-inventory.md` | Created: E6 audit inventory drafted from the code (every input of the 8 endpoints, decision tracking table, suspected findings F01–F10), for me to check against the code |
| 24.12.2026 | `AI-USAGE.md` | Edited: concept notes row and "Deep-reading" section describe the E6 burst method (AI-written concept text copied by hand) |
| 24.12.2026 | `README.md` | Edited: "How I will work" step 4 says that from E6 on the AI drafts the note text I copy by hand |
| 24.12.2026 | `docs/notes/E5-EXPLAIN-ANALYZE.md` | Edited: "Generator" section with the bulk-insert SQL and count query used for the E5 EXPLAIN study (results unchanged) |
| 24.12.2026 | `client/src/index.css` | Edited: `.more.back` variant, a « marker for "Back" links instead of » |
| 24.12.2026 | `client/src/index.css` | Edited: transaction history (E5): compact filter grid, `select` styling and light form controls, `table.history` (fixed columns, in/out colours, tabular amounts), "Load more" width, skeleton bones with shimmer (off under reduced motion), and the date picker (`.dp-*`: trigger, dark popup, day grid, selection; `.panel:has(.datepicker)` lets the popup out of the panel) |
| 23.12.2026 | `README.md` | Edited: threat-model row "Expensive history queries" (keyset paging, limit, B2 rate limiting and statement timeout) |
| 22.12.2026 | `client/src/index.css` | Edited: `.strip.ok` (green success notice) for the transfer form |
| 09.12.2026 | `client/src/index.css` | Edited: `.facts dd.with-action` (value with an inline button) and `.btn.small` (compact button), for the account number's Copy button |
| 09.12.2026 | `docs/notes/E4.md` | Appended E4.3 (account numbers in code & schema), transcribed from my handwritten notes (no content changes) |
| 06.12.2026 | `docs/notes/E4.md` | Transcribed from my handwritten E4 notes, incl. E4.2 account numbers (no content changes) |
| 06.12.2026 | `README.md` | Edited: "How I will work" step 4 mentions handwritten notes |
| 06.12.2026 | `AI-USAGE.md` | Edited: concept notes row and the "Deep-reading" section |
| 04.12.2026 | `README.md` | Edited: threat-model row "Compromised or buggy app wipes or rewrites the ledger" (append-only triggers, least-privilege DB role at deployment) |
| 04.12.2026 | `client/public/favicon.svg` | Rewritten: the Vite default replaced by the Obscura ring from the banner logo (same geometry and colours as `.ring` in `index.css`) |
| 04.12.2026 | `README.md` | Edited: "Running it" section (prerequisites, first run, dev script commands, manual commands) |
| 04.12.2026 | `docs/handoff/2026-11-24-dev-script.md` | Edited: the remaining dev-script decisions (bash in paste mode, migration guard, AI-USAGE wording deferred) |
| 03.12.2026 | `docs/handoff/2026-11-24-dev-script.md` | Edited: added the author's decisions on the dev script (and the open points) |
| 24.11.2026 | `docs/handoff/2026-11-24-dev-script.md` | Handoff note to the Overview Chat: proposal for a dev quick-command script and how to integrate it |
| 22.11.2026 | `client/src/index.css` | Edited: the shell fills the viewport (`min-height` on `.shell`, `flex: 1` on `.body`), so login and register share one frame height; `scrollbar-gutter: stable` on `html` |
| 22.11.2026 | `docs/handoff/2026-11-22-claude-code-frontend.md` | Handoff note to the architecture chat: decisions from the E2 frontend session |
| 22.11.2026 | `AI-USAGE.md` | This file |
| 22.11.2026 | `client/src/index.css` | Rewritten: the Vite template theme replaced by the Obscura look ported from the proposal page (tokens, page frame, panels, buttons, forms, notices) |

Docs written earlier with the AI on request: the concept notes in `docs/notes/` and the feature map `docs/progress.json` (updated through a tool during sessions).

## Rules for adding to this list

- Every file the AI writes or rewrites directly gets a row here in the same change, with the date and a one-line summary.
- Code the AI proposes in the chat that I type or paste myself is not listed file by file. It is covered by the table above.
