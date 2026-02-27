using DatabaseIntegration.Api.Data;
using DatabaseIntegration.Api.Endpoints;
using DatabaseIntegration.Api.Repositories;
using DatabaseIntegration.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ----- Database: SQLite by default (change to SqlServer/PostgreSQL via config) -----
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=app.db";

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
    switch (provider.ToLowerInvariant())
    {
        case "sqlserver":
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer"));
            break;
        case "postgres":
        case "postgresql":
            options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
            break;
        default:
            options.UseSqlite(connectionString);
            break;
    }
});

// ----- Repositories (both EF and Dapper for comparison) -----
builder.Services.AddScoped<EfProductRepository>();
builder.Services.AddScoped<DapperProductRepository>();

// ----- Redis cache (falls back to memory when Redis unavailable) -----
var redisConfig = builder.Configuration["Redis:Configuration"];
if (!string.IsNullOrEmpty(redisConfig))
{
    builder.Services.AddStackExchangeRedisCache(o =>
    {
        o.Configuration = redisConfig;
        o.InstanceName = builder.Configuration["Redis:InstanceName"] ?? "DatabaseIntegration:";
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();

// ----- Swagger -----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new() { Title = "Database Integration API", Version = "v1" }));

var app = builder.Build();

// ----- Ensure DB exists and seed -----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (!await db.Products.AnyAsync())
    {
        db.Products.AddRange(
            new Product { Name = "Widget A", Price = 9.99m, Category = "Electronics", Stock = 100 },
            new Product { Name = "Gadget B", Price = 19.99m, Category = "Home", Stock = 50 },
            new Product { Name = "Gizmo C", Price = 29.99m, Category = "Sports", Stock = 25 });
        await db.SaveChangesAsync();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapProductEndpoints();
app.MapComparisonEndpoints();
app.MapTransactionEndpoints();

app.MapGet("/", () => new
{
    message = "Session 7: Database Integration – SQL & NoSQL",
    endpoints = new
    {
        ef = "GET /api/products/ef - EF Core",
        dapper = "GET /api/products/dapper - Dapper",
        cached = "GET /api/products/cached/{id} - Redis/memory cache",
        compare = "GET /api/compare/ef-vs-dapper - Performance comparison",
        transfer = "POST /api/transactions/transfer - Transaction demo",
        swagger = "/swagger"
    }
});

app.Run();
