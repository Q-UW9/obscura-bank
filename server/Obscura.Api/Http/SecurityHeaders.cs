namespace Obscura.Api.Http;

// E7 (H2, H3): the security headers for every response, set in one place
// Burst II: the Content Security Policy, chosen by path; the other headers join in burst III
public static class SecurityHeaders
{
    // Pages (the React client): everything only from our own origin, no plugins, no <base>,
    // forms only to us, never inside a frame
    private const string PagePolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; " +
        "font-src 'self'; object-src 'none'; base-uri 'none'; form-action 'self'; frame-ancestors 'none'";
    // API (JSON): loads nothing, so allows nothing
    private const string ApiPolicy = "default-src 'none'; frame-ancestors 'none'";

    // First in the pipeline, so it sees every request
    // The headers are added in OnStarting, just before the response's headers are sent:
    // the exception handler clears the headers on a 500, and anything set earlier would be lost
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app) =>
        app.Use(async (http, next) =>
        {
            http.Response.OnStarting(() =>
            {
                http.Response.Headers.ContentSecurityPolicy =
                    http.Request.Path.StartsWithSegments("/api") ? ApiPolicy : PagePolicy;
                return Task.CompletedTask;
            });
            await next(http);
        });
}