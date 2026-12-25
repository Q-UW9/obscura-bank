using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dapper;
using Microsoft.AspNetCore.Http;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// M3 payload tests (E6, note IX.2): SQL and quote payloads in every text input
// Each case: the normal status for that input, never a 500, no echo, data unchanged
// (row counts before and after + ledger invariant) - a successful injection can look like a normal 401
// NUL, the lone surrogate and cap + 1 are covered in HostileInputTests and the raw-cap tests
[Collection(DatabaseCollection.Name)]
public sealed class PayloadTests : IAsyncLifetime
{
    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";

    private static readonly string[] Payloads =
    [
        "' OR 1=1 --",
        "'; DROP TABLE users; --",
        "/*",
        "\\",
        "\u2019", // ’ right single quotation mark
        "\u02BC", // ʼ modifier letter apostrophe
        "\uFF07", // ＇ fullwidth apostrophe (NFKC turns it into ')
    ];

    private static readonly string[] HistoryParameters = ["cursor", "limit", "from", "to", "direction", "min", "max"];

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client; // https + cookies sent by hand

    public PayloadTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    public static TheoryData<string> PayloadsOnly() => new(Payloads);

    public static TheoryData<string, string, string> BodyInputsWithPayloads()
    {
        (string Path, string Field)[] inputs =
        [
            ("/api/auth/register", "email"), ("/api/auth/register", "password"),
            ("/api/auth/login", "email"), ("/api/auth/login", "password"),
            ("/api/transfers", "recipient"), ("/api/transfers", "amount"),
        ];
        var data = new TheoryData<string, string, string>();
        foreach (var (path, field) in inputs)
            foreach (var payload in Payloads)
                data.Add(path, field, payload);
        return data;
    }

    public static TheoryData<string, string> HistoryParametersWithPayloads()
    {
        var data = new TheoryData<string, string>();
        foreach (var name in HistoryParameters)
            foreach (var payload in Payloads)
                data.Add(name, payload);
        return data;
    }

    // Attack = SQL injection through a JSON field
    [Theory]
    [MemberData(nameof(BodyInputsWithPayloads))]
    public async Task SqlPayload_GetsTheNormalStatus_NoEcho_DataUnchanged(string path, string field, string payload)
    {
        var token = await _client.RegisterAndLoginAsync(AliceEmail);
        await _client.RegisterAndLoginAsync(BobEmail);
        await _db.DataSource.IssueToAsync(AliceEmail, 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var value = (path, field) switch
        {
            // Embedded in a valid shape: payloads without whitespace pass validation and reach the INSERT
            ("/api/auth/register", "email") => $"zz{payload}@example.com",
            ("/api/auth/register", "password") => $"zz{payload} horse battery staple",
            _ => payload,
        };
        JsonObject body = path switch
        {
            "/api/auth/register" => new() { ["email"] = "carol@example.com", ["password"] = TestHttp.Password },
            "/api/auth/login" => new() { ["email"] = AliceEmail, ["password"] = TestHttp.Password },
            "/api/transfers" => new() { ["recipient"] = bobNumber, ["amount"] = "10" },
            _ => throw new ArgumentException($"No body for {path}"),
        };
        body[field] = value;
        var (expected, newUsers) = Expected(path, field, payload);
        var (usersBefore, othersBefore) = await CountsAsync();

        var response = await _client.SendWithSessionAsync(HttpMethod.Post, path, token, JsonContent.Create(body));
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(expected, response.StatusCode);
        AssertNoEcho(raw);
        var (usersAfter, othersAfter) = await CountsAsync();
        Assert.Equal(usersBefore + newUsers, usersAfter);
        Assert.Equal(othersBefore, othersAfter);
        // Accepted email: stored exactly as sent (normalised) - the quote was data, not SQL
        if (newUsers == 1 && field == "email")
            Assert.Equal(1L, await CountUsersWithEmailAsync(value.ToLowerInvariant()));
    }

    // Attack = SQL injection through a history filter
    [Theory]
    [MemberData(nameof(HistoryParametersWithPayloads))]
    public async Task History_SqlPayload_Is400OnThatParameter_NoEcho_DataUnchanged(string name, string payload)
    {
        var token = await _client.RegisterAndLoginAsync(AliceEmail);
        var before = await CountsAsync();

        var response = await _client.SendWithSessionAsync(
            HttpMethod.Get, $"/api/account/history?{name}={Uri.EscapeDataString(payload)}", token);
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = JsonSerializer.Deserialize<HttpValidationProblemDetails>(raw, JsonSerializerOptions.Web);
        Assert.Equal([name], problem!.Errors.Keys);
        AssertNoEcho(raw);
        Assert.Equal(before, await CountsAsync());
    }

    // Attack = SQL injection through the session cookie
    [Theory]
    [MemberData(nameof(PayloadsOnly))]
    public async Task Me_SqlPayloadAsSessionCookie_Is401_DataUnchanged(string payload)
    {
        await _client.RegisterAndLoginAsync(AliceEmail);
        var before = await CountsAsync();

        var response = await _client.SendWithSessionAsync(HttpMethod.Get, "/api/me", Uri.EscapeDataString(payload));
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        AssertNoEcho(raw);
        Assert.Equal(before, await CountsAsync());
    }

    // Register: a payload with whitespace fails the email structure (400), any other one is a valid,
    // odd address (201) - the password accepts anything of the right length
    private static (HttpStatusCode Status, long NewUsers) Expected(string path, string field, string payload) =>
        (path, field) switch
        {
            ("/api/auth/register", "email") when payload.Any(char.IsWhiteSpace) => (HttpStatusCode.BadRequest, 0),
            ("/api/auth/register", _) => (HttpStatusCode.Created, 1),
            ("/api/auth/login", _) => (HttpStatusCode.Unauthorized, 0),
            _ => (HttpStatusCode.BadRequest, 0),
        };

    // JSON may escape quotes (\u0027), so check the payloads' letters, not their exact text
    private static void AssertNoEcho(string raw)
    {
        Assert.DoesNotContain("1=1", raw);
        Assert.DoesNotContain("DROP", raw, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("zz", raw);
    }

    // Users apart (register may add one); sessions, transfers and ledger entries must never change
    // If a payload had dropped a table, this query itself would fail
    private async Task<(long Users, long Others)> CountsAsync() =>
        (await _db.DataSource.CountAsync("SELECT count(*) FROM users"),
         await _db.DataSource.CountAsync(
             "SELECT (SELECT count(*) FROM sessions) + (SELECT count(*) FROM transfers) + (SELECT count(*) FROM ledger_entries)"));

    private async Task<long> CountUsersWithEmailAsync(string email)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return await conn.ExecuteScalarAsync<long>("SELECT count(*) FROM users WHERE email = @email", new { email });
    }
}