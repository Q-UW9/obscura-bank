# E6 Inventory: every input of the API

Audit of every value that enters the API (E6). One row per input. A row is **done** when its *Proving test* names a green test. A gap becomes a **finding** `E6-Fnn`: a red test tagged `[Trait("Finding", "E6-Fnn")]`, listed below, then fixed in its own step (red → fix → green, and the tag is removed).

Drafted 24.12.2026 from the code (endpoints, request records, validators, auth handler) and the existing test names. Complete in burst I–III: later bursts fill rows in, they don't add any.

## Decisions and methods: where each one closes

The acceptance report is built from this table. "Commit" = the session commit that closed it.

| Id | Rule (short) | Burst | Findings | Status | Commit |
|---|---|---|---|---|---|
| D1 | Unknown JSON property → 400; every binder failure → our generic 400 ProblemDetails | IV | F06, F07 | open | |
| D2 | Duplicate JSON key → 400 (top level and nested) | V | F08 | open | |
| D3 | Body cap 16 KB → 413 (Content-Length and chunked) | IV | F09 | open | |
| D4 | Non-JSON `Content-Type` → 415 (proof only) | IV | none expected | open | |
| D5 | Raw caps first; Cc (incl. NUL) in email/recipient → 400 before DB; NUL in password never 500 | I–III, VI | F01–F04, F11 | open | |
| D6 | One shared query helper; repeated parameter → 400 field error | V | F05 | open | |
| D7 | Two `__Host-session` cookies (raw header) → unauthenticated | V | F10 | open | |
| M1 | This inventory, incl. the "Echoes input?" column | I–III | | in progress | |
| M2 | Source-scanning test: no SQL built from strings (grep below as backup) | IX | | open | |
| M3 | Payload tests on every text input; never 500, no echo, data unchanged | VII–VIII | | open | |

## Findings

Suspected = seen in the code, no red test yet. Confirmed = red test exists. Fixed = green, tag removed.

| Id | Where | Problem | Decision | Status |
|---|---|---|---|---|
| F01 | register + login: `email` | Normalised (`Trim`, `ToLowerInvariant`) **before** any length check; no raw cap of 512 | D5 | fixed: `EmailAddress.MaxRawLength` (512) checked first, normalised once; `RegisterValidator` / `LoginValidator` return `ValidRegistration` / `ValidLogin`, no `request.Email!` / `request.Password!` left in the endpoints; both F01 tests green, tags removed, existing E1 tests unchanged (was: 201 / 204 for 513 raw chars of padding + a valid email) |
| F02 | login: `email` | No control-character check (only register runs `EmailAddress.IsValid`). An email containing NUL is sent to `FindByEmailAsync`; PostgreSQL rejects NUL in `text` → expected **500** | D5 | fixed: login rejects Cc (incl. NUL) before any DB access; `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` green, tag removed (was: `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` (3 cases) fails with `PostgresException 22021` from `FindByEmailAsync`) |
| F03 | transfers: `amount`; history: `min`, `max` | No raw cap of 32 before `long.TryParse` | D5 | suspected |
| F04 | history: `cursor`, `limit`, `direction`, `from`, `to` | No raw caps (20 / 3 / 8 / 64 / 64) | D5 | suspected |
| F05 | history: all query parameters | A repeated parameter is rejected only by accident: `Read` joins it into `"5,500"` and the parser fails. No explicit check, no shared helper | D6 | suspected |
| F06 | register, login, transfers: body | Unknown JSON properties are silently ignored | D1 | suspected |
| F07 | register, login, transfers: body | Binder failures (malformed JSON, wrong type, empty body) are not our ProblemDetails: Development throws (`ThrowOnBadRequest`, the developer page shows parser text), other environments return a bare 400 | D1 | suspected |
| F08 | register, login, transfers: body | Duplicate JSON keys accepted, the last one wins | D2 | suspected |
| F09 | all endpoints: body | No body cap of our own; Kestrel default ~30 MB | D3 | suspected |
| F10 | every endpoint that reads the session cookie | Two `__Host-session` cookies: `Request.Cookies` silently picks one | D7 | suspected |
| F11 | history: `from`, `to` | `DateTimeOffset.TryParse` accepts any invariant-culture form (`12/01/2026`, `Dec 1 2026`, date-only, no offset read as UTC). Breaks the E5 decision "ISO 8601 instants with offset or `Z`". Fix: exact formats only (date `T` time to the second, optional fraction up to 7 digits, required `Z` or `±HH:MM`); the client's `toISOString()` shape (`…T23:00:00.000Z`) must pass. Existing tests that accept date-only (`HistoryValidatorTests`, `HistoryEndpointTests`) encode the old behaviour and change in the fix | D5 (Manager 24.12, Q1) | suspected |

## Request-level inputs (headers and the body as a whole)

