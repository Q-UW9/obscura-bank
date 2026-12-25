# E6 Inventory: every input of the API

Audit of every value that enters the API (E6). One row per input. A row is **done** when its *Proving test* names a green test. A gap becomes a **finding** `E6-Fnn`: a red test tagged `[Trait("Finding", "E6-Fnn")]`, listed below, then fixed in its own step (red → fix → green, and the tag is commented out, not deleted).

Drafted 24.12.2026 from the code (endpoints, request records, validators, auth handler) and the existing test names. Complete in burst I–III: later bursts fill rows in, they don't add any. Final pass (M1) 25.12.2026: every row names a green proving test; no open finding.

## Decisions and methods: where each one closes

The acceptance report is built from this table. "Commit" = the session commit that closed it.

| Id | Rule (short) | Burst | Findings | Status | Commit |
|---|---|---|---|---|---|
| D1 | Unknown JSON property → 400; every binder failure → our generic 400 ProblemDetails | IV | F06, F07 | done | |
| D2 | Duplicate JSON key → 400 (top level and nested) | V | F08 | done | |
| D3 | Body cap 16 KB → 413 (Content-Length and chunked) | IV | F09 | done | |
| D4 | Non-JSON `Content-Type` → 415 (proof only) | IV | none (proof green from the start) | done | |
| D5 | Raw caps first; Cc (incl. NUL) in email/recipient → 400 before DB; NUL in password never 500 | I–III, VI | F01–F04, F11, F12 | done | |
| D6 | One shared query helper; repeated parameter → 400 field error | V | F05 | done | |
| D7 | Two `__Host-session` cookies (raw header) → unauthenticated | V | F10 | done | |
| M1 | This inventory, incl. the "Echoes input?" column | I–III | | done (final pass 25.12.2026: every row has a green proving test, every "Echoes input?" cell is "no"; kept true by `Security/InventoryDriftTests`: the mapped endpoints must equal the section headings below) | |
| M2 | Source-scanning test: no SQL built from strings (grep below as backup) | IX | | done (`Security/SqlSourceScanTests`: scan of every Dapper/Npgsql file, coverage check of the repositories, 9 self-tests of the scan; one allow-listed line) | |
| M3 | Payload tests on every text input; never 500, no echo, data unchanged | VII–VIII | | done (`Http/PayloadTests`: 98 cases, SQL and quote payloads in every body field, history parameter and the session cookie, all green; NUL, lone surrogate, cap + 1 in `HostileInputTests` and the raw-cap tests) | |

## Findings

Suspected = seen in the code, no red test yet. Confirmed = red test exists. Fixed = green, tag removed.

