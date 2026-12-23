using Microsoft.Extensions.Time.Testing;
using Obscura.Api.Data;
using Obscura.Api.History;
using Obscura.Api.Tests.Infrastructure;
using Obscura.Api.Transfers;

namespace Obscura.Api.Tests.History;

// HistoryRepository against the real schema (E5)
// Money moves through the real TransferRepository, at controlled times
[Collection(DatabaseCollection.Name)]
public sealed class HistoryRepositoryTests : IAsyncLifetime
{
    private static readonly DateTimeOffset Start = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    private readonly DatabaseFixture _db;
    private readonly FakeTimeProvider _clock = new(Start);
    private readonly HistoryRepository _history;
    private readonly TransferRepository _transfers;

    public HistoryRepositoryTests(DatabaseFixture db)
    {
        _db = db;
        _history = new HistoryRepository(db.DataSource);
        _transfers = new TransferRepository(db.DataSource, _clock);
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    [Fact]
    public async Task Page_IsNewestFirst_AndShowsIssueAndBothDirections()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100);
        await SendAsync(alice, BobEmail, 30);
        await SendAsync(bob, AliceEmail, 5);

        var page = await _history.FindPageAsync(alice, Filter());

        // newest first: +5 from bob, -30 to bob, +100 issue
        Assert.Equal([5L, -30L, 100L], page.Items.Select(i => i.Amount));
        Assert.Equal(["transfer", "transfer", "issue"], page.Items.Select(i => i.Kind));
        Assert.Null(page.NextCursor);
    }

    // Privacy: the recipient's number only for OUTGOING transfers
    [Fact]
    public async Task Counterparty_OnlyForOutgoing_NeverTheSender_NeverForIssues()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100);
        await SendAsync(alice, BobEmail, 30);
        await SendAsync(bob, AliceEmail, 5);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        var items = (await _history.FindPageAsync(alice, Filter())).Items;

        Assert.Null(items[0].Counterparty);              // incoming from bob: bob's number NOT shown
        Assert.Equal(bobNumber, items[1].Counterparty);  // outgoing to bob: his number
        Assert.Null(items[2].Counterparty);              // issue
    }

    // Attack = IDOR: bob's entries never appear in alice's history, whatever the cursor
    [Fact]
    public async Task Page_ContainsOnlyTheUsersOwnEntries_EvenWithAForeignCursor()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100, bobFunds: 50);
        await SendAsync(bob, AliceEmail, 1);
        var aliceAccount = await _db.DataSource.AccountIdOfAsync(AliceEmail);

        // A cursor far above every id - only "older than" filtering, still alice only
        var page = await _history.FindPageAsync(alice, Filter(cursor: long.MaxValue));

        var aliceEntryIds = await EntryIdsOfAsync(aliceAccount);
        Assert.All(page.Items, i => Assert.Contains(i.Id, aliceEntryIds));
        Assert.Equal(2, page.Items.Count); // the +1 from bob and the issue
    }

    // Keyset paging: every entry exactly once, and new entries don't shift older pages
    [Fact]
    public async Task Paging_VisitsEveryEntryOnce_EvenWhenNewEntriesArriveMeanwhile()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        for (var i = 0; i < 6; i++)
            await SendAsync(alice, BobEmail, 1); // 7 entries: 6 transfers + the issue

        var page1 = await _history.FindPageAsync(alice, Filter(limit: 3));
        // Meanwhile: two more transfers - with OFFSET they would push rows into page 2 again
        await SendAsync(alice, BobEmail, 1);
        await SendAsync(alice, BobEmail, 1);
        var page2 = await _history.FindPageAsync(alice, Filter(limit: 3, cursor: page1.NextCursor));
        var page3 = await _history.FindPageAsync(alice, Filter(limit: 3, cursor: page2.NextCursor));

        var seen = page1.Items.Concat(page2.Items).Concat(page3.Items).Select(i => i.Id).ToList();
        Assert.Equal(7, seen.Count);
        Assert.Equal(seen.Count, seen.Distinct().Count());        // no duplicates
        Assert.Equal(seen.OrderDescending(), seen);              // strictly newest first
        Assert.NotNull(page1.NextCursor);
        Assert.Null(page3.NextCursor);                            // 3 + 3 + 1 -> last page
    }

    // Exactly `limit` entries left: the probe row finds nothing -> no empty extra page
    [Fact]
    public async Task Paging_ExactlyLimitEntries_HasNoNextCursor()
    {
        var (alice, _) = await AliceAndBobAsync(aliceFunds: 100);
        await SendAsync(alice, BobEmail, 1);
        await SendAsync(alice, BobEmail, 1); // 3 entries

        var page = await _history.FindPageAsync(alice, Filter(limit: 3));

        Assert.Equal(3, page.Items.Count);
        Assert.Null(page.NextCursor);
    }

    [Fact]
    public async Task Filters_DirectionAmountAndHalfOpenTimeRange()
    {
        var (alice, bob) = await AliceAndBobAsync(aliceFunds: 100);  // issue at 09:00
        _clock.Advance(TimeSpan.FromHours(1));
        await SendAsync(alice, BobEmail, 30);                         // 10:00
        _clock.Advance(TimeSpan.FromHours(1));
        await SendAsync(bob, AliceEmail, 5);                          // 11:00

        // Awaited before the asserts: a collection expression becomes a ReadOnlySpan here,
        // and a span can't live across an await
        var incoming = await AmountsAsync(alice, Filter(direction: HistoryDirection.In));
        var outgoing = await AmountsAsync(alice, Filter(direction: HistoryDirection.Out));
        // min/max on the ABSOLUTE amount: -30 counts as 30
        var byAmount = await AmountsAsync(alice, Filter(min: 10, max: 50));
        // [10:00, 11:00): 10:00 included, 11:00 excluded
        var inRange = await AmountsAsync(alice, Filter(from: Start.AddHours(1), to: Start.AddHours(2)));

        Assert.Equal([5L, 100L], incoming);
        Assert.Equal([-30L], outgoing);
        Assert.Equal([-30L], byAmount);
        Assert.Equal([-30L], inRange);
    }

    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";

    private static HistoryFilter Filter(
        long? cursor = null, int limit = 20, DateTimeOffset? from = null, DateTimeOffset? to = null,
        HistoryDirection direction = HistoryDirection.All, long? min = null, long? max = null) =>
        new(cursor, limit, from, to, direction, min, max);

    // Users through the real repository (account + number), funds from the treasury
    private async Task<(long Alice, long Bob)> AliceAndBobAsync(long aliceFunds, long bobFunds = 0)
    {
        var users = new UserRepository(_db.DataSource);
        var alice = (await users.CreateAsync(AliceEmail, "not-a-hash"))!.Value;
        var bob = (await users.CreateAsync(BobEmail, "not-a-hash"))!.Value;

        if (aliceFunds > 0) await _db.DataSource.IssueToAsync(AliceEmail, aliceFunds);
        if (bobFunds > 0) await _db.DataSource.IssueToAsync(BobEmail, bobFunds);
        return (alice, bob);
    }

    private async Task SendAsync(long fromUserId, string toEmail, long amount)
    {
        var number = await _db.DataSource.AccountNumberOfAsync(toEmail);
        var result = await _transfers.TransferAsync(fromUserId, new ValidTransfer(number, amount));
        Assert.Equal(TransferStatus.Completed, result.Status);
    }

    private async Task<long[]> AmountsAsync(long userId, HistoryFilter filter) =>
        (await _history.FindPageAsync(userId, filter)).Items.Select(i => i.Amount).ToArray();

    private async Task<HashSet<long>> EntryIdsOfAsync(long accountId)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return (await Dapper.SqlMapper.QueryAsync<long>(conn,
            "SELECT id FROM ledger_entries WHERE account_id = @accountId", new { accountId })).ToHashSet();
    }
}