using PerformanceScalability.Api.Models;

namespace PerformanceScalability.Api.Services;

/// <summary>Async I/O: simulates fetching products from database/external API.</summary>
public interface IProductService
{
    Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Product>> GetCatalogAsync(int count = 50, CancellationToken cancellationToken = default);
}
