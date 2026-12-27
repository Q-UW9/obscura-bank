# E6 steps: Input validation and safe queries

State: 27.12.2026. **22 steps: all done.** E6 accepted by the Manager (25.12.2026); steps 21–22 are the Manager's checks before E7.
Committed: `c1788e6`, `78350f6`, `19d54d1`, `939947a`. Commits: once per work session.
Server tests: 465 green (452 + 5 in `ErrorScopeTests` + 8 in the integer scan); `obscura finding check`: ok (F01–F13 all fixed). Finding runs: `obscura finding run Fnn` (log in `E6-tests.md`).

| # | Step | Status | Covers | Proof |
|---|---|---|---|---|
| 1 | Start handoff | ✅ 24.12 | D1–D7, M1–M3 | `docs/handoff/2026-12-24-e6-start.md` (Manager's answers appended) |
| 2 | Concept Part 1 (I–VI) | ✅ 24.12 | background for D1–D7 | taught in chat |
| 3 | Note Part 1 (I–VI) | ✅ 24.12 | — | `docs/notes/E6.md`; transcription approved 25.12 |
| 4 | Concept Part 2 (VII–IX) | ✅ 25.12 | background for M2, M3 | taught in chat, deep-read by hand |
| 5 | Burst method agreed | ✅ 24.12 | way of working | CLAUDE.md "Bursts" (Manager, with conditions) |
| 6 | Dev script: findings excluded, `--findings` | ✅ 24.12 | commit gate | untagged tests still run (204 → 211); empty `--findings` exits ok |
| 7 | Inventory skeleton | ✅ 24.12 | M1 (until burst IX) | `docs/notes/E6-inventory.md` |
| 8 | Inventory questions to the Manager | ✅ 24.12 | → new finding F11 | `docs/handoff/2026-12-24-e6-inventory-questions.md` |
| 9 | F02: login email with NUL → 500 | ✅ 24.12 | D5 (Cc/NUL) | `LoginTests.Login_EmailWithNul_…` (3 cases), red → green in `E6-tests.md` |
| 10 | F01: email raw cap 512 before normalising; `ValidRegistration` / `ValidLogin` | ✅ 24.12 | D5 (caps), Manager Q2 | `Register_EmailOverRawCap_…`, `Login_EmailOverRawCap_…`, `*AtRawCap*`; `Infrastructure/TestInputs.cs`; `E6-tests.md` |
| 11 | F03: amount raw cap 32 (transfer amount, history min/max) | ✅ 25.12 | D5 | shared `Accounts/PiconeroAmount`; `TransferValidatorTests` / `HistoryValidatorTests.Amount_OverRawCap_…` + boundary tests |
| 12 | F04: history raw caps (cursor 20, limit 3; direction already safe; from/to moved to F11) | ✅ 25.12 | D5 | `HistoryValidatorTests.Paging_OverRawCap_…`, `Paging_AtRawCap_…`, `Direction_OverRawCap_Is400` |
| 13 | F11: from/to strict ISO 8601 (`Z` or `±HH:MM`; client `toISOString` passes) | ✅ 25.12 | D5, Manager Q1 | `HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400`, `Time_OverRawCap_Is400`, `Time_TrailingNewline_Is400`, `Time_StrictIsoInstant_IsAccepted_AsUtc`; date-only tests moved to full instants |
| 14 | Burst IV: layers | ✅ 25.12 | D1 (F06, F07), D3 (F09), D4 (415 proof) | `Http/RequestBodyTests` (415, unknown property, 21 broken bodies), `Http/BodySizeTests` (real Kestrel; chunked cap counts framing) |
| 15 | Burst V: parser differentials | ✅ 25.12 | D2 (F08), D6 (F05), D7 (F10) | `RequestBodyTests.DuplicateKey_…` (.NET 10 `AllowDuplicateProperties`), `HistoryEndpointTests.History_RepeatedParameter_…` (shared `QueryParameters`), `SessionHttpTests.*TwoSessionCookies*` (`SessionCookie.ReadSingle`) |
| 16 | Burst VI: error responses | ✅ 25.12 | rest of D5, no-echo column, `"\ud800"` | `Http/HostileInputTests` (NUL, BEL, lone surrogate in every text input; password with NUL logs in; no echo); new finding F12 (trailing NUL in numbers) fixed |
| 17 | Note Part 2 (VII–IX) | ✅ 25.12 | — | `docs/notes/E6.md` VII–IX; transcription approved 25.12 |
| 18 | Payload tests | ✅ 25.12 | M3 | `Http/PayloadTests` (98 cases, green: only emails reach SQL as text, stored literally; everything else is typed first) |
| 19 | Source-scanning test + inventory finished | ✅ 25.12 | M2, M1 | `Security/SqlSourceScanTests` (11 green); inventory final pass: every row with a green proving test; drift test `Security/InventoryDriftTests` (green) |
| 20 | Wrap-up | ✅ 25.12 (accepted 25.12, commit `939947a`) | all | `docs/handoff/2026-12-25-e6-done.md` (D/M → commit table) |
| 21 | Section X + F13: status pages only on `/api` | ✅ 27.12 | D1 (F07 side effect) | `docs/notes/E6.md` X; `Http/ErrorScopeTests` (non-API 404 without body; unknown `/api` path stays JSON 404) |
| 22 | One integer helper + M2 scan extension | ✅ 27.12 | F12 rule (Manager 25.12) | `Http/RequestInteger.TryParse` used by `PiconeroAmount` and the history validator; `SqlSourceScanTests.IntegersAreParsedOnlyByTheHelper` + 7 self-tests (red first: 3 hits, incl. `GetUserId`, allow-listed as our own claim) |

✅ done · ◐ in progress · ○ open

## Findings

| Id | What | Step | Status |
|---|---|---|---|
| F01 | email normalised before its raw cap | 10 | fixed |
| F02 | NUL in login email → 500 | 9 | fixed |
| F03 | amount raw cap 32 | 11 | fixed |
| F04 | history raw caps | 12 | fixed |
| F05 | repeated query parameter: shared helper, explicit 400 | 15 | fixed |
| F06 | unknown JSON properties accepted | 14 | fixed |
| F07 | binder failures not our generic 400 | 14 | fixed |
| F08 | duplicate JSON keys (top level + nested) | 15 | fixed |
| F09 | body cap 16 KB → 413 (Content-Length + chunked) | 14 | fixed |
| F10 | two session cookies → unauthenticated | 15 | fixed |
| F11 | from/to strict ISO 8601 | 13 | fixed |
| F12 | trailing NUL accepted in numbers (`long.TryParse`) | 16 | fixed |
| F13 | status pages wrote ProblemDetails outside `/api` | 21 | fixed |

## Decisions

Closed: **D1**, **D3**, **D4** (commit of 25.12, bursts I–IV); **D2**, **D6**, **D7** (burst V). **D5** (F01–F04, F11, F12; burst VI). All decisions D1–D7 closed; M1–M3 remain.
