using Microsoft.Extensions.Caching.Memory;
using PerformanceScalability.Api.Models;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Api.Endpoints;

/// <summary>Topic: Caching strategies (IMemoryCache, GetOrCreateAsync).</summary>
public static class CachingEndpoints
{
    public static void MapCachingEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/products").WithTags("2. Caching");

        // ValueTask + cache: cache hit = sync return, cache miss = async
        g.MapGet("/cached/{sku}", async (string sku, ICachedProductService svc, CancellationToken ct) =>
        {
            var product = await svc.GetBySkuAsync(sku, ct);
            return product is not null ? Results.Ok(product) : Results.NotFound();
        })
        .WithName("GetProductCached")
        .Produces<Product>(200).Produces(404);

        // GetOrCreateAsync pattern - cache expensive catalog query
        g.MapGet("/catalog/cached", async (IProductService svc, IMemoryCache cache, int count, CancellationToken ct) =>
        {
            var key = $"catalog:{count}";
            var products = await cache.GetOrCreateAsync(key, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2);
                entry.Size = 1;
                return await svc.GetCatalogAsync(count > 0 ? count : 100, ct).ConfigureAwait(false);
            });
            return Results.Ok(products);
        })
        .WithName("GetCatalogCached")
        .Produces<IReadOnlyList<Product>>(200);
    }
}
