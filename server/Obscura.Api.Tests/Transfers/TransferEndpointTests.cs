using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Obscura.Api.Accounts;
using Obscura.Api.Tests.Infrastructure;
using Obscura.Api.Transfers;

namespace Obscura.Api.Tests.Transfers;

// POST /api/transfers over HTTP (E4)
// Real registration, real sessions, real commits - the concurrency tests need them
[Collection(DatabaseCollection.Name)]
public sealed class TransferEndpointTests : IAsyncLifetime
{
    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client; // https + cookies sent by hand

    public TransferEndpointTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    // After every test: every transfer balanced, nobody negative
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    // Attack = moving money without logging in
    [Fact]
    public async Task Transfer_Anonymous_Returns401_AndMovesNothing()
    {
        await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(token: null, bobNumber, "10");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(1L, await CountTransfersAsync()); // only the issue
    }

    [Fact]
    public async Task Transfer_Valid_Returns201_WithOnlyTheNewBalance_AndMovesTheMoney()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        // Grouped and lowercase - the way a user pastes it
        var response = await TransferAsync(alice, AccountNumber.Format(bobNumber).ToLowerInvariant(), "30");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Null(response.Headers.Location);
        // Exact body: the sender's new balance, nothing about the recipient
        Assert.Equal("""{"balance":"70"}""", await response.Content.ReadAsStringAsync());
        Assert.Equal(70L, await BalanceOfAsync(AliceEmail));
        Assert.Equal(30L, await BalanceOfAsync(BobEmail));
    }

    // Attack = double spend
    // 10 simultaneous transfers of 30 from a balance of 100: exactly 3 can be covered
    [Fact]
    public async Task Transfer_ConcurrentDoubleSpend_OnlyTheAffordableOnesSucceed()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 10).Select(_ => TransferAsync(alice, bobNumber, "30")));

        Assert.Equal(3, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(7, responses.Count(r => r.StatusCode == HttpStatusCode.UnprocessableEntity));
        Assert.Equal(10L, await BalanceOfAsync(AliceEmail));
        Assert.Equal(90L, await BalanceOfAsync(BobEmail));
    }

    // Attack-ish = deadlock: A->B and B->A at the same moment, 20 rounds
    // Locking in sender-first order would let the two wait on each other,
    // and PostgreSQL would abort one of them (40P01)
    [Fact]
    public async Task Transfer_OppositeDirectionsAtOnce_NeverDeadlock()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 1000, bobFunds: 1000);
        var aliceNumber = await _db.DataSource.AccountNumberOfAsync(AliceEmail);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        for (var round = 0; round < 20; round++)
        {
            var responses = await Task.WhenAll(
                TransferAsync(alice, bobNumber, "1"),
                TransferAsync(bob, aliceNumber, "1"));

            Assert.All(responses, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        }

        Assert.Equal(1000L, await BalanceOfAsync(AliceEmail));
        Assert.Equal(1000L, await BalanceOfAsync(BobEmail));
        Assert.Equal(2L + 40L, await CountTransfersAsync()); // 2 issues + 40 transfers
    }

    // Attack = overdraft: one piconero more than you have
    [Fact]
    public async Task Transfer_MoreThanTheBalance_Returns422_AndMovesNothing()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(alice, bobNumber, "101");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("Insufficient funds.", (await ReadJsonAsync(response))["title"]!.GetValue<string>());
        Assert.Equal(100L, await BalanceOfAsync(AliceEmail));
        Assert.Equal(1L, await CountTransfersAsync());
    }

    // The boundary: the whole balance is allowed, and leaves exactly 0
    [Fact]
    public async Task Transfer_ExactlyTheBalance_LeavesZero()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(alice, bobNumber, "100");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("""{"balance":"0"}""", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Transfer_FrozenSender_Returns403_AndMovesNothing()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);
        await FreezeAsync(AliceEmail);

        var response = await TransferAsync(alice, bobNumber, "10");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(100L, await BalanceOfAsync(AliceEmail));
    }

    // Attack = probing account state
    // A frozen recipient must look exactly like a number that doesn't exist
    [Fact]
    public async Task Transfer_FrozenRecipient_IsIndistinguishableFromAnUnknownNumber()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);
        await FreezeAsync(BobEmail);

        var frozen = await TransferAsync(alice, bobNumber, "10");
        var unknown = await TransferAsync(alice, AccountNumber.Generate(), "10");

        Assert.Equal(HttpStatusCode.NotFound, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(await BodyWithoutTraceIdAsync(unknown), await BodyWithoutTraceIdAsync(frozen));
        Assert.Equal(100L, await BalanceOfAsync(AliceEmail));
    }

    // Any spelling of your own number is still your own number
    [Fact]
    public async Task Transfer_ToOwnAccount_AnySpelling_Returns400()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var ownNumber = await _db.DataSource.AccountNumberOfAsync(AliceEmail);

        var response = await TransferAsync(alice, AccountNumber.Format(ownNumber).ToLowerInvariant(), "10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["recipient"], await ErrorFieldsAsync(response));
        Assert.Equal(1L, await CountTransfersAsync());
    }

    // A typo is a 400 from validation, never a 404 from the database
    [Fact]
    public async Task Transfer_RecipientWithWrongCheckCharacter_Returns400_NotA404()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);
        var typo = bobNumber[..^1] + (bobNumber[^1] == '0' ? '1' : '0');

        var response = await TransferAsync(alice, typo, "10");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["recipient"], await ErrorFieldsAsync(response));
    }

    // The unit tests cover every amount rule - these prove the endpoint really calls the validator
    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.5")]
    [InlineData("9223372036854775808")] // long.MaxValue + 1
    public async Task Transfer_InvalidAmount_Returns400_AndMovesNothing(string amount)
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(alice, bobNumber, amount);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["amount"], await ErrorFieldsAsync(response));
        Assert.Equal(100L, await BalanceOfAsync(AliceEmail));
    }

    // Alice CAN afford max + 1 - only the configured limit stops it
    [Fact]
    public async Task Transfer_AboveTheConfiguredMaximum_Returns400_EvenWhenAffordable()
    {
        var max = _db.Factory.Services.GetRequiredService<IOptions<TransferOptions>>().Value.MaxAmount;
        var (alice, _) = await AliceAndBobAsync(aliceFunds: max + 1);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(alice, bobNumber, (max + 1).ToString());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["amount"], await ErrorFieldsAsync(response));
        Assert.Equal(max + 1, await BalanceOfAsync(AliceEmail));
    }

    // A new balance above 2^53 comes back exactly, as a string
    [Fact]
    public async Task Transfer_NewBalanceAbove2Pow53_IsExact()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 10_000_000_000_000_001);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var response = await TransferAsync(alice, bobNumber, "1");

        Assert.Equal("""{"balance":"10000000000000000"}""", await response.Content.ReadAsStringAsync());
    }

    // Alice and Bob, registered and logged in (real endpoints), with optional starting funds
    private async Task<(string Alice, string Bob)> AliceAndBobAsync(long aliceFunds, long bobFunds = 0)
    {
        var alice = await _client.RegisterAndLoginAsync(AliceEmail);
        var bob = await _client.RegisterAndLoginAsync(BobEmail);

        if (aliceFunds > 0)
            await _db.DataSource.IssueToAsync(AliceEmail, aliceFunds);
        if (bobFunds > 0)
            await _db.DataSource.IssueToAsync(BobEmail, bobFunds);

        return (alice, bob);
    }

    private Task<HttpResponseMessage> TransferAsync(string? token, string recipient, string amount) =>
        _client.SendWithSessionAsync(HttpMethod.Post, "/api/transfers", token,
            JsonContent.Create(new { recipient, amount }));

    private async Task<long> BalanceOfAsync(string email)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return await conn.ExecuteScalarAsync<long>(
            """
            SELECT COALESCE(SUM(e.amount), 0)::bigint
            FROM accounts a
            JOIN users u ON u.id = a.user_id
            LEFT JOIN ledger_entries e ON e.account_id = a.id
            WHERE u.email = @email
            """,
            new { email });
    }

    private Task<long> CountTransfersAsync() =>
        _db.DataSource.CountAsync("SELECT count(*) FROM transfers");

    // There's no freeze endpoint yet (admin = E8), so straight to the table
    private async Task FreezeAsync(string email)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync("UPDATE users SET is_frozen = true WHERE email = @email", new { email });
    }

    private static async Task<JsonObject> ReadJsonAsync(HttpResponseMessage response) =>
        JsonNode.Parse(await response.Content.ReadAsStringAsync())!.AsObject();

    // ProblemDetails carry a per-request traceId - everything else must be identical
    private static async Task<string> BodyWithoutTraceIdAsync(HttpResponseMessage response)
    {
        var json = await ReadJsonAsync(response);
        json.Remove("traceId");
        return json.ToJsonString();
    }

    // The field names in a 400 ValidationProblem's "errors", sorted
    private static async Task<string[]> ErrorFieldsAsync(HttpResponseMessage response) =>
        (await ReadJsonAsync(response))["errors"]!.AsObject().Select(p => p.Key).Order().ToArray();
}