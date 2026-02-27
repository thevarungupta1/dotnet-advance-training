namespace PerformanceScalability.Api.Models;

/// <summary>Product model for async I/O and caching examples.</summary>
public record Product(int Id, string Sku, string Name, decimal Price, string Category);
