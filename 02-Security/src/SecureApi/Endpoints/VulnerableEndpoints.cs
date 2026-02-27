using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc;
using SecureApi.Models;
using SecureApi.Services;

namespace SecureApi.Endpoints;

/// <summary>
/// Intentionally vulnerable endpoints for security training.
/// Fix these as part of the hands-on exercise.
/// </summary>
public static class VulnerableEndpoints
{
    public static void MapVulnerableEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/vulnerable")
            .WithTags("Vulnerable (Fix in Exercise)")
            .WithOpenApi();

        // ----- 1. SQL INJECTION (simulated) -----
        // VULNERABLE: Builds filter from raw input - in real SQL this would be dangerous
        group.MapGet("/search", (string? q, IReportService reports) =>
        {
            var filter = $"Title LIKE '%{q ?? ""}%' OR Content LIKE '%{q ?? ""}%'";
            // In real scenario: "SELECT * FROM Reports WHERE " + filter;  // DANGEROUS!
            var results = reports.Search(q ?? "");
            return Results.Ok(new { filterUsed = filter, results });
        })
        .WithName("SearchVulnerable")
        .WithDescription("VULNERABLE: SQL Injection - raw input in filter. Try q='; DROP TABLE--");

        // SAFE version for comparison
        group.MapGet("/search/safe", (string? q, IReportService reports) =>
        {
            var results = reports.SearchSafe(q ?? "");
            return Results.Ok(results);
        })
        .WithName("SearchSafe");

        // ----- 2. XSS (Cross-Site Scripting) -----
        // VULNERABLE: Returns raw user input - could be rendered as HTML/JS
        group.MapGet("/display", (string? text) =>
        {
            var content = text ?? "No input";
            return Results.Ok(new { rawOutput = content, warning = "VULNERABLE: This could execute scripts if rendered in HTML" });
        })
        .WithName("DisplayVulnerable")
        .WithDescription("VULNERABLE: XSS - raw output. Try text=<script>alert(1)</script>");

        // SAFE: Encoded output
        group.MapGet("/display/safe", (string? text, HtmlEncoder encoder) =>
        {
            var encoded = encoder.Encode(text ?? "No input");
            return Results.Ok(new { encodedOutput = encoded });
        })
        .WithName("DisplaySafe");

        // ----- 3. BROKEN AUTHENTICATION -----
        // VULNERABLE: Weak validation - accepts any non-empty password for demo users
        // No rate limiting, no password complexity, credentials in code
        group.MapPost("/login", (
            [FromBody] LoginRequest request,
            IJwtService jwt,
            IAuthService auth) =>
        {
            if (string.IsNullOrEmpty(request.Username))
                return Results.BadRequest("Username required");

            // VULNERABLE: No minimum password length, no rate limit
            var (success, userId, role) = auth.ValidateCredentials(request.Username, request.Password ?? "");
            if (!success)
                return Results.Unauthorized();

            var token = jwt.GenerateToken(request.Username, role!, userId!);
            return Results.Ok(new LoginResponse(token, request.Username, role!, DateTime.UtcNow.AddMinutes(60)));
        })
        .WithName("LoginVulnerable")
        .WithDescription("VULNERABLE: Broken Auth - weak validation, no rate limiting")
        .AllowAnonymous();

        // ----- 4. CSRF (conceptual) -----
        // For API-only scenarios, CSRF is less common (no cookies for auth).
        // When using cookie auth, use anti-forgery tokens.
        group.MapGet("/csrf-info", () => Results.Ok(new
        {
            message = "CSRF protection: Use anti-forgery tokens for form posts, SameSite cookies, validate Origin/Referer",
            whenNeeded = "Cookie-based auth, state-changing GET requests"
        }))
        .WithName("CsrfInfo");
    }
}
