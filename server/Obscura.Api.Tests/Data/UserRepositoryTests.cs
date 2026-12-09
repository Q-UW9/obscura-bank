using Dapper;
using Npgsql;
using Obscura.Api.Accounts;
using Obscura.Api.Data;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Data;

// UserRepository.CreateAsync and account numbers (E4)
// A fake generator forces collisions that 60 random bits never produce on their own
[Collection(DatabaseCollection.Name)]
public sealed class UserRepositoryTests : IAsyncLifetime
{
    // Valid canonical numbers (check characters worked out in AccountNumberTests)
    private const string Taken = "000011111111M";
    private const string Fresh = "0000000000000";

    private readonly DatabaseFixture _db;

    public UserRepositoryTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => Task.CompletedTask;

    // The real generator: the stored number is canonical and valid
    [Fact]
    public async Task Create_GivesTheAccountAValidCanonicalNumber()
    {
        await new UserRepository(_db.DataSource).CreateAsync("alice@example.com", "not-a-hash");

        var number = await ReadNumberAsync("alice@example.com");
        Assert.True(AccountNumber.TryNormalize(number, out var canonical));
        Assert.Equal(number, canonical);
    }

    // Collision on the first try -> the whole transaction is retried with a fresh number
    [Fact]
    public async Task Create_NumberCollision_RetriesWithAFreshNumber()
    {
        var numbers = new Queue<string>([Taken, Taken, Fresh]);
        var repository = new UserRepository(_db.DataSource, numbers.Dequeue);

        await repository.CreateAsync("alice@example.com", "not-a-hash"); // gets Taken
        var bobId = await repository.CreateAsync("bob@example.com", "not-a-hash"); // Taken -> collision -> Fresh

        Assert.NotNull(bobId);
        Assert.Equal(Fresh, await ReadNumberAsync("bob@example.com"));
        Assert.Empty(numbers);
    }

    // A generator stuck on one value -> gives up after 3 attempts instead of looping
    // and the failed attempts left no half-created user behind
    [Fact]
    public async Task Create_NumberAlwaysTaken_ThrowsAfterThreeAttempts_AndLeavesNoUser()
    {
        var calls = 0;
        var repository = new UserRepository(_db.DataSource, () => { calls++; return Taken; });
        await repository.CreateAsync("alice@example.com", "not-a-hash");

        var ex = await Assert.ThrowsAsync<PostgresException>(
            () => repository.CreateAsync("bob@example.com", "not-a-hash"));

        Assert.Equal(UserRepository.AccountNumberUniqueConstraint, ex.ConstraintName);
        Assert.Equal(1 + UserRepository.MaxNumberAttempts, calls); // alice once, bob three times
        Assert.Equal(1L, await _db.DataSource.CountAsync("SELECT count(*) FROM users"));
    }

    private async Task<string> ReadNumberAsync(string email)
    {
        await using var conn = await _db.DataSource.OpenConnectionAsync();
        return await conn.QuerySingleAsync<string>(
            "SELECT a.number FROM accounts a JOIN users u ON u.id = a.user_id WHERE u.email = @email",
            new { email });
    }
}