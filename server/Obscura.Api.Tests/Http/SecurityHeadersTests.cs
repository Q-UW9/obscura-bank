using System.Net;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// E7 (H2, H3): every response carries a Content Security Policy, chosen by path
// /api -> the API policy (JSON loads nothing); everything else -> the page policy
// Burst II covers the CSP; the other headers join these tests in burst III
[Collection(DatabaseCollection.Name)]
public sealed class SecurityHeadersTests : IAsyncLifetime
{
    // The agreed policies (E7, H3), written out here - never read from the production constants,
    // so a changed constant can't make its own test pass
    private const string PagePolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; " +
        "font-src 'self'; object-src 'none'; base-uri 'none'; form-action 'self'; frame-ancestors 'none'";
    private const string ApiPolicy = "default-src 'none'; frame-ancestors 'none'";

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