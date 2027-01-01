# Purpose

This file contains notes written by the developer.

Exceptions written by the AI are marked with an `AI-generated` note directly below them.

## Note types

> [!NOTE] - N00 *means*
    > AI-generated: the paragraph above, copied char by char in order to acknowledge.

## Burst 1

### Test

```tsx
    // TEMPORARY (E7): proves the escape-hatch rules fail the lint - delete after the run, never commit
    export function LintProbe() {
    const el = document.createElement('div')
    el.innerHTML = '<b>x</b>'
    el['outerHTML'] = '<b>x</b>'
    el.insertAdjacentHTML('beforeend', '<b>x</b>')
    eval('1 + 1')
    setTimeout('console.log(1)', 0)
    new Function('return 1')
    return <div dangerouslySetInnerHTML={{ __html: '<b>x</b>' }} />
    }
```

### Results

*Command ran*: `obscura test --client`

```
    == client lint

    > client@0.0.0 lint
    > eslint .


    <repo>/client/src/LintProbe.tsx
    4:3   error    No innerHTML/outerHTML assignments (E7): use textContent or React                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                no-restricted-syntax
    5:3   error    No innerHTML/outerHTML assignments (E7): use textContent or React                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                no-restricted-syntax
    6:3   error    No insertAdjacentHTML (E7): build elements with React                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            no-restricted-syntax
    7:3   warning  Compilation Skipped: The 'eval' function is not supported

    Eval is an anti-pattern in JavaScript, and the code executed cannot be evaluated by React Compiler.

    <repo>/client/src/LintProbe.tsx:7:3
    5 |   el['outerHTML'] = '<b>x</b>'
    6 |   el.insertAdjacentHTML('beforeend', '<b>x</b>')
    >  7 |   eval('1 + 1')
        |   ^^^^ The 'eval' function is not supported
    8 |   setTimeout('console.log(1)', 0)
    9 |   new Function('return 1')
    10 |   return <div dangerouslySetInnerHTML={{ __html: '<b>x</b>' }} />

    react-hooks/unsupported-syntax
    7:3   error    `eval` can be harmful                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            no-eval
    8:3   error    Implied eval. Consider passing a function instead of a string                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    no-implied-eval
    9:3   error    The Function constructor is eval                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 no-new-func
    10:15  error    No dangerouslySetInnerHTML (E7): render text with {value}, React escapes it                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      no-restricted-syntax

    ✖ 8 problems (7 errors, 1 warning)

    == client types

    client lint: FAILED
    client types: ok
```

### Notes

The following rules succesfully fired and were violated:

| Line | Rule | Catches |
|---|---|---|
| 4, 5 | our `innerHTML` / `outerHTML` selector | both spellings, `el.innerHTML` and `el['outerHTML']` |
| 6 | our `insertAdjacentHTML` selector | |
| 7 | `no-eval` | |
| 8 | `no-implied-eval` | the string in `setTimeout` |
| 9 | `no-new-func` | |
| 10 | our `dangerouslySetInnerHTML` selector | |

> [!NOTE]
> AI-generated: the table above.

## Burst 2

### Test

*Command ran*: obscura test --filter "SecurityHeadersTests|BodySizeTests"

