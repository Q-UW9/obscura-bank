# E6 steps: Input validation and safe queries

State: 24.12.2026. **20 steps: 9 done, 2 in progress, 9 open.**
Nothing from E6 is committed yet; "done" means done in the working tree. Commits: once per work session.
Server tests: 211 green; `obscura test --findings`: nothing tagged.

| # | Step | Status | Covers | Proof |
|---|---|---|---|---|
| 1 | Start handoff | ✅ 24.12 | D1–D7, M1–M3 | `docs/handoff/2026-12-24-e6-start.md` (Manager's answers appended) |
| 2 | Concept Part 1 (I–VI) | ✅ 24.12 | background for D1–D7 | taught in chat |
| 3 | Note Part 1 (I–VI) | ✅ 24.12 | — | `docs/notes/E6.md`; transcription check open |
| 4 | Concept Part 2 (VII–IX) | ◐ received in chat, not deep-read yet | background for M2, M3 | deep-read continues in step 17 |
| 5 | Burst method agreed | ✅ 24.12 | way of working | CLAUDE.md "Bursts" (Manager, with conditions) |
| 6 | Dev script: findings excluded, `--findings` | ✅ 24.12 | commit gate | untagged tests still run (204 → 211); empty `--findings` exits ok |
| 7 | Inventory skeleton | ✅ 24.12 | M1 (until burst IX) | `docs/notes/E6-inventory.md` |
| 8 | Inventory questions to the Manager | ✅ 24.12 | → new finding F11 | `docs/handoff/2026-12-24-e6-inventory-questions.md` |
| 9 | F02: login email with NUL → 500 | ✅ 24.12 | D5 (Cc/NUL) | `LoginTests.Login_EmailWithNul_…` (3 cases), red → green in `E6-tests.md` |
| 10 | F01: email raw cap 512 before normalising; `ValidRegistration` / `ValidLogin` | ✅ 24.12 | D5 (caps), Manager Q2 | `Register_EmailOverRawCap_…`, `Login_EmailOverRawCap_…`, `*AtRawCap*`; `Infrastructure/TestInputs.cs`; `E6-tests.md` |
| 11 | F03: amount raw cap 32 (transfer amount, history min/max) | ◐ red tests given, not pasted | D5 | `TransferValidatorTests` / `HistoryValidatorTests.Amount_OverRawCap_…` + boundary tests |
| 12 | F04: history raw caps (cursor 20, limit 3, direction 8, from/to 64) | ○ | D5 | — |
| 13 | F11: from/to strict ISO 8601 (`Z` or `±HH:MM`; client `toISOString` passes) | ○ | D5, Manager Q1 | — (existing date-only history tests change) |
| 14 | Burst IV: layers | ○ | D1 (F06, F07), D3 (F09), D4 (415 proof) | — |
| 15 | Burst V: parser differentials | ○ | D2 (F08), D6 (F05), D7 (F10) | — |
| 16 | Burst VI: error responses | ○ | rest of D5, no-echo column, `"\ud800"` | — |
| 17 | Note Part 2 (VII–IX) | ○ | — | deep-read text → handwritten → transcribed; then note step done |
| 18 | Payload tests | ○ | M3 | every text input: never 500, no echo, data unchanged |
| 19 | Source-scanning test + inventory finished | ○ | M2, M1 | optional: inventory drift test |
| 20 | Wrap-up | ○ | all | CLAUDE.md status, progress map, E6-done handoff (commit per D/M) |

✅ done · ◐ in progress · ○ open

## Findings

| Id | What | Step | Status |
|---|---|---|---|
| F01 | email normalised before its raw cap | 10 | fixed |
| F02 | NUL in login email → 500 | 9 | fixed |
| F03 | amount raw cap 32 | 11 | in progress |
| F04 | history raw caps | 12 | open |
| F05 | repeated query parameter: shared helper, explicit 400 | 15 | open |
| F06 | unknown JSON properties accepted | 14 | open |
| F07 | binder failures not our generic 400 | 14 | open |
| F08 | duplicate JSON keys (top level + nested) | 15 | open |
| F09 | body cap 16 KB → 413 (Content-Length + chunked) | 14 | open |
| F10 | two session cookies → unauthenticated | 15 | open |
| F11 | from/to strict ISO 8601 | 13 | open |

## Decisions

None fully closed yet. **D5** partly: F01 and F02 done; F03, F04, F11 and burst VI remain.
