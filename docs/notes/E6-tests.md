# Tests done during E6
- `--findings`

## F01

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,6s)
  Obscura.Api net10.0 Erfolgreich (0,3s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (2,1s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.07]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.14]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:00.16]   Starting:    Obscura.Api.Tests
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Testing
info: Microsoft.Hosting.Lifetime[0]
      Content root path: <repo>/server/Obscura.Api
[xUnit.net 00:00:00.89]     Obscura.Api.Tests.Auth.RegisterTests.Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim [FAIL]
[xUnit.net 00:00:00.89]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:00.89]       Expected: BadRequest
[xUnit.net 00:00:00.89]       Actual:   Created
[xUnit.net 00:00:00.89]       Stack Trace:
[xUnit.net 00:00:00.89]         <repo>/server/Obscura.Api.Tests/Auth/RegisterTests.cs(138,0): at Obscura.Api.Tests.Auth.RegisterTests.Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim()
[xUnit.net 00:00:00.89]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.20]     Obscura.Api.Tests.Auth.LoginTests.Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim [FAIL]
[xUnit.net 00:00:01.20]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:01.20]       Expected: Unauthorized
[xUnit.net 00:00:01.20]       Actual:   NoContent
[xUnit.net 00:00:01.20]       Stack Trace:
[xUnit.net 00:00:01.20]         <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(162,0): at Obscura.Api.Tests.Auth.LoginTests.AssertGenericFailureAsync(HttpResponseMessage response)
[xUnit.net 00:00:01.20]         <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(99,0): at Obscura.Api.Tests.Auth.LoginTests.Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim()
[xUnit.net 00:00:01.20]         --- End of stack trace from previous location ---
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[xUnit.net 00:00:01.21]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 fehlerhaft mit 2 Fehler(n) (1,8s)
    <repo>/server/Obscura.Api.Tests/Auth/RegisterTests.cs(138): error TESTERROR: 
      Obscura.Api.Tests.Auth.RegisterTests.Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim (442ms): Fehlerme
      ldung: Assert.Equal() Failure: Values differ
      Expected: BadRequest
      Actual:   Created
      Stapelverfolgung:
         at Obscura.Api.Tests.Auth.RegisterTests.Register_EmailOverRawCap_Returns400_EvenIfValidAfterTrim() in <repo>
      /server/Obscura.Api.Tests/Auth/RegisterTests.cs:line 138
      --- End of stack trace from previous location ---
    <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(162): error TESTERROR: 
      Obscura.Api.Tests.Auth.LoginTests.Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim (203ms): 
      Fehlermeldung: Assert.Equal() Failure: Values differ
      Expected: Unauthorized
      Actual:   NoContent
      Stapelverfolgung:
         at Obscura.Api.Tests.Auth.LoginTests.AssertGenericFailureAsync(HttpResponseMessage response) in <repo>
      /server/Obscura.Api.Tests/Auth/LoginTests.cs:line 162
         at Obscura.Api.Tests.Auth.LoginTests.Login_EmailOverRawCap_ReturnsTheSameGeneric401_EvenIfValidAfterTrim() i
      n <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs:line 99
      --- End of stack trace from previous location ---

Testzusammenfassung: insgesamt: 2; fehlgeschlagen: 2; erfolgreich: 0; übersprungen: 0; Dauer: 1,8 Sek.
Erstellen von fehlerhaft mit 2 Fehler(n) in 4,9s

E6 finding tests (red until fixed): FAILED

*Changes*:
- Raw cap on Email for Auth
- Updated RegisterValidator
- Updated LoginValidator
- Updated AuthEndpoints to send errors if there are any detected during validation (Register)
    - For Login, the same generic message is still sent, so on TryValidate only Failure is returned

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,4s)
  Obscura.Api net10.0 Erfolgreich (0,0s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (0,8s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.08]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.15]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:00.17]   Starting:    Obscura.Api.Tests
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Testing
info: Microsoft.Hosting.Lifetime[0]
      Content root path: <repo>/server/Obscura.Api
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[xUnit.net 00:00:01.02]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 Erfolgreich (1,6s)

Testzusammenfassung: insgesamt: 2; fehlgeschlagen: 0; erfolgreich: 2; übersprungen: 0; Dauer: 1,6 Sek.
Erstellen von Erfolgreich in 3,0s

E6 finding tests (red until fixed): ok

## F02

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,4s)
  Obscura.Api net10.0 Erfolgreich (0,1s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (0,2s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.05]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.11]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:00.13]   Starting:    Obscura.Api.Tests
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Testing
info: Microsoft.Hosting.Lifetime[0]
      Content root path: <repo>/server/Obscura.Api
