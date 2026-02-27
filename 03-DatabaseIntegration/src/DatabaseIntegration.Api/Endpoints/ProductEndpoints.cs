using System.Diagnostics;
using DatabaseIntegration.Api.Data;
using DatabaseIntegration.Api.Repositories;
using DatabaseIntegration.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace DatabaseIntegration.Api.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api/products").WithTags("Products");

        // ----- EF Core -----
        g.MapGet("/ef", async (EfProductRepository repo, CancellationToken ct) =>
        {
            var products = await repo.GetAllAsync(ct);
            return Results.Ok(products);
        }).WithName("GetAllEf");

        g.MapGet("/ef/{id:int}", async (int id, EfProductRepository repo, CancellationToken ct) =>
        {
            var product = await repo.GetByIdAsync(id, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        }).WithName("GetByIdEf");

        // ----- Dapper -----
        g.MapGet("/dapper", async (DapperProductRepository repo, CancellationToken ct) =>
        {
            var products = await repo.GetAllAsync(ct);
            return Results.Ok(products);
        }).WithName("GetAllDapper");

        g.MapGet("/dapper/{id:int}", async (int id, DapperProductRepository repo, CancellationToken ct) =>
        {
            var product = await repo.GetByIdAsync(id, ct);
            return product is null ? Results.NotFound() : Results.Ok(product);
        }).WithName("GetByIdDapper");

        // ----- Cached (Redis or memory fallback) -----
        g.MapGet("/cached/{id:int}", async (int id, EfProductRepository repo, IRedisCacheService cache, CancellationToken ct) =>
        {
            var key = $"product:{id}";
            var cached = await cache.GetAsync<Product>(key, ct);
            if (cached is not null)
                return Results.Ok(new { source = "cache", product = cached });

            var product = await repo.GetByIdAsync(id, ct);
            if (product is null) return Results.NotFound();

            await cache.SetAsync(key, product, TimeSpan.FromMinutes(5), ct);
            return Results.Ok(new { source = "database", product });
        }).WithName("GetByIdCached");

        // ----- Add (EF) -----
        g.MapPost("/", async (ProductCreateRequest req, EfProductRepository repo, CancellationToken ct) =>
        {
            var product = new Product
            {
                Name = req.Name,
                Price = req.Price,
                Category = req.Category ?? "General",
                Stock = req.Stock
            };
            var added = await repo.AddAsync(product, ct);
            return Results.Created($"/api/products/ef/{added.Id}", added);
        }).WithName("AddProduct");

        // ----- Update (optimistic concurrency) -----
        g.MapPut("/{id:int}", async (int id, ProductUpdateRequest req, EfProductRepository repo, CancellationToken ct) =>
        {
            var product = await repo.GetByIdAsync(id, ct);
            if (product is null) return Results.NotFound();

            product.Name = req.Name;
            product.Price = req.Price;
            product.Category = req.Category ?? product.Category;
            product.Stock = req.Stock;
            // product.Version already set from GetById — used for optimistic concurrency

            var updated = await repo.UpdateAsync(product, ct);
            return updated ? Results.Ok(product) : Results.Conflict(new { message = "Concurrent update detected" });
        }).WithName("UpdateProduct");
    }
}

public record ProductCreateRequest(string Name, decimal Price, string? Category, int Stock);
public record ProductUpdateRequest(string Name, decimal Price, string? Category, int Stock);
