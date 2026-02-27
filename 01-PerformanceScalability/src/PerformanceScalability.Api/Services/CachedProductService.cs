using Microsoft.Extensions.Caching.Memory;
using PerformanceScalability.Api.Models;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// ValueTask + IMemoryCache: cache hit returns synchronously (ValueTask.FromResult),
/// cache miss returns async. Reduces Task allocation on hot path.
/// </summary>
public sealed class CachedProductService : ICachedProductService
{
    private readonly IProductService _productService;
    private readonly IMemoryCache _cache;

    public CachedProductService(IProductService productService, IMemoryCache cache)
    {
        _productService = productService;
        _cache = cache;
    }

    public async ValueTask<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        var key = $"product:{sku}";
        if (_cache.TryGetValue(key, out Product? cached))
            return cached;

        var product = await _productService.GetBySkuAsync(sku, cancellationToken).ConfigureAwait(false);
        if (product is not null)
            _cache.Set(key, product, TimeSpan.FromMinutes(5));

        return product;
    }
}
