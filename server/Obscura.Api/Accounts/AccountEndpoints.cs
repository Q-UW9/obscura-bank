using System.Globalization;
using System.Security.Claims;
using Obscura.Api.Data;
using Obscura.Api.Sessions;

namespace Obscura.Api.Accounts;

// JSON of GET /api/account
// Number is the canonical 13 characters, which the client groups for display
// The balance as a string of integer piconero
// JS numbers are exactly only up to 2^53
public sealed record AccountResponse(string Number, string Balance);

public static class AccountEndpoints
{
    // Extension method: lets Program.cs write app.MapAccountEndpoints()
    public static void MapAccountEndpoints(this IEndpointRouteBuilder app)
    {
        // No account id in the route:
        // The account is always the session user's
        // Thus, no IDOR is possible
        app.MapGet("/api/account", GetAccountAsync).RequireAuthorization();
    }

    private static async Task<IResult> GetAccountAsync(ClaimsPrincipal user, AccountRepository accounts)
    {
        var account = await accounts.FindSummaryAsync(user.GetUserId())
            ?? throw new InvalidOperationException("Logged-in user has no account.");

        return Results.Ok(new AccountResponse(
            account.Number,
            account.Balance.ToString(CultureInfo.InvariantCulture)));
    }
}