```
    [xUnit.net 00:00:33.11]   Finished:    Obscura.Api.Tests
    Obscura.Api.Tests Test net10.0 fehlerhaft mit 7 Fehler(n) (34,2s)
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(102): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500Proble
        m_WithTheApiPolicy (1s 616ms): Fehlermeldung: System.InvalidOperationExcep
        tion : E7 test
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.ThrowingPathFilter.<>c.<
        Configure>b__0_2(HttpContext _) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 1
        02
            at Microsoft.AspNetCore.Builder.Extensions.MapMiddleware.InvokeCore(Htt
        pContext context, PathString matchedPath, PathString remainingPath)
            at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(Ht
        tpContext context)
            at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(
        HttpContext context)
            at Program.<>c.<<<Main>$>b__0_6>d.MoveNext() in <repo>
        /server/Obscura.Api/Program.cs:line 159
        --- End of stack trace from previous location ---
            at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(Ht
        tpContext context)
            at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23
        _0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
        --- End of stack trace from previous location ---
            at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMes
        sage request, CancellationToken cancellationToken)
            at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.Sen
        dAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
            at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessag
        e request, HttpCompletionOption completionOption, CancellationTokenSource 
        cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, Cance
        llationToken originalCancellationToken)
            at Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500
        Problem_WithTheApiPolicy() in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 75
            at Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500
        Problem_WithTheApiPolicy() in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 80
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(51): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheApiPolic
        y(kind: "200 health", expected: OK) (313ms): Fehlermeldung: Assert.Equal()
        Failure: Strings differ
        Expected: "default-src 'none'; frame-ancestors 'none"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheAp
        iPolicy(String kind, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersT
        ests.cs:line 51
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(51): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheApiPolic
        y(kind: "404 unknown path", expected: NotFound) (23ms): Fehlermeldung: Ass
        ert.Equal() Failure: Strings differ
        Expected: "default-src 'none'; frame-ancestors 'none"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheAp
        iPolicy(String kind, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersT
        ests.cs:line 51
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(51): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheApiPolic
        y(kind: "415 not JSON", expected: UnsupportedMediaType) (13ms): Fehlermeld
        ung: Assert.Equal() Failure: Strings differ
        Expected: "default-src 'none'; frame-ancestors 'none"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheAp
        iPolicy(String kind, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersT
        ests.cs:line 51
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(51): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheApiPolic
        y(kind: "401 anonymous", expected: Unauthorized) (9ms): Fehlermeldung: Ass
        ert.Equal() Failure: Strings differ
        Expected: "default-src 'none'; frame-ancestors 'none"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.ApiResponse_CarriesTheAp
        iPolicy(String kind, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersT
        ests.cs:line 51
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(60): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.PagePath_CarriesThePagePolicy 
        (3ms): Fehlermeldung: Assert.Equal() Failure: Strings differ
        Expected: "default-src 'self'; script-src 'self'; st"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.PagePath_CarriesThePageP
        olicy() in <repo>/server/Obs
        cura.Api.Tests/Http/SecurityHeadersTests.cs:line 60
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/BodySizeTests.cs(71): error TESTERROR: 
        Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_413_CarriesTheApiPolicy (
        167ms): Fehlermeldung: Assert.Equal() Failure: Strings differ
        Expected: "default-src 'none'; frame-ancestors 'none"···
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_413_CarriesTheApiPo
        licy() in <repo>/server/Obsc
        ura.Api.Tests/Http/BodySizeTests.cs:line 71
        --- End of stack trace from previous location ---

    Testzusammenfassung: insgesamt: 11; fehlgeschlagen: 7; erfolgreich: 4; übersprungen: 0; Dauer: 34,2 Sek.
    Erstellen von fehlerhaft mit 7 Fehler(n) in 42,1s

    server tests (E6 findings excluded): FAILED
```

*After applying the middleware fix `SecurityHeaders.cs` ...*:

```
    Testzusammenfassung: insgesamt: 11; fehlgeschlagen: 0; erfolgreich: 11; übersprungen: 0; Dauer: 2,5 Sek.
    Erstellen von Erfolgreich in 4,8s

    server tests (E6 findings excluded): ok
```

## Burst 3

### Tests

`obscura test --filter "SecurityHeadersTests|BodySizeTests"`