[xUnit.net 00:00:00.88]     Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "alice@example.com\0") [FAIL]
[xUnit.net 00:00:00.88]       Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
[xUnit.net 00:00:00.88]       Stack Trace:
[xUnit.net 00:00:00.88]            at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
[xUnit.net 00:00:00.88]            at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
[xUnit.net 00:00:00.88]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]         /_/Dapper/SqlMapper.Async.cs(489,0): at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command)
[xUnit.net 00:00:00.88]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:00.88]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:00.88]         <repo>/server/Obscura.Api/Auth/AuthEndpoints.cs(67,0): at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
[xUnit.net 00:00:00.88]         --- End of stack trace from previous location ---
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
[xUnit.net 00:00:00.88]         --- End of stack trace from previous location ---
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:00.88]            at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationToken originalCancellationToken)
[xUnit.net 00:00:00.88]         <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(85,0): at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email)
[xUnit.net 00:00:00.88]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.07]     Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "alice@exam\0ple.com") [FAIL]
[xUnit.net 00:00:01.07]       Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
[xUnit.net 00:00:01.07]       Stack Trace:
[xUnit.net 00:00:01.07]            at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
[xUnit.net 00:00:01.07]            at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
[xUnit.net 00:00:01.07]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]         /_/Dapper/SqlMapper.Async.cs(489,0): at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command)
[xUnit.net 00:00:01.07]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:01.07]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:01.07]         <repo>/server/Obscura.Api/Auth/AuthEndpoints.cs(67,0): at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
[xUnit.net 00:00:01.07]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
[xUnit.net 00:00:01.07]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.07]            at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationToken originalCancellationToken)
[xUnit.net 00:00:01.07]         <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(85,0): at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email)
[xUnit.net 00:00:01.07]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.29]     Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "ali\0ce@example.com") [FAIL]
[xUnit.net 00:00:01.29]       Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
[xUnit.net 00:00:01.29]       Stack Trace:
[xUnit.net 00:00:01.29]            at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
[xUnit.net 00:00:01.29]            at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
[xUnit.net 00:00:01.29]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]         /_/Dapper/SqlMapper.Async.cs(489,0): at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command)
[xUnit.net 00:00:01.29]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:01.29]         <repo>/server/Obscura.Api/Data/UserRepository.cs(93,0): at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email)
[xUnit.net 00:00:01.29]         <repo>/server/Obscura.Api/Auth/AuthEndpoints.cs(67,0): at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
[xUnit.net 00:00:01.29]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
[xUnit.net 00:00:01.29]         --- End of stack trace from previous location ---
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
[xUnit.net 00:00:01.29]            at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationToken originalCancellationToken)
[xUnit.net 00:00:01.29]         <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs(85,0): at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email)
[xUnit.net 00:00:01.29]         --- End of stack trace from previous location ---
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[xUnit.net 00:00:01.30]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 fehlerhaft mit 3 Fehler(n) (1,8s)
    /_/Dapper/SqlMapper.Async.cs(489): error TESTERROR: 
      Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "alice@example.com\0") (326ms): Fehlermeldung: Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
      Stapelverfolgung:
         at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
         at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
         at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command) in /_/Dapper/SqlMapper.Async.cs:line 489
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http) in <repo>/server/Obscura.Api/Auth/AuthEndpoints.
      cs:line 67
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationTok
      en originalCancellationToken)
         at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email) in <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs:line 85
      --- End of stack trace from previous location ---
    /_/Dapper/SqlMapper.Async.cs(489): error TESTERROR: 
      Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "alice@exam\0ple.com") (92ms): Fehlermeldung: Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
      Stapelverfolgung:
         at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
         at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
         at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command) in /_/Dapper/SqlMapper.Async.cs:line 489
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http) in <repo>/server/Obscura.Api/Auth/AuthEndpoints.
      cs:line 67
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationTok
      en originalCancellationToken)
         at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email) in <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs:line 85
      --- End of stack trace from previous location ---
    /_/Dapper/SqlMapper.Async.cs(489): error TESTERROR: 
      Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(email: "ali\0ce@example.com") (121ms): Fehlermeldung: Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
      Stapelverfolgung:
         at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
         at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
         at Npgsql.NpgsqlCommand.ExecuteDbDataReaderAsync(CommandBehavior behavior, CancellationToken cancellationToken)
         at Dapper.SqlMapper.QueryRowAsync[T](IDbConnection cnn, Row row, Type effectiveType, CommandDefinition command) in /_/Dapper/SqlMapper.Async.cs:line 489
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Data.UserRepository.FindByEmailAsync(String email) in <repo>/server/Obscura.Api/Data/UserRepository.cs:line 93
         at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http) in <repo>/server/Obscura.Api/Auth/AuthEndpoints.
      cs:line 67
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
         at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
         at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
      --- End of stack trace from previous location ---
         at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.CookieContainerHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
         at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationTok
      en originalCancellationToken)
         at Obscura.Api.Tests.Auth.LoginTests.Login_EmailWithNul_ReturnsTheSameGeneric401_NeverA500(String email) in <repo>/server/Obscura.Api.Tests/Auth/LoginTests.cs:line 85
      --- End of stack trace from previous location ---

Testzusammenfassung: insgesamt: 3; fehlgeschlagen: 3; erfolgreich: 0; übersprungen: 0; Dauer: 1,8 Sek.
Erstellen von fehlerhaft mit 3 Fehler(n) in 2,7s

E6 finding tests (red until fixed): FAILED

*After fixing* - added a validation check inside Login.cs to reject Control Characters inside the email.

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,4s)
  Obscura.Api net10.0 Erfolgreich (0,6s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (0,6s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.08]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.15]   Discovered:  Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 erfolgreich mit 1 Warnung(en) (0,7s)
    <path>/Microsoft.TestPlatform.targets(48,5): warning Kein Test entspricht dem angegebenen Testfallfilter "Finding~E6" in "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll".

Testzusammenfassung: insgesamt: 0; fehlgeschlagen: 0; erfolgreich: 0; übersprungen: 0; Dauer: 0,7 Sek.
Erstellen von erfolgreich mit 1 Warnung(en) in 2,5s

E6 finding tests (red until fixed): ok

## F03

Amount raw cap

Leading zeros make a valid amount arbitrarily long.
Today, a 33-character "000...01" is a valid transfer of one piconero, but with the new cap it would be 400.

### Findings results

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,6s)
  Obscura.Api net10.0 Erfolgreich (0,3s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (2,0s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:01.29]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:01.94]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:01.95]   Starting:    Obscura.Api.Tests
[xUnit.net 00:00:02.08]     Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(field: "min") [FAIL]
[xUnit.net 00:00:02.08]       Assert.False() Failure
[xUnit.net 00:00:02.08]       Expected: False
[xUnit.net 00:00:02.08]       Actual:   True
[xUnit.net 00:00:02.08]       Stack Trace:
[xUnit.net 00:00:02.08]         <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(133,0): at Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(String field)
[xUnit.net 00:00:02.08]            at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
[xUnit.net 00:00:02.08]            at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFlags invokeAttr)
[xUnit.net 00:00:02.08]     Obscura.Api.Tests.Transfers.TransferValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne [FAIL]
[xUnit.net 00:00:02.08]       Assert.False() Failure
[xUnit.net 00:00:02.08]       Expected: False
[xUnit.net 00:00:02.08]       Actual:   True
[xUnit.net 00:00:02.08]       Stack Trace:
[xUnit.net 00:00:02.08]         <repo>/server/Obscura.Api.Tests/Transfers/TransferValidatorTests.cs(62,0): at Obscura.Api.Tests.Transfers.TransferValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne()
[xUnit.net 00:00:02.08]            at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
[xUnit.net 00:00:02.08]            at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
[xUnit.net 00:00:02.08]     Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(field: "max") [FAIL]
[xUnit.net 00:00:02.08]       Assert.False() Failure
[xUnit.net 00:00:02.08]       Expected: False
[xUnit.net 00:00:02.08]       Actual:   True
[xUnit.net 00:00:02.08]       Stack Trace:
[xUnit.net 00:00:02.08]         <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(133,0): at Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(String field)
[xUnit.net 00:00:02.08]            at InvokeStub_HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(Object, Span`1)
[xUnit.net 00:00:02.08]            at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
[xUnit.net 00:00:02.09]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 fehlerhaft mit 3 Fehler(n) (3,2s)
    <repo>/server/Obscura.Api.Tests/Transfers/TransferValidatorTests.cs(62): error TESTERROR: 
      Obscura.Api.Tests.Transfers.TransferValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne (94ms): Fehlerme
      ldung: Assert.False() Failure
      Expected: False
      Actual:   True
      Stapelverfolgung:
         at Obscura.Api.Tests.Transfers.TransferValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne() in <repo>
      /server/Obscura.Api.Tests/Transfers/TransferValidatorTests.cs:line 62
         at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
         at System.Reflection.RuntimeMethodInfo.Invoke(Object obj, BindingFlags invokeAttr, Binder binder, Object[] p
      arameters, CultureInfo culture)
    <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(133): error TESTERROR: 
      Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(field: "min") (94ms
      ): Fehlermeldung: Assert.False() Failure
      Expected: False
      Actual:   True
      Stapelverfolgung:
         at Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(String field)
       in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 133
         at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
         at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFl
      ags invokeAttr)
    <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(133): error TESTERROR: 
      Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(field: "max") (< 1m
      s): Fehlermeldung: Assert.False() Failure
      Expected: False
      Actual:   True
      Stapelverfolgung:
         at Obscura.Api.Tests.History.HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(String field)
       in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 133
         at InvokeStub_HistoryValidatorTests.Amount_OverRawCap_Is400_EvenIfItParsesAsOne(Object, Span`1)
         at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, 
      Object[] parameters, CultureInfo culture)

