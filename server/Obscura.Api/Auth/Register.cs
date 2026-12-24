using System.Diagnostics.CodeAnalysis;
using Obscura.Api.Security;

namespace Obscura.Api.Auth;

// JSON body of POST /api/auth/register
// Nullable - a client can leave fields out
public sealed record RegisterRequest(string? Email, string? Password);

// A registration that passed validation (E6): email normalised once, password checked
// The endpoint works with this, never with the raw request
public sealed record ValidRegistration(string Email, string Password);

public static class RegisterValidator
{
    // true  -> registration is set, errors is empty
    // false -> errors: field name -> message (400 ProblemDetails)
    public static bool TryValidate(
        RegisterRequest request,
        [NotNullWhen(true)] out ValidRegistration? registration,
        out Dictionary<string, string[]> errors)
    {
        registration = null;
        errors = [];

        // Order (E6, D5): raw cap -> normalise once -> structural check on that form
        // Null or empty, or over the raw cap: never normalised at all
        var email = request.Email is { Length: > 0 and <= EmailAddress.MaxRawLength } rawEmail
            ? EmailAddress.Normalize(rawEmail)
            : null;
        if (email is null || !EmailAddress.IsValid(email))
            errors["email"] = [$"Enter a valid email address (at most {EmailAddress.MaxLength} characters)."];

        // HasValidLength starts with its own raw cap (512) before NFKC
        if (string.IsNullOrEmpty(request.Password) || !PasswordPolicy.HasValidLength(request.Password))
            errors["password"] = [$"Use {PasswordPolicy.MinLength} to {PasswordPolicy.MaxLength} characters."];

        if (errors.Count > 0)
            return false;

        // Both are non-null here: each null case added an error and returned above
        registration = new ValidRegistration(email!, request.Password!);
        return true;
    }
}