```
    Obscura.Api.Tests Test net10.0 fehlerhaft mit 8 Fehler(n) (2,2s)
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500Problem_WithTheApiPolicy (399ms): Fehlermeld
        ung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500Problem_WithTheApiPolicy() in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 138
            at Obscura.Api.Tests.Http.SecurityHeadersTests.UnhandledException_Is500Problem_WithTheApiPolicy() in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 138
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(kind: "200 health") (2ms): Feh
        lermeldung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(String kind) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 100
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(kind: "404 unknown path") (1ms
        ): Fehlermeldung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(String kind) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 100
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(kind: "415 not JSON") (1ms): F
        ehlermeldung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(String kind) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 100
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(kind: "page /history") (1ms): 
        Fehlermeldung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(String kind) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 100
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(kind: "401 anonymous") (2ms): 
        Fehlermeldung: Assert.Equal() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.SecurityHeadersTests.EveryResponse_CarriesTheSharedHeaders(String kind) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 100
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs(47): error TESTERROR: 
        Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_413_CarriesTheSecurityHeaders (139ms): Fehlermeldung: Assert.Eq
        ual() Failure: Dictionaries differ
        Expected: [["X-Content-Type-Options"] = "nosniff", ["Referrer-Policy"] = "no-referrer", ["Permissions-Policy"] =
        "accelerometer=(), autoplay=(), camera=(), clipboar"···, ["Cross-Origin-Opener-Policy"] = "same-origin", ["Cros
        s-Origin-Resource-Policy"] = "same-origin", ···]
        Actual:   [["X-Content-Type-Options"] = null, ["Referrer-Policy"] = null, ["Permissions-Policy"] = null, ["Cross
        -Origin-Opener-Policy"] = null, ["Cross-Origin-Resource-Policy"] = null, ···]
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.SecurityHeadersTests.AssertSharedHeaders(HttpResponseMessage response) in <repo>
        /server/Obscura.Api.Tests/Http/SecurityHeadersTests.cs:line 47
            at Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_413_CarriesTheSecurityHeaders() in <repo>
        /server/Obscura.Api.Tests/Http/BodySizeTests.cs:line 73
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/BodySizeTests.cs(84): error TESTERROR: 
        Obscura.Api.Tests.Http.BodySizeTests.RealKestrel_SendsNoServerHeader (108ms): Fehlermeldung: Assert.False() Fail
        ure
        Expected: False
        Actual:   True
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.BodySizeTests.RealKestrel_SendsNoServerHeader() in <repo>
        /server/Obscura.Api.Tests/Http/BodySizeTests.cs:line 84
        --- End of stack trace from previous location ---

    Testzusammenfassung: insgesamt: 19; fehlgeschlagen: 8; erfolgreich: 11; übersprungen: 0; Dauer: 2,2 Sek.
    Erstellen von fehlerhaft mit 8 Fehler(n) in 5,6s

    server tests (E6 findings excluded): FAILED
```

The red run came out as predicted:
- 5 `EveryResponse` cases, the 500 and the 413 show all six shared headers as `null`.
- `RealKestrel_SendsNoServerHeader` fails because `Server` is present.
- The 2 `LeftOutHeader` guards and the 6 CSP tests are green.

### Fix

- The header middleware (`Http/SecurityHeaders.cs`) sets six more headers in the same `OnStarting` callback as the CSP, identical on every response (API, pages, errors including the 413 and the 500):
    `X-Content-Type-Options: nosniff` = The browser trusts `Content-Type` and never guesses a script from the content.
    `X-Frame-Options: DENY` = No framing for browsers without CSP `frame-ancestors`.
    `Referrer-Policy: no-referrer` = Our URLs, including the history filters, are never sent to another site.
    `Permissions-Policy` = Every Chromium-based browser feature is denied. Only `clipboard-write=(self)` is used for the [Copy] button.
    `Cross-Origin-Opener-Policy: same-origin` = There is no window handle between our tab and another origin's.
    `Cross-Origin-Resource-Policy: same-origin` = Other origins cannot load our responses as resources.
- Typed header properties where *ASP.NET Core* has them, the string indexer for the newer headers. Both replace the value, so each header is sent once.
- `Server: Kestrel` is switched off in *Kestrel* itself, via `AddServerHeader = false` in `ConfigureKestrel`. Kestrel writes it after `OnStarting`, so the middleware cannot remove it reliably.
- `X-XSS-Protection` and *COEP* were left out on purpose and guarded by the tests.

```
    Testzusammenfassung: insgesamt: 19; fehlgeschlagen: 0; erfolgreich: 19; übersprungen: 0; Dauer: 2,1 Sek.
    Erstellen von Erfolgreich in 3,6s
```

## Burst 4

### Tests Round 1

#### Tests

