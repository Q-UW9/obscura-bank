# Tests done during E6
- `--findings`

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

