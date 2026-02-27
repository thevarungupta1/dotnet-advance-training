using PerformanceScalability.Api.Models;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// Async I/O best practices: async all the way, CancellationToken, ConfigureAwait.
/// Simulates database/external API calls.
/// </summary>
public sealed class ProductService : IProductService
{
    private static readonly string[] Categories = ["Electronics", "Clothing", "Home", "Sports", "Books"];
    private static readonly string[] ProductNames = ["Widget", "Gadget", "Gizmo", "Thingamajig", "Doohickey"];

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default)
    {
        await Task.Delay(15, cancellationToken).ConfigureAwait(false); // Simulate DB round-trip
        var id = Math.Abs(sku.GetHashCode()) % 10000;
        return new Product(id, sku.ToUpperInvariant(), $"{ProductNames[id % 5]}-{sku}", 9.99m + (id % 100), Categories[id % 5]);
    }

    public async Task<IReadOnlyList<Product>> GetCatalogAsync(int count = 50, CancellationToken cancellationToken = default)
    {
        await Task.Delay(20, cancellationToken).ConfigureAwait(false); // Simulate I/O
        var products = new List<Product>(count);
        for (var i = 0; i < count; i++)
            products.Add(new Product(i, $"SKU-{i:D5}", $"{ProductNames[i % 5]} #{i}", 10m + i, Categories[i % 5]));
        return products;
    }
}
