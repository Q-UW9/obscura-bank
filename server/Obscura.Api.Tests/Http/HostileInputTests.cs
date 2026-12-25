using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Http;
using Obscura.Api.Tests.Infrastructure;

namespace Obscura.Api.Tests.Http;

// Hostile characters in every text input (E6, burst VI: rest of D5, no echo, the lone surrogate)
// NUL, another control character (BEL), and "\ud800": half of a UTF-16 pair, invalid on its own
// Each case: the endpoint's normal error, never a 500, the input never echoed, nothing written
[Collection(DatabaseCollection.Name)]
public sealed class HostileInputTests : IAsyncLifetime
{
    private const string AliceEmail = "alice@example.com";
    private const string BobEmail = "bob@example.com";
    // Valid on their own, and distinctive enough to spot if an error echoes them
    private const string ProbeEmail = "zzprobe@example.com";
    private const string ProbePassword = "zzprobe horse battery staple";
    private const string Placeholder = "@@HOSTILE@@";

    // The hostile character as JSON escape text: a C# string with a lone surrogate
    // can't go through the JSON writer, so the body is finished as text
    private static readonly Dictionary<string, string> JsonEscapes = new()
    {
        ["nul"] = @"\u0000",
        ["bel"] = @"\u0007",
        ["loneSurrogate"] = @"\ud800",
    };

    private readonly DatabaseFixture _db;
    private readonly HttpClient _client; // https + cookies sent by hand

    public HostileInputTests(DatabaseFixture db)
    {
        _db = db;
        _client = db.Factory.CreateHttpsClient();
    }

    public Task InitializeAsync() => _db.ResetDataAsync();
    public Task DisposeAsync() => _db.AssertLedgerInvariantAsync();

    public static TheoryData<string, string> HistoryParametersWithHostileValues()
    {
        (string Name, string Valid)[] parameters =
        [
            ("cursor", "5"), ("limit", "5"), ("from", "2026-12-01T00:00:00Z"), ("to", "2026-12-02T00:00:00Z"),
            ("direction", "in"), ("min", "1"), ("max", "5"),
        ];
        // URL-encoded: NUL, BEL, and the UTF-8 bytes of U+D800 (invalid UTF-8)
        string[] suffixes = ["%00", "%07", "%ED%A0%80"];

        var data = new TheoryData<string, string>();
        foreach (var (name, valid) in parameters)
        {
            foreach (var suffix in suffixes)
                data.Add(name, valid + suffix);
            data.Add(name, "zzprobe"); // only for the echo check
        }
        return data;
    }

