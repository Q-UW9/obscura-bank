using System.Security.Claims;
using Obscura.Api.Data;
using Obscura.Api.Security;
using Obscura.Api.Sessions;

namespace Obscura.Api.Auth;

public static class AuthEndpoints
{
    // Extension method:
    // lets Program.cs write app.MapAuthEndpoints()
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");
        group.MapPost("/register", RegisterAsync);
        group.MapPost("/login", LoginAsync);
        group.MapPost("/logout", LogoutAsync);

        // The current user
        // Anonymous requests get 401 from the authorization middleware
        app.MapGet("/api/me", GetMeAsync).RequireAuthorization();

        return group;
    }

    // 201 on success (no Location, no id)
    // 400 on validation errors
    // 409 when the email is taken
    private static async Task<IResult> RegisterAsync(
        RegisterRequest request, PasswordHasher hasher, UserRepository users
    )
    {
        // CHANGED (E6): typed value - nothing below touches the raw request
        if (!RegisterValidator.TryValidate(request, out var registration, out var errors))
            return Results.ValidationProblem(errors);

        var hash = hasher.Hash(registration.Password);

        var id = await users.CreateAsync(registration.Email, hash);
        if (id is null)
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "This email is already registered."
            );

        return Results.StatusCode(StatusCodes.Status201Created);
    }

    // 204 on success (E2 will create the session here)
    // 401 on every failure
    // + SessionStore and HttpContext -> read the incoming cookie and set the new one
    private static async Task<IResult> LoginAsync(
        LoginRequest request, PasswordHasher hasher, UserRepository users,
        SessionStore sessions, HttpContext http)
    {
        var failure = Results.Problem(
            statusCode: StatusCodes.Status401Unauthorized,
            title: "Wrong email or password."
        );

        // CHANGED (E6): typed value - nothing below touches the raw request
        if (!LoginValidator.TryValidate(request, out var login))
            return failure;

        var user = await users.FindByEmailAsync(login.Email);

        // Unknown email:
        // verify agains the dummy hash anyways, so both paths cost one
        // Argon2id run
        var passwordOk = hasher.Verify(login.Password, user?.PasswordHash ?? hasher.DummyHash);
        if (user is null || !passwordOk)
            return failure;

        // Only after a successful Verify:
        // the one moment plaintext is here to rehash
        if (hasher.NeedsRehash(user.PasswordHash))
            await users.UpdatePasswordHashAsync(user.Id, hasher.Hash(login.Password));

        // Fixation
        // A session that existed before this login (planted or left over) is ended,
        // never reused
        // CHANGED (E6, D7): only with exactly one cookie - with two, nobody knows which is "the old one"
        if (SessionToken.TryHash(SessionCookie.ReadSingle(http.Request)) is { } oldHash)
            await sessions.DeleteAsync(oldHash);

        // A brand-new session
        // The cookie carries the token, the database only its hash
        var token = await sessions.CreateAsync(user.Id);
        SessionCookie.Set(http.Response, token);

        return Results.NoContent();
    }

    private static async Task<IResult> GetMeAsync(ClaimsPrincipal user, UserRepository users)
    {
        var profile = await users.FindProfileAsync(user.GetUserId());
        return profile is null ? Results.Unauthorized() : Results.Ok(profile);
    }

    // Ends the session on the server first, then removes the cookie.
    // Always 204, even without a session, so a logout after the session has already
    // expired still clears the browser's cookie.
    private static async Task<IResult> LogoutAsync(HttpContext http, SessionStore sessions)
    {
        // CHANGED (E6, D7): two cookies revoke nothing; the cookie is still cleared below
        if (SessionToken.TryHash(SessionCookie.ReadSingle(http.Request)) is { } tokenHash)
            await sessions.DeleteAsync(tokenHash);

        SessionCookie.Expire(http.Response);
        return Results.NoContent();
    }
}