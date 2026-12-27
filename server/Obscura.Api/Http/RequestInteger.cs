using System.Globalization;

namespace Obscura.Api.Http;

// The one way to turn a request string into an integer (E6, note X.1; rule from F12)
// raw cap -> ASCII digits only -> long.TryParse, in that order
// The source scan fails on any other integer Parse/TryParse in the API
public static class RequestInteger
{
    // Digits only: no sign, spaces, separators, decimal point or exponent
    // Null, empty, over the cap or outside long -> false
    public static bool TryParse(string? raw, int maxLength, out long value)
    {
        value = 0;
        return raw is { Length: > 0 } && raw.Length <= maxLength
            // An explicit allowlist first: long.TryParse ignores a trailing '\0'
            // even with NumberStyles.None, so it can't be the only gate (F12)
            && raw.All(char.IsAsciiDigit)
            && long.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }
}