using DatabaseIntegration.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DatabaseIntegration.Api.Repositories;

/// <summary>
/// EF Core implementation — change tracking, LINQ, migrations.
/// Use AsNoTracking for read-only queries (performance).
/// </summary>
public class EfProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public EfProductRepository(AppDbContext context) => _context = context;

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(ct);
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
        return product;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        var existing = await _context.Products.FindAsync([product.Id], ct);
        if (existing is null) return false;

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Category = product.Category;
        existing.Stock = product.Stock;
        existing.Version++; // Increment for next update

        // Tell EF the original Version (client's value) for WHERE clause in optimistic concurrency
        _context.Entry(existing).Property(p => p.Version).OriginalValue = product.Version;

        try
        {
            await _context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            return false; // Concurrent update detected
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await _context.Products.FindAsync([id], ct);
        if (product is null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);
        return true;
    }
}
