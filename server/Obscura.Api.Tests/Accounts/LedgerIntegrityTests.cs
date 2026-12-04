using Dapper;
using Npgsql;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Accounts;

// Attacks on the ledger at the database level (E3)
// No API: these rules must hold even if application code is buggy or bypassed
[Collection(DatabaseCollection.Name)]
public sealed class LedgerIntegrityTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;

    public LedgerIntegrityTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    // Attack = money from nothing
    // a credit without a matching debit is rejected at COMMIT
    [Fact]
    public async Task UnbalancedTransfer_IsRejectedAtCommit()
    {
        var accountId = await CreateUserAccountAsync();

        await using var conn = await _db.DataSource.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        var transferId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO transfers (kind, created_at) VALUES ('issue', now()) RETURNING id",
            transaction: tx);

        // Accepted for now: the trigger is deferred, it only checks at commit
        await conn.ExecuteAsync(
            "INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES (@transferId, @accountId, 5)",
            new { transferId, accountId },
            transaction: tx);

        var ex = await Assert.ThrowsAsync<PostgresException>(() => tx.CommitAsync());
        // 23514 = check_violation, raised by ledger_check_transfer_balanced
        Assert.Equal("23514", ex.SqlState);

        // Nothing of the transfer survived
        Assert.Equal(0L, await CountAsync("SELECT count(*) FROM transfers"));
        Assert.Equal(0L, await CountAsync("SELECT count(*) FROM ledger_entries"));
    }

    // A user with an account, inserted directly
    // The hash is never verified here, so a placeholder is enough
    private async Task<long> CreateUserAccountAsync()
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        var userId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO users (email, password_hash) VALUES ('alice@example.com', 'not-a-hash') RETURNING id");
        return await conn.ExecuteScalarAsync<long>(
            "INSERT INTO accounts (user_id, kind) VALUES (@userId, 'user') RETURNING id",
            new { userId });
    }

    // Attack = rewriting history
    // a committed transfer can't be changed or removed, only reversed by a new one
    [Theory]
    [InlineData("UPDATE ledger_entries SET amount = amount * 1000")]
    [InlineData("DELETE FROM ledger_entries")]
    [InlineData("UPDATE transfers SET kind = 'transfer'")]
    [InlineData("DELETE FROM transfers")]
    public async Task CommittedLedger_RejectsUpdateAndDelete(string sql)
    {
        await IssueAsync(await CreateUserAccountAsync(), 5);

        await using var conn = await _db.DataSource.OpenConnectionAsync();
        var ex = await Assert.ThrowsAsync<PostgresException>(() => conn.ExecuteAsync(sql));

        // P0001 = raise_exception, the default code of RAISE EXCEPTION in ledger_reject_change
        Assert.Equal("P0001", ex.SqlState);
        Assert.Contains("append-only", ex.MessageText);

        // Still exactly the one balanced pair
        Assert.Equal(2L, await CountAsync("SELECT count(*) FROM ledger_entries"));
        Assert.Equal(0L, await CountAsync("SELECT COALESCE(SUM(amount), 0)::bigint FROM ledger_entries"));
    }

    // A balanced transfer the trigger accepts: treasury +5, user -5 (an overdraft)
    // [Fact]
    // public async Task Temp_Overdraft_IsCaughtByTheInvariant()
    // {
    //     await IssueAsync(await CreateUserAccountAsync(), -5);
    // }
    // Kept because it proves the invariant check can fail

    // A correct, balanced issue transfer: treasury -amount, account +amount
    private async Task IssueAsync(long accountId, long amount)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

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
    }
    
    private async Task<long> CountAsync(string sql)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return await conn.ExecuteScalarAsync<long>(sql);
    }
}