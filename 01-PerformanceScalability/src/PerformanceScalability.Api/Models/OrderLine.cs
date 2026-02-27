namespace PerformanceScalability.Api.Models;

/// <summary>Parsed order line: SKU|Quantity|UnitPrice (e.g. "WIDGET-001|5|29.99").</summary>
public record OrderLine(string Sku, int Quantity, decimal UnitPrice);
