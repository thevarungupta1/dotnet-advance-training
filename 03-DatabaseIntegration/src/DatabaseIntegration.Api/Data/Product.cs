using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DatabaseIntegration.Api.Data;

/// <summary>
/// Product entity for EF Core and Dapper demos.
/// RowVersion enables optimistic concurrency.
/// </summary>
public class Product
{
    public int Id { get; set; }
    [MaxLength(200)]
    public required string Name { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    [MaxLength(100)]
    public string Category { get; set; } = "General";
    public int Stock { get; set; }

    /// <summary>For optimistic concurrency — increment on update. Works with SQLite, SQL Server, PostgreSQL.</summary>
    public int Version { get; set; }
}