Testzusammenfassung: insgesamt: 3; fehlgeschlagen: 3; erfolgreich: 0; übersprungen: 0; Dauer: 3,2 Sek.
Erstellen von fehlerhaft mit 3 Fehler(n) in 6,1s

E6 finding tests (red until fixed): FAILED

### Fix

- One amount parser for every endpoint

## F04

The history caps

- `cursor` 20
- `limit` 3
- `direction` 8

This is the same trick as F03: leading zeros keep `cursor` and `limit` valid while making them too long.
`direction` is different and not a finding. Its validator is an exact-match allowlist, so anything longer than 8 characters is already rejected. This is a green test from the start, so this is a proving test for the inventory row, not a red one.

### Reds

== E6 finding tests (red until fixed)
Wiederherstellung abgeschlossen (0,4s)
  Obscura.Api net10.0 Erfolgreich (0,0s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (0,6s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.05]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.10]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:00.11]   Starting:    Obscura.Api.Tests
[xUnit.net 00:00:00.14]     Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(field: "limit") [FAIL]
[xUnit.net 00:00:00.14]       Assert.False() Failure
[xUnit.net 00:00:00.14]       Expected: False
[xUnit.net 00:00:00.14]       Actual:   True
[xUnit.net 00:00:00.14]       Stack Trace:
[xUnit.net 00:00:00.14]         <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(159,0): at Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(String field)
[xUnit.net 00:00:00.14]            at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
[xUnit.net 00:00:00.14]            at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFlags invokeAttr)
[xUnit.net 00:00:00.15]     Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(field: "cursor") [FAIL]
[xUnit.net 00:00:00.15]       Assert.False() Failure
[xUnit.net 00:00:00.15]       Expected: False
[xUnit.net 00:00:00.15]       Actual:   True
[xUnit.net 00:00:00.15]       Stack Trace:
[xUnit.net 00:00:00.15]         <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(159,0): at Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(String field)
[xUnit.net 00:00:00.15]            at InvokeStub_HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(Object, Span`1)
[xUnit.net 00:00:00.15]            at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
[xUnit.net 00:00:00.15]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 fehlerhaft mit 2 Fehler(n) (0,6s)
    <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(159): error TESTERROR: 
      Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(field: "limit") (2ms): F
      ehlermeldung: Assert.False() Failure
      Expected: False
      Actual:   True
      Stapelverfolgung:
         at Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(String field) in <repo>
      /server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 159
         at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
         at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFl
      ags invokeAttr)
    <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs(159): error TESTERROR: 
      Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(field: "cursor") (< 1ms)
      : Fehlermeldung: Assert.False() Failure
      Expected: False
      Actual:   True
      Stapelverfolgung:
         at Obscura.Api.Tests.History.HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(String field) in <repo>
      /server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 159
         at InvokeStub_HistoryValidatorTests.Paging_OverRawCap_Is400_EvenIfItParses(Object, Span`1)
         at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, 
      Object[] parameters, CultureInfo culture)

Testzusammenfassung: insgesamt: 2; fehlgeschlagen: 2; erfolgreich: 0; übersprungen: 0; Dauer: 0,6 Sek.
Erstellen von fehlerhaft mit 2 Fehler(n) in 1,8s

E6 finding tests (red until fixed): FAILED

### Fix

- Cap constants
- TryParseDigits; should take the cap, so a call does not forget it

## F05

A repeated query parameter is rejected only by accident. (D6)

The history endpoint joins a repeated parameter into one value (`?limit=5&limit=5` becomes `"5,5"`), and the 400 comes only from the parser failing on the comma, with that parser's message.
Nothing checks the repetition itself, so a future parser that accepts commas would quietly pick a value, and a proxy and the app could disagree about which copy counts.

