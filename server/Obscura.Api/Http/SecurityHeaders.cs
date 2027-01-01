namespace Obscura.Api.Http;

// E7 (H2, H3, H6): the security headers for every response, set in one place
// The CSP is chosen by path; the other headers are the same on every response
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
                var headers = http.Response.Headers;
                // CHANGED (E7, H6): the path decides twice now, so it's read once
                var isApi = http.Request.Path.StartsWithSegments("/api");
                headers.ContentSecurityPolicy = isApi ? ApiPolicy : PagePolicy;
                // NEW (E7, H6): API responses are private (balances, history): never stored, errors included
                // Pages and files get their caching from the static-file options in Program.cs
                if (isApi)
                    headers.CacheControl = "no-store";
                headers.ContentSecurityPolicy =
                    http.Request.Path.StartsWithSegments("/api") ? ApiPolicy : PagePolicy;
                // NEW (E7, H6): the same on every response
                // Trust Content-Type, never guess a script or stylesheet from the content
                headers.XContentTypeOptions = "nosniff";
                // Never frame us - the older twin of frame-ancestors 'none', for browsers without CSP level 2
                headers.XFrameOptions = "DENY";
                // Never tell another site which URL we came from (history filters sit in the URL)
                headers["Referrer-Policy"] = "no-referrer";
                headers["Permissions-Policy"] = PermissionsPolicy;
                // No window handle between our tab and another origin's (reverse tabnabbing, cross-window leaks)
                headers["Cross-Origin-Opener-Policy"] = "same-origin";
                // Only our own origin may load our responses as a resource (<img>, <script>)
                headers["Cross-Origin-Resource-Policy"] = "same-origin";
                return Task.CompletedTask;
            });
            await next(http);
        });

    // NEW (E7, H6): every browser feature denied, even to our own page; only Copy may write the clipboard
    // Only features Chromium knows: an unknown name is a console warning (Firefox ignores the header)
    private const string PermissionsPolicy =
        "accelerometer=(), autoplay=(), camera=(), clipboard-read=(), clipboard-write=(self), " +
        "display-capture=(), encrypted-media=(), fullscreen=(), geolocation=(), gyroscope=(), hid=(), " +
        "idle-detection=(), magnetometer=(), microphone=(), midi=(), payment=(), picture-in-picture=(), " +
        "publickey-credentials-get=(), screen-wake-lock=(), serial=(), usb=(), xr-spatial-tracking=()";
}