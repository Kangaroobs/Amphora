using Api.Identity;
using Microsoft.AspNetCore.Identity;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public sealed record RegisterRequest(string Email, string Password);
    public sealed record LoginRequest(string Email, string Password);
    public sealed record AuthResponse(string AccessToken, DateTime ExpiresAtUtc);

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (RegisterRequest request, UserManager<ApplicationUser> userManager, JwtTokenService tokenService, AuthOptions authOptions) =>
        {
            // Same { errors } shape as the Identity failures below, which HttpAuthService already surfaces.
            if (!authOptions.AllowRegistration)
                return Results.Json(new { errors = new[] { "Registration is currently disabled." } }, statusCode: StatusCodes.Status403Forbidden);

            var user = new ApplicationUser { UserName = request.Email, Email = request.Email };
            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return Results.BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            var token = tokenService.IssueToken(user);
            return Results.Ok(new AuthResponse(token.AccessToken, token.ExpiresAtUtc));
        });

        group.MapPost("/login", async (LoginRequest request, UserManager<ApplicationUser> userManager, JwtTokenService tokenService) =>
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
                return Results.Unauthorized();

            var token = tokenService.IssueToken(user);
            return Results.Ok(new AuthResponse(token.AccessToken, token.ExpiresAtUtc));
        });

        return app;
    }
}