| Id | Where | Problem | Decision | Status |
|---|---|---|---|---|
| F01 | register + login: `email` | Normalised (`Trim`, `ToLowerInvariant`) **before** any length check; no raw cap of 512 | D5 | fixed: `EmailAddress.MaxRawLength` (512) checked first, normalised once; `RegisterValidator` / `LoginValidator` return `ValidRegistration` / `ValidLogin`, no `request.Email!` / `request.Password!` left in the endpoints; both F01 tests green, tags removed, existing E1 tests unchanged (was: 201 / 204 for 513 raw chars of padding + a valid email) |
| F02 | login: `email` | No control-character check (only register runs `EmailAddress.IsValid`). An email containing NUL is sent to `FindByEmailAsync`; PostgreSQL rejects NUL in `text` → expected **500** | D5 | fixed: login rejects Cc (incl. NUL) before any DB access; `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` green, tag removed (was: `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` (3 cases) fails with `PostgresException 22021` from `FindByEmailAsync`) |
| F03 | transfers: `amount`; history: `min`, `max` | No raw cap of 32 before `long.TryParse` | D5 | fixed: one shared parser `Accounts/PiconeroAmount.TryParse` (raw cap 32, then `NumberStyles.None`) used by `TransferValidator` and `HistoryValidator`; F03 tests green, tags removed; existing amount tests unchanged (was: 33 chars of leading zeros + `1` accepted as 1) |
| F04 | history: `cursor`, `limit` | No raw caps (20 / 3) before the digit parse | D5 | **fixed** (`TryParseDigits` checks `MaxCursorLength` / `MaxLimitLength` first; tag commented out). Was confirmed: `HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses` (cursor, limit) fails: `"000…01"` (21 chars) is accepted as cursor 1, `"0005"` as limit 5. Scope: `direction` is no finding (its exact-match allowlist already rejects anything over 8: `Direction_OverRawCap_Is400`, green from the start); `from` / `to` caps (64) move to F11, because their padding needs the strict format first |
| F05 | history: all query parameters | A repeated parameter is rejected only by accident: `Read` joins it into `"5,500"` and the parser fails. No explicit check, no shared helper | D6 | **fixed** (shared `Http/QueryParameters.ReadSingle`: absent → null, once → value, repeated → field error "Give this parameter only once."; `HistoryEndpoints` reads every parameter through it and returns before the validator; tag commented out). Was confirmed: `HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition` (7 parameters, each copy valid on its own): 400 on the right field, but with the parser's message, not "Give this parameter only once." (6 cases; the `limit` case crashed in setup, a 23503 from a parallel test run on `obscura_test`, not the finding) |
| F06 | register, login, transfers: body | Unknown JSON properties are silently ignored | D1 | **fixed** (`ConfigureHttpJsonOptions` → `JsonUnmappedMemberHandling.Disallow`, global; tag commented out). Was confirmed: `RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing` fails on all 3 endpoints (`"role": "admin"` ignored, the request succeeds and writes a row) |
| F07 | register, login, transfers: body | Binder failures (malformed JSON, wrong type, empty body) are not our ProblemDetails: Development throws (`ThrowOnBadRequest`, the developer page shows parser text), other environments return a bare 400 | D1 | **fixed** (`AddProblemDetails` + `UseStatusCodePages` writing one generic detail for a bare 400; `ThrowOnBadRequest = false` in every environment, Development checked by hand with curl; tag commented out). Was confirmed: `RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing` fails for all 21 cases (3 endpoints × empty, `null`, array, string, cut off, trailing comma, object for a string): bare 400, no `application/problem+json` |
| F08 | register, login, transfers: body | Duplicate JSON keys accepted, the last one wins | D2 | **fixed** (.NET 10 `AllowDuplicateProperties = false` in `ConfigureHttpJsonOptions`, next to F06; also catches `email`/`Email`, so no `Utf8JsonReader` fallback needed; tag commented out). Was confirmed: `RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing` fails for 6 of 9 cases: the same key twice and `email`/`Email` (or `amount`/`Amount`) on all 3 endpoints are accepted and the request succeeds. Nested duplicates (an object where a string belongs) are already the generic 400 (F07), kept as cases |
| F09 | all endpoints: body | No body cap of our own; Kestrel default ~30 MB | D3 | **fixed** (Kestrel `MaxRequestBodySize` = 16 KB; a middleware before authentication reads the body once into a buffer, so the limit fires there and the 413 is caught and becomes ProblemDetails through `UseStatusCodePages`, instead of being swallowed as an IOException by the JSON binder; tag commented out). Chunked: Kestrel counts the chunk framing as well, so the cap is in wire bytes (measured 25.12.2026: one chunk = 13 bytes framing; payload 16,371 read, 16,372 → 413); `BodyWithinCap_IsRead` uses cap − 256 for chunked. Was confirmed: `BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing` (Content-Length and chunked, on real Kestrel via .NET 10 `UseKestrel`) fails: 16 KB + 1 byte is read and reaches the validator (400) instead of 413. `BodyAtCap_IsRead` (both paths) green at the time |
| F10 | every endpoint that reads the session cookie | Two `__Host-session` cookies: `Request.Cookies` silently picks one | D7 | **fixed** (`SessionCookie.ReadSingle` counts on the raw `Cookie` header with the framework parser `CookieHeaderValue.TryParseList`, names compared ignoring case like `Request.Cookies`; exactly one → token, else null; used by the session handler (two = anonymous, `NoResult`), login (no fixation delete) and logout (no revoke, cookie still cleared); tags commented out). Was confirmed: `SessionHttpTests.Me_WithTwoSessionCookies_Returns401` red for `valid, valid` and `unknown, valid` (the **last** cookie wins: 200 as that session; `valid, unknown` is 401 only because the unknown one wins); `Login_WithTwoSessionCookies_IssuesANewSession_AndRevokesNeither` and `Logout_WithTwoSessionCookies_RevokesNeither_ButClearsTheCookie` red (one session is deleted) |
| F11 | history: `from`, `to` | `DateTimeOffset.TryParse` accepts any invariant-culture form (`12/01/2026`, `Dec 1 2026`, date-only, no offset read as UTC). Breaks the E5 decision "ISO 8601 instants with offset or `Z`". Fix: exact formats only (date `T` time to the second, optional fraction up to 7 digits, required `Z` or `±HH:MM`); the client's `toISOString()` shape (`…T23:00:00.000Z`) must pass. Existing tests that accept date-only (`HistoryValidatorTests`, `HistoryEndpointTests`) encode the old behaviour and change in the fix | D5 (Manager 24.12, Q1) | **fixed** (raw cap 64, then `[GeneratedRegex]` shape `…[0-9]{2}(\.[0-9]{1,7})?(Z|[+-][0-9]{2}:[0-9]{2})\z`, then `TryParse` with `AdjustToUniversal` for the values; date-only tests in `HistoryValidatorTests`/`HistoryEndpointTests` moved to full instants; tags commented out). Was confirmed: `HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400` (as `from` and `to`) fails for 8 shapes: no offset, date only, space for `T`, no seconds, 8 fraction digits, `+0200`, `12/01/2026`, `Dec 1 2026`; `Time_OverRawCap_Is400` fails (65-char padded instant accepted). Already rejected today: week date `2026-W49-2`, ordinal `2026-335` (kept as cases). Accepted shapes pinned by `Time_StrictIsoInstant_IsAccepted_AsUtc` (green). Follow-up in the fix: the first regex ended in `$`, which in .NET also matches before a final `\n`; `Time_TrailingNewline_Is400` was red (11:06), fixed with `\z` |
| F12 | transfers: `amount`; history: `cursor`, `limit`, `min`, `max` | `long.TryParse` ignores trailing `'\0'` characters even with `NumberStyles.None`, so `"5\0"` is accepted as 5: breaks "digits only", parser differential (found in burst VI) | D5 | **fixed** (explicit `All(char.IsAsciiDigit)` before `long.TryParse` in `PiconeroAmount.TryParse` and `HistoryValidator.TryParseDigits`; tags commented out; 29/29 green). Was confirmed: `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` red for `cursor`, `limit`, `min`, `max` with `%00` (200, value read as 5 / 1); transfer amount: `Transfer_AmountWithTrailingNul_Is400_NothingWritten` (201 before the fix). NUL in the middle and BEL are rejected |

