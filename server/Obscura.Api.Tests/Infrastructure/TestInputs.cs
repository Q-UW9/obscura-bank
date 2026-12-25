namespace Obscura.Api.Tests.Infrastructure;

// The agreed E6 input limits and inputs built from them (D5)
// Stated here on their own on purpose: never read from the production constants,
// so a changed production limit makes the tests fail instead of quietly agreeing
// Grows during E6: more caps as their findings come up, then the M3 payload list
public static class TestInputs
{
    // Raw caps, checked before any normalising (Manager, 24.12.2026)
    public const int EmailRawCap = 512;
    public const int AmountRawCap = 32;
    public const int CursorRawCap = 20;
    public const int LimitRawCap = 3;
    public const int DirectionRawCap = 8;
    public const int TimeRawCap = 64;

    // A valid email with leading spaces up to exactly rawLength characters:
    // valid after Trim(), too long raw
    public static string PaddedEmail(int rawLength) => "alice@example.com".PadLeft(rawLength);

    // digits with leading zeros up to exactly rawLength characters:
    // still parses to the same number (zeros are digits), too long raw
    public static string ZeroPadded(string digits, int rawLength) => digits.PadLeft(rawLength, '0');

    // "1" with leading zeros up to exactly rawLength characters:
    // still parses as 1 (zeros are digits), too long raw
    public static string PaddedAmount(int rawLength) => ZeroPadded("1", rawLength);

    // A valid instant with leading spaces up to exactly rawLength characters:
    // a lax parser skips the spaces, a strict one (or the raw cap) must not
    public static string PaddedInstant(int rawLength) => "2026-12-01T10:00:00Z".PadLeft(rawLength);
}