    // D5 + section VI: the hostile character goes into the middle of an otherwise valid value
    // Expected = what the endpoint answers for any bad value of that field
    // A lone surrogate is expected to fail at binding already (the generic 400), on every endpoint
    [Theory]
    [InlineData("/api/auth/register", "email", "nul", 400)]
    [InlineData("/api/auth/register", "email", "bel", 400)]
    [InlineData("/api/auth/register", "email", "loneSurrogate", 400)]
    [InlineData("/api/auth/register", "password", "loneSurrogate", 400)]
    [InlineData("/api/auth/login", "email", "nul", 401)]
    [InlineData("/api/auth/login", "email", "bel", 401)]
    [InlineData("/api/auth/login", "email", "loneSurrogate", 400)]
    [InlineData("/api/auth/login", "password", "nul", 401)]
    [InlineData("/api/auth/login", "password", "bel", 401)]
    [InlineData("/api/auth/login", "password", "loneSurrogate", 400)]
    [InlineData("/api/transfers", "recipient", "nul", 400)]
    [InlineData("/api/transfers", "recipient", "bel", 400)]
    [InlineData("/api/transfers", "recipient", "loneSurrogate", 400)]
    [InlineData("/api/transfers", "amount", "nul", 400)]
    [InlineData("/api/transfers", "amount", "bel", 400)]
    [InlineData("/api/transfers", "amount", "loneSurrogate", 400)]
    public async Task HostileCharacter_GetsTheNormalError_NeverA500_NoEcho_NothingWritten(
        string path, string field, string kind, int expected)
    {
        var (token, body, value) = await ArrangeAsync(path, field);
        var half = value.Length / 2;
        var hostile = "\"" + value[..half] + JsonEscapes[kind] + value[half..] + "\"";
        var json = body.ToJsonString().Replace($"\"{Placeholder}\"", hostile);
        var before = await RowsAsync();

        var response = await PostJsonAsync(path, token, json);
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal((HttpStatusCode)expected, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        if (value.Length >= 8)
            Assert.DoesNotContain(value[..half], raw);
        Assert.Equal(before, await RowsAsync());
    }

    // NEW
    // Attack = trailing NUL (E6-F12): .NET's integer parser ignores trailing '\0' characters,
    // so "10\0" would move 10 piconero although the rule is "digits only"
    [Fact]
    // [Trait("Finding", "E6-F12")]
    public async Task Transfer_AmountWithTrailingNul_Is400_NothingWritten()
    {
        var (token, body, _) = await ArrangeAsync("/api/transfers", "amount");
        var json = body.ToJsonString().Replace($"\"{Placeholder}\"", "\"10\\u0000\"");
        var before = await RowsAsync();

        var response = await PostJsonAsync("/api/transfers", token, json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await RowsAsync());
    }

    // NUL in a password is just a character: hashed, never stored as text, so never a 500 (D5)
    // No composition rules, so it's accepted - and the same password logs in
    [Fact]
    public async Task Register_PasswordWithNul_IsAccepted_AndTheSamePasswordLogsIn()
    {
        var json = $$"""{"email":"{{ProbeEmail}}","password":"zzprobe\u0000horse battery staple"}""";

        var register = await PostJsonAsync("/api/auth/register", null, json);
        var login = await PostJsonAsync("/api/auth/login", null, json);

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
    }

    // The same for the query: a field error on exactly that parameter, never a 500, no echo
    [Theory]
    // [Trait("Finding", "E6-F12")]
    [MemberData(nameof(HistoryParametersWithHostileValues))]
    public async Task History_HostileValue_Is400OnThatParameter_NoEcho(string name, string value)
    {
        var token = await _client.RegisterAndLoginAsync(AliceEmail);

        var response = await _client.SendWithSessionAsync(
            HttpMethod.Get, $"/api/account/history?{name}={value}", token);
        var raw = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>();
        Assert.Equal([name], problem!.Errors.Keys);
        Assert.DoesNotContain("zzprobe", raw);
    }

    // Alice (logged in, 100 piconero) and Bob; a valid body with a placeholder in `field`,
    // and the valid value the hostile character goes into
    private async Task<(string Token, JsonObject Body, string Value)> ArrangeAsync(string path, string field)
    {
        var token = await _client.RegisterAndLoginAsync(AliceEmail);
        await _client.RegisterAndLoginAsync(BobEmail);
        await _db.DataSource.IssueToAsync(AliceEmail, 100);
        var bobNumber = await _db.DataSource.AccountNumberOfAsync(BobEmail);

        JsonObject body = path switch
        {
            "/api/auth/register" => new() { ["email"] = ProbeEmail, ["password"] = ProbePassword },
            // Alice's real email, so a hostile password really reaches the hasher
            "/api/auth/login" => new() { ["email"] = AliceEmail, ["password"] = TestHttp.Password },
            "/api/transfers" => new() { ["recipient"] = bobNumber, ["amount"] = "10" },
            _ => throw new ArgumentException($"No body for {path}"),
        };
        var value = field switch
        {
            "email" => ProbeEmail,
            "password" => ProbePassword,
            "recipient" => bobNumber,
            "amount" => "10",
            _ => throw new ArgumentException($"Unknown field {field}"),
        };
        body[field] = Placeholder;
        return (token, body, value);
    }

    private Task<HttpResponseMessage> PostJsonAsync(string path, string? token, string json) =>
        _client.SendWithSessionAsync(HttpMethod.Post, path, token,
            new StringContent(json, Encoding.UTF8, "application/json"));

    // Every table an accepted request could write to, in one number
    private Task<long> RowsAsync() => _db.DataSource.CountAsync(
        "SELECT (SELECT count(*) FROM users) + (SELECT count(*) FROM sessions) + (SELECT count(*) FROM transfers)");
}