| Input | Applies to | Source | Raw cap | Rule | Enforced by | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| Body size | all | body | 16 KB (D3) | `Content-Length` > cap → reject before reading; chunked → abort while reading | Kestrel `MaxRequestBodySize` (to add) | 413 ProblemDetails | must be no | **F09** |
| `Content-Type` | register, login, transfers | header | | must be JSON | minimal API binding | 415 | must be no | none yet (D4) |
| Body syntax | register, login, transfers | body | | well-formed JSON object, right types, not empty | JSON binder | 400 generic ProblemDetails | must be no | **F07** |
| Unknown properties | register, login, transfers | body | | only the record's fields | `JsonUnmappedMemberHandling.Disallow` (to add) | 400 generic | must be no | **F06** |
| Duplicate keys | register, login, transfers | body | | each key once, at every depth | .NET 10 `AllowDuplicateProperties = false`, else a `Utf8JsonReader` filter (to add) | 400 generic | must be no | **F08** |
| Repeated query parameter | history (every endpoint with query parameters) | query | | each known parameter at most once | shared query helper (to add) | 400 field error | no (field name only) | `History_InvalidQuery_Returns400Problem` (implicit only, **F05**) |
| Unknown query parameters | history | query | | ignored (agreed E5) | not read | none | no | `History_UnknownParameters_AreIgnored` |
| `Cookie: __Host-session` count | me, account, history, transfers, login, logout | header | | exactly one, counted on the raw header | session handler + login/logout (to add) | 401 (protected); login: new session, nothing revoked; logout: 204, nothing revoked | no | **F10** |

## Per endpoint

Columns: Input, Source, Type, Raw cap, Rule (allowlist), Validator, Error, Echoes input?, Proving test.

### 1. `GET /api/health/db` (anonymous)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| none | | | | reads no request data | | | | `HealthTests` |

### 2. `POST /api/auth/register` (anonymous), body `RegisterRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `email` | body | string? | 512 raw (checked first); 254 after normalising | trim + lowercase, then structure: one `@`, non-empty local part and domain, no whitespace, no Cc | `RegisterValidator` → `EmailAddress.IsValid` (typed value `ValidRegistration`, since F01) | 400 field `email` | no (message names the rule) | `Register_EmailOver254Characters_Returns400`, `Register_InvalidField_Returns400WithThatFieldError`; raw cap: `Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim`, `Register_EmailAtRawCap_IsAccepted`; NUL/Cc: none yet |
| `password` | body | string? | 512 UTF-16 units, before NFKC | 15–128 code points after NFKC; no composition rules | `RegisterValidator` → `PasswordPolicy.HasValidLength` | 400 field `password` | no | `HasValidLength_EnforcesMaximum`, `Register_InvalidField_…`; NUL never 500: none yet |

### 3. `POST /api/auth/login` (anonymous), body `LoginRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `email` | body | string? | 512 raw (checked first); 254 after normalising | non-empty, no Cc (incl. NUL), ≤ 254 after normalising | `LoginValidator.IsAcceptable` (typed value `ValidLogin`, since F01) | 401 generic (every failure) | no | `Login_EmailIsNormalized_Returns204`, `Login_UnknownEmail_TakesAsLongAsWrongPassword`; raw cap: `Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim`, `Login_EmailAtRawCap_StillWorks`; NUL/Cc: `Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500` (F02 fixed) |
| `password` | body | string? | 512 UTF-16 units, before NFKC | non-empty, ≤ 128 code points after NFKC; no minimum | `LoginValidator` → `PasswordPolicy.IsAcceptableForLogin` | 401 generic | no | `Login_PasswordOverMaximum_ReturnsTheSameGeneric401`, `Login_PasswordBelowRegistrationMinimum_StillWorks`; NUL never 500: none yet |
| `__Host-session` (old session, fixation) | cookie | string | none of its own (Kestrel header limits) | 43 base64url chars = 32 bytes, else ignored | `SessionToken.TryHash` | none (ignored) | no | `SessionHttpTests` (fixation) |

### 4. `POST /api/auth/logout` (anonymous)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | none of its own | 43 base64url chars = 32 bytes, else nothing is deleted | `SessionToken.TryHash` | always 204 | no | `Logout_ThenReplayingTheOldCookie_Returns401` |

### 5. `GET /api/me` (session)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | none of its own | 43 base64url chars = 32 bytes; hash found, not idle or absolute-expired | `SessionAuthenticationHandler` → `SessionToken.TryHash`, `SessionStore.FindValidAsync` | 401 | no (Fail reasons are logged, never sent) | `Me_WithoutCookie_Returns401`, `Me_WithForgedCookie_Returns401`, `Me_WithOneCharacterOfARealTokenChanged_Returns401` |

### 6. `GET /api/account` (session)

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `AccountEndpointTests` (anonymous 401, own balance only incl. smuggled ids) |

