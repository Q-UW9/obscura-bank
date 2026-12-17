using System.Diagnostics;
using System.Globalization;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Obscura.Api.Sessions;

namespace Obscura.Api.Transfers;

// JSON of a completed transfer: only the sender's new balance
// No transfer id, no Location, nothing about the recipient
public sealed record TransferResponse(string Balance);

public static class TransferEndpoints
{
    public static void MapTransferEndpoints(this IEndpointRouteBuilder app)
    {
        // No account id anywhere in the request: the sender is the session user
        app.MapPost("/api/transfers", TransferAsync).RequireAuthorization();
    }

    // 201 { balance } on success
    // 400 malformed input / own account
    // 403 frozen sender
    // 404 unknown or frozen recipient (identical)
    // 422 insufficient funds
    private static async Task<IResult> TransferAsync(
        TransferRequest request, ClaimsPrincipal user,
        TransferRepository transfers, IOptions<TransferOptions> options)
    {
        // Malformed input never reaches the database
        if (!TransferValidator.TryValidate(request, options.Value.MaxAmount, out var transfer, out var errors))
            return Results.ValidationProblem(errors);

        var result = await transfers.TransferAsync(user.GetUserId(), transfer);

        return result.Status switch
        {
            // Results.Created would need a Location - deliberately none
            TransferStatus.Completed => Results.Json(
                new TransferResponse(result.Balance!.Value.ToString(CultureInfo.InvariantCulture)),
                statusCode: StatusCodes.Status201Created),

            TransferStatus.OwnAccount => Results.ValidationProblem(
                new Dictionary<string, string[]> { ["recipient"] = ["You can't send money to your own account."] }),

            TransferStatus.SenderFrozen => Results.Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Your account is frozen."),

            TransferStatus.RecipientNotFound => Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "No account with this number."),

            TransferStatus.InsufficientFunds => Results.Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Insufficient funds."),

            // Every enum value is handled above - a new one without a mapping is a bug
            _ => throw new UnreachableException($"Unhandled transfer status {result.Status}."),
        };
    }
}