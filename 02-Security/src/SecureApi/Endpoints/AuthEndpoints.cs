using Microsoft.AspNetCore.Mvc;
using SecureApi.Models;
using SecureApi.Services;

namespace SecureApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost("/login", (
            [FromBody] LoginRequest request,
            IJwtService jwt,
            IAuthService auth) =>
        {
            var (success, userId, role) = auth.ValidateCredentials(request.Username, request.Password);
            if (!success)
                return Results.Unauthorized();

            var token = jwt.GenerateToken(request.Username, role!, userId!);
            var expiry = DateTime.UtcNow.AddMinutes(60);
            return Results.Ok(new LoginResponse(token, request.Username, role!, expiry));
        })
        .WithName("Login")
        .WithOpenApi()
        .AllowAnonymous();
    }
}
