using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SecureApi.Authorization;
using SecureApi.Services;

namespace SecureApi.Endpoints;

public static class SecureEndpoints
{
    public static void MapSecureEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/reports")
            .WithTags("Reports (Secure)")
            .RequireAuthorization();

        group.MapGet("/", (IReportService reports) => Results.Ok(reports.GetAll()))
            .WithName("GetAllReports");

        group.MapGet("/{id:int}", (int id, IReportService reports) =>
        {
            var report = reports.GetById(id);
            return report is null ? Results.NotFound() : Results.Ok(report);
        })
        .WithName("GetReportById");

        group.MapGet("/search/safe", (string? q, IReportService reports) =>
        {
            var results = reports.SearchSafe(q ?? "");
            return Results.Ok(results);
        })
        .WithName("SearchReportsSafe");

        group.MapDelete("/{id:int}", async (int id, IReportService reports, ClaimsPrincipal user, IAuthorizationService auth) =>
        {
            var authResult = await auth.AuthorizeAsync(user, id, "CanManageReports");
            if (!authResult.Succeeded)
                return Results.Forbid();

            var report = reports.GetById(id);
            if (report is null) return Results.NotFound();
            return Results.Ok(new { message = $"Report {id} would be deleted (demo - no persistence)" });
        })
        .WithName("DeleteReport")
        .RequireAuthorization("CanManageReports");
    }
}
