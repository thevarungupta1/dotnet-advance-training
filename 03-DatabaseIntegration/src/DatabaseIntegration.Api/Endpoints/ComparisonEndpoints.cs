using System.Diagnostics;
using DatabaseIntegration.Api.Repositories;

namespace DatabaseIntegration.Api.Endpoints;

/// <summary>
/// Compare EF Core vs Dapper performance for the same operations.
/// Hands-on: Run multiple times, observe timing differences.
/// </summary>
public static class ComparisonEndpoints
{
    public static void MapComparisonEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/compare").WithTags("Comparison");

        g.MapGet("/ef-vs-dapper", async (EfProductRepository efRepo, DapperProductRepository dapperRepo, CancellationToken ct) =>
        {
            var sw = Stopwatch.StartNew();
            var efResults = await efRepo.GetAllAsync(ct);
            var efMs = sw.ElapsedMilliseconds;

            sw.Restart();
            var dapperResults = await dapperRepo.GetAllAsync(ct);
            var dapperMs = sw.ElapsedMilliseconds;

            return Results.Ok(new
            {
                ef = new { count = efResults.Count, elapsedMs = efMs },
                dapper = new { count = dapperResults.Count, elapsedMs = dapperMs },
                note = "Run multiple times; Dapper often faster for simple reads due to no change tracking"
            });
        }).WithName("CompareEfVsDapper");
    }
}
