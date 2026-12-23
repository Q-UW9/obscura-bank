using Dapper;
using Npgsql;

namespace Obscura.Api.History;

// One row of the history, as read from the database (E5)
// Amount is signed here (negative = out); the endpoint turns it into direction + absolute amount
// Time is a DateTime because Npgsql reads timestamptz as a UTC DateTime
public sealed record HistoryEntry(long Id, DateTime Time, string Kind, long Amount, string? Counterparty);

// One page: the entries, newest first, and where the next page starts (null = last page)
public sealed record HistoryPage(IReadOnlyList<HistoryEntry> Items, long? NextCursor);

// Read side of the ledger for one user's history (E5)
// Keyset pagination: continue after the last seen id, never OFFSET
public sealed class HistoryRepository
{
    private readonly NpgsqlDataSource _db;

    public HistoryRepository(NpgsqlDataSource db)
    {
        _db = db;
    }

    public async Task<HistoryPage> FindPageAsync(long userId, HistoryFilter filter)
    {
        await using var conn = await _db.OpenConnectionAsync();

        // One fixed SQL text - the request only changes parameter VALUES, never the SQL
        // Each optional filter: (@p IS NULL OR …) switches itself off when not given
        // The ::casts give NULL parameters a type PostgreSQL can work with
        var rows = (await conn.QueryAsync<HistoryEntry>(
            """
            SELECT
                e.id,
                t.created_at AS time,
                t.kind,
                e.amount,
                -- The other side's number: ONLY for an outgoing transfer
                -- Incoming money and issues -> NULL: the sender's number is never shown
                CASE WHEN t.kind = 'transfer' AND e.amount < 0 THEN
                    (SELECT a2.number
                     FROM ledger_entries e2
                     JOIN accounts a2 ON a2.id = e2.account_id
                     WHERE e2.transfer_id = e.transfer_id AND e2.id <> e.id)
                END AS counterparty
            FROM ledger_entries e
            JOIN transfers t ON t.id = e.transfer_id
            -- The account from the session user, never from the request (IDOR)
            WHERE e.account_id = (SELECT id FROM accounts WHERE user_id = @userId)
              AND (@cursor::bigint      IS NULL OR e.id < @cursor)
              AND (@from::timestamptz   IS NULL OR t.created_at >= @from)
              AND (@to::timestamptz     IS NULL OR t.created_at <  @to)
              AND (@direction = 'all'
                   OR (@direction = 'in'  AND e.amount > 0)
                   OR (@direction = 'out' AND e.amount < 0))
              AND (@min::bigint IS NULL OR abs(e.amount) >= @min)
              AND (@max::bigint IS NULL OR abs(e.amount) <= @max)
            ORDER BY e.id DESC
            LIMIT @take
            """,
            new
            {
                userId,
                cursor = filter.Cursor,
                from = filter.From,
                to = filter.To,
                direction = filter.Direction switch
                {
                    HistoryDirection.In => "in",
                    HistoryDirection.Out => "out",
                    _ => "all",
                },
                min = filter.Min,
                max = filter.Max,
                // One row more than asked: if it exists, there is a next page
                take = filter.Limit + 1,
            })).AsList();

        if (rows.Count <= filter.Limit)
            return new HistoryPage(rows, NextCursor: null);

        // Drop the probe row; the next page continues after the last row we RETURN
        rows.RemoveAt(rows.Count - 1);
        return new HistoryPage(rows, NextCursor: rows[^1].Id);
    }
}