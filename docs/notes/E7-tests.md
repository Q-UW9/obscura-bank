# Purpose

This file contains notes written by the developer.

Exceptions written by the AI are marked with an `AI-generated` note directly below them.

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