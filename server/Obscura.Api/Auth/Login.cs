using System.Diagnostics.CodeAnalysis;
using Obscura.Api.Security;

namespace Obscura.Api.Auth;

// JSON body of POST /api/auth/login
public sealed record LoginRequest(string? Email, string? Password);

// A login attempt worth checking against the database (E6): email normalised once
public sealed record ValidLogin(string Email, string Password);

// Filters out input that can never succeed
// No field errors: every login failure collapses into the same 401 (E1), so there is
// nothing to report per field - just "worth a lookup" (login set) or not
public static class LoginValidator
{
    public static bool TryValidate(LoginRequest request, [NotNullWhen(true)] out ValidLogin? login)
    {
        login = null;

        // Raw cap and control characters first, on the input as received (E6-F01, E6-F02)
        // Cc (incl. NUL) can't be in a stored email, and NUL would make PostgreSQL reject the query
        if (request.Email is not { Length: > 0 and <= EmailAddress.MaxRawLength } rawEmail
            || rawEmail.Any(char.IsControl))
            return false;

        var email = EmailAddress.Normalize(rawEmail);
        if (email.Length > EmailAddress.MaxLength)
            return false;

        // Non-empty, raw cap 512 before NFKC, at most 128 code points - no minimum (E1)
        if (request.Password is not { } password || !PasswordPolicy.IsAcceptableForLogin(password))
            return false;

        login = new ValidLogin(email, password);
        return true;
    }
}