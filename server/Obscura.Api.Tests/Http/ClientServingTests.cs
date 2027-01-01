using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// E7 (H1, H6): the API serves the built client - pages get index.html, files get themselves or a 404,
// /api always gets JSON; each kind with its own Cache-Control
// Runs on a fixture web root (a temp folder with a fake build), never on the real wwwroot:
// the result must not depend on whether a client build exists on this machine
[Collection(DatabaseCollection.Name)]
public sealed class ClientServingTests : IAsyncLifetime
{
    private const string IndexMarker = "<!-- E7 fixture index -->";
    private const string AssetPath = "/assets/index-Bx3k9aQ1.js";

    private readonly DirectoryInfo _webRoot = Directory.CreateTempSubdirectory("obscura-webroot-");
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ClientServingTests(DatabaseFixture db)
    {
        // The fake build: what Vite would write, reduced to one page and one hashed asset
        File.WriteAllText(Path.Combine(_webRoot.FullName, "index.html"), $"<!doctype html>{IndexMarker}");
        Directory.CreateDirectory(Path.Combine(_webRoot.FullName, "assets"));
        File.WriteAllText(Path.Combine(_webRoot.FullName, "assets", "index-Bx3k9aQ1.js"), "console.log('fixture');");

        _factory = db.Factory.WithWebHostBuilder(builder => builder.UseWebRoot(_webRoot.FullName));
        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    // No data is written: nothing to reset, no ledger to check
    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _factory.DisposeAsync();
        _webRoot.Delete(recursive: true);
    }

    // A page route exists only in React Router: the server answers with index.html, which must be
    // revalidated on every use (it names the current assets)
    [Theory]
    [InlineData("/")]
    [InlineData("/history")]
    public async Task PageRoute_ServesIndexHtml_NoCache(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains(IndexMarker, await response.Content.ReadAsStringAsync());
        Assert.Equal("no-cache", response.SingleHeader("Cache-Control"));
        SecurityHeadersTests.AssertSharedHeaders(response);
    }

    // A hashed asset never changes under its name: cached for a year without asking
    [Fact]
    public async Task HashedAsset_IsServed_Immutable()
    {
        var response = await _client.GetAsync(AssetPath);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("public, max-age=31536000, immutable", response.SingleHeader("Cache-Control"));
        SecurityHeadersTests.AssertSharedHeaders(response);
    }

    // Attack = HTML disguised as a script: a missing file must be a plain 404, never index.html,
    // and never a JSON problem (status pages are for /api only, E6-F13)
    [Fact]
    public async Task MissingAsset_IsPlain404()
    {
        var response = await _client.GetAsync("/assets/missing-00000000.js");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("", await response.Content.ReadAsStringAsync());
    }

    // An unknown /api path is a JSON 404 with any method - never the page
    // Green today; goes red the moment the fallback exists without the /api catch-all
    [Theory]
    [InlineData("GET")]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("DELETE")]
    public async Task UnknownApiPath_IsJson404_AnyMethod(string method)
    {
        var response = await _client.SendAsync(new HttpRequestMessage(new HttpMethod(method), "/api/nope"));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // CHANGED (E7): a real /api path with the wrong method keeps its 405, as a JSON problem
    // Guard: a catch-all endpoint under /api would turn it into a 404
    [Fact]
    public async Task WrongMethodOnRealEndpoint_IsJson405()
    {
        var response = await _client.GetAsync("/api/auth/login");

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // Private data never lands in a cache: every /api response is no-store, errors included
    [Theory]
    [InlineData("/api/health/db", HttpStatusCode.OK)]
    [InlineData("/api/me", HttpStatusCode.Unauthorized)]
    [InlineData("/api/nope", HttpStatusCode.NotFound)]
    public async Task ApiResponse_IsNoStore(string path, HttpStatusCode expected)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal("no-store", response.SingleHeader("Cache-Control"));
    }
}