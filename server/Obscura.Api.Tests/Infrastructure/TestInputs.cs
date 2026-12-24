namespace Obscura.Api.Tests.Infrastructure;

// The agreed E6 input limits and inputs built from them (D5)
// Stated here on their own on purpose: never read from the production constants,
// so a changed production limit makes the tests fail instead of quietly agreeing
// Grows during E6: more caps as their findings come up, then the M3 payload list
public static class TestInputs
{
    // Raw caps, checked before any normalising (Manager, 24.12.2026)
    public const int EmailRawCap = 512;

    // A valid email with leading spaces up to exactly rawLength characters:
    // valid after Trim(), too long raw
    public static string PaddedEmail(int rawLength) => "alice@example.com".PadLeft(rawLength);
}