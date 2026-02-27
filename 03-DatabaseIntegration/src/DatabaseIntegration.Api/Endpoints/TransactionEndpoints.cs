using DatabaseIntegration.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace DatabaseIntegration.Api.Endpoints;

/// <summary>
/// Demonstrates transactions and atomic operations.
/// Transfer "stock" between two products in a single transaction.
/// </summary>
public static class TransactionEndpoints
{
    public static void MapTransactionEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/transactions").WithTags("Transactions");

        g.MapPost("/transfer", async (TransferRequest req, AppDbContext db, CancellationToken ct) =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            try
            {
                var from = await db.Products.FindAsync([req.FromProductId], ct);
                var to = await db.Products.FindAsync([req.ToProductId], ct);

                if (from is null || to is null)
                    return Results.NotFound(new { message = "Product not found" });

                if (from.Stock < req.Quantity)
                    return Results.BadRequest(new { message = "Insufficient stock" });

                from.Stock -= req.Quantity;
                to.Stock += req.Quantity;

                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return Results.Ok(new
                {
                    fromProductId = req.FromProductId,
                    toProductId = req.ToProductId,
                    quantity = req.Quantity,
                    fromStock = from.Stock,
                    toStock = to.Stock
                });
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }).WithName("TransferStock");
    }
}

public record TransferRequest(int FromProductId, int ToProductId, int Quantity);
