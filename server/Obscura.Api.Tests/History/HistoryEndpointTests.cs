using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.History;

// GET /api/account/history over HTTP (E5)
[Collection(DatabaseCollection.Name)]
public sealed class HistoryEndpointTests : IAsyncLifetime
{
    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client;

    public HistoryEndpointTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    // Attack = reading someone's history without logging in
    [Fact]
    public async Task History_Anonymous_Returns401()
    {
        var response = await GetAsync(token: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // The exact JSON of one outgoing transfer: every field, nothing else
    [Fact]
    public async Task History_Row_HasExactlyTheAgreedShape()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        await SendAsync(alice, BobEmail, "30");
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var body = await ReadJsonAsync(await GetAsync(alice, "?limit=1"));
        var row = body["items"]!.AsArray().Single()!.AsObject();

        Assert.Equal(["amount", "counterparty", "direction", "id", "kind", "time"],
            row.Select(p => p.Key).Order());
        Assert.Equal("transfer", (string?)row["kind"]);
        Assert.Equal("out", (string?)row["direction"]);
        Assert.Equal("30", (string?)row["amount"]);           // absolute, a string
        Assert.Equal(bobNumber, (string?)row["counterparty"]);
        Assert.EndsWith("Z", (string?)row["time"]);            // UTC
        Assert.True(DateTimeOffset.TryParse((string?)row["time"], out _));
        // limit=1 and 2 entries -> there is a next page, the cursor is the row's id
        Assert.Equal((string?)row["id"], (string?)body["nextCursor"]);
    }

    // Attack = data leak through the response
    // The raw body never contains an email, and an incoming row never names the sender
    [Fact]
    public async Task History_RawBody_NeverContainsEmails_OrTheSendersNumber()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100, bobFunds: 100);
        await SendAsync(alice, BobEmail, "30");   // bob receives 30 from alice
        var aliceNumber = await _db.DataSource.AccountNumberOfAsync(AliceEmail);

        var raw = await (await GetAsync(bob)).Content.ReadAsStringAsync();

        Assert.DoesNotContain("@", raw);           // no email anywhere
        Assert.DoesNotContain(aliceNumber, raw);   // the sender's number is never shown to the recipient
    }

    // Each user sees only their own entries
    [Fact]
    public async Task History_TwoUsers_EachSeesOnlyTheirOwnEntries()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100, bobFunds: 7);

        var aliceAmounts = await AmountsAsync(alice);
        var bobAmounts = await AmountsAsync(bob);

        Assert.Equal(["100"], aliceAmounts);
        Assert.Equal(["7"], bobAmounts);
    }

    // Paging through nextCursor reaches every entry exactly once
    [Fact]
    public async Task History_FollowingNextCursor_VisitsEveryEntryOnce()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        for (var i = 0; i < 4; i++)
            await SendAsync(alice, BobEmail, "1"); // 5 entries

        var ids = new List<string>();
        string? cursor = null;
        do
        {
            var body = await ReadJsonAsync(await GetAsync(alice, cursor is null ? "?limit=2" : $"?limit=2&cursor={cursor}"));
            ids.AddRange(body["items"]!.AsArray().Select(r => (string)r!["id"]!));
            cursor = (string?)body["nextCursor"];
        } while (cursor is not null);

        Assert.Equal(5, ids.Count);
        Assert.Equal(5, ids.Distinct().Count());
    }

    // Attack = parameter pollution: a repeated parameter is an error, never "one of them"
    [Theory]
    [InlineData("?limit=500")]
    [InlineData("?limit=5&limit=500")]
    [InlineData("?cursor=abc")]
    [InlineData("?direction=IN")]
    [InlineData("?from=2026-12-02T00:00:00Z&to=2026-12-01T00:00:00Z")]
    [InlineData("?limit=")]
    public async Task History_InvalidQuery_Returns400Problem(string query)
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);

        var response = await GetAsync(alice, query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    // NEW
    // Attack = parameter pollution (E6-F05): a repeated parameter must be rejected for being repeated,
    // explicitly - today it fails only by accident (the copies are joined with a comma and the parser chokes)
    // Each copy is valid on its own, so only the repetition can make this a 400
    [Theory]
    // [Trait("Finding", "E6-F05")]
    [InlineData("cursor", "5")]
    [InlineData("limit", "5")]
    [InlineData("from", "2026-12-01T00:00:00Z")]
    [InlineData("to", "2026-12-02T00:00:00Z")]
    [InlineData("direction", "in")]
    [InlineData("min", "1")]
    [InlineData("max", "5")]
    public async Task History_RepeatedParameter_Returns400_NamingTheRepetition(string name, string value)
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);

        var response = await GetAsync(alice, $"?{name}={value}&{name}={value}");
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([name], problem!.Errors.Keys);
        Assert.Equal(["Give this parameter only once."], problem.Errors[name]);
    }

    // Unknown parameters are ignored (agreed) - including attempts to pick another account
    [Fact]
    public async Task History_UnknownParameters_AreIgnored()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100, bobFunds: 7);
        var bobAccount = await _db.DataSource.AccountIdOfAsync(BobEmail);

        var response = await GetAsync(alice, $"?accountId={bobAccount}&userId=2&foo=bar");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["100"], await AmountsFromAsync(response));
    }

    private async Task<(string Alice, string Bob)> AliceAndBobAsync(long aliceFunds, long bobFunds = 0)
    {
        var alice = await _client.RegisterAndLoginAsync(AliceEmail);
        var bob = await _client.RegisterAndLoginAsync(BobEmail);
        if (aliceFunds > 0) await _db.DataSource.IssueToAsync(AliceEmail, aliceFunds);
        if (bobFunds > 0) await _db.DataSource.IssueToAsync(BobEmail, bobFunds);
        return (alice, bob);
    }

    private async Task SendAsync(string token, string toEmail, string amount)
    {
        var number = await _db.DataSource.AccountNumberOfAsync(toEmail);
        var response = await _client.SendWithSessionAsync(HttpMethod.Post, "/api/transfers", token,
            JsonContent.Create(new { recipient = number, amount }));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private Task<HttpResponseMessage> GetAsync(string? token, string query = "") =>
        _client.SendWithSessionAsync(HttpMethod.Get, "/api/account/history" + query, token);

    private async Task<string[]> AmountsAsync(string token) => await AmountsFromAsync(await GetAsync(token));

    private static async Task<string[]> AmountsFromAsync(HttpResponseMessage response) =>
        (await ReadJsonAsync(response))["items"]!.AsArray().Select(r => (string)r!["amount"]!).ToArray();

    private static async Task<JsonObject> ReadJsonAsync(HttpResponseMessage response) =>
        JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();
}