## E6-F05 · 25.12.2026 13:37 · failed: 7 failed, 0 passed of 7 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.95]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "to", value: "2026-12-02T00:00:00Z") [FAIL]
[xUnit.net 00:00:01.04]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "min", value: "1") [FAIL]
[xUnit.net 00:00:01.14]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "from", value: "2026-12-01T00:00:00Z") [FAIL]
[xUnit.net 00:00:01.24]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "max", value: "5") [FAIL]
[xUnit.net 00:00:01.31]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "direction", value: "in") [FAIL]
[xUnit.net 00:00:01.42]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "limit", value: "5") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "to", value: "2026-12-02T00:00:00Z") [574 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 168
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "min", value: "1") [86 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "from", value: "2026-12-01T00:00:00Z") [93 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "max", value: "5") [85 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "direction", value: "in") [56 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "limit", value: "5") [93 ms]
  Fehlermeldung:
   Npgsql.PostgresException : 23503: insert or update on table "sessions" violates foreign key constraint "sessions_user_id_fkey"

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  Stapelverfolgung:
     at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery(Boolean async, CancellationToken cancellationToken)
   at Dapper.SqlMapper.ExecuteImplAsync(IDbConnection cnn, CommandDefinition command, Object param) in /_/Dapper/SqlMapper.Async.cs:line 663
   at Obscura.Api.Sessions.SessionStore.CreateAsync(Int64 userId) in <repo>/server/Obscura.Api/Sessions/SessionStore.cs:line 38
   at Obscura.Api.Sessions.SessionStore.CreateAsync(Int64 userId) in <repo>/server/Obscura.Api/Sessions/SessionStore.cs:line 45
   at Obscura.Api.Auth.AuthEndpoints.LoginAsync(LoginRequest request, PasswordHasher hasher, UserRepository users, SessionStore sessions, HttpContext http) in <repo>/server/Obscura.Api/Auth/AuthEndpoints.cs:line 87
   at Microsoft.AspNetCore.Http.RequestDelegateFactory.ExecuteTaskResult[T](Task`1 task, HttpContext httpContext)
   at Microsoft.AspNetCore.Http.RequestDelegateFactory.<>c__DisplayClass102_2.<<HandleRequestBodyAndCompileRequestDelegateForJson>b__2>d.MoveNext()
--- End of stack trace from previous location ---
   at Microsoft.AspNetCore.Authorization.AuthorizationMiddleware.Invoke(HttpContext context)
   at Microsoft.AspNetCore.Authentication.AuthenticationMiddleware.Invoke(HttpContext context)
   at Program.<>c.<<<Main>$>b__0_6>d.MoveNext() in <repo>/server/Obscura.Api/Program.cs:line 155
--- End of stack trace from previous location ---
   at Microsoft.AspNetCore.Diagnostics.StatusCodePagesMiddleware.Invoke(HttpContext context)
   at Microsoft.AspNetCore.TestHost.HttpContextBuilder.<>c__DisplayClass23_0.<<SendAsync>g__RunRequestAsync|0>d.MoveNext()
--- End of stack trace from previous location ---
   at Microsoft.AspNetCore.TestHost.ClientHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
   at Microsoft.AspNetCore.Mvc.Testing.Handlers.RedirectHandler.SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
   at System.Net.Http.HttpClient.<SendAsync>g__Core|83_0(HttpRequestMessage request, HttpCompletionOption completionOption, CancellationTokenSource cts, Boolean disposeCts, CancellationTokenSource pendingRequestsCts, CancellationToken originalCancellationToken)
   at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 23
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
[xUnit.net 00:00:01.48]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "cursor", value: "5") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "cursor", value: "5") [47 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F05.trx

Fehler!      : Fehler:     7, erfolgreich:     0, übersprungen:     0, gesamt:     7, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

## E6-F05 · 25.12.2026 13:43 · failed: 6 failed, 1 passed of 7 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.80]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "to", value: "2026-12-02T00:00:00Z") [FAIL]
[xUnit.net 00:00:01.46]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "from", value: "2026-12-01T00:00:00Z") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "to", value: "2026-12-02T00:00:00Z") [425 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
[xUnit.net 00:00:01.51]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "max", value: "5") [FAIL]
[xUnit.net 00:00:02.52]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "direction", value: "in") [FAIL]
[xUnit.net 00:00:02.57]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "limit", value: "5") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "from", value: "2026-12-01T00:00:00Z") [227 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 168
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "max", value: "5") [42 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "direction", value: "in") [1 ms]
  Fehlermeldung:
   Npgsql.PostgresException : 40P01: deadlock detected

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  Stapelverfolgung:
     at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery(Boolean async, CancellationToken cancellationToken)
   at Dapper.SqlMapper.ExecuteImplAsync(IDbConnection cnn, CommandDefinition command, Object param) in /_/Dapper/SqlMapper.Async.cs:line 663
   at Obscura.Api.Tests.Infrastructure.DatabaseFixture.ResetDataAsync() in <repo>/server/Obscura.Api.Tests/Infrastructure/DatabaseFixture.cs:line 36
   at Obscura.Api.Tests.Infrastructure.DatabaseFixture.ResetDataAsync() in <repo>/server/Obscura.Api.Tests/Infrastructure/DatabaseFixture.cs:line 36
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "limit", value: "5") [43 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Created
Actual:   Conflict
  Stapelverfolgung:
     at Obscura.Api.Tests.Infrastructure.TestHttp.RegisterAndLoginAsync(HttpClient client, String email, String password) in <repo>/server/Obscura.Api.Tests/Infrastructure/TestHttp.cs:line 21
   at Obscura.Api.Tests.History.HistoryEndpointTests.AliceAndBobAsync(Int64 aliceFunds, Int64 bobFunds) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 167
   at Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(String name, String value) in <repo>/server/Obscura.Api.Tests/History/HistoryEndpointTests.cs:line 142
--- End of stack trace from previous location ---
[xUnit.net 00:00:03.57]     Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "cursor", value: "5") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryEndpointTests.History_RepeatedParameter_Returns400_NamingTheRepetition(name: "cursor", value: "5") [1 ms]
  Fehlermeldung:
   Npgsql.PostgresException : 40P01: deadlock detected

DETAIL: Detail redacted as it may contain sensitive data. Specify 'Include Error Detail' in the connection string to include this information.
  Stapelverfolgung:
     at Npgsql.Internal.NpgsqlConnector.ReadMessageLong(Boolean async, DataRowLoadingMode dataRowLoadingMode, Boolean readingNotifications, Boolean isReadingPrependedMessage)
   at System.Runtime.CompilerServices.PoolingAsyncValueTaskMethodBuilder`1.StateMachineBox`1.System.Threading.Tasks.Sources.IValueTaskSource<TResult>.GetResult(Int16 token)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlDataReader.NextResult(Boolean async, Boolean isConsuming, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteReader(Boolean async, CommandBehavior behavior, CancellationToken cancellationToken)
   at Npgsql.NpgsqlCommand.ExecuteNonQuery(Boolean async, CancellationToken cancellationToken)
   at Dapper.SqlMapper.ExecuteImplAsync(IDbConnection cnn, CommandDefinition command, Object param) in /_/Dapper/SqlMapper.Async.cs:line 663
   at Obscura.Api.Tests.Infrastructure.DatabaseFixture.ResetDataAsync() in <repo>/server/Obscura.Api.Tests/Infrastructure/DatabaseFixture.cs:line 36
   at Obscura.Api.Tests.Infrastructure.DatabaseFixture.ResetDataAsync() in <repo>/server/Obscura.Api.Tests/Infrastructure/DatabaseFixture.cs:line 36
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F05.trx

Fehler!      : Fehler:     6, erfolgreich:     1, übersprungen:     0, gesamt:     7, Dauer: 3 s - Obscura.Api.Tests.dll (net10.0)
```

### Fix

- One shared helper `Http/QueryParameters.ReadSingle`: 
	absent -> null
	once -> the value
	repeated -> field error "Give this parameter only once."
- The history endpoint reads every parameter through it and returns before the validator, so only the repeated field is reported.

## E6-F05 · 25.12.2026 13:47 · passed: 0 failed, 7 passed of 7 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F05.trx

Bestanden!   : Fehler:     0, erfolgreich:     7, übersprungen:     0, gesamt:     7, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

## F06

Unknown JSON properties are ignored. (D1)

Register, login and transfers accept a body with an extra field, such as `"role":"admin"`, thus the request succeeds.
This is the groundwork for mass assignment: the smuggled field would start working the day a record gains that property.

## E6-F06 · 25.12.2026 11:13 · failed: 3 failed, 0 passed of 3 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:02.65]     Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/auth/login") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/auth/login") [2 s]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   NoContent
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(String path) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 97
--- End of stack trace from previous location ---
[xUnit.net 00:00:08.78]     Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/auth/register") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/auth/register") [6 s]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(String path) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 97
--- End of stack trace from previous location ---
[xUnit.net 00:00:09.21]     Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/transfers") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(path: "/api/transfers") [368 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.UnknownProperty_Returns400_AndChangesNothing(String path) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 97
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F06.trx

