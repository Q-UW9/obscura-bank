using Obscura.Api.History;
using static Obscura.Api.Tests.Infrastructure.TestInputs;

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
        var request = Request("42", "100", "2026-12-01T00:00:00Z", "2026-12-01T12:00:00+02:00", "out", "0", "500");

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
    [InlineData("2026-12-02T00:00:00Z", "2026-12-01T00:00:00Z")]
    [InlineData("2026-12-01T00:00:00Z", "2026-12-01T00:00:00Z")]
    [InlineData("2026-12-01T12:00:00+02:00", "2026-12-01T10:00:00Z")]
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

    // Attack = work before the cap (E6-F03): as in TransferValidatorTests, for both bounds
    [Theory]
    // [Trait("Finding", "E6-F03")]
    [InlineData("min")]
    [InlineData("max")]
    public void Amount_OverRawCap_Is400_EvenIfItParsesAsOne(string field)
    {
        var padded = PaddedAmount(AmountRawCap + 1);
        var request = field == "min" ? Request(min: padded) : Request(max: padded);

        Assert.False(HistoryValidator.TryValidate(request, out _, out var errors));
        Assert.Equal([field], errors.Keys);
    }

    // Boundary: exactly at the raw cap is still read as 1
    [Fact]
    public void Amount_AtRawCap_IsAccepted()
    {
        var padded = PaddedAmount(AmountRawCap);

        Assert.True(HistoryValidator.TryValidate(Request(min: padded, max: padded), out var filter, out _));
        Assert.Equal(1L, filter?.Min);
    }

    // Attack = work before the cap (E6-F04): leading zeros keep cursor and limit valid
    // "000…01" is cursor 1 and "0005" is limit 5 today; the raw caps must reject them first
    [Theory]
    // [Trait("Finding", "E6-F04")]
    [InlineData("cursor")]
    [InlineData("limit")]
    public void Paging_OverRawCap_Is400_EvenIfItParses(string field)
    {
        var request = field == "cursor"
            ? Request(cursor: ZeroPadded("1", CursorRawCap + 1))
            : Request(limit: ZeroPadded("5", LimitRawCap + 1));

        Assert.False(HistoryValidator.TryValidate(request, out _, out var errors));
        Assert.Equal([field], errors.Keys);
    }

    // Boundary: exactly at the raw caps is still read as cursor 1, limit 5
    [Fact]
    public void Paging_AtRawCap_IsAccepted()
    {
        var request = Request(cursor: ZeroPadded("1", CursorRawCap), limit: ZeroPadded("5", LimitRawCap));

        Assert.True(HistoryValidator.TryValidate(request, out var filter, out _));
        Assert.Equal(1L, filter?.Cursor);
        Assert.Equal(5, filter?.Limit);
    }

    // direction is already capped by its allowlist: only exact "all" / "in" / "out" pass,
    // so anything over 8 characters is rejected today - no finding, this test keeps it so
    [Fact]
    public void Direction_OverRawCap_Is400()
    {
        var request = Request(direction: new string('a', DirectionRawCap + 1));

        Assert.False(HistoryValidator.TryValidate(request, out _, out var errors));
        Assert.Equal(["direction"], errors.Keys);
    }

    // Attack = lax date parsing (E6-F11): the E5 rule is ISO 8601 instants with Z or an offset
    // DateTimeOffset.TryParse accepts far more, and reads a missing offset as UTC by assumption
    // Each shape is checked as from and as to (same parser, two fields)
    [Theory]
    // [Trait("Finding", "E6-F11")]
    [InlineData("2026-12-01T10:00:00")]            // no offset: 10:00 where?
    [InlineData("2026-12-01")]                     // date only
    [InlineData("2026-12-01 10:00:00Z")]           // space instead of T
    [InlineData("2026-12-01T10:00Z")]              // no seconds
    [InlineData("2026-12-01T10:00:00.12345678Z")]  // 8 fraction digits
    [InlineData("2026-12-01T10:00:00+0200")]       // offset without the colon
    [InlineData("12/01/2026")]                     // locale format
    [InlineData("Dec 1 2026")]                     // locale format
    [InlineData("2026-W49-2")]                     // week date
    [InlineData("2026-335")]                       // ordinal date
    public void Time_NotAStrictIsoInstant_Is400(string value)
    {
        Assert.False(HistoryValidator.TryValidate(Request(from: value), out _, out var fromErrors));
        Assert.Equal(["from"], fromErrors.Keys);

        Assert.False(HistoryValidator.TryValidate(Request(to: value), out _, out var toErrors));
        Assert.Equal(["to"], toErrors.Keys);
    }

    // Attack = work before the cap (E6-F11): padding a lax parser silently skips
    [Fact]
    // [Trait("Finding", "E6-F11")]
    public void Time_OverRawCap_Is400()
    {
        Assert.False(HistoryValidator.TryValidate(Request(from: PaddedInstant(TimeRawCap + 1)), out _, out var errors));
        Assert.Equal(["from"], errors.Keys);
    }

    // Attack = trailing newline (E6-F11): in .NET regex, $ also matches before a final \n
    // The shape check must end at the real end of the string (\z)
    [Fact]
    // [Trait("Finding", "E6-F11")]
    public void Time_TrailingNewline_Is400()
    {
        Assert.False(HistoryValidator.TryValidate(Request(from: "2026-12-01T10:00:00Z\n"), out _, out var errors));
        Assert.Equal(["from"], errors.Keys);
    }

    // Every allowed shape is accepted and lands on the same UTC instant, 10:00:00Z
    // The second row is exactly what the client's Date.toISOString() sends
    [Theory]
    [InlineData("2026-12-01T10:00:00Z")]
    [InlineData("2026-12-01T10:00:00.000Z")]
    [InlineData("2026-12-01T10:00:00.0000000Z")]   // 7 fraction digits, the maximum
    [InlineData("2026-12-01T12:00:00+02:00")]
    [InlineData("2026-12-01T04:30:00-05:30")]
    public void Time_StrictIsoInstant_IsAccepted_AsUtc(string value)
    {
        var expected = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

        Assert.True(HistoryValidator.TryValidate(Request(from: value), out var fromFilter, out _));
        Assert.Equal(expected, fromFilter.From);
        Assert.Equal(TimeSpan.Zero, fromFilter.From!.Value.Offset);

        Assert.True(HistoryValidator.TryValidate(Request(to: value), out var toFilter, out _));
        Assert.Equal(expected, toFilter.To);
    }

    [Fact]
    public void SeveralInvalid_ReportsEveryField()
    {
        Assert.False(HistoryValidator.TryValidate(
            Request(cursor: "x", limit: "0", direction: "up"), out _, out var errors));
        Assert.Equal(["cursor", "direction", "limit"], errors.Keys.Order());
    }
}