The new test class runs the API on a small fake build of the client: a temporary folder holding `index.html` and one hashed JavaScript file, so the results never depend on whether a real build exists on the machine. 
The tests check that page routes such as `/` and `/history` are answered with `index.html`, which the browser must revalidate before every use, and that a hashed asset is served with a cache lifetime of one year.
A missing asset must be a plain, empty 404 and never the HTML page.
Unknown paths under `/api` must return a JSON 404 with any method, and a real API path called with the wrong method must return the same JSON 404 instead of a 405.
Finally, every API response, including errors, must forbid caching entirely, because balances and history are private. The missing-asset and unknonw-path tests already pass today; they are guards for the moment the fallback to `index.html` is added.

> [!NOTE] - N00

`obscura test --filter ClientServingTests`

```
    Obscura.Api.Tests Test net10.0 fehlerhaft mit 7 Fehler(n) (2,4s)
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(68): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.HashedAsset_IsServed_Immutable (110ms): Fehlermeldung: Assert.Equal() 
        Failure: Values differ
        Expected: OK
        Actual:   NotFound
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.HashedAsset_IsServed_Immutable() in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 68
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(120): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(path: "/api/health/db", expected: OK) (129ms): F
        ehlermeldung: Assert.Equal() Failure: Strings differ
        Expected: "no-store"
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(String path, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 120
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(120): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(path: "/api/me", expected: Unauthorized) (103ms)
        : Fehlermeldung: Assert.Equal() Failure: Strings differ
        Expected: "no-store"
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(String path, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 120
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(120): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(path: "/api/nope", expected: NotFound) (99ms): F
        ehlermeldung: Assert.Equal() Failure: Strings differ
        Expected: "no-store"
        Actual:   null
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.ApiResponse_IsNoStore(String path, HttpStatusCode expected) in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 120
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(55): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.PageRoute_ServesIndexHtml_NoCache(path: "/") (102ms): Fehlermeldung: A
        ssert.Equal() Failure: Values differ
        Expected: OK
        Actual:   NotFound
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.PageRoute_ServesIndexHtml_NoCache(String path) in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 55
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(55): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.PageRoute_ServesIndexHtml_NoCache(path: "/history") (112ms): Fehlermel
        dung: Assert.Equal() Failure: Values differ
        Expected: OK
        Actual:   NotFound
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.PageRoute_ServesIndexHtml_NoCache(String path) in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 55
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ClientServingTests.cs(106): error TESTERROR: 
        Obscura.Api.Tests.Http.ClientServingTests.WrongMethodOnRealEndpoint_IsJson404 (117ms): Fehlermeldung: Assert.Equ
        al() Failure: Values differ
        Expected: NotFound
        Actual:   MethodNotAllowed
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ClientServingTests.WrongMethodOnRealEndpoint_IsJson404() in <repo>
        /server/Obscura.Api.Tests/Http/ClientServingTests.cs:line 106
        --- End of stack trace from previous location ---

    Testzusammenfassung: insgesamt: 12; fehlgeschlagen: 7; erfolgreich: 5; übersprungen: 0; Dauer: 2,4 Sek.
    Erstellen von fehlerhaft mit 7 Fehler(n) in 6,6s

    server tests (E6 findings excluded): FAILED
```

#### Fix

The API could not serve the client at all: page routes and assets were answered with a 404 and no response said whether it may be cached. The server now delivers the files of the built client and answers page routes with `index.html`, so reloading a page such as `/history` works.
Each kind of response received its own caching rule: hashes assets are kept for a year, `index.html` is revalidated before every use and API responses *are never stored*. 
A rule that catches every unknown path under `/api` was added, so that these paths return a JSON 404 and never the HTML page. 
All 12 tests of the new class passed after this change.

> [!NOTE] - N00

### Tests Round 2

#### Meta

This round was not planned. The new tests of Round 1 were all green, but they only describe the new behaviour, so they could not show that something older had broken. 
The full suite did: tests written during E6 for rules that had nothing to do with serving the client suddenly failed. This is called a [regression], meaning that a change breaks something that worked before, and a test that catches it is a regression test.
The issue was found before the commit, so the faulty version never reached the repository.
The lesson is that a green run of the new tests is not enough, and that the full test suite is to run after every change that affects all requests, such as routing or middleware.

