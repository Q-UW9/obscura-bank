using Dapper;
using Npgsql;

namespace Obscura.Api.Data;

// Read side of the money model (E3)
// Balances are derived from the ledger, never stored
public sealed class AccountRepository
{
    private readonly NpgsqlDataSource _db;

    public AccountRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    // Balance of a user's account in integer piconero
    // null only if the user has no account at all
    // - never expected, see the endpoint
    public async Task<long?> FindBalanceAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        return await conn.QuerySingleOrDefaultAsync<long?>(
            """
            SELECT COALESCE(SUM(e.amount), 0)::bigint
            FROM accounts a
            LEFT JOIN ledger_entries e ON e.account_id = a.id
            WHERE a.user_id = @userId
            GROUP BY a.id
            """,
            new { userId });
    }
}