## Request-level inputs (headers and the body as a whole)

| Input | Applies to | Source | Raw cap | Rule | Enforced by | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| Body size | all | body | 16 KB (D3); approximate for chunked (framing counted, accepted by the Manager 25.12.2026) | `Content-Length` > cap → reject before reading; chunked → abort while reading | Kestrel `MaxRequestBodySize` + body-reading middleware | 413 ProblemDetails | no | `BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing`, `BodyWithinCap_IsRead` (F09, fixed) |
| `Content-Type` | register, login, transfers | header | | must be JSON | minimal API binding | 415 | no | `RequestBodyTests.NonJsonContentType_Returns415_AndChangesNothing` (`text/plain`, form, none) |
| Body syntax | register, login, transfers | body | | well-formed JSON object, right types, not empty | JSON binder → `UseStatusCodePages` | 400 generic ProblemDetails | no | `RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing` (F07, fixed) |
| Unknown properties | register, login, transfers | body | | only the record's fields | `JsonUnmappedMemberHandling.Disallow` (global, since F06) | 400 generic (body: F07) | no | `RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing` (F06, fixed) |
| Duplicate keys | register, login, transfers | body | | each key once, at every depth | .NET 10 `AllowDuplicateProperties = false` (global, since F08) | 400 generic | no | `RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing` (F08, fixed) |
| Repeated query parameter | history (every endpoint with query parameters) | query | | each known parameter at most once | `Http/QueryParameters.ReadSingle` (since F05) | 400 field error | no (field name only) | `History_RepeatedParameter_Returns400_NamingTheRepetition` (7 parameters, F05 fixed) |
| Unknown query parameters | history | query | | ignored (agreed E5) | not read | none | no | `History_UnknownParameters_AreIgnored` |
| `Cookie: __Host-session` count | me, account, history, transfers, login, logout | header | | exactly one, counted on the raw header | `SessionCookie.ReadSingle` in the session handler, login and logout (since F10) | 401 (protected); login: new session, nothing revoked; logout: 204, nothing revoked | no | `SessionHttpTests.Me_WithTwoSessionCookies_Returns401` (3 pairs), `Login_WithTwoSessionCookies_…`, `Logout_WithTwoSessionCookies_…` (F10, fixed) |