### 7. `GET /api/account/history` (session), query → `HistoryRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `HistoryEndpointTests` (anonymous 401) |
| `cursor` | query | string? | 20 (D5, **F04**) | digits only (`NumberStyles.None`), > 0 | `HistoryValidator` | 400 field `cursor` | no | `Cursor_Invalid_Is400`; raw cap: **F04** |
| `limit` | query | string? | 3 (**F04**) | digits only, 1–100, rejected not clamped | `HistoryValidator` | 400 field `limit` | no | `Limit_OutsideOneToHundred_Is400`, `Limit_AtTheBounds_IsAccepted`; raw cap: **F04** |
| `from` | query | string? | 64 (**F04**) | strict ISO 8601 instant with `Z` or `±HH:MM` (**F11**; today `DateTimeOffset.TryParse`, any invariant form, no offset → UTC) | `HistoryValidator.ParseTime` | 400 field `from` | no | `Time_FromNotBeforeTo_Is400`; raw cap: **F04** |
| `to` | query | string? | 64 (**F04**) | as `from`; `from < to` | `HistoryValidator.ParseTime` | 400 field `to` | no | `Time_FromNotBeforeTo_Is400`; raw cap: **F04** |
| `direction` | query | string? | 8 (**F04**) | exactly `all` / `in` / `out` | `HistoryValidator` (switch) | 400 field `direction` | no | `Direction_Unknown_Is400`; raw cap: **F04** |
| `min` | query | string? | 32 (D5, **F03**) | digits only (piconero), `min ≤ max` | `HistoryValidator.ParseAmount` | 400 field `min` | no | `Amount_NotDigits_Is400`, `Amount_MinAboveMax_Is400_ButEqualIsFine`; raw cap: **F03** |
| `max` | query | string? | 32 (**F03**) | as `min` | `HistoryValidator.ParseAmount` | 400 field `max` | no | as `min`; raw cap: **F03** |

### 8. `POST /api/transfers` (session), body `TransferRequest`

| Input | Source | Type | Raw cap | Rule | Validator | Error | Echoes input? | Proving test |
|---|---|---|---|---|---|---|---|---|
| `__Host-session` | cookie | string | as in 5 | as in 5 | as in 5 | 401 | no | `TransferEndpointTests` (anonymous 401) |
| `recipient` | body | string? | 64 raw, before normalising | dashes and whitespace removed, uppercase, O→0, I/L→1, then only the Crockford alphabet, 13 characters, Luhn mod N check character (Cc can't pass the alphabet) | `TransferValidator` → `AccountNumber.TryNormalize` | 400 field `recipient`; own account 400; unknown or frozen 404 (identical) | no | `TryNormalize_RawLengthLimit_Is64`, `TryNormalize_RejectsMalformedInput`, `Recipient_WrongCheckCharacter_Is400`, `Transfer_FrozenRecipient_IsIndistinguishableFromAnUnknownNumber`; NUL/Cc: none yet |
| `amount` | body | string? | 32 (D5, **F03**) | digits only (`NumberStyles.None`), within `long`, 1 … `MaxAmount` | `TransferValidator` | 400 field `amount` | no (message shows the configured maximum, not the input) | `Amount_Invalid_Is400`, `Amount_AtTheLimits_IsAccepted`, `Transfer_AboveTheConfiguredMaximum_Returns400_EvenWhenAffordable`; raw cap: **F03** |

Not inputs: no endpoint has route values (no `{id}` anywhere), and no endpoint reads any header other than `Cookie`, `Content-Type` and the body framing (`Content-Length` / `Transfer-Encoding`).

## Safe queries (M2 backup)

All SQL goes through Dapper with `@` parameters; history uses one fixed SQL text with `(@p::type IS NULL OR …)` filters. Backup check until the source-scanning test exists (burst IX), run from `server/Obscura.Api`:

```bash
# SQL built from strings: interpolated or concatenated text passed to Dapper/Npgsql
grep -rnE '\$"|\$"""|string\.Format|string\.Concat' --include=*.cs . | grep -v '/bin/\|/obj/'
```

Expected: no hit inside a Dapper/Npgsql call. Result on 24.12.2026: not run yet.

## Settled questions

1. **`from` / `to` format:** Manager 24.12 (Q1): a finding against E5, not a rule change → **F11**.
2. **The session cookie has no raw cap of its own:** informational. `SessionToken.TryHash` accepts only exactly 32 bytes of base64url; Kestrel limits total header size (32 KB by default). No decision needed.
3. **Typed values for register/login:** Manager 24.12 (Q2): agreed, no separate finding. The F01 fix returns `ValidRegistration` / `ValidLogin`; no `request.Email!` / `request.Password!` left in either endpoint. The existing E1 tests stay green **unchanged** (proof that behaviour is kept). F02 was already fixed minimally (Cc check in `LoginValidator`) before the answer; F01 does the conversion.
4. **Login body: 400 vs 401:** Manager 24.12 (Q3): agreed. *Before binding* (malformed JSON, wrong type, unknown property, duplicate key, > 16 KB, wrong `Content-Type`) → the framework-level 400 / 413 / 415 ProblemDetails. *After binding* → E1's one identical 401 for every failure, including missing or `null` fields and the raw caps (email 512, password 512). Register keeps field-level 400s.
