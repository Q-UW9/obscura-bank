using System.Net;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Accounts;

// GET /api/account over HTTP (E3)
// Real registration, real login, real session cookie
[Collection(DatabaseCollection.Name)]
public sealed class AccountEndpointTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private readonly HttpClient _client; // https + cookies sent by hand

    public AccountEndpointTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    // Attack = reading a balance without logging in
    [Fact]
    public async Task Account_Anonymous_Returns401()
    {
        var response = await GetAccountAsync(token: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // A fresh account has no ledger entries: balance 0, not null, not 404
    [Fact]
    public async Task Account_NewUser_HasBalanceZero()
    {
        var token = await _client.RegisterAndLoginAsync("alice@example.com");

        await AssertAccountAsync(token, "alice@example.com", "0");
    }

    // Attack = IDOR
    // two users, different balances: each sees only their own,
    // and an id smuggled into the query string is ignored
    [Fact]
    public async Task Account_TwoUsers_EachSeesOnlyTheirOwnBalance()
    {
        var alice = await _client.RegisterAndLoginAsync("alice@example.com");
        var bob = await _client.RegisterAndLoginAsync("bob@example.com");
        await _db.DataSource.IssueToAsync("alice@example.com", 5);
        var bobAccountId = await _db.DataSource.IssueToAsync("bob@example.com", 7);

        await AssertAccountAsync(alice, "alice@example.com", "5");
        await AssertAccountAsync(bob, "bob@example.com", "7");

        // The endpoint reads no id from the request, so this is just noise
        await AssertAccountAsync(alice, "alice@example.com", "5", $"?accountId={bobAccountId}&userId=2");
    }

    // Attack = silent rounding
    // above 2^53 a JS Number (a double) can't hold every integer
    // a JSON string keeps every digit
    [Fact]
    public async Task Account_AmountAbove2Pow53_RoundTripsExactly_AsString()
    {
        const long amount = 10_000_000_000_000_001; // carol's seed amount
        // Proof that the test is meaningful: as a double, this value is already wrong
        Assert.NotEqual(amount, (long)(double)amount);

        var token = await _client.RegisterAndLoginAsync("carol@example.com");
        await _db.DataSource.IssueToAsync("carol@example.com", amount);

        await AssertAccountAsync(token, "carol@example.com", "10000000000000001");
    }

    // The exact raw body:
    // The caller's OWN number, the balance as a JSON string
    private async Task AssertAccountAsync(string token, string email, string expectedBalance, string query = "")
    {
        var number = await _db.DataSource.AccountNumberOfAsync(email);
        var response = await GetAccountAsync(token, query);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(
            $$"""{"number":"{{number}}","balance":"{{expectedBalance}}"}""",
            await response.Content.ReadAsStringAsync());
    }

    private Task<HttpResponseMessage> GetAccountAsync(string? token, string query = "") =>
        _client.SendWithSessionAsync(HttpMethod.Get, "/api/account" + query, token);
}
