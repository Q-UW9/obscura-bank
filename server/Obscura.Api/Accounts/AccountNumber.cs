using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;

namespace Obscura.Api.Accounts;

// Public account numbers (E4)
// 12 random Crockford Base32 characters (60 bits) + 1 Luhn mod N check character
// Stored canonical: 13 characters, no dashes  -> 7K3M9QX2BWT4H
// Shown grouped:                              -> 7K3M-9QX2-BWT4-H
// Random, never derived from the id or email: nothing to enumerate
public static class AccountNumber
{
    // Crockford Base32: no I, L, O, U (look like 1, 1, 0, V)
    private const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
    private const int DataLength = 12; // 12 * 5 bits = 60 bits
    public const int Length = DataLength + 1;

    // Longer input can't be a number, even with dashes
    // Rejected before any work, like the raw password pre-check
    private const int MaxInputLength = 64;

    public static string Generate()
    {
        // Uniform pick from the alphabet, no modulo bias
        var data = RandomNumberGenerator.GetString(Alphabet, DataLength);
        return data + CheckCharacter(data);
    }

    // Display only - the canonical form is what gets stored and compared
    public static string Format(string canonical) =>
        $"{canonical[..4]}-{canonical[4..8]}-{canonical[8..12]}-{canonical[12]}";

    // User input -> canonical form
    // false = malformed or wrong check character (-> 400, never a DB lookup)
    public static bool TryNormalize(string? input, [NotNullWhen(true)] out string? canonical)
    {
        canonical = null;
        if (input is null || input.Length > MaxInputLength)
            return false;

        var sb = new StringBuilder(Length);
        foreach (var raw in input)
        {
            // Grouping only - dashes and ANY whitespace
            // (spaces, tabs, non-breaking spaces that copy-paste from web pages brings along)
            if (raw == '-' || char.IsWhiteSpace(raw))
                continue;

            var c = char.ToUpperInvariant(raw);

            // Crockford decoding: the characters people confuse map back
            c = c switch
            {
                'O' => '0',
                'I' or 'L' => '1',
                _ => c,
            };

            // Anything else outside the alphabet: U, spaces, symbols
            if (Alphabet.IndexOf(c) < 0)
                return false;

            sb.Append(c);
        }

        if (sb.Length != Length)
            return false;

        var candidate = sb.ToString();
        if (CheckCharacter(candidate[..DataLength]) != candidate[DataLength])
            return false;

        canonical = candidate;
        return true;
    }

    // Luhn mod N over the 32 symbols
    // From the right, every second value is doubled
    // A doubled value >= 32 is folded back: quotient + remainder in base 32
    // The check value makes the total a multiple of 32
    // -> catches every single wrong character and every neighbour swap except 0 <-> Z
    private static char CheckCharacter(string data)
    {
        const int n = 32;
        var factor = 2;
        var sum = 0;

        for (var i = data.Length - 1; i >= 0; i--)
        {
            var addend = factor * Alphabet.IndexOf(data[i]);
            factor = factor == 2 ? 1 : 2;
            sum += addend / n + addend % n;
        }

        return Alphabet[(n - sum % n) % n];
    }
}