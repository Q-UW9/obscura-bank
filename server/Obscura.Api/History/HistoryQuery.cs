using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Obscura.Api.History;

// The raw query string of GET /api/account/history (E5)
// Every value an untrusted string - nothing here reaches SQL
public sealed record HistoryRequest(
    string? Cursor, string? Limit, string? From, string? To,
    string? Direction, string? Min, string? Max);

public enum HistoryDirection { All, In, Out }

// A request that passed validation - the only shape the repository accepts
public sealed record HistoryFilter(
    long? Cursor,
    int Limit,
    DateTimeOffset? From,      // inclusive
    DateTimeOffset? To,        // exclusive
    HistoryDirection Direction,
    long? Min,                 // on the absolute amount
    long? Max);

public static class HistoryValidator
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 100;

    // true  -> filter is set, errors empty
    // false -> errors: field name -> message (400 ProblemDetails)
    public static bool TryValidate(
        HistoryRequest request,
        [NotNullWhen(true)] out HistoryFilter? filter,
        out Dictionary<string, string[]> errors)
    {
        filter = null;
        errors = [];

        // Cursor: the last entry id of the previous page, digits only, > 0
        long? cursor = null;
        if (request.Cursor is not null)
        {
            if (TryParseDigits(request.Cursor, out var c) && c > 0)
                cursor = c;
            else
                errors["cursor"] = ["Invalid cursor."];
        }

        // Limit: 1..100, rejected outside - never clamped
        var limit = DefaultLimit;
        if (request.Limit is not null)
        {
            if (TryParseDigits(request.Limit, out var l) && l is >= 1 and <= MaxLimit)
                limit = (int)l;
            else
                errors["limit"] = [$"Use a limit from 1 to {MaxLimit}."];
        }

        var from = ParseTime(request.From, "from", errors);
        var to = ParseTime(request.To, "to", errors);
        // Half-open [from, to): from must be strictly before to
        if (from is not null && to is not null && from >= to)
            errors["to"] = ["'to' must be after 'from'."];

        var direction = HistoryDirection.All;
        if (request.Direction is not null)
        {
            // Exact lowercase values only - no Enum.Parse (it would accept "1" or "IN")
            switch (request.Direction)
            {
                case "all": direction = HistoryDirection.All; break;
                case "in": direction = HistoryDirection.In; break;
                case "out": direction = HistoryDirection.Out; break;
                default: errors["direction"] = ["Use 'in', 'out' or 'all'."]; break;
            }
        }

        // Amount bounds: the same strict piconero parsing as transfers (E4)
        var min = ParseAmount(request.Min, "min", errors);
        var max = ParseAmount(request.Max, "max", errors);
        if (min is not null && max is not null && min > max)
            errors["max"] = ["'max' must not be smaller than 'min'."];

        if (errors.Count > 0)
            return false;

        filter = new HistoryFilter(cursor, limit, from, to, direction, min, max);
        return true;
    }

    // Digits only: no sign, spaces, separators or exponent; outside long -> false
    private static bool TryParseDigits(string s, out long value) =>
        long.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out value);

    private static long? ParseAmount(string? s, string field, Dictionary<string, string[]> errors)
    {
        if (s is null)
            return null;
        if (TryParseDigits(s, out var v))
            return v;
        errors[field] = ["Use an amount in piconero (digits only)."];
        return null;
    }

    // ISO 8601, e.g. 2026-12-01 or 2026-12-01T10:00:00Z
    // No offset given -> UTC (the server's time zone for history, agreed)
    private static DateTimeOffset? ParseTime(string? s, string field, Dictionary<string, string[]> errors)
    {
        if (s is null)
            return null;
        if (DateTimeOffset.TryParse(s, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var t))
            return t;
        errors[field] = ["Use an ISO 8601 date, e.g. 2026-12-01 or 2026-12-01T10:00:00Z."];
        return null;
    }
}