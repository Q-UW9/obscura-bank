using System.Globalization;
using System.Security.Claims;
using Obscura.Api.Http;
using Obscura.Api.Sessions;

namespace Obscura.Api.History;

// One history row as JSON (E5)
// Exactly these fields - no email, no user/account id, no frozen state
public sealed record HistoryItem(
    string Id,             // entry id as a string, like nextCursor
    string Time,           // UTC, ISO 8601 with Z
    string Kind,           // issue | transfer
    string Direction,      // in | out
    string Amount,         // absolute integer piconero as a string
    string? Counterparty); // recipient's canonical number for "out" transfers, else null

public sealed record HistoryResponse(IReadOnlyList<HistoryItem> Items, string? NextCursor);

public static class HistoryEndpoints
{
    public static void MapHistoryEndpoints(this IEndpointRouteBuilder app)
    {
        // No account id in the route: always the session user's history (IDOR)
        app.MapGet("/api/account/history", GetHistoryAsync).RequireAuthorization();
    }

    private static async Task<IResult> GetHistoryAsync(
        HttpRequest http, ClaimsPrincipal user, HistoryRepository history)
    {
        // CHANGED
        // Every parameter through the shared helper: a repeated one is reported and stops here,
        // before the validator could add knock-on errors (e.g. "to must be after from")
        var queryErrors = new Dictionary<string, string[]>();
        string? Read(string name) => QueryParameters.ReadSingle(http, name, queryErrors);

        var request = new HistoryRequest(
            Read("cursor"), Read("limit"), Read("from"), Read("to"),
            Read("direction"), Read("min"), Read("max"));
        // Unknown parameters are simply never read (agreed: ignored)

        // NEW
        if (queryErrors.Count > 0)
            return Results.ValidationProblem(queryErrors);

        if (!HistoryValidator.TryValidate(request, out var filter, out var errors))
            return Results.ValidationProblem(errors);

        var page = await history.FindPageAsync(user.GetUserId(), filter);

        return Results.Ok(new HistoryResponse(
            page.Items.Select(ToItem).ToList(),
            page.NextCursor?.ToString(CultureInfo.InvariantCulture)));
    }

    private static HistoryItem ToItem(HistoryEntry e) => new(
        e.Id.ToString(CultureInfo.InvariantCulture),
        // Npgsql gives Kind=Utc; "O" = round-trip ISO 8601, ends in Z for UTC
        DateTime.SpecifyKind(e.Time, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture),
        e.Kind,
        e.Amount < 0 ? "out" : "in",
        Math.Abs(e.Amount).ToString(CultureInfo.InvariantCulture),
        e.Counterparty);
}