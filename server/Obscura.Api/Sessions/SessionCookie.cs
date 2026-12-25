using CookieHeaderValue = Microsoft.Net.Http.Headers.CookieHeaderValue;

namespace Obscura.Api.Sessions;

// The session cookie comes from the E2 decision
// One place for its flags, so setting and deleting always match.
public static class SessionCookie
{
    // No Expires/Max-Age: a browser-session cookie
    // The server enforces the real timeouts
    private static CookieOptions Options() => new()
    {
        Secure = true,
        HttpOnly = true,
        SameSite = SameSiteMode.Strict,
        Path = "/",
    };

    public static void Set(HttpResponse response, string token) =>
        response.Cookies.Append(SessionAuthenticationHandler.CookieName, token, Options());

    // Sends the cookie again with an expiry in the past, so the browser drops it
    public static void Expire(HttpResponse response) =>
        response.Cookies.Delete(SessionAuthenticationHandler.CookieName, Options());

    // NEW (E6, D7)
    // The session token, only if the raw Cookie header carries exactly one session cookie
    // Counted on the raw header: Request.Cookies has already kept one of two and lost the ambiguity
    // None or several -> null: two cookies make the request anonymous, and nothing acts on a guess
    // Same parser and same case rule (ignore case) as Request.Cookies, so the count can't disagree with it
    public static string? ReadSingle(HttpRequest request)
    {
        if (!CookieHeaderValue.TryParseList(request.Headers.Cookie, out var cookies))
            return null;

        var matches = cookies
            .Where(c => c.Name.Equals(SessionAuthenticationHandler.CookieName, StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();
        return matches.Count == 1 ? matches[0].Value.ToString() : null;
    }
}