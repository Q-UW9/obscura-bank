using Obscura.Api.Accounts;
using Obscura.Api.Transfers;
using static Obscura.Api.Tests.Infrastructure.TestInputs;

namespace Obscura.Api.Tests.Transfers;

public sealed class TransferValidatorTests
{
    private const long Max = 1_000_000_000_000_000; // 1000 XMR-t

    private static readonly string ValidNumber = AccountNumber.Generate();

    [Fact]
    public void ValidRequest_GivesCanonicalNumberAndAmount()
    {
        var request = new TransferRequest(AccountNumber.Format(ValidNumber).ToLowerInvariant(), "1500");

        Assert.True(TransferValidator.TryValidate(request, Max, out var transfer, out var errors));
        Assert.Empty(errors);
        Assert.Equal(new ValidTransfer(ValidNumber, 1500), transfer);
    }

    // The limits themselves are allowed
    [Theory]
    [InlineData("1")]
    [InlineData("1000000000000000")]
    public void Amount_AtTheLimits_IsAccepted(string amount)
    {
        Assert.True(TransferValidator.TryValidate(new TransferRequest(ValidNumber, amount), Max, out _, out _));
    }

    // Attack = amounts the server must never misread
    // Negative (reverse transfer), decimal (rounding), overflow (wrap), whitespace or sign (lenient parsing)
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("+5")]
    [InlineData("1.5")]
    [InlineData("1,5")]
    [InlineData(" 5")]
    [InlineData("5 ")]
    [InlineData("1e3")]
    [InlineData("1000000000000001")]    // max + 1
    [InlineData("9223372036854775808")] // long.MaxValue + 1
    public void Amount_Invalid_Is400(string? amount)
    {
        Assert.False(TransferValidator.TryValidate(new TransferRequest(ValidNumber, amount), Max, out var transfer, out var errors));
        Assert.Null(transfer);
        Assert.Equal(["amount"], errors.Keys);
    }

    // Attack = work before the cap (E6-F03): leading zeros make "1" arbitrarily long
    // long.TryParse accepts them and reads 1; the raw cap must reject the input first
    [Fact]
    // [Trait("Finding", "E6-F03")]
    public void Amount_OverRawCap_Is400_EvenIfItParsesAsOne()
    {
        var request = new TransferRequest(ValidNumber, PaddedAmount(AmountRawCap + 1));

        Assert.False(TransferValidator.TryValidate(request, Max, out var transfer, out var errors));
        Assert.Null(transfer);
        Assert.Equal(["amount"], errors.Keys);
    }

    // Boundary: exactly at the raw cap is still read as 1
    [Fact]
    public void Amount_AtRawCap_IsAccepted()
    {
        var request = new TransferRequest(ValidNumber, PaddedAmount(AmountRawCap));

        Assert.True(TransferValidator.TryValidate(request, Max, out var transfer, out _));
        Assert.Equal(1L, transfer?.Amount);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-number")]
    public void Recipient_Malformed_Is400(string? recipient)
    {
        Assert.False(TransferValidator.TryValidate(new TransferRequest(recipient, "5"), Max, out _, out var errors));
        Assert.Equal(["recipient"], errors.Keys);
    }

    // A typo in the check character is a 400 here, never a 404 from the database
    [Fact]
    public void Recipient_WrongCheckCharacter_Is400()
    {
        var last = ValidNumber[^1];
        var typo = ValidNumber[..^1] + (last == '0' ? '1' : '0');

        Assert.False(TransferValidator.TryValidate(new TransferRequest(typo, "5"), Max, out _, out var errors));
        Assert.Equal(["recipient"], errors.Keys);
    }

    [Fact]
    public void BothInvalid_ReportsBothFields()
    {
        Assert.False(TransferValidator.TryValidate(new TransferRequest("x", "-1"), Max, out _, out var errors));
        Assert.Equal(["amount", "recipient"], errors.Keys.Order());
    }
}