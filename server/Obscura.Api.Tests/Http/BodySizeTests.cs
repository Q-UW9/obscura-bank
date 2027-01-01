using System.Net;
using System.Text;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// D3: the request body cap (16 KB) is a Kestrel limit, so these tests run the API on real Kestrel
// (.NET 10 UseKestrel) - the in-memory TestServer of the other tests ignores Kestrel limits
// Register is enough: the cap is global and register needs no session
[Collection(DatabaseCollection.Name)]
public sealed class BodySizeTests : IAsyncLifetime
{
    private const int BodyCap = 16 * 1024;

    private readonly DatabaseFixture _db;
    private readonly ObscuraApiFactory _kestrel = new();
    private readonly HttpClient _client;

    public BodySizeTests(DatabaseFixture db)
    {
        _db = db;
        // Port 0 = any free port; must be called before the first CreateClient
        _kestrel.UseKestrel(0);
        _client = _kestrel.CreateClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();

    public async Task DisposeAsync()
    {
        _client.Dispose();
        await _kestrel.DisposeAsync();
    }

    // Within the cap the body is read: the over-long password is the validator's 400, not a 413
    // Content-Length: exactly at the cap. Chunked: Kestrel counts the chunk framing (size lines, CRLFs,
    // the final 0-chunk) against the limit too, so the payload stays below it
    // (measured 25.12.2026: one chunk = 13 bytes of framing; 256 leaves room for several chunks)
    [Theory]
    [InlineData(false, BodyCap)]
    [InlineData(true, BodyCap - 256)]
    public async Task BodyWithinCap_IsRead(bool chunked, int size)
    {
        var response = await RegisterWithBodyOfAsync(size, chunked);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // Attack = memory/CPU exhaustion with a huge body (E6-F09): Kestrel's default allows about 30 MB
    // With Content-Length the size is announced; chunked announces nothing and must be cut off while reading
    [Theory]
    // [Trait("Finding", "E6-F09")]
    [InlineData(false)]
    [InlineData(true)]
    public async Task BodyOverCap_Returns413Problem_AndChangesNothing(bool chunked)
    {
        var response = await RegisterWithBodyOfAsync(BodyCap + 1, chunked);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(0L, await _db.DataSource.CountAsync("SELECT count(*) FROM users"));
    }

    // CHANGED (E7, H2, H6): the 413 comes from our body middleware, deep in the pipeline - it still carries
    // the API policy and the shared headers
    [Fact]
    public async Task BodyOverCap_413_CarriesTheSecurityHeaders()
    {
        var response = await RegisterWithBodyOfAsync(BodyCap + 1, chunked: false);

        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.Equal("default-src 'none'; frame-ancestors 'none'", response.SingleHeader("Content-Security-Policy"));
        SecurityHeadersTests.AssertSharedHeaders(response);
    }

    // NEW (E7, H6): "Server: Kestrel" names the software to look up vulnerabilities for
    // Only real Kestrel adds it (the in-memory TestServer never does), so the test lives here
    [Fact]
    public async Task RealKestrel_SendsNoServerHeader()
    {
        var response = await _client.GetAsync("/api/health/db");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("Server"));
    }

    // A syntactically valid register body of exactly `size` bytes (ASCII, so chars = bytes)
    private Task<HttpResponseMessage> RegisterWithBodyOfAsync(int size, bool chunked)
    {
        const string start = """{"email":"alice@example.com","password":" """;
        const string end = "\"}";
        var body = start.TrimEnd() + new string('x', size - start.TrimEnd().Length - end.Length) + end;
        Assert.Equal(size, Encoding.UTF8.GetByteCount(body));

        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/register")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        // true = no Content-Length header, the body goes in chunks of unknown total size
        request.Headers.TransferEncodingChunked = chunked;
        return _client.SendAsync(request);
    }
}