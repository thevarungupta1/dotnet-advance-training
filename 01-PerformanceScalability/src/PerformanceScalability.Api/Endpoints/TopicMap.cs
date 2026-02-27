namespace PerformanceScalability.Api.Endpoints;

/// <summary>
/// Session 5 topic-to-endpoint map. Use this to find examples for each topic.
/// </summary>
public static class TopicMap
{
    /// <summary>Async I/O best practices: CancellationToken, ConfigureAwait, async all the way.</summary>
    public const string AsyncIo = "/api/products/{sku}, /api/products/catalog";

    /// <summary>Memory allocation patterns: avoid substrings, use Span/Memory, ArrayPool.</summary>
    public const string MemoryAllocation = "/api/orders/parse/legacy vs /api/orders/parse/optimized, /api/decode";

    /// <summary>Span, Memory, ValueTask usage.</summary>
    public const string SpanMemoryValueTask = "/api/orders/parse/optimized, /api/decode, /api/products/cached/{sku}";

    /// <summary>Caching strategies: IMemoryCache, GetOrCreateAsync, response caching.</summary>
    public const string Caching = "/api/products/cached/{sku}, /api/products/catalog/cached";

    /// <summary>Response compression: Brotli/Gzip. Large payloads compress well.</summary>
    public const string Compression = "/api/products/catalog (returns 100 items - check Content-Encoding)";

    /// <summary>HTTP/3: Kestrel configured for HTTP/1.1, HTTP/2, HTTP/3 (where supported).</summary>
    public const string Http3 = "Configured in Program.cs - use HTTPS on 5001";

    /// <summary>Identifying bottlenecks: CPU-bound vs I/O-bound.</summary>
    public const string Bottlenecks = "/api/demo/cpu-bound (CPU) vs /api/products/{sku} (I/O)";
}
