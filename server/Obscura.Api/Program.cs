using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json.Serialization;
using Npgsql;
using Obscura.Api.Accounts;
using Obscura.Api.Auth;
using Obscura.Api.Data;
using Obscura.Api.History;
using Obscura.Api.Http;
using Obscura.Api.Security;
using Obscura.Api.Sessions;
using Obscura.Api.Transfers;

// Phase I
// Registering services before Build
var builder = WebApplication.CreateBuilder(args);

// Database connection string from configuration (appsettings.Development.json in dev).
// Fail at startup if it is missing, not on the first request
var connectionString = builder.Configuration.GetConnectionString("Obscura")
    ?? throw new InvalidOperationException("Missing connection string 'Obscura'.");

//      SINGLETONS

// One data source for the whole app: it owns the connection pool so it is a singleton
builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
// Password hashing - both singletons: immutable / stateless, so safe to share between requests
// The container builds PasswordHasher itself and injects Argon2Parameters into its constructor.
builder.Services.AddSingleton(Argon2Parameters.Default);
builder.Services.AddSingleton<PasswordHasher>();

//  REPOSITORIES

// All SQL for users, stateless
// It opens a pooled connection per call, so a singleton is safe
builder.Services.AddSingleton<UserRepository>();
// Read side of the ledger (balances)
// Stateless, so a singleton like UserRepository
builder.Services.AddSingleton<AccountRepository>();
// The transfer write side
// Stateless apart from the shared data source and clock
builder.Services.AddSingleton<TransferRepository>();
// Read side of the history, stateless like the others
builder.Services.AddSingleton<HistoryRepository>();

// The app's clock. Tests replace it with a FakeTimeProvider to move time forward.
builder.Services.AddSingleton(TimeProvider.System);

// Session timeouts from appsettings.json, checked at startup
// (fail fast on a missing or wrong section)
builder.Services.AddOptions<SessionTimeoutOptions>()
    .Bind(builder.Configuration.GetSection(SessionTimeoutOptions.SectionName))
    .Validate(o => o.IdleTimeout > TimeSpan.Zero && o.AbsoluteTimeout > o.IdleTimeout,
        "Sessions: IdleTimeout must be positive and shorter than AbsoluteTimeout.")
    .ValidateOnStart();
// NEW (E4): transfer limits, checked at startup
// A missing section binds MaxAmount = 0 -> the API refuses to start instead of rejecting every transfer
builder.Services.AddOptions<TransferOptions>()
    .Bind(builder.Configuration.GetSection(TransferOptions.SectionName))
    .Validate(o => o.MaxAmount > 0, "Transfers: MaxAmount must be positive.")
    .ValidateOnStart();

// CHANGED (E6, D1 + D2): strict JSON bodies, global for every endpoint
// - a property the record doesn't have is a 400, not silently dropped (mass assignment)
// - a key twice, also in another case, is a 400: no guessing which copy is real (parser differential)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
    options.SerializerOptions.AllowDuplicateProperties = false;
});
// NEW (E6, D1): one ProblemDetails writer for the whole app (used by the status-code pages below)
builder.Services.AddProblemDetails();
// NEW (E6, D1): bind failures never throw, in every environment
// Default is true in Development: the developer page would then show the parser's message, input included
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
// NEW (E6, D3): the request body cap, for every request
// With Content-Length, Kestrel rejects as soon as reading starts; chunked is cut off while reading
const long MaxRequestBodyBytes = 16 * 1024;
// CHANGED (E7, H6): also no "Server: Kestrel" header - it names the software to look up vulnerabilities for
builder.WebHost.ConfigureKestrel(kestrel =>
{
    kestrel.Limits.MaxRequestBodySize = MaxRequestBodyBytes;
    kestrel.AddServerHeader = false;
});

// All SQL for sessions. Stateless (pooled connection per call)
// A singleton like the others
builder.Services.AddSingleton<SessionStore>();

// My own authentication scheme as the default, plus authorization for RequireAuthorization()
builder.Services.AddAuthentication(SessionAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, SessionAuthenticationHandler>(
        SessionAuthenticationHandler.SchemeName, configureOptions: null);
builder.Services.AddAuthorization();

// Phase II
// Building the app, then middleware and routes
var app = builder.Build();

// Build the hasher (and its dummy hash) now, not during the first login request
_ = app.Services.GetRequiredService<PasswordHasher>();

// Applying migrations at startup, in Development only
// Production migrates as a deliberate deploy step instead
if (app.Environment.IsDevelopment())
{
    var migrationsDir = Path.Combine(AppContext.BaseDirectory, "migrations");
    await MigrationRunner.ApplyAsync(
        app.Services.GetRequiredService<NpgsqlDataSource>(),
        migrationsDir,
        app.Logger);
    
    // Demo users with starting balance (E3)
    // Idempotent => safe on every start
    await DevelopmentSeed.RunAsync(
        app.Services.GetRequiredService<NpgsqlDataSource>(),
        app.Services.GetRequiredService<PasswordHasher>(),
        app.Services.GetRequiredService<TimeProvider>(),
        app.Logger);
}

// NEW (E7, H2): security headers on every response - first, so nothing can answer before it
app.UseSecurityHeaders();
// NEW (E7, H2): an unhandled exception becomes a 500 ProblemDetails, never the exception's message
// Uses the AddProblemDetails writer registered above
app.UseExceptionHandler();

// CHANGED (E6-F13): any /api error response that has no body yet gets a ProblemDetails body
// Our own problems already have a body and pass untouched; a bare 400 can only come from the binder,
// so it gets the one generic detail - never the parser's message or the input
app.UseStatusCodePages(async statusContext =>
{
    var http = statusContext.HttpContext;
    // NEW (E6-F13): ProblemDetails only for our client under /api
    // Pages and files belong to the browser: they keep a plain status with no body
    if (!http.Request.Path.StartsWithSegments("/api"))
        return;
    var problems = http.RequestServices.GetRequiredService<IProblemDetailsService>();
    await problems.WriteAsync(new ProblemDetailsContext
    {
        HttpContext = http,
        ProblemDetails = new ProblemDetails
        {
            Status = http.Response.StatusCode,
            Detail = http.Response.StatusCode == StatusCodes.Status400BadRequest
                ? "The request body is not valid."
                : null,
        },
    });
});

// NEW (E7, H1, H6): the built client (wwwroot) and its cache rules, shared by the files and the fallback
// - /assets/* carry a content hash in their name: a changed file gets a new name, so a copy never goes stale
// - index.html names the current assets: stored, but revalidated before every use
var clientFiles = new StaticFileOptions
{
    OnPrepareResponse = file =>
    {
        if (file.Context.Request.Path.StartsWithSegments("/assets"))
            file.Context.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
        else if (file.File.Name == "index.html")
            file.Context.Response.Headers.CacheControl = "no-cache";
    },
};
// CHANGED (E7, H1): a page route (/, /history) exists only in React Router, so it gets index.html
// Not an endpoint on purpose: a catch-all endpoint also catches wrong methods and content types,
// which turned the 405 and 415 of real /api endpoints into 404
// Skipped: real endpoints, /api (stays a JSON 404) and anything with a file extension (stays a plain 404)
app.Use(async (http, next) =>
{
    var request = http.Request;
    var isPage = (HttpMethods.IsGet(request.Method) || HttpMethods.IsHead(request.Method))
        && http.GetEndpoint() is null
        && !request.Path.StartsWithSegments("/api")
        && !Path.HasExtension(request.Path.Value);
    if (isPage)
        request.Path = "/index.html";
    await next(http);
});
// Before the body limit and authentication: a file needs neither,
// and authentication would look up the session in the database for every asset
app.UseStaticFiles(clientFiles);

// NEW (E6, D3): read the body once, up front, so Kestrel's limit fires here and not inside the JSON binder
// (the binder would treat it as a lost connection, with no 413)
// Buffered, so the endpoint can read it again from the start; at most 16 KB, kept in memory
app.Use(async (http, next) =>
{
    http.Request.EnableBuffering();
    try
    {
        await http.Request.Body.CopyToAsync(Stream.Null, http.RequestAborted);
    }
    catch (BadHttpRequestException e) when (e.StatusCode == StatusCodes.Status413PayloadTooLarge)
    {
        // Bare 413: UseStatusCodePages (registered before) turns it into ProblemDetails
        http.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        return;
    }
    http.Request.Body.Position = 0;
    await next(http);
});

// Authentication (who is this)
// Authorization  (what may they)
app.UseAuthentication();
app.UseAuthorization();

// GET /api/health/db: proves API to PostgreSQL works
// Returns only "ok" and the db name
// Version details should never be returned - security CVE!
app.MapGet("/api/health/db", async (NpgsqlDataSource db) =>
{
    await using var conn = await db.OpenConnectionAsync();
    var name = await conn.ExecuteScalarAsync<string>("SELECT current_database()");
    return Results.Ok(new { status = "ok", database = name });
});

//  ENDPOINTS

// POST /api/auth/register
app.MapAuthEndpoints();
// GET /api/account
app.MapAccountEndpoints();
// GET /api/account/history
app.MapHistoryEndpoints();
// POST /api/transfers
app.MapTransferEndpoints();

// ARCHIVED
// Two dev-only endpoints that verified, before any session code existed, that
// browsers accept the session cookie as decided: "__Host-session" with 
// Secure, HttpOnly, SameSite=Strict, Path=/ and no Expires, over plain
// http://localhost through the Vite proxy.
// Result = accepted and sent back in Brave (Chromium) and Firefox, hidden from
// document.cookie.
// Kept as a record of that check, though the following code is safe to delete.
// The real cookie is set by the login endpoint.
// if (app.Environment.IsDevelopment())
// {
//     app.MapGet("/api/dev/cookie-check/set", (HttpContext http) =>
//     {
//         http.Response.Cookies.Append("__Host-session", "browser-check", new CookieOptions
//         {
//             Secure = true,
//             HttpOnly = true,
//             SameSite = SameSiteMode.Strict,
//             Path = "/",
//         });
//         return Results.Text("Cookie set. Now open /api/dev/cookie-check/echo");
//     });

//     app.MapGet("/api/dev/cookie-check/echo", (HttpContext http) =>
//         Results.Ok(new { received = http.Request.Cookies.ContainsKey("__Host-session") }));
// }

// Start the server; blocks until shutdown
app.Run();