## Per endpoint

Columns: Input, Source, Type, Raw cap, Rule (allowlist), Validator, Error, Echoes input?, Proving test.

### 1. `GET /api/health/db` (anonymous)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| none | | | | reads no request data | | | | `HealthTests` |

### 2. `POST /api/auth/register` (anonymous), body `RegisterRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `email` | body | string? | 512 raw (checked first); 254 after normalising | trim + lowercase, then structure: one `@`, non-empty local part and domain, no whitespace, no Cc | `RegisterValidator` → `EmailAddress.IsValid` (typed value `ValidRegistration`, since F01) | 400 field `email` | no (message names the rule) | `Register_EmailOver254Characters_Returns400`, `Register_InvalidField_Returns400WithThatFieldError`; raw cap: `Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim`, `Register_EmailAtRawCap_IsAccepted`; NUL/Cc and lone surrogate: `HostileInputTests.HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten` (400); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |
| `password` | body | string? | 512 UTF-16 units, before NFKC | 15–128 code points after NFKC; no composition rules | `RegisterValidator` → `PasswordPolicy.HasValidLength` | 400 field `password` | no | `HasValidLength_EnforcesMaximum`, `Register_InvalidField_…`; NUL never 500: `HostileInputTests.Register_PasswordWithNul_IsAccepted_AndTheSamePasswordLogsIn` (register 201, login 204), `HostileInputTests.HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten` (login 401; lone surrogate 400); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |

### 3. `POST /api/auth/login` (anonymous), body `LoginRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `email` | body | string? | 512 raw (checked first); 254 after normalising | non-empty, no Cc (incl. NUL), ≤ 254 after normalising | `LoginValidator.IsAcceptable` (typed value `ValidLogin`, since F01) | 401 generic (every failure) | no | `Login_EmailIsNormalized_Returns204`, `Login_UnknownEmail_TakesAsLongAsWrongPassword`; raw cap: `Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim`, `Login_EmailAtRawCap_StillWorks`; NUL/Cc: `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` (F02 fixed); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |
| `password` | body | string? | 512 UTF-16 units, before NFKC | non-empty, ≤ 128 code points after NFKC; no minimum | `LoginValidator` → `PasswordPolicy.IsAcceptableForLogin` | 401 generic | no | `Login_PasswordOverMaximum_ReturnsTheSameGeneric401`, `Login_PasswordBelowRegistrationMinimum_StillWorks`; NUL never 500: `HostileInputTests.Register_PasswordWithNul_IsAccepted_AndTheSamePasswordLogsIn` (register 201, login 204), `HostileInputTests.HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten` (login 401; lone surrogate 400); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |
| `__Host-session` (old session, fixation) | cookie | string | none of its own (Kestrel header limits) | exactly one cookie (counted on the raw header, F10), 43 base64url chars = 32 bytes, else ignored | `SessionCookie.ReadSingle` → `SessionToken.TryHash` | none (ignored; two cookies: nothing revoked) | no | `SessionHttpTests` (fixation), `SessionHttpTests.*TwoSessionCookies*` (F10) |

