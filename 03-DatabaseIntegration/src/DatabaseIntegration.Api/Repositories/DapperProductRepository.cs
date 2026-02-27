using System.Data;
using Dapper;
using DatabaseIntegration.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DatabaseIntegration.Api.Repositories;

/// <summary>
/// Dapper implementation — raw SQL, minimal overhead, no change tracking.
/// Uses same connection as EF DbContext for consistency.
/// </summary>
public class DapperProductRepository : IProductRepository
{
    private readonly IDbConnection _connection;

    public DapperProductRepository(AppDbContext context)
    {
        _connection = context.Database.GetDbConnection();
        if (_connection.State != ConnectionState.Open)
            _connection.Open();
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        var cmd = new CommandDefinition(
            "SELECT Id, Name, Price, Category, Stock, Version FROM Products ORDER BY Id",
            cancellationToken: ct);
        var list = await _connection.QueryAsync<Product>(cmd);
        return list.ToList();
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var cmd = new CommandDefinition(
            "SELECT Id, Name, Price, Category, Stock, Version FROM Products WHERE Id = @Id",
            new { Id = id },
            cancellationToken: ct);
        return await _connection.QueryFirstOrDefaultAsync<Product>(cmd);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        var cmd = new CommandDefinition(
            "INSERT INTO Products (Name, Price, Category, Stock, Version) VALUES (@Name, @Price, @Category, @Stock, 0); SELECT last_insert_rowid();",
            new { product.Name, product.Price, product.Category, product.Stock },
            cancellationToken: ct);
        var id = await _connection.ExecuteScalarAsync<long>(cmd);
        product.Id = (int)id;
        product.Version = 0;
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        var cmd = new CommandDefinition(
            "UPDATE Products SET Name = @Name, Price = @Price, Category = @Category, Stock = @Stock, Version = Version + 1 WHERE Id = @Id AND Version = @Version",
            new { product.Id, product.Name, product.Price, product.Category, product.Stock, product.Version },
            cancellationToken: ct);
        var rows = await _connection.ExecuteAsync(cmd);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var cmd = new CommandDefinition("DELETE FROM Products WHERE Id = @Id", new { Id = id }, cancellationToken: ct);
        var rows = await _connection.ExecuteAsync(cmd);
        return rows > 0;
    }
}
