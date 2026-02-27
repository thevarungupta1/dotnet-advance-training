using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Api.Endpoints;

/// <summary>Topic: Identifying bottlenecks - CPU vs I/O.</summary>
public static class BottleneckEndpoints
{
    public static void MapBottleneckEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/demo").WithTags("4. CPU vs I/O Bottlenecks");

        // CPU-bound: SHA256 iterations - profile to see high CPU
        g.MapGet("/cpu-bound", (int iterations) =>
        {
            var n = iterations is > 0 and <= 200_000 ? iterations : 50_000;
            var hash = CpuBoundService.ComputeHashWithIterations(n);
            return Results.Ok(new { iterations = n, hash });
        })
        .WithName("CpuBound");

        // I/O-bound: compare with /api/products/{sku} - profile to see wait time, low CPU
        g.MapGet("/io-bound", async (IProductService svc, CancellationToken ct) =>
        {
            var product = await svc.GetBySkuAsync("DEMO-SKU", ct).ConfigureAwait(false);
            return Results.Ok(product);
        })
        .WithName("IoBound");
    }
}
