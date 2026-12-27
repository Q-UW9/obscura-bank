using Obscura.Api.Http;

namespace Obscura.Api.Accounts;

// Amount strings from requests (E4, E6): integer piconero, digits only
// One parser for every endpoint that takes an amount (transfers, history min/max),
// so the rules can't drift apart
public static class PiconeroAmount
{
    // Raw cap (E6, D5): long.MaxValue has 19 digits, 32 leaves room
    // Stops absurd input (e.g. thousands of leading zeros) before parsing
    public const int MaxRawLength = 32;

    // Digits only: no sign, spaces, separators, decimal point or exponent
    // Over the cap, empty or outside long -> false
    // CHANGED (E6, note X.1): through the one integer helper
    public static bool TryParse(string? raw, out long value) =>
        RequestInteger.TryParse(raw, MaxRawLength, out value);
}