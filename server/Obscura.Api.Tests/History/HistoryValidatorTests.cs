using Obscura.Api.History;

namespace Obscura.Api.Tests.History;

public sealed class HistoryValidatorTests
{
    private static HistoryRequest Request(
        string? cursor = null, string? limit = null, string? from = null, string? to = null,
        string? direction = null, string? min = null, string? max = null) =>
        new(cursor, limit, from, to, direction, min, max);

    [Fact]
    public void NoParameters_GivesTheDefaults()
    {
        Assert.True(HistoryValidator.TryValidate(Request(), out var filter, out var errors));
        Assert.Empty(errors);
        Assert.Equal(new HistoryFilter(null, 20, null, null, HistoryDirection.All, null, null), filter);
    }

    [Fact]
    public void AllParametersValid_AreParsed_AndTimesBecomeUtc()
    {
        var request = Request("42", "100", "2026-12-01", "2026-12-01T12:00:00+02:00", "out", "0", "500");

        Assert.True(HistoryValidator.TryValidate(request, out var filter, out _));
        Assert.Equal(42, filter.Cursor);
        Assert.Equal(100, filter.Limit);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero), filter.From);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero), filter.To);
        Assert.Equal(TimeSpan.Zero, filter.To!.Value.Offset);
        Assert.Equal(HistoryDirection.Out, filter.Direction);
        Assert.Equal(0, filter.Min);
        Assert.Equal(500, filter.Max);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("+5")]
    [InlineData("1.5")]
    [InlineData(" 5")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("9223372036854775808")] // long.MaxValue + 1
    public void Cursor_Invalid_Is400(string cursor)
    {
        Assert.False(HistoryValidator.TryValidate(Request(cursor: cursor), out var filter, out var errors));
        Assert.Null(filter);
        Assert.Equal(["cursor"], errors.Keys);
    }

    // Attack = one request, unbounded work: a huge limit is rejected, never clamped
    [Theory]
    [InlineData("0")]
    [InlineData("101")]
    [InlineData("10000000")]
    [InlineData("-1")]
    [InlineData("20.0")]
    public void Limit_OutsideOneToHundred_Is400(string limit)
    {
        Assert.False(HistoryValidator.TryValidate(Request(limit: limit), out _, out var errors));
        Assert.Equal(["limit"], errors.Keys);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("100")]
    public void Limit_AtTheBounds_IsAccepted(string limit)
    {
        Assert.True(HistoryValidator.TryValidate(Request(limit: limit), out _, out _));
    }

    [Theory]
    [InlineData("IN")]       // exact lowercase only
    [InlineData("1")]        // Enum.Parse would accept this
    [InlineData("incoming")]
    [InlineData("")]
    public void Direction_Unknown_Is400(string direction)
    {
        Assert.False(HistoryValidator.TryValidate(Request(direction: direction), out _, out var errors));
        Assert.Equal(["direction"], errors.Keys);
    }

    [Theory]
    [InlineData("yesterday")]
    [InlineData("2026-13-01")]
    [InlineData("")]
    public void Time_Unparseable_Is400(string from)
    {
        Assert.False(HistoryValidator.TryValidate(Request(from: from), out _, out var errors));
        Assert.Equal(["from"], errors.Keys);
    }

    // [from, to) needs from < to - an empty or backwards range is a client bug
    [Theory]
    [InlineData("2026-12-02", "2026-12-01")]
    [InlineData("2026-12-01", "2026-12-01")]
    public void Time_FromNotBeforeTo_Is400(string from, string to)
    {
        Assert.False(HistoryValidator.TryValidate(Request(from: from, to: to), out _, out var errors));
        Assert.Equal(["to"], errors.Keys);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("1.5")]
    [InlineData("1e3")]
    public void Amount_NotDigits_Is400(string min)
    {
        Assert.False(HistoryValidator.TryValidate(Request(min: min), out _, out var errors));
        Assert.Equal(["min"], errors.Keys);
    }

    [Fact]
    public void Amount_MinAboveMax_Is400_ButEqualIsFine()
    {
        Assert.False(HistoryValidator.TryValidate(Request(min: "10", max: "5"), out _, out var errors));
        Assert.Equal(["max"], errors.Keys);
        Assert.True(HistoryValidator.TryValidate(Request(min: "5", max: "5"), out _, out _));
    }

    [Fact]
    public void SeveralInvalid_ReportsEveryField()
    {
        Assert.False(HistoryValidator.TryValidate(
            Request(cursor: "x", limit: "0", direction: "up"), out _, out var errors));
        Assert.Equal(["cursor", "direction", "limit"], errors.Keys.Order());
    }
}