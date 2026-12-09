using Dapper;
using Npgsql;
using Obscura.Api.Accounts;
using Obscura.Api.Security;

namespace Obscura.Api.Data;

// Development seed (E3)
// Demo users with starting balances, issued from the treasury
// Idempotent: each demo user is created together with their funds
// in ONE transaction
// "The user exists" means that "the funds were issued"
// Thus, a second run skips them
public static class DevelopmentSeed
{
    // Dev-only demo password
    // 15+ chars, in accordance with PasswordPolicy
    // only ever used in dev
    public const string DemoPassword = "obscura demo passphrase";

    // Amounts in integer piconero (1 XMR-t = 10^12)
    private static readonly (string Email, long Piconero)[] DemoUsers =
    [
        ("alice@obscura.test", 1_000_000_000_000_000),  // 1 000 XMR-t
        ("bob@obscura.test",       25_500_000_000_000), // 25.5 XMR-t
        ("carol@obscura.test", 10_000_000_000_000_001), // 10 000.000000000001 XMR-t: above 2^53 -> a JS Number would round it
    ];

    public static async Task RunAsync(NpgsqlDataSource db, PasswordHasher hasher, TimeProvider time, ILogger logger)
    {
        foreach (var (email, piconero) in DemoUsers)
        {
            // Same collision retry as registration
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    if (await TrySeedUserAsync(db, hasher, time, email, piconero))
                        logger.LogInformation("Seeded demo user {Email} with {Piconero} piconero", email, piconero);
                    break;
                }
                catch (PostgresException e) when (e.SqlState == PostgresErrorCodes.UniqueViolation
                    && e.ConstraintName == UserRepository.AccountNumberUniqueConstraint
                    && attempt < UserRepository.MaxNumberAttempts)
                {
                    // Rolled back (user, account and funds) -> again with a fresh number
                }
            }
        }
    }

    // True  => created with funds
    // False => already there from an earlier run = nothing changed
    private static async Task<bool> TrySeedUserAsync(
        NpgsqlDataSource db, PasswordHasher hasher, TimeProvider time, string email, long piconero)
    {
        await using var conn = await db.OpenConnectionAsync();
        await using var tx = await conn.BeginTransactionAsync();

        // No row back when the email exists
        // RETURNING only returns inserted rows
        var userId = await conn.ExecuteScalarAsync<long?>(
            """
            INSERT INTO users (email, password_hash) VALUES (@email, @passwordHash)
            ON CONFLICT (email) DO NOTHING
            RETURNING id
            """,
            new { email, passwordHash = hasher.Hash(DemoPassword) },
            transaction: tx);

        if (userId is null)
            return false; // tx is disposed without commit -> nothing written

        // The account gets its public number
        var accountId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO accounts (user_id, kind, number) VALUES (@userId, 'user', @number) RETURNING id",
            new { userId, number = AccountNumber.Generate() },
            transaction: tx);

        var transferId = await conn.ExecuteScalarAsync<long>(
            "INSERT INTO transfers (kind, created_at) VALUES ('issue', @createdAt) RETURNING id",
            new { createdAt = time.GetUtcNow().UtcDateTime },
            transaction: tx);

        // The balanced pair
        // Built here to sum to zero, checked again by the DB trigger at commit
        // The treasury is looked up by kind, never by id
        await conn.ExecuteAsync(
            """
            INSERT INTO ledger_entries (transfer_id, account_id, amount) VALUES
                (@transferId, (SELECT id FROM accounts WHERE kind = 'treasury'), @debit),
                (@transferId, @accountId, @credit)
            """,
            new { transferId, accountId, debit = -piconero, credit = piconero },
            transaction: tx);

        await tx.CommitAsync();
        return true;
    }
}