Fehler!      : Fehler:     3, erfolgreich:     0, übersprungen:     0, gesamt:     3, Dauer: 8 s - Obscura.Api.Tests.dll (net10.0)
```

## E6-F06 · 25.12.2026 11:23 · passed: 0 failed, 3 passed of 3 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F06.trx

Bestanden!   : Fehler:     0, erfolgreich:     3, übersprungen:     0, gesamt:     3, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

## F07

Binder failures are not our ProblemDetails. (D1)

Register, login and transfers answer a broken body (empty, `null`, an array or string instead of an object, cut-off JSON, a trailing comma, an object where a string belongs) with a bare 400 and no body.
In Development, the same failures throw and the developer pages shows the parser's message, which repeats the input.
A bare status breaks the "always ProblemDetails" rule and an echoed parser message turns errors into a probe for the parser and a carrier for reflected input.

## E6-F07 · 25.12.2026 11:17 · failed: 21 failed, 0 passed of 21 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.94]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "") [FAIL]
[xUnit.net 00:00:01.11]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [FAIL]
[xUnit.net 00:00:01.30]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "\"ZZPROBE\"") [FAIL]
[xUnit.net 00:00:01.47]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "\"ZZPROBE\"") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "") [611 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [170 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "\"ZZPROBE\"") [175 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
[xUnit.net 00:00:01.64]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "") [FAIL]
[xUnit.net 00:00:01.84]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "") [FAIL]
[xUnit.net 00:00:02.02]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [FAIL]
[xUnit.net 00:00:02.20]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "[\"ZZPROBE\"]") [FAIL]
[xUnit.net 00:00:02.38]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "null") [FAIL]
[xUnit.net 00:00:02.54]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"ZZPROBE\":") [FAIL]
[xUnit.net 00:00:02.72]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"<key>\": \"ZZPROBE\",}") [FAIL]
[xUnit.net 00:00:02.89]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "[\"ZZPROBE\"]") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "\"ZZPROBE\"") [165 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "") [168 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "") [189 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [169 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "[\"ZZPROBE\"]") [171 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "null") [167 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"ZZPROBE\":") [160 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"<key>\": \"ZZPROBE\",}") [164 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "[\"ZZPROBE\"]") [168 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
[xUnit.net 00:00:03.06]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"ZZPROBE\":") [FAIL]
[xUnit.net 00:00:03.24]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"ZZPROBE\":") [FAIL]
[xUnit.net 00:00:03.41]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "\"ZZPROBE\"") [FAIL]
[xUnit.net 00:00:03.58]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "null") [FAIL]
[xUnit.net 00:00:03.74]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"<key>\": \"ZZPROBE\",}") [FAIL]
[xUnit.net 00:00:03.91]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "null") [FAIL]
[xUnit.net 00:00:04.08]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [FAIL]
[xUnit.net 00:00:04.25]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"<key>\": \"ZZPROBE\",}") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"ZZPROBE\":") [162 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"ZZPROBE\":") [167 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "\"ZZPROBE\"") [160 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "null") [162 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/login", body: "{\"<key>\": \"ZZPROBE\",}") [161 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "null") [162 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "{\"<key>\": {\"ZZPROBE\": 1}}") [161 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/auth/register", body: "{\"<key>\": \"ZZPROBE\",}") [159 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
[xUnit.net 00:00:04.42]     Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "[\"ZZPROBE\"]") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(path: "/api/transfers", body: "[\"ZZPROBE\"]") [161 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Strings differ
Expected: "application/problem+json"
Actual:   null
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(String path, String body) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 115
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F07.trx

Fehler!      : Fehler:    21, erfolgreich:     0, übersprungen:     0, gesamt:    21, Dauer: 4 s - Obscura.Api.Tests.dll (net10.0)
```

## E6-F07 · 25.12.2026 11:31 · passed: 0 failed, 21 passed of 21 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F07.trx

Bestanden!   : Fehler:     0, erfolgreich:    21, übersprungen:     0, gesamt:    21, Dauer: 4 s - Obscura.Api.Tests.dll (net10.0)
```

## F08

Duplicate JSON keys are accepted. (D2)

Register, login and transfers accept a body with the same key twice or with the same key in a different case (`email` next to `Email`), and the request succeeds.
This is a parser differential: a proxy, WAF or logger can check one copy while the app uses the other, so a check passes on one value and the action sees another.
Nested duplicates are already rejected, because an object where a string belongs is the generic 400.

## E6-F08 · 25.12.2026 13:27 · failed: 6 failed, 3 passed of 9 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.97]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/transfers", kind: "same") [FAIL]
[xUnit.net 00:00:01.39]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/login", kind: "same") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/transfers", kind: "same") [648 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/login", kind: "same") [215 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   NoContent
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
[xUnit.net 00:00:01.61]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/register", kind: "differentCase") [FAIL]
[xUnit.net 00:00:02.03]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/register", kind: "same") [FAIL]
[xUnit.net 00:00:02.24]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/login", kind: "differentCase") [FAIL]
[xUnit.net 00:00:02.43]     Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/transfers", kind: "differentCase") [FAIL]
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/register", kind: "differentCase") [210 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/register", kind: "same") [219 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/auth/login", kind: "differentCase") [206 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   NoContent
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(path: "/api/transfers", kind: "differentCase") [177 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.RequestBodyTests.DuplicateKey_Returns400GenericProblem_AndChangesNothing(String path, String kind) in <repo>/server/Obscura.Api.Tests/Http/RequestBodyTests.cs:line 146
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F08.trx

Fehler!      : Fehler:     6, erfolgreich:     3, übersprungen:     0, gesamt:     9, Dauer: 2 s - Obscura.Api.Tests.dll (net10.0)
```

### Fix

- `AllowDuplicateProperties = false` in `ConfigureHttpJsonOptions`, next to the F06 setting
- Catches `email` next to `Email` too, because the matching is case-insensitive; no `Utf8JsonReader` filter is needed

## E6-F08 · 25.12.2026 13:32 · passed: 0 failed, 9 passed of 9 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F08.trx

Bestanden!   : Fehler:     0, erfolgreich:     9, übersprungen:     0, gesamt:     9, Dauer: 2 s - Obscura.Api.Tests.dll (net10.0)
```

## F09

No body cap of our own. (D3)

Every endpoint accepts request bodies up to Kestrel's default of about 30 MB.
A register body of 16 KB + 1 byte is not rejected with 413, either with a `Content-Length` header or sent chunked without one.
A huge body costs memory and CPU before any validator runs, so a single client can tie up the server for everyone.

## E6-F09 · 25.12.2026 11:37 · failed: 2 failed, 0 passed of 2 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.59]     Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(chunked: True) [FAIL]
[xUnit.net 00:00:00.72]     Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(chunked: False) [FAIL]
  Fehler Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(chunked: True) [254 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: RequestEntityTooLarge
Actual:   BadRequest
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(Boolean chunked) in <repo>/server/Obscura.Api.Tests/Http/BodySizeTests.cs:line 56
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(chunked: False) [119 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: RequestEntityTooLarge
Actual:   BadRequest
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.BodySizeTests.BodyOverCap_Returns413Problem_AndChangesNothing(Boolean chunked) in <repo>/server/Obscura.Api.Tests/Http/BodySizeTests.cs:line 56
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F09.trx

Fehler!      : Fehler:     2, erfolgreich:     0, übersprungen:     0, gesamt:     2, Dauer: 417 ms - Obscura.Api.Tests.dll (net10.0)
```

