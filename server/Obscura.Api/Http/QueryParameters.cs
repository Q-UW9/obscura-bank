namespace Obscura.Api.Http;

// The one way to read a query parameter (E6, D6)
// Absent -> null; once -> its value; repeated -> a field error, never "one of them"
public static class QueryParameters
{
    public const string RepeatedMessage = "Give this parameter only once.";

    public static string? ReadSingle(HttpRequest http, string name, Dictionary<string, string[]> errors)
    {
        if (!http.Query.TryGetValue(name, out var values))
            return null;
        if (values.Count > 1)
        {
            errors[name] = [RepeatedMessage];
            return null;
        }
        return values[0];
    }
}