### 4. `POST /api/auth/logout` (anonymous)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | none of its own | exactly one cookie (F10), 43 base64url chars = 32 bytes, else nothing is deleted | `SessionCookie.ReadSingle` → `SessionToken.TryHash` | always 204, cookie cleared | no | `Logout_ThenReplayingTheOldCookie_Returns401`, `SessionHttpTests.*TwoSessionCookies*` (F10) |

### 5. `GET /api/me` (session)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | none of its own | exactly one cookie (two = anonymous, F10); 43 base64url chars = 32 bytes; hash found, not idle or absolute-expired | `SessionAuthenticationHandler` → `SessionCookie.ReadSingle`, `SessionToken.TryHash`, `SessionStore.FindValidAsync` | 401 | no (Fail reasons are logged, never sent) | `Me_WithoutCookie_Returns401`, `Me_WithForgedCookie_Returns401`, `Me_WithOneCharacterOfARealTokenChanged_Returns401`, `SessionHttpTests.*TwoSessionCookies*` (F10), `PayloadTests.Me_SqlPayloadAsSessionCookie_Is401_DataUnchanged` |

### 6. `GET /api/account` (session)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `AccountEndpointTests` (anonymous 401, own balance only incl. smuggled ids) |

### 7. `GET /api/account/history` (session), query → `HistoryRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `HistoryEndpointTests` (anonymous 401) |
| `cursor` | query | string? | 20 (D5, F04) | ASCII digits only (explicit check, F12), > 0 | `HistoryValidator` | 400 field `cursor` | no | `Cursor_Invalid_Is400`; raw cap: `Paging_OverRawCap_Is400_EvenIfItParses`, `Paging_AtRawCap_IsAccepted` (F04, fixed); `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `limit` | query | string? | 3 (F04) | ASCII digits only (F12), 1–100, rejected not clamped | `HistoryValidator` | 400 field `limit` | no | `Limit_OutsideOneToHundred_Is400`, `Limit_AtTheBounds_IsAccepted`; raw cap: `Paging_OverRawCap_Is400_EvenIfItParses`, `Paging_AtRawCap_IsAccepted` (F04, fixed); `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `from` | query | string? | 64 (F11) | strict ISO 8601 instant with `Z` or `±HH:MM` (F11, fixed: regex shape, then `TryParse` for values, converted to UTC) | `HistoryValidator.ParseTime` | 400 field `from` | no | `Time_FromNotBeforeTo_Is400`, `Time_NotAStrictIsoInstant_Is400`, `Time_StrictIsoInstant_IsAccepted_AsUtc`; raw cap: `Time_OverRawCap_Is400` (F11, fixed); `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `to` | query | string? | 64 (F11) | as `from`; `from < to` | `HistoryValidator.ParseTime` | 400 field `to` | no | `Time_FromNotBeforeTo_Is400`, `Time_NotAStrictIsoInstant_Is400`, `Time_StrictIsoInstant_IsAccepted_AsUtc`; raw cap: `Time_OverRawCap_Is400` (F11, fixed); `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `direction` | query | string? | 8 (enforced by the exact-match allowlist) | exactly `all` / `in` / `out` | `HistoryValidator` (switch) | 400 field `direction` | no | `Direction_Unknown_Is400`; raw cap: `Direction_OverRawCap_Is400`; `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `min` | query | string? | 32 (checked first) | ASCII digits only (piconero, F12), `min ≤ max` | `HistoryValidator.ParseAmount` → `PiconeroAmount.TryParse` | 400 field `min` | no | `Amount_NotDigits_Is400`, `Amount_MinAboveMax_Is400_ButEqualIsFine`; raw cap: `Amount_OverRawCap_Is400_EvenIfItParsesAsOne` (min, max), `Amount_AtRawCap_IsAccepted`; `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |
| `max` | query | string? | 32 (checked first) | as `min` | `HistoryValidator.ParseAmount` → `PiconeroAmount.TryParse` | 400 field `max` | no | as `min`; `HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` (NUL, BEL, lone surrogate, echo), `PayloadTests.History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged`; repeated: `History_RepeatedParameter_Returns400_NamingTheRepetition` (F05) |

