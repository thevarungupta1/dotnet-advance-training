using PerformanceScalability.Api.Models;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Api.Endpoints;

/// <summary>Topic: Async I/O best practices.</summary>
public static class AsyncEndpoints
{
    public static void MapAsyncEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/products").WithTags("1. Async I/O");

        // Fetch single product - simulates DB/external API call
        g.MapGet("/{sku}", async (string sku, IProductService svc, CancellationToken ct) =>
        {
            var product = await svc.GetBySkuAsync(sku, ct).ConfigureAwait(false);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        })
        .WithName("GetProduct")
        .Produces<Product>(200).Produces(404);

        // Fetch catalog - simulates I/O-bound list query
        g.MapGet("/catalog", async (IProductService svc, int count, CancellationToken ct) =>
        {
            var products = await svc.GetCatalogAsync(count > 0 ? count : 100, ct).ConfigureAwait(false);
            return Results.Ok(products);
        })
        .WithName("GetCatalog")
        .Produces<IReadOnlyList<Product>>(200);
    }
}
