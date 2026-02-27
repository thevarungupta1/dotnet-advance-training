using System.IO.Compression;
using Microsoft.AspNetCore.ResponseCompression;
using PerformanceScalability.Api.Endpoints;
using PerformanceScalability.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- 2. Caching -----
builder.Services.AddMemoryCache(o => { o.SizeLimit = 1024; o.CompactionPercentage = 0.25; });
builder.Services.AddResponseCaching();

// ----- Response compression (Brotli/Gzip) - large payloads benefit -----
builder.Services.AddResponseCompression(o =>
{
    o.EnableForHttps = true;
    o.Providers.Add<BrotliCompressionProvider>();
    o.Providers.Add<GzipCompressionProvider>();
});
builder.Services.Configure<BrotliCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(o => o.Level = CompressionLevel.Fastest);

// ----- Services -----
builder.Services.AddSingleton<IProductService, ProductService>();
builder.Services.AddSingleton<ICachedProductService, CachedProductService>();

// ----- Kestrel: HTTP/2, HTTP/3 (HTTPS) -----
builder.WebHost.ConfigureKestrel(o =>
{
    o.ListenAnyIP(5000);
    o.ListenAnyIP(5001, listen => listen.UseHttps());
});

var app = builder.Build();

app.UseResponseCompression();
app.UseResponseCaching();

// Map endpoints by topic
app.MapAsyncEndpoints();
app.MapCachingEndpoints();
app.MapSpanMemoryEndpoints();
app.MapBottleneckEndpoints();

app.MapGet("/", () => new
{
    message = "Session 5: Performance & Scalability API",
    topics = new
    {
        asyncIo = "GET /api/products/{sku}, /api/products/catalog",
        caching = "GET /api/products/cached/{sku}, /api/products/catalog/cached",
        spanMemory = "POST /api/orders/parse/legacy, /api/orders/parse/optimized, GET /api/decode?base64=..., GET /api/tokens/legacy|optimized/{tokens}",
        cpuVsIo = "GET /api/demo/cpu-bound?iterations=50000, /api/demo/io-bound"
    }
});

app.Run();
