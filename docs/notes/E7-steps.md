# E7 steps: Security headers

Decisions: `docs/handoff/2026-12-28-e7-start.md` ("Manager's answers", H1–H8). Format of this file: `STEPS-FORMAT.md`.
Rules for every burst: tests red → green in the same session; broken existing behaviour → finding `E7-Fnn`; from burst IV on, an `obscura serve` browser check before every E7 commit that changes the client or the policy. Commits: once per work session.
Server tests: 465 green (state after E6).

## Start
Covers: H1–H8
- [x] **handoff** (28.12): start handoff with the Manager's answers
  - `docs/handoff/2026-12-28-e7-start.md`

## Burst I: How a Browser Loads a Page, Cross-Site Scripting
Covers: H8 (MANIFESTO "never injected as raw HTML")
- [x] **concept** (29.12): I. How a Browser Loads a Page, II. Cross-Site Scripting
  - deep-read text, handwritten
- [x] **note** (29.12): `docs/notes/E7.md` I–II (transcribed)
- [x] **practice** (29.12): ESLint escape-hatch rules
  - `client/eslint.config.js`: `no-restricted-syntax` against `dangerouslySetInnerHTML`, `innerHTML`/`outerHTML` assignments (incl. `el['…']`), `insertAdjacentHTML`; `no-eval`, `no-implied-eval`, `no-new-func`, each with a reason
  - proof: temporary `LintProbe.tsx` (7 errors, deleted, never committed) + clean run; log in `E7-tests.md` "Burst 1"

## Burst II: Response Headers, Content Security Policy
Covers: H2, H3, H5
- [x] **concept** (29.12): III. Response Headers (what a header is, middleware and the pipeline, `OnStarting`), IV. Content Security Policy (directives, fallback to `default-src`, the two policies)
  - deep-read text given
- [x] **note** (29.12): `docs/notes/E7.md` III–IV (transcribed, checked)
- [x] **practice** (29.12): security-headers middleware + CSP
  - one hand-written middleware, first in the pipeline, headers in `Response.OnStarting`
  - CSP by path (`/api` → API policy, else page policy)
  - `UseExceptionHandler` + test-only throwing endpoint → 500 ProblemDetails with every header
  - header theory tests red → green over API 200/401/404/415, 413 (real Kestrel), the 500, unknown `/api`

## Burst III: Framing and Clickjacking, The Other Headers
Covers: H6
- [x] **concept** (31.12): V. Framing and Clickjacking (`frame-ancestors`, `X-Frame-Options`), VI. The Other Headers
- [x] **note** (01.01): `docs/notes/E7.md` V–VI (transcribed, checked)
- [x] **practice** (01.01): the other headers
  - `nosniff`, `Referrer-Policy`, `Permissions-Policy` (Chromium-recognised features only, `clipboard-write=(self)`), COOP, CORP, `X-Frame-Options: DENY` in the middleware
  - `AddServerHeader = false`; no `X-XSS-Protection`, no COEP
  - a test per header

## Burst IV: Serving the Client, Caching
Covers: H1, H4, tooling
- [x] **concept** (01.01): VII. Serving the Client (static files, SPA fallback, `/api` catch-all, `wwwroot`, Vite build options), VIII. Caching
- [ ] ◐ **note**: `docs/notes/E7.md` VII–VIII (transcribed, to be checked by me)
- [x] **practice** (01.01): production serving + caching
  - Vite `build.outDir` → `server/Obscura.Api/wwwroot` (git-ignored), `emptyOutDir: true`, `assetsInlineLimit: 0` (my config)
  - `UseStaticFiles` + page fallback as a middleware (GET/HEAD, no endpoint matched, not `/api`, no file extension → `index.html`); the planned `MapFallbackToFile` + catch-all `/api/{**rest}` turned 415 and 405 into 404 (details: `E7-tests.md`, Burst 4, Round 2)
  - fixture web-root tests: `/`, `/history` → `index.html`; missing `/assets/x.js` → 404; unknown `/api`, any method → JSON 404; pages and static files carry the page headers
  - caching via `StaticFileOptions.OnPrepareResponse` (`no-cache` on `index.html`, `immutable` on hashed assets); `no-store` on `/api` in the middleware
  - `obscura serve` (AI-written in `dev.sh`)
  - threat-model row for the dev-only gap (no CSP in the Vite dev server)

## Burst V: HTTPS and HSTS
Covers: H7, H8
- [ ] **concept**: IX. HTTPS and HSTS
- [ ] **note**: `docs/notes/E7.md` IX
- [ ] **practice**: HSTS
  - `UseHsts()` outside Development (1 year, `includeSubDomains`, no preload)
  - tests: HTTPS + non-localhost → present, HTTP → absent, HTTPS + `localhost` → absent
- [ ] **inventory**: response-headers inventory + drift test
  - "Response headers" section in `docs/notes/E6-inventory.md`; second drift check (real API and page responses vs. the rows)
- [ ] **browser check**: Brave and Firefox, every page incl. Copy and the date picker
  - clean console (no CSP violations, no Permissions-Policy warnings); headers in the Network tab; dated in the E7 note

## Wrap-up
- [ ] **done handoff**: E7-done handoff

## Findings

None yet.

## Decisions

Agreed 28.12 (H1–H8). Closed: none yet; **H8** in progress (ESLint part done in burst I).
