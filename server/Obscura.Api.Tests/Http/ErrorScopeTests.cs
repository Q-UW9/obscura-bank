using System.Net;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// Error format per audience (E6, the Manager's check before E7; finding F13)
// ProblemDetails is for our JS client under /api; page paths and files belong to the browser
// The tests run without a client build, so both answer 404 - what differs is the body's format
[Collection(DatabaseCollection.Name)]
public sealed class ErrorScopeTests : IAsyncLifetime
{
    private readonly HttpClient _client;

    public ErrorScopeTests(DatabaseFixture db)
    {
        _client = db.Factory.CreateHttpsClient();
    }

    // No database work: nothing to reset, no ledger to check
    public Task InitializeAsync() => Task.CompletedTask;
    public Task DisposeAsync() => Task.CompletedTask;

    // Guard: an unknown /api path stays a JSON 404 (same-origin rule: the SPA fallback never catches /api)
    [Theory]
    [InlineData("/api/nope")]
    [InlineData("/api/account/nope")]
    public async Task UnknownApiPath_Is404Problem(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // F13: UseStatusCodePages must leave non-API responses alone
    [Theory]
    // [Trait("Finding", "E6-F13")]
    [InlineData("/history")]
    [InlineData("/assets/x.js")]
    // /apix: StartsWithSegments matches whole segments, so this is not an API path
    [InlineData("/apix")]
    public async Task NonApiPath_Is404_WithoutProblemBody(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.NotEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Empty(await response.Content.ReadAsStringAsync());
    }
}