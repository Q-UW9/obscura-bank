using System.Net;
using System.Net.Http.Json;
using Dapper;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Accounts;

// GET /api/account over HTTP (E3)
// Real registration, real login, real session cookie
[Collection(DatabaseCollection.Name)]
public sealed class AccountEndpointTests : IAsyncLifetime
{
    private const string Password = "correct horse battery staple";
    private const string CookieName = "__Host-session";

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
        var token = await RegisterAndLoginAsync("alice@example.com");

        await AssertBalanceAsync(token, "0");
    }

    // Attack = IDOR
    // two users, different balances: each sees only their own,
    // and an id smuggled into the query string is ignored
    [Fact]
    public async Task Account_TwoUsers_EachSeesOnlyTheirOwnBalance()
    {
        var alice = await RegisterAndLoginAsync("alice@example.com");
        var bob = await RegisterAndLoginAsync("bob@example.com");
        await IssueAsync("alice@example.com", 5);
        var bobAccountId = await IssueAsync("bob@example.com", 7);

        await AssertBalanceAsync(alice, "5");
        await AssertBalanceAsync(bob, "7");

        // The endpoint reads no id from the request, so this is just noise
        var smuggled = await GetAccountAsync(alice, $"?accountId={bobAccountId}&userId=2");
        Assert.Equal("""{"balance":"5"}""", await smuggled.Content.ReadAsStringAsync());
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

        var token = await RegisterAndLoginAsync("carol@example.com");
        await IssueAsync("carol@example.com", amount);

        await AssertBalanceAsync(token, "10000000000000001");
    }

    // The exact raw body: proves the balance is a JSON string
    // and that nothing else (account id, user id) leaks into the response
    private async Task AssertBalanceAsync(string token, string expected)
    {
        var response = await GetAccountAsync(token);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal($$"""{"balance":"{{expected}}"}""", await response.Content.ReadAsStringAsync());
    }

    private async Task<string> RegisterAndLoginAsync(string email)
    {
        var register = await _client.PostAsJsonAsync("/api/auth/register", new { email, password = Password });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var login = await _client.PostAsJsonAsync("/api/auth/login", new { email, password = Password });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        // "__Host-session=<token>; path=/; secure; ..." -> <token>
        var setCookie = Assert.Single(login.Headers.GetValues("Set-Cookie"));
        return setCookie.Split(';')[0][(CookieName.Length + 1)..];
    }

    private Task<HttpResponseMessage> GetAccountAsync(string? token, string query = "")
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/account" + query);
        if (token is not null)
            request.Headers.Add("Cookie", $"{CookieName}={token}");
        return _client.SendAsync(request);
    }

    // A balanced issue transfer from the treasury to the user's account
    // Returns the account id (used to try the IDOR)
    private async Task<long> IssueAsync(string email, long amount)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        var accountId = await conn.ExecuteScalarAsync<long>(
            "SELECT a.id FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = @email",
            new { email },
            transaction: tx);

        var transferId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO transfers (kind, created_at) VALUES ('issue', now()) RETURNING id",
            transaction: tx);

        await conn.ExecuteAsync(
            """
            INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES
                (@transferId, (SELECT id FROM accounts WHERE kind = 'treasury'), @debit),
                (@transferId, @accountId, @amount)
            """,
            new { transferId, accountId, amount, debit = -amount },
            transaction: tx);

        await tx.CommitAsync();
        return accountId;
    }
}