using Dapper;
using Npgsql;

namespace Obscura.Api.Transfers;

// What one transfer attempt ended in - the endpoint turns each into a status code
public enum TransferStatus
{
    Completed,
    OwnAccount,         // 400
    SenderFrozen,       // 403
    RecipientNotFound,  // 404 - also a frozen recipient: the same answer, account state stays private
    InsufficientFunds,  // 422
}

// Balance = the sender's new balance, only set when Completed
public sealed record TransferResult(TransferStatus Status, long? Balance = null);

// The write side of the ledger for user transfers (E4)
// Protocol: anything that debits a user account locks its accounts row FOR UPDATE first
public sealed class TransferRepository
{
    private readonly NpgsqlDataSource _db;
    private readonly TimeProvider _time;

    public TransferRepository(NpgsqlDataSource db, TimeProvider time)
    {
        _db = db;
        _time = time;
    }

    public async Task<TransferResult> TransferAsync(long senderUserId, ValidTransfer transfer)
    {
        await using var conn = await _db.OpenConnectionAsync();
        // Every early return below leaves without CommitAsync:
        // dispose rolls back and releases the locks
        await using var tx = await conn.BeginTransactionAsync();

        // 1. Resolve both accounts - plain reads, no lock yet
        // The sender comes from the session, never from the request (IDOR)
        var senderId = await conn.QuerySingleAsync<long>(
            "SELECT id FROM accounts WHERE user_id = @senderUserId",
            new { senderUserId },
            transaction: tx);

        // The recipient comes from the number - the treasury has none, so it can never be a target
        var recipientId = await conn.QuerySingleOrDefaultAsync<long?>(
            "SELECT id FROM accounts WHERE number = @number",
            new { number = transfer.RecipientNumber },
            transaction: tx);

        if (recipientId is null)
            return new TransferResult(TransferStatus.RecipientNotFound);

        // Compared after normalisation: any spelling of your own number is caught
        if (recipientId == senderId)
            return new TransferResult(TransferStatus.OwnAccount);

        // 2. Lock both rows, smaller id first, one statement per lock
        // Same order for everyone -> A->B and B->A can't wait on each other (no deadlock)
        long[] ids = [senderId, recipientId.Value];
        foreach (var id in ids.Order())
        {
            await conn.ExecuteAsync(
                "SELECT id FROM accounts WHERE id = @id FOR UPDATE",
                new { id },
                transaction: tx);
        }

        // 3. Everything below is a NEW statement, started after the locks:
        // in Read Committed it sees what other transfers committed while we waited

        // Frozen states, re-read now - an earlier read could be stale
        var (senderFrozen, recipientFrozen) = await conn.QuerySingleAsync<(bool, bool)>(
            """
            SELECT
                (SELECT u.is_frozen FROM accounts a JOIN users u ON u.id = a.user_id WHERE a.id = @senderId),
                (SELECT u.is_frozen FROM accounts a JOIN users u ON u.id = a.user_id WHERE a.id = @recipientId)
            """,
            new { senderId, recipientId },
            transaction: tx);

        if (senderFrozen)
            return new TransferResult(TransferStatus.SenderFrozen);
        if (recipientFrozen)
            return new TransferResult(TransferStatus.RecipientNotFound);

        // The balance - after the lock, so no concurrent transfer can spend the same funds
        var balance = await conn.ExecuteScalarAsync<long>(
            "SELECT COALESCE(SUM(amount), 0)::bigint FROM ledger_entries WHERE account_id = @senderId",
            new { senderId },
            transaction: tx);

        if (balance < transfer.Amount)
            return new TransferResult(TransferStatus.InsufficientFunds);

        // 4. The transfer and its balanced pair
        // Built here to sum to zero, checked again by the deferred trigger at commit
        var transferId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO transfers (kind, created_at) VALUES ('transfer', @createdAt) RETURNING id",
            new { createdAt = _time.GetUtcNow().UtcDateTime },
            transaction: tx);

        await conn.ExecuteAsync(
            """
            INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES
                (@transferId, @senderId, @debit),
                (@transferId, @recipientId, @amount)
            """,
            new { transferId, senderId, recipientId, amount = transfer.Amount, debit = -transfer.Amount },
            transaction: tx);

        await tx.CommitAsync();

        // No overflow possible: 0 <= amount <= balance
        return new TransferResult(TransferStatus.Completed, balance - transfer.Amount);
    }
}