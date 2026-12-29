using System.Net;
using System.Net.Http.Json;
using Microsoft.Net.Http.Headers;

namespace Obscura.Api.Tests.Infrastructure;

// Shared HTTP helpers for tests that need a logged-in user
// Extracted at the third use (E4)
// Extension methods: called as _client.RegisterAndLoginAsync(...)
public static class TestHttp
{
    public const string Password = "correct horse battery staple";
    public const string CookieName = "__Host-session";

    // Registers through the real endpoint (user + account in one transaction), then logs in
    // Returns the raw session token from Set-Cookie
    public static async Task<string> RegisterAndLoginAsync(
        this HttpClient client, string email, string password = Password)
    {
        var register = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        var cookie = SetCookieHeaderValue.Parse(Assert.Single(login.Headers.GetValues("Set-Cookie")));
        Assert.Equal(CookieName, cookie.Name.ToString());
        return cookie.Value.ToString();
    }

    // A request with the session cookie sent by hand
    // token null = anonymous
    public static Task<HttpResponseMessage> SendWithSessionAsync(
        this HttpClient client, HttpMethod method, string url, string? token, HttpContent? content = null)
    {
        var request = new HttpRequestMessage(method, url) { Content = content };
        if (token is not null)
            request.Headers.Add("Cookie", $"{CookieName}={token}");
        return client.SendAsync(request);
    }

    // NEW (E7): the one value of a response header, or null when it's missing
    // Two values fail: every security header is sent exactly once (two CSP headers would both apply,
    // which hides a wrong one)
    public static string? SingleHeader(this HttpResponseMessage response, string name) =>
        response.Headers.TryGetValues(name, out var values) ? Assert.Single(values) : null;
}