using PerformanceScalability.Api.Models;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// ValueTask: cache hit returns synchronously (ValueTask.FromResult), cache miss returns async.
/// Reduces Task allocation on hot path.
/// </summary>
public interface ICachedProductService
{
    ValueTask<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
}
