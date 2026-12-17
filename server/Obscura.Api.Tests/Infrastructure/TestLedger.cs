using Dapper;
using Npgsql;

namespace Obscura.Api.Tests.Infrastructure;

// Shared ledger helpers: direct SQL past the API, to set up money for a test
// Extracted at the third use (E4)
public static class TestLedger
{
    // Throws if the user has no account - a broken setup should fail loudly, not return 0
    public static async Task<long> AccountIdOfAsync(this NpgsqlDataSource db, string email)
    {
        await using var conn = await db.OpenConnectionAsync();
        return await conn.QuerySingleAsync<long>(
            "SELECT a.id FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = @email",
            new { email });
    }

    // A correct, balanced issue transfer: treasury -amount, account +amount
    // The treasury is looked up by kind, never by id
    public static async Task IssueAsync(this NpgsqlDataSource db, long accountId, long amount)
    {
        await using var conn = await db.OpenConnectionAsync();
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

    // The stored canonical account number of a user
    public static async Task<string> AccountNumberOfAsync(this NpgsqlDataSource db, string email)
    {
        await using var conn = await db.OpenConnectionAsync();
        return await conn.QuerySingleAsync<string>(
            "SELECT a.number FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = @email",
            new { email });
    }

    // Issue by email, returning the account id (handy for IDOR attempts)
    public static async Task<long> IssueToAsync(this NpgsqlDataSource db, string email, long amount)
    {
        var accountId = await db.AccountIdOfAsync(email);
        await db.IssueAsync(accountId, amount);
        return accountId;
    }

    // Any single bigint answer: count(*), SUM(...)::bigint
    public static async Task<long> CountAsync(this NpgsqlDataSource db, string sql)
    {
        await using var conn = await db.OpenConnectionAsync();
        return await conn.ExecuteScalarAsync<long>(sql);
    }
}