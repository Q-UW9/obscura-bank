using System.Text.RegularExpressions;
using Obscura.Api.Accounts;

namespace Obscura.Api.Tests.Accounts;

public sealed class AccountNumberTests
{
    private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";

    [Fact]
    public void Generate_ReturnsCanonicalValidNumbers()
    {
        for (var i = 0; i < 1000; i++)
        {
            var number = AccountNumber.Generate();

            Assert.Equal(AccountNumber.Length, number.Length);
            Assert.True(AccountNumber.TryNormalize(number, out var canonical));
            Assert.Equal(number, canonical);
        }
    }

    // 60 random bits: 1000 numbers never collide in practice
    // A broken generator (fixed seed, constant) would
    [Fact]
    public void Generate_IsRandom()
    {
        var numbers = Enumerable.Range(0, 1000).Select(_ => AccountNumber.Generate()).ToHashSet();

        Assert.Equal(1000, numbers.Count);
    }

    [Fact]
    public void Format_GroupsFourFourFourOne_AndRoundTrips()
    {
        var number = AccountNumber.Generate();

        var formatted = AccountNumber.Format(number);

        Assert.Matches(new Regex("^[0-9A-Z]{4}-[0-9A-Z]{4}-[0-9A-Z]{4}-[0-9A-Z]$"), formatted);
        Assert.True(AccountNumber.TryNormalize(formatted, out var canonical));
        Assert.Equal(number, canonical);
    }

    // Known vectors, worked out by hand:
    // all zeros -> sum 0 -> check '0'
    // 0000 1111 1111 -> doubled from the right: 2+1+2+1+2+1+2+1 = 12 -> (32 - 12) = 20 -> 'M'
    [Theory]
    [InlineData("0000000000000", "0000000000000")]
    [InlineData("0000-1111-1111-M", "000011111111M")]
    [InlineData("oooo-iiii-llll-m", "000011111111M")] // lowercase + Crockford substitutions
    public void TryNormalize_KnownVectors(string input, string expected)
    {
        Assert.True(AccountNumber.TryNormalize(input, out var canonical));
        Assert.Equal(expected, canonical);
    }

    // Attack-ish: typo -> money to the wrong place
    // Every single wrong character is caught before any lookup
    [Fact]
    public void TryNormalize_RejectsEverySingleCharacterChange()
    {
        var number = AccountNumber.Generate();

        for (var position = 0; position < number.Length; position++)
        {
            foreach (var replacement in Alphabet.Where(c => c != number[position]))
            {
                var typo = number[..position] + replacement + number[(position + 1)..];
                Assert.False(AccountNumber.TryNormalize(typo, out _), $"{typo} was accepted");
            }
        }
    }

    // Every neighbour swap is caught - except 0 <-> Z, the known Luhn mod N blind spot
    [Fact]
    public void TryNormalize_RejectsNeighbourSwaps_ExceptZeroAndZ()
    {
        for (var round = 0; round < 200; round++)
        {
            var number = AccountNumber.Generate();

            for (var i = 0; i < number.Length - 1; i++)
            {
                var (a, b) = (number[i], number[i + 1]);
                if (a == b || (a, b) is ('0', 'Z') or ('Z', '0'))
                    continue;

                var swapped = number[..i] + b + a + number[(i + 2)..];
                Assert.False(AccountNumber.TryNormalize(swapped, out _), $"{swapped} was accepted");
            }
        }
    }

    // Documents the blind spot instead of hiding it
    // 00000000000Z and 0000000000Z0 both sum to 31 -> same check character '1'
    [Fact]
    public void TryNormalize_ZeroZSwap_IsTheKnownBlindSpot()
    {
        Assert.True(AccountNumber.TryNormalize("00000000000Z1", out _));
        Assert.True(AccountNumber.TryNormalize("0000000000Z01", out _));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0000-0000-0000")]          // check character missing
    [InlineData("0000-0000-0000-00")]       // one too many
    [InlineData("UUUU-UUUU-UUUU-U")]        // U isn't in the alphabet
    [InlineData("0000 0000 0000 0")]        // spaces aren't ignored
    [InlineData("0000-0000-0000-0\n")]      // control character
    [InlineData("--------------------------------0000000000000")] // too long before any work
    public void TryNormalize_RejectsMalformedInput(string? input)
    {
        Assert.False(AccountNumber.TryNormalize(input, out var canonical));
        Assert.Null(canonical);
    }
}