### 8. `POST /api/transfers` (session), body `TransferRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `TransferEndpointTests` (anonymous 401) |
| `recipient` | body | string? | 64 raw, before normalising | dashes and whitespace removed, uppercase, O→0, I/L→1, then only the Crockford alphabet, 13 characters, Luhn mod N check character (Cc can't pass the alphabet) | `TransferValidator` → `AccountNumber.TryNormalize` | 400 field `recipient`; own account 400; unknown or frozen 404 (identical) | no | `TryNormalize_RawLengthLimit_Is64`, `TryNormalize_RejectsMalformedInput`, `Recipient_WrongCheckCharacter_Is400`, `Transfer_FrozenRecipient_IsIndistinguishableFromAnUnknownNumber`; NUL/Cc and lone surrogate: `HostileInputTests.HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten` (400); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |
| `amount` | body | string? | 32 (checked first) | ASCII digits only (explicit check, F12), within `long`, 1 … `MaxAmount` | `TransferValidator` → `PiconeroAmount.TryParse` | 400 field `amount` | no (message shows the configured maximum, not the input) | `Amount_Invalid_Is400`, `Amount_AtTheLimits_IsAccepted`, `Transfer_AboveTheConfiguredMaximum_Returns400_EvenWhenAffordable`; raw cap: `Amount_OverRawCap_Is400_EvenIfItParsesAsOne`, `Amount_AtRawCap_IsAccepted`; NUL/Cc/lone surrogate: `HostileInputTests.HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten`; trailing NUL: `Transfer_AmountWithTrailingNul_Is400_NothingWritten` (F12); SQL/quote payloads: `PayloadTests.SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged` |

Not inputs: no endpoint has route values (no `{id}` anywhere), and no endpoint reads any header other than `Cookie`, `Content-Type` and the body framing (`Content-Length` / `Transfer-Encoding`).

## Safe queries (M2 backup)

All SQL goes through Dapper with `@` parameters; history uses one fixed SQL text with `(@p::type IS NULL OR …)` filters. Backup check next to the source-scanning test (`SqlSourceScanTests`, which can't see SQL built in another file and passed in), run from `server/Obscura.Api`:

```bash
# SQL built from strings: interpolated or concatenated text passed to Dapper/Npgsql
grep -rnE '\$"|\$"""|string\.Format|string\.Concat' --include=*.cs . | grep -v '/bin/\|/obj/'
```

Expected: no hit inside a Dapper/Npgsql call. Result on 25.12.2026: 10 hits in the whole project, all error messages or display formatting (`Register.cs`, `Transfer.cs`, `HistoryQuery.cs`, `TransferEndpoints.cs`, `PasswordHasher.cs` PHC string, `AccountNumber.Format`); the only one in a Dapper/Npgsql file is the exception message in `Data/MigrationRunner.cs:13`, allow-listed in `SqlSourceScanTests` with its reason. No `" +` concatenation or `StringBuilder` in any Dapper/Npgsql file.

## Settled questions

1. **`from` / `to` format:** Manager 24.12 (Q1): a finding against E5, not a rule change → **F11**.
2. **The session cookie has no raw cap of its own:** informational. `SessionToken.TryHash` accepts only exactly 32 bytes of base64url; Kestrel limits total header size (32 KB by default). No decision needed.
3. **Typed values for register/login:** Manager 24.12 (Q2): agreed, no separate finding. The F01 fix returns `ValidRegistration` / `ValidLogin`; no `request.Email!` / `request.Password!` left in either endpoint. The existing E1 tests stay green **unchanged** (proof that behaviour is kept). F02 was already fixed minimally (Cc check in `LoginValidator`) before the answer; F01 does the conversion.
4. **Login body: 400 vs 401:** Manager 24.12 (Q3): agreed. *Before binding* (malformed JSON, wrong type, unknown property, duplicate key, > 16 KB, wrong `Content-Type`) → the framework-level 400 / 413 / 415 ProblemDetails. *After binding* → E1's one identical 401 for every failure, including missing or `null` fields and the raw caps (email 512, password 512). Register keeps field-level 400s.