> [!NOTE] - N00

#### Tests

The full test suite was run to check that the serving client had not changed anything that worked before.
Ten tests send a request body that is not a JSON and expect a 415, but received a 404, because the rule for unknown `/api` paths accepts any kind of content and answered in place of the real endpoint.
One test checks the error page of a crashing request, but the same rule answered before the crash could happen.
The last test compares the API's routes with the input inventory and reported two new routes as undocumented.
The 405 for a wrong method has become a 404 for the same reason, which Round 1 had wrongly accepted as intended.

> [!NOTE] - N00

(the red run: 492 tests, 12 failing)

#### Fix

Both routes from Round 1 were removed, because a route that matches every path also hides the precise errors of the real endpoints.
Page requests are now recognised by a small stept that runs before the files are served: it hands out `index.html` only if no endpoint matches, the path is not under `/api` and it does not look like a file.
An unknown `/api` path therefore matches nothing and keeps the JSON 404 it always had, while the 415 and 405 of the real endpoints are back.
The wrong-method test was corrected to expect the 405 again and now guards against the same mistake. 
No new routes exist, so the inventory did not need to change.

> [!NOTE] - N00

```
    Obscura.Api.Tests Test net10.0 fehlerhaft mit 2 Fehler(n) (45,1s)
        <repo>/server/Obscura.Api.Tests/Http/ErrorScopeTests.cs(46): error TESTERROR: 
        Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/history") (3ms): Fehlermeldun
        g: Assert.Equal() Failure: Values differ
        Expected: NotFound
        Actual:   OK
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(String path) in <repo>
        /server/Obscura.Api.Tests/Http/ErrorScopeTests.cs:line 46
        --- End of stack trace from previous location ---
        <repo>/server/Obscura.Api.Tests/Http/ErrorScopeTests.cs(46): error TESTERROR: 
        Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/apix") (1ms): Fehlermeldung: 
        Assert.Equal() Failure: Values differ
        Expected: NotFound
        Actual:   OK
        Stapelverfolgung:
            at Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(String path) in <repo>
        /server/Obscura.Api.Tests/Http/ErrorScopeTests.cs:line 46
        --- End of stack trace from previous location ---

    Testzusammenfassung: insgesamt: 492; fehlgeschlagen: 2; erfolgreich: 490; übersprungen: 0; Dauer: 45,1 Sek.
    Erstellen von fehlerhaft mit 2 Fehler(n) in 46,0s
    == client lint
```

(2 out of 492 were still red!)

### Tests Round 3

#### Meta

The run that confirmed the fix of Round 2 showed two new failures. Between the two runs the client had been built for the first time, so a real build now existed on the machine.
The application behaved correctly; the tests were at fault, because their result depended on files that happened to be there. 
Such a test can pass on one machine and fail on another with the same code.

> [!NOTE] - N00

#### Tests

Two tests from the E6 check that an error on a page is a plain 404 without a JSON body. 
They were written when the API served no pages and they ran against the real folder of the built client.
As soon as that folder was filled, `/history` and `/apix` were answered with the page and a 200 instead of a 404.

> [!NOTE] - N00

#### Fix

The shared test setup now points to a folder that does not exist, so the tests never see the real build.
Only the tests for serving the client use files and they create their own small fake build. 
The results are therefore the same whether the client has been built or not.
The application itself did not change.

> [!NOTE] - N00

(the green run: 492 tests)

### Browser Check

Date: 01.01.2027, browser: Brave, pages: /, /transfer, /history

The tests only check that the headers are sent, not that the client still works under them, so the real build was also tried by hand.
It was served by the API with `obscura serve`, because the Vite dev server sends no Content Security Policy.
The pages that were opened loaded and worked, the browser console showed no message, the Copy button could still write to the clipboard and the date picker worked.
The policy therefore blocks nothing that these parts of the client need. This was a first look at a few pages; the full check of every page in Brave and Firefox follows in Burst 5.

> [!NOTE] - N00
