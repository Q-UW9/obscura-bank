using System.Globalization;
using System.Security.Claims;
using Obscura.Api.Data;
using Obscura.Api.Sessions;

namespace Obscura.Api.Accounts;

// JSON of GET /api/account
// The balance as a string of integer piconero
// JS numbers are exactly only up to 2^53
public sealed record AccountResponse(string Balance);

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
        // Every user has an account (created with the user, 0004 backfill)
        // If not, that is a bug: 500, logged
        var balance = await accounts.FindBalanceAsync(user.GetUserId())
            ?? throw new InvalidOperationException("Logged-in user has no account.");

        return Results.Ok(new AccountResponse(balance.ToString(CultureInfo.InvariantCulture)));
    }
}