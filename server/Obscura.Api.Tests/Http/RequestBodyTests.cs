using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// Request-level body rules for every endpoint that reads a JSON body (E6, burst IV)
// D4: non-JSON Content-Type -> 415
// D1: unknown property and every binder failure -> 400 problem+json with one generic detail
// Each attack also checks that nothing was written (users + sessions + transfers)
[Collection(DatabaseCollection.Name)]
public sealed class RequestBodyTests : IAsyncLifetime
{
    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";
    private const string GenericDetail = "The request body is not valid.";
    // A marker inside the broken bodies: it must never come back in the response
    private const string Probe = "ZZPROBE";

    private static readonly string[] Paths = ["/api/auth/register", "/api/auth/login", "/api/transfers"];

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client; // https + cookies sent by hand

    public RequestBodyTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    public static TheoryData<string> Endpoints() => new(Paths);

    public static TheoryData<string, string> EndpointsWithNonJsonTypes()
    {
        var data = new TheoryData<string, string>();
        foreach (var path in Paths)
            foreach (var type in new[] { "text/plain", "application/x-www-form-urlencoded", "" }) // "" = no header
                data.Add(path, type);
        return data;
    }

    // <key> is replaced by a property the endpoint really has (email or amount)
    public static TheoryData<string, string> EndpointsWithBrokenBodies()
    {
        string[] bodies =
        [
            "",                                // empty body
            "null",                            // JSON null instead of an object
            $"[\"{Probe}\"]",                  // array instead of an object
            $"\"{Probe}\"",                    // string instead of an object
            $"{{\"{Probe}\":",                 // cut off
            $"{{\"<key>\": \"{Probe}\",}}",    // trailing comma
            $"{{\"<key>\": {{\"{Probe}\": 1}}}}", // object where a string belongs
        ];
        var data = new TheoryData<string, string>();
        foreach (var path in Paths)
            foreach (var body in bodies)
                data.Add(path, body);
        return data;
    }

    // D4: only JSON is bound; a form post or plain text never reaches the validator
    // The body itself is valid JSON - only the header is wrong
    [Theory]
    [MemberData(nameof(EndpointsWithNonJsonTypes))]
    public async Task NonJsonContentType_Returns415_AndChangesNothing(string path, string contentType)
    {
        var (token, body) = await ArrangeAsync(path);
        var before = await RowsAsync();

        var response = await PostRawAsync(path, token, body.ToJsonString(), contentType);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
        Assert.Equal(before, await RowsAsync());
    }

    // Attack = mass assignment (E6-F06): a smuggled field is ignored today,
    // and starts working the day somebody adds it to the request record
    [Theory]
    // [Trait("Finding", "E6-F06")]
    [MemberData(nameof(Endpoints))]
    public async Task UnknownProperty_Returns400_AndChangesNothing(string path)
    {
        var (token, body) = await ArrangeAsync(path);
        body["role"] = "admin";
        var before = await RowsAsync();

        var response = await PostRawAsync(path, token, body.ToJsonString(), "application/json");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await RowsAsync());
    }

    // Attack = probing the parser (E6-F07): every binder failure is our problem+json
    // with one generic detail - never a bare 400, never the parser's message, never the input
    [Theory]
    // [Trait("Finding", "E6-F07")]
    [MemberData(nameof(EndpointsWithBrokenBodies))]
    public async Task BrokenBody_Returns400GenericProblem_WithoutEcho_AndChangesNothing(string path, string body)
    {
        var (token, _) = await ArrangeAsync(path);
        var before = await RowsAsync();

        var response = await PostRawAsync(path, token, body.Replace("<key>", KeyOf(path)), "application/json");
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(GenericDetail, JsonSerializer.Deserialize<ProblemDetails>(raw, JsonSerializerOptions.Web)?.Detail);
        Assert.DoesNotContain(Probe, raw);
        Assert.Equal(before, await RowsAsync());
    }

    // NEW
    // Attack = parser differential (E6-F08): with a key twice, a proxy, WAF or logger may read one value
    // while the app uses the other - the check passes on one value, the action uses another
    [Theory]
    // [Trait("Finding", "E6-F08")]
    [MemberData(nameof(EndpointsWithDuplicateKeys))]
    public async Task DuplicateKey_Returns400GenericProblem_AndChangesNothing(string path, string kind)
    {
        var (token, body) = await ArrangeAsync(path);
        var key = KeyOf(path);
        var json = kind switch
        {
            // The same key again at the end, same value: today the last one silently wins
            "same" => AppendKey(body, key, key),
            // "Email" next to "email": a case-sensitive proxy sees two keys, the case-insensitive binder one
            "differentCase" => AppendKey(body, key, char.ToUpperInvariant(key[0]) + key[1..]),
            // A duplicate inside a nested object, where the record expects a string
            "nested" => body.ToJsonString().Replace(body[key]!.ToJsonString(), """{"x":1,"x":2}"""),
            _ => throw new ArgumentException($"Unknown case {kind}"),
        };
        var before = await RowsAsync();

        var response = await PostRawAsync(path, token, json, "application/json");
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(GenericDetail, JsonSerializer.Deserialize<ProblemDetails>(raw, JsonSerializerOptions.Web)?.Detail);
        Assert.Equal(before, await RowsAsync());
    }

    // Alice (logged in, 100 piconero) and Bob, plus a body the endpoint would accept today
    private async Task<(string Token, JsonObject Body)> ArrangeAsync(string path)
    {
        var token = await _client.RegisterAndLoginAsync(AliceEmail);
        await _client.RegisterAndLoginAsync(BobEmail);
        await _db.DataSource.IssueToAsync(AliceEmail, 100);

        JsonObject body = path switch
        {
            "/api/auth/register" => new() { ["email"] = "carol@example.com", ["password"] = TestHttp.Password },
            "/api/auth/login" => new() { ["email"] = AliceEmail, ["password"] = TestHttp.Password },
            "/api/transfers" => new()
            {
                ["recipient"] = await _db.DataSource.AccountNumberOfAsync(BobEmail),
                ["amount"] = "10",
            },
            _ => throw new ArgumentException($"No body for {path}"),
        };
        return (token, body);
    }

    private static string KeyOf(string path) => path == "/api/transfers" ? "amount" : "email";

    // Raw text, so the test controls every byte and the Content-Type header ("" = none)
    private Task<HttpResponseMessage> PostRawAsync(string path, string token, string body, string contentType)
    {
        var content = new StringContent(body, Encoding.UTF8);
        content.Headers.ContentType = contentType == "" ? null : new MediaTypeHeaderValue(contentType);
        return _client.SendWithSessionAsync(HttpMethod.Post, path, token, content);
    }

    // Every table an accepted request could write to, in one number
    private Task<long> RowsAsync() => _db.DataSource.CountAsync(
        "SELECT (SELECT count(*) FROM users) + (SELECT count(*) FROM sessions) + (SELECT count(*) FROM transfers)");

    public static TheoryData<string, string> EndpointsWithDuplicateKeys()
    {
        var data = new TheoryData<string, string>();
        foreach (var path in Paths)
            foreach (var kind in new[] { "same", "differentCase", "nested" })
                data.Add(path, kind);
        return data;
    }

    // The valid body's JSON text with one more property at the end: `name`, carrying the value of `key`
    // Built as text: JsonObject can't hold a key twice
    private static string AppendKey(JsonObject body, string key, string name)
    {
        var json = body.ToJsonString();
        return json.Insert(json.Length - 1, $",\"{name}\":{body[key]!.ToJsonString()}");
    }
}