### Fix

Kestrel's `MaxRequestBodySize` is set to 16 KB in `Program.cs`.
A small middleware reads the body once, up front, so the limit fires there and not inside the JSON binder, which would treat it as a lost connection.
It catches the 413 with an exception filter (`catch ... when`) and stops the request. `UseStatusCodePages` turns the bare 413 into ProblemDetails.
The body is buffered (`EnableBuffering`) and rewound, so the endpoint reads the same bytes again.

## E6-F09 · 25.12.2026 11:44 · passed: 0 failed, 2 passed of 2 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F09.trx

Bestanden!   : Fehler:     0, erfolgreich:     2, übersprungen:     0, gesamt:     2, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

## F10

## E6-F10 · 25.12.2026 13:55 · failed: 4 failed, 1 passed of 5 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.92]     Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(pair: "valid, valid") [FAIL]
[xUnit.net 00:00:01.17]     Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(pair: "unknown, valid") [FAIL]
  Fehler Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(pair: "valid, valid") [399 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Unauthorized
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(String pair) in <repo>/server/Obscura.Api.Tests/Sessions/SessionHttpTests.cs:line 181
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(pair: "unknown, valid") [169 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: Unauthorized
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Sessions.SessionHttpTests.Me_WithTwoSessionCookies_Returns401(String pair) in <repo>/server/Obscura.Api.Tests/Sessions/SessionHttpTests.cs:line 181
--- End of stack trace from previous location ---
[xUnit.net 00:00:01.74]     Obscura.Api.Tests.Sessions.SessionHttpTests.Logout_WithTwoSessionCookies_RevokesNeither_ButClearsTheCookie [FAIL]
[xUnit.net 00:00:01.98]     Obscura.Api.Tests.Sessions.SessionHttpTests.Login_WithTwoSessionCookies_IssuesANewSession_AndRevokesNeither [FAIL]
  Fehler Obscura.Api.Tests.Sessions.SessionHttpTests.Logout_WithTwoSessionCookies_RevokesNeither_ButClearsTheCookie [168 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: 2
Actual:   1
  Stapelverfolgung:
     at Obscura.Api.Tests.Sessions.SessionHttpTests.Logout_WithTwoSessionCookies_RevokesNeither_ButClearsTheCookie() in <repo>/server/Obscura.Api.Tests/Sessions/SessionHttpTests.cs:line 216
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Sessions.SessionHttpTests.Login_WithTwoSessionCookies_IssuesANewSession_AndRevokesNeither [153 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: 3
Actual:   2
  Stapelverfolgung:
     at Obscura.Api.Tests.Sessions.SessionHttpTests.Login_WithTwoSessionCookies_IssuesANewSession_AndRevokesNeither() in <repo>/server/Obscura.Api.Tests/Sessions/SessionHttpTests.cs:line 199
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F10.trx

Fehler!      : Fehler:     4, erfolgreich:     1, übersprungen:     0, gesamt:     5, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

### Fix 

- One method `SessionCookie.ReadSingle`: counts `__Host-session` on the raw `Cookie` header with the framework's own parser, ignoring case like `Request.Cookies`;
	exactly one -> the token
	otherwise   -> null
- Used by the session handler (two cookies = anonymous), login (no fixation delete) and logout (no revoke, cookie still cleared)

## E6-F10 · 25.12.2026 14:11 · passed: 0 failed, 5 passed of 5 · commit 78350f6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F10.trx

Bestanden!   : Fehler:     0, erfolgreich:     5, übersprungen:     0, gesamt:     5, Dauer: 1 s - Obscura.Api.Tests.dll (net10.0)
```

## F11

`from` / `to` as strict ISO 8601 instants.

An ISO 8601 instant is a date and time written in the international ISO 8601 format, together with its offset from UTC.

## E6-F11 · 25.12.2026 10:51 · failed: 9 failed, 2 passed of 11 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.15]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01 10:00:00Z") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "Dec 1 2026") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00+0200") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "12/01/2026") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01") [FAIL]
[xUnit.net 00:00:00.16]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00Z") [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01 10:00:00Z") [3 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(Object obj, Span`1 copyOfArgs, BindingFlags invokeAttr)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "Dec 1 2026") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00+0200") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "12/01/2026") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00Z") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
[xUnit.net 00:00:00.18]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00.12345678Z") [FAIL]
[xUnit.net 00:00:00.18]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_OverRawCap_Is400 [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(value: "2026-12-01T10:00:00.12345678Z") [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(String value) in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 202
   at InvokeStub_HistoryValidatorTests.Time_NotAStrictIsoInstant_Is400(Object, Span`1)
   at System.Reflection.MethodBaseInvoker.InvokeWithOneArg(Object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture)
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_OverRawCap_Is400 [< 1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_OverRawCap_Is400() in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 214
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F11.trx

Fehler!      : Fehler:     9, erfolgreich:     2, übersprungen:     0, gesamt:    11, Dauer: 39 ms - Obscura.Api.Tests.dll (net10.0)
```

## E6-F11 · 25.12.2026 11:02 · passed: 0 failed, 11 passed of 11 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F11.trx

Bestanden!   : Fehler:     0, erfolgreich:    11, übersprungen:     0, gesamt:    11, Dauer: 37 ms - Obscura.Api.Tests.dll (net10.0)
```

## E6-F11 · 25.12.2026 11:06 · failed: 1 failed, 11 passed of 12 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.20]     Obscura.Api.Tests.History.HistoryValidatorTests.Time_TrailingNewline_Is400 [FAIL]
  Fehler Obscura.Api.Tests.History.HistoryValidatorTests.Time_TrailingNewline_Is400 [1 ms]
  Fehlermeldung:
   Assert.False() Failure
Expected: False
Actual:   True
  Stapelverfolgung:
     at Obscura.Api.Tests.History.HistoryValidatorTests.Time_TrailingNewline_Is400() in <repo>/server/Obscura.Api.Tests/History/HistoryValidatorTests.cs:line 225
   at System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(Object obj, IntPtr* args)
   at System.Reflection.MethodBaseInvoker.InvokeWithNoArgs(Object obj, BindingFlags invokeAttr)
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F11.trx

Fehler!      : Fehler:     1, erfolgreich:    11, übersprungen:     0, gesamt:    12, Dauer: 50 ms - Obscura.Api.Tests.dll (net10.0)
```

## E6-F11 · 25.12.2026 11:07 · passed: 0 failed, 12 passed of 12 · commit c1788e6 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F11.trx

Bestanden!   : Fehler:     0, erfolgreich:    12, übersprungen:     0, gesamt:    12, Dauer: 36 ms - Obscura.Api.Tests.dll (net10.0)
```

## F12

`HostileInputTests`

Trailing NUL characters are ignored in numbers. (D5)

`long.TryParse` skips trailing `'\0'` characters even with `NumberStyles.None`, so `"5\0"` is read as 5.
The history parameters `cursor`, `limit`, `min` and `max` answer 200 with a trailing NUL and a transfer with the amount `"10\0"` goes through and moves 10 piconero.
This breaks the _"digits only"_ allowlist and is a parser differential: a log or a proxy sees `5\0`, while the application uses `5`.
`HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho` is red for 4 cases (`%00` on the four numeric parameters) and `Transfer_AmountWithTrailingNul_Is400_NothingWritten` is red (201).

### Raw results

[+] up 1/1
 ✔ Container obscura-db Healthy                                                                               0.5s
== server tests (E6 findings excluded)
Wiederherstellung abgeschlossen (0,4s)
  Obscura.Api net10.0 Erfolgreich (0,1s) → Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests net10.0 Erfolgreich (0,2s) → Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v3.1.4+50e68bbb8b (64-bit .NET 10.0.15)
[xUnit.net 00:00:00.05]   Discovering: Obscura.Api.Tests
[xUnit.net 00:00:00.11]   Discovered:  Obscura.Api.Tests
[xUnit.net 00:00:00.14]   Starting:    Obscura.Api.Tests
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Testing
info: Microsoft.Hosting.Lifetime[0]
      Content root path: <repo>/server/Obscura.Api
[xUnit.net 00:00:06.17]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "limit", value: "5%00") [FAIL]
[xUnit.net 00:00:06.17]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:06.17]       Expected: BadRequest
[xUnit.net 00:00:06.17]       Actual:   OK
[xUnit.net 00:00:06.17]       Stack Trace:
[xUnit.net 00:00:06.17]         <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128,0): at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value)
[xUnit.net 00:00:06.17]         --- End of stack trace from previous location ---
[xUnit.net 00:00:06.26]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "cursor", value: "5%00") [FAIL]
[xUnit.net 00:00:06.26]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:06.26]       Expected: BadRequest
[xUnit.net 00:00:06.26]       Actual:   OK
[xUnit.net 00:00:06.26]       Stack Trace:
[xUnit.net 00:00:06.26]         <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128,0): at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value)
[xUnit.net 00:00:06.26]         --- End of stack trace from previous location ---
[xUnit.net 00:00:06.35]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "max", value: "5%00") [FAIL]
[xUnit.net 00:00:06.35]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:06.35]       Expected: BadRequest
[xUnit.net 00:00:06.35]       Actual:   OK
[xUnit.net 00:00:06.35]       Stack Trace:
[xUnit.net 00:00:06.35]         <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128,0): at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value)
[xUnit.net 00:00:06.35]         --- End of stack trace from previous location ---
[xUnit.net 00:00:06.62]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "min", value: "1%00") [FAIL]
[xUnit.net 00:00:06.62]       Assert.Equal() Failure: Values differ
[xUnit.net 00:00:06.62]       Expected: BadRequest
[xUnit.net 00:00:06.62]       Actual:   OK
[xUnit.net 00:00:06.62]       Stack Trace:
[xUnit.net 00:00:06.62]         <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128,0): at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value)
[xUnit.net 00:00:06.62]         --- End of stack trace from previous location ---
info: Microsoft.Hosting.Lifetime[0]
      Application is shutting down...
[xUnit.net 00:00:07.81]   Finished:    Obscura.Api.Tests
  Obscura.Api.Tests Test net10.0 fehlerhaft mit 4 Fehler(n) (8,3s)
    <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128): error TESTERROR: 
      Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "limit", val
      ue: "5%00") (88ms): Fehlermeldung: Assert.Equal() Failure: Values differ
      Expected: BadRequest
      Actual:   OK
      Stapelverfolgung:
         at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name,
       String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line
       128
      --- End of stack trace from previous location ---
    <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128): error TESTERROR: 
      Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "cursor", va
      lue: "5%00") (79ms): Fehlermeldung: Assert.Equal() Failure: Values differ
      Expected: BadRequest
      Actual:   OK
      Stapelverfolgung:
         at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name,
       String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line
       128
      --- End of stack trace from previous location ---
    <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128): error TESTERROR: 
      Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "max", value
      : "5%00") (87ms): Fehlermeldung: Assert.Equal() Failure: Values differ
      Expected: BadRequest
      Actual:   OK
      Stapelverfolgung:
         at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name,
       String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line
       128
      --- End of stack trace from previous location ---
    <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs(128): error TESTERROR: 
      Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "min", value
      : "1%00") (85ms): Fehlermeldung: Assert.Equal() Failure: Values differ
      Expected: BadRequest
      Actual:   OK
      Stapelverfolgung:
         at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name,
       String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line
       128
      --- End of stack trace from previous location ---

Testzusammenfassung: insgesamt: 45; fehlgeschlagen: 4; erfolgreich: 41; übersprungen: 0; Dauer: 8,2 Sek.
Erstellen von fehlerhaft mit 4 Fehler(n) in 9,1s

## E6-F12 · 25.12.2026 19:23 · failed: 5 failed, 24 passed of 29 · commit 19d54d1 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:02.63]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "limit", value: "5%00") [FAIL]
  Fehler Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "limit", value: "5%00") [159 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line 146
--- End of stack trace from previous location ---
[xUnit.net 00:00:02.84]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "cursor", value: "5%00") [FAIL]
[xUnit.net 00:00:02.96]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "max", value: "5%00") [FAIL]
[xUnit.net 00:00:03.31]     Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "min", value: "1%00") [FAIL]
  Fehler Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "cursor", value: "5%00") [137 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "max", value: "5%00") [110 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line 146
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(name: "min", value: "1%00") [110 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   OK
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.HostileInputTests.History_HostileValue_Is400OnThatParameter_NoEcho(String name, String value) in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line 146
--- End of stack trace from previous location ---
[xUnit.net 00:00:04.84]     Obscura.Api.Tests.Http.HostileInputTests.Transfer_AmountWithTrailingNul_Is400_NothingWritten [FAIL]
  Fehler Obscura.Api.Tests.Http.HostileInputTests.Transfer_AmountWithTrailingNul_Is400_NothingWritten [212 ms]
  Fehlermeldung:
   Assert.Equal() Failure: Values differ
Expected: BadRequest
Actual:   Created
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.HostileInputTests.Transfer_AmountWithTrailingNul_Is400_NothingWritten() in <repo>/server/Obscura.Api.Tests/Http/HostileInputTests.cs:line 116
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F12.trx

Fehler!      : Fehler:     5, erfolgreich:    24, übersprungen:     0, gesamt:    29, Dauer: 4 s - Obscura.Api.Tests.dll (net10.0)
```

### Fix

- An explicit allowlist `All(char.IsAsciiDigit)` before `long.TryParse`, in both digit parsers (`PiconeroAmount.TryParse` and the history paging parser)
- `TryParse` now only converts and checks the range
	=> `NumberStyles.None` alone is not an allowlist

## E6-F12 · 25.12.2026 19:30 · passed: 0 failed, 29 passed of 29 · commit 19d54d1 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F12.trx

Bestanden!   : Fehler:     0, erfolgreich:    29, übersprungen:     0, gesamt:    29, Dauer: 5 s - Obscura.Api.Tests.dll (net10.0)
```

## F13

`ErrorScopeTests`

Error responses outside `/api` get a ProblemDetails body. (D1, side effect of F07)

`UseStatusCodePages` writes ProblemDetails into every bare error response, not only into the API's.
`GET /history`, `/assets/x.js` and `/apix` answer 404 with `application/problem+json`, a JSON error meant for our client.
With the SPA fallback planned for production, a missing page or file would show the browser a JSON error instead of a plain 404.
`ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody` is red for all 3 paths; the guard `UnknownApiPath_Is404Problem` (unknown `/api` paths stay a JSON 404) is green.

## E6-F13 · 27.12.2026 15:09 · failed: 3 failed, 0 passed of 3 · commit 3259441 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
[xUnit.net 00:00:00.75]     Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/history") [FAIL]
[xUnit.net 00:00:00.76]     Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/assets/x.js") [FAIL]
[xUnit.net 00:00:00.76]     Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/apix") [FAIL]
  Fehler Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/history") [264 ms]
  Fehlermeldung:
   Assert.NotEqual() Failure: Strings are equal
Expected: Not "application/problem+json"
Actual:       "application/problem+json"
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(String path) in <repo>/server/Obscura.Api.Tests/Http/ErrorScopeTests.cs:line 47
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/assets/x.js") [2 ms]
  Fehlermeldung:
   Assert.NotEqual() Failure: Strings are equal
Expected: Not "application/problem+json"
Actual:       "application/problem+json"
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(String path) in <repo>/server/Obscura.Api.Tests/Http/ErrorScopeTests.cs:line 47
--- End of stack trace from previous location ---
  Fehler Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(path: "/apix") [2 ms]
  Fehlermeldung:
   Assert.NotEqual() Failure: Strings are equal
Expected: Not "application/problem+json"
Actual:       "application/problem+json"
  Stapelverfolgung:
     at Obscura.Api.Tests.Http.ErrorScopeTests.NonApiPath_Is404_WithoutProblemBody(String path) in <repo>/server/Obscura.Api.Tests/Http/ErrorScopeTests.cs:line 47
--- End of stack trace from previous location ---
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F13.trx

Fehler!      : Fehler:     3, erfolgreich:     0, übersprungen:     0, gesamt:     3, Dauer: 285 ms - Obscura.Api.Tests.dll (net10.0)
```

### Fix

- The `UseStatusCodePages` handler returns early unless `Request.Path.StartsWithSegments("/api")`
- Non-API errors keep their status with no body and no `Content-Type`; unknown `/api` paths still get a ProblemDetails 404
	=> `StartsWithSegments` compares whole segments, so `/apix` is not an API path

## E6-F13 · 27.12.2026 15:19 · passed: 0 failed, 3 passed of 3 · commit 3259441 + uncommitted changes

```text
  Wiederherzustellende Projekte werden ermittelt...
  Alle Projekte sind für die Wiederherstellung auf dem neuesten Stand.
  Obscura.Api -> <repo>/server/Obscura.Api/bin/Debug/net10.0/Obscura.Api.dll
  Obscura.Api.Tests -> <repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll
Testlauf für "<repo>/server/Obscura.Api.Tests/bin/Debug/net10.0/Obscura.Api.Tests.dll" (.NETCoreApp,Version=v10.0)
Insgesamt 1 Testdateien stimmten mit dem angegebenen Muster überein.
Ergebnisdatei: <repo>/.dev/audit/trx/E6-F13.trx

Bestanden!   : Fehler:     0, erfolgreich:     3, übersprungen:     0, gesamt:     3, Dauer: 293 ms - Obscura.Api.Tests.dll (net10.0)
```

## M1

The inventory of every input. (M1)

`E6-inventory.md` lists every input of all 8 endpoints, with source, type, raw cap, rule, validator, error, "Echoes input?" and proving test, plus the request-level inputs (body size, `Content-Type`, body syntax, unknown and duplicate keys, repeated query parameters, the cookie count).
The final pass gave every row a green proving test and every "Echoes input?" cell is "no".
The audit found 12 findings (F01-F12), each one fixed through red test
	-> fix
	-> green,
with the tag commented out as a trace; F12 (trailing NUL in numbers) only appeared in burst VI.
All decisions D1-D7 and methods M1-M3 are closed.

## M2

Source-scanning test against SQL built from strings. (M2)

`SqlSourceScanTests` reads every `.cs` file in `Obscura.Api` that uses Dapper or Npgsql and fails on string building:
	- interpolation (`$"…"`, `$"""…"""`), 
	- `string.Format`, `string.Concat`, 
	- `StringBuilder` 
	- and `+` joining a string literal.
An exception needs an allow-list entry with its reason, keyed by file and exact line, so an edited line fails again; the only entry is the exception message in `MigrationRunner.cs`.
Two extra tests keep the guard rail honest: the scan must cover every repository, and every parameterised SQL, arithmetic inside SQL text and comments are not.
It cannot prove absence (SQL built in another file and passed in slips past), so the grep stays in the inventory as backup; its run found 10 hits projects-wide, none of them SQL.
`SqlSourceScanTests` is green for all 11 cases, with no finding.

### Integer rule (27.12.2026)

F12 is now a general rule: every integer from a request goes through one helper, `RequestInteger.TryParse` (raw cap -> ASCII digits only -> `long.TryParse`).
`SqlSourceScanTests.IntegersAreParsedOnlyByTheHelper` scans every API file and fails on any other integer `Parse` / `TryParse`.
Its first run was red with 3 hits: the two old parsers (`PiconeroAmount`, `HistoryValidator`) and `GetUserId`, which parses our own user-id claim and is allow-listed next to `PasswordHasher`.
After the refactor all 19 scan tests are green and no behaviour changed.

## M3

Payload tests on every text input. (M3)

Every body field (register and login email and password, transfer recipient and amount), all 7 history parameters and the session cookie get the payload list from note IX.2: 
	- `' OR 1=1 --`, 
	- `'; DROP TABLE users; --`, 
	- `/*`, `\` 
	- and the Unicode quotes `’`, `ʼ`, `＇`.
Each case expects the normal status for that input, no echo of the payload, and unchanged data (row counts before and after + the ledger invariant), because a successful injection can still answer a normal 401.
Only the emails reach SQL as text and a register email with a quote is stored exactly as sent; every other input is turned into a typed value before any query.
`PayloadTests` is green for all 98 cases (42 body, 49 history, 7 cookie), with no finding. NUL, the lone surrogate and cap + 1 are covered by `HostileInputTests` and the raw-cap tests.
