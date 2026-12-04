using Dapper;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net.Http.Json;
using Obscura.Api.Data;
using Obscura.Api.Security;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Accounts;

// The Development seed (E3): demo users with funds, idempotent
// Called directly: the Testing environment never runs it at startup
[Collection(DatabaseCollection.Name)]
public sealed class DevelopmentSeedTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private readonly PasswordHasher _hasher = new(Argon2Parameters.Default);

    public DevelopmentSeedTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    // Attack (well, accident) = every API restart issues the funds again
    // -> money from nothing, one restart at a time
    [Fact]
    public async Task Seed_RunTwice_IssuesFundsOnlyOnce()
    {
        await RunSeedAsync();
        await RunSeedAsync();

        Assert.Equal(
            [
                ("alice@obscura.test", 1_000_000_000_000_000L),
                ("bob@obscura.test", 25_500_000_000_000L),
                ("carol@obscura.test", 10_000_000_000_000_001L),
            ],
            await ReadUserBalancesAsync());
        Assert.Equal(3L, await CountAsync("SELECT count(*) FROM transfers"));
    }

    // The seeded password really logs in: the hash went through the same PasswordHasher
    [Fact]
    public async Task Seed_DemoUsers_CanLogIn()
    {
        await RunSeedAsync();
        var client = _db.Factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new { email = "carol@obscura.test", password = DevelopmentSeed.DemoPassword });

        Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
    }

    private Task RunSeedAsync() =>
        DevelopmentSeed.RunAsync(_db.DataSource, _hasher, _db.Factory.Clock, NullLogger.Instance);

    private async Task<(string Email, long Balance)[]> ReadUserBalancesAsync()
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        var rows = await conn.QueryAsync<(string, long)>("""
            SELECT u.email, COALESCE(SUM(e.amount), 0)::bigint
            FROM users u
            JOIN accounts a ON a.user_id = u.id
            LEFT JOIN ledger_entries e ON e.account_id = a.id
            GROUP BY u.email
            ORDER BY u.email
            """);
        return rows.ToArray();
    }

    private async Task<long> CountAsync(string sql)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return await conn.ExecuteScalarAsync<long>(sql);
    }
}