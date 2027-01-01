using System.Net;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// E7 (H2, H3, H6): every response carries the security headers
// The CSP is chosen by path (/api -> the API policy, else the page policy); the other headers are the same everywhere
[Collection(DatabaseCollection.Name)]
public sealed class SecurityHeadersTests : IAsyncLifetime
{
    // The agreed policies (E7, H3), written out here - never read from the production constants,
    // so a changed constant can't make its own test pass
    private const string ApiPolicy = "default-src 'none'; frame-ancestors 'none'";
    private const string PagePolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; " +
        "font-src 'self'; object-src 'none'; base-uri 'none'; form-action 'self'; frame-ancestors 'none'";
    // NEW (E7, H6): browser features nobody may use, not even our own page; Copy needs clipboard-write
    // Only features Chromium knows: an unknown name is a console warning (Firefox ignores the header)
    private const string PermissionsPolicy =
        "accelerometer=(), autoplay=(), camera=(), clipboard-read=(), clipboard-write=(self), " +
        "display-capture=(), encrypted-media=(), fullscreen=(), geolocation=(), gyroscope=(), hid=(), " +
        "idle-detection=(), magnetometer=(), microphone=(), midi=(), payment=(), picture-in-picture=(), " +
        "publickey-credentials-get=(), screen-wake-lock=(), serial=(), usb=(), xr-spatial-tracking=()";

    // NEW (E7, H6): the headers every response carries, whatever its path or status
    // Exact values, not presence: X-Frame-Options SAMEORIGIN would still allow framing by our own pages
    internal static readonly IReadOnlyDictionary<string, string> SharedHeaders = new Dictionary<string, string>
    {
        ["X-Content-Type-Options"] = "nosniff",
        ["Referrer-Policy"] = "no-referrer",
        ["Permissions-Policy"] = PermissionsPolicy,
        ["Cross-Origin-Opener-Policy"] = "same-origin",
        ["Cross-Origin-Resource-Policy"] = "same-origin",
        ["X-Frame-Options"] = "DENY",
    };

    // NEW (E7, H6): compares all shared headers at once, so a red run lists every missing or wrong one
    internal static void AssertSharedHeaders(HttpResponseMessage response)
    {
        var expected = SharedHeaders.ToDictionary(pair => pair.Key, pair => (string?)pair.Value);
        var actual = SharedHeaders.Keys.ToDictionary(name => name, name => response.SingleHeader(name));
        Assert.Equal(expected, actual);
    }

    private const string ThrowPath = "/api/test/throw";

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client;

    public SecurityHeadersTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    // No data is written: nothing to reset, no ledger to check
    public Task InitializeAsync() => Task.CompletedTask;
    public Task DisposeAsync() => Task.CompletedTask;

    // Responses from different places in the pipeline: an endpoint (200), the session handler (401),
    // routing (404), the JSON binder (415)
    [Theory]
    [InlineData("200 health", HttpStatusCode.OK)]
    [InlineData("401 anonymous", HttpStatusCode.Unauthorized)]
    [InlineData("404 unknown path", HttpStatusCode.NotFound)]
    [InlineData("415 not JSON", HttpStatusCode.UnsupportedMediaType)]
    public async Task ApiResponse_CarriesTheApiPolicy(string kind, HttpStatusCode expected)
    {
        var response = await _client.SendAsync(Request(kind));

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(ApiPolicy, response.SingleHeader("Content-Security-Policy"));
    }

    // A non-API path gets the page policy - today a plain 404, from burst IV on the client's index.html
    [Fact]
    public async Task PagePath_CarriesThePagePolicy()
    {
        var response = await _client.GetAsync("/history");

        Assert.Equal(PagePolicy, response.SingleHeader("Content-Security-Policy"));
    }

    // NEW (E7, H6): the shared headers on API responses from every place in the pipeline and on a page path
    [Theory]
    [InlineData("200 health")]
    [InlineData("401 anonymous")]
    [InlineData("404 unknown path")]
    [InlineData("415 not JSON")]
    [InlineData("page /history")]
    public async Task EveryResponse_CarriesTheSharedHeaders(string kind)
    {
        var response = await _client.SendAsync(Request(kind));

        AssertSharedHeaders(response);
    }

    // NEW (E7, H6): left out on purpose - X-XSS-Protection switched on a removed browser filter that could
    // itself leak data; COEP would force every resource to opt in, for features we don't use
    // Green from the start: a guard against someone adding them "for completeness"
    [Theory]
    [InlineData("X-XSS-Protection")]
    [InlineData("Cross-Origin-Embedder-Policy")]
    public async Task LeftOutHeader_IsNeverSent(string name)
    {
        var api = await _client.SendAsync(Request("200 health"));
        var page = await _client.SendAsync(Request("page /history"));

        Assert.False(api.Headers.Contains(name));
        Assert.False(page.Headers.Contains(name));
    }

    // Attack = an error page without the policy: the exception handler clears the response's headers
    // on a 500, so headers set before it would be lost (H2: they're added in OnStarting)
    [Fact]
    public async Task UnhandledException_Is500Problem_WithTheApiPolicy()
    {
        await using var factory = _db.Factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services => services.AddSingleton<IStartupFilter, ThrowingPathFilter>()));
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });

        var response = await client.GetAsync(ThrowPath);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("E7 test", await response.Content.ReadAsStringAsync());
        Assert.Equal(ApiPolicy, response.SingleHeader("Content-Security-Policy"));
        Assert.Equal(ApiPolicy, response.SingleHeader("Content-Security-Policy"));
        // NEW (E7, H6): the 500 keeps the shared headers too
        AssertSharedHeaders(response);
    }

    private static HttpRequestMessage Request(string kind) => kind switch
    {
        "200 health" => new(HttpMethod.Get, "/api/health/db"),
        "401 anonymous" => new(HttpMethod.Get, "/api/me"),
        "404 unknown path" => new(HttpMethod.Get, "/api/nope"),
        "415 not JSON" => new(HttpMethod.Post, "/api/auth/login")
        {
            Content = new StringContent("x", Encoding.UTF8, "text/plain"),
        },
        // NEW (E7, H6)
        "page /history" => new(HttpMethod.Get, "/history"),
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    // Test-only: a path that throws, added behind the whole app pipeline (E7, H2)
    // A middleware branch, not an endpoint, so the inventory drift test never sees it
    private sealed class ThrowingPathFilter : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
        {
            next(app);
            app.Map(ThrowPath, branch => branch.Run(_ => throw new InvalidOperationException("E7 test")));
        };
    }
}