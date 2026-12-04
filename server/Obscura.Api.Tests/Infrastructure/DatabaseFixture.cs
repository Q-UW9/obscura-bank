using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Obscura.Api.Data;

namespace Obscura.Api.Tests.Infrastructure;

// Shared by every database test: one instance per test run
public sealed class DatabaseFixture : IAsyncLifetime
{
    // Dev-only credentials, as in docker-compose.yml
    // Always obscura_test: the tests wipe it
    public const string ConnectionString = 
        "Host=localhost;Port=5432;Database=obscura_test;Username=obscura;Password=obscura_dev";
    
    public NpgsqlDataSource DataSource { get; } = NpgsqlDataSource.Create(ConnectionString);
    public ObscuraApiFactory Factory { get; } = new();

    // Once per run: an empty schema, then every migration, as if it were a new db
    public async Task InitializeAsync()
    {
        await using (var conn = await DataSource.OpenConnectionAsync())
        {
            await conn.ExecuteAsync("DROP SCHEMA public CASCADE; CREATE SCHEMA public;");
        }

        var migrationsDir = Path.Combine(AppContext.BaseDirectory, "migrations");
        await MigrationRunner.ApplyAsync(DataSource, migrationsDir, NullLogger.Instance);
    }

    // Before each test, delete every row in every data table
    // Only the schema and the schema_migrations stay
    public async Task ResetDataAsync()
    {
        await using var conn = await DataSource.OpenConnectionAsync();
        await conn.ExecuteAsync("""
            DO $$
            DECLARE tables text;
            BEGIN
                SELECT string_agg(format('%I', tablename), ', ') INTO tables
                FROM pg_tables
                WHERE schemaname = 'public' AND tablename <> 'schema_migrations';

                IF tables IS NOT NULL THEN
                    EXECUTE 'TRUNCATE ' || tables || ' RESTART IDENTITY CASCADE';
                END IF;

                -- TRUNCATE removed from the treasury row from 0004
                -- Same statement as the migration, so tests see the same structure as a real db
                INSERT INTO accounts (kind) VALUES ('treasury');
            END $$;
            """);
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
        await DataSource.DisposeAsync();
    }

    // NEW (E3): global ledger invariant, called after every test that writes money
    // Must hold no matter what the test did:
    // - every transfer sums to zero (stronger than "the total is zero": two broken ones could cancel out)
    // - so the whole ledger sums to zero: money is only moved, never created
    // - no user account is negative (only the treasury may be)
    public async Task AssertLedgerInvariantAsync()
    {
        await using var conn = await DataSource.OpenConnectionAsync();
        var (total, unbalancedTransfers, negativeUserAccounts) =
            await conn.QuerySingleAsync<(long, long, long)>("""
                SELECT
                    (SELECT COALESCE(SUM(amount), 0)::bigint FROM ledger_entries),
                    (SELECT count(*) FROM (
                        SELECT transfer_id FROM ledger_entries
                        GROUP BY transfer_id HAVING SUM(amount) <> 0) t),
                    (SELECT count(*) FROM (
                        SELECT a.id FROM accounts a JOIN ledger_entries e ON e.account_id = a.id
                        WHERE a.kind = 'user'
                        GROUP BY a.id HAVING SUM(e.amount) < 0) n)
                """);

        Assert.Equal(0L, unbalancedTransfers);
        Assert.Equal(0L, total);
        Assert.Equal(0L, negativeUserAccounts);
    }
}