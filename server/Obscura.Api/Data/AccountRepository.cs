using Dapper;
using Npgsql;

namespace Obscura.Api.Data;

// What GET /api/account shows
// The public number and the derived balance
public sealed record AccountSummary(string Number, long Balance);

// Read side of the money model (E3)
// Balances are derived from the ledger, never stored
public sealed class AccountRepository
{
    private readonly NpgsqlDataSource _db;

    public AccountRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    public async Task<AccountSummary?> FindSummaryAsync(long userId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        return await conn.QuerySingleOrDefaultAsync<AccountSummary>(
            """
            SELECT a.number, COALESCE(SUM(e.amount), 0)::bigint AS balance
            FROM accounts a
            LEFT JOIN ledger_entries e ON e.account_id = a.id
            WHERE a.user_id = @userId
            GROUP BY a.id
            """,
            new { userId });
    }
}
