using PerformanceScalability.Api.Models;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Api.Endpoints;

/// <summary>Topic: Span, Memory, ValueTask - allocation optimization.</summary>
public static class SpanMemoryEndpoints
{
    public static void MapSpanMemoryEndpoints(this IEndpointRouteBuilder routes)
    {
        var g = routes.MapGroup("/api").WithTags("3. Span & Memory");

        // Order line parsing: "SKU|Qty|Price" per line - LEGACY (high allocation)
        g.MapGet("/orders/parse/legacy", (string lines) =>
        {
            var parsed = OrderLineParser.ParseLegacy(lines ?? "");
            return Results.Ok(new { count = parsed.Length, items = parsed });
        })
        .WithName("ParseOrderLinesLegacy");

        g.MapPost("/orders/parse/legacy", (OrderParseRequest req) =>
        {
            var parsed = OrderLineParser.ParseLegacy(req.Lines ?? "");
            return Results.Ok(new { count = parsed.Length, items = parsed });
        })
        .WithName("ParseOrderLinesLegacyPost");

        // Order line parsing - OPTIMIZED (Span-based)
        g.MapGet("/orders/parse/optimized", (string lines) =>
        {
            var parsed = OrderLineParser.ParseWithSpan((lines ?? "").AsSpan());
            return Results.Ok(new { count = parsed.Length, items = parsed });
        })
        .WithName("ParseOrderLinesOptimized");

        g.MapPost("/orders/parse/optimized", (OrderParseRequest req) =>
        {
            var parsed = OrderLineParser.ParseWithSpan((req.Lines ?? "").AsSpan());
            return Results.Ok(new { count = parsed.Length, items = parsed });
        })
        .WithName("ParseOrderLinesOptimizedPost");

        // Base64 decode with ArrayPool (e.g. image/document payloads)
        g.MapGet("/decode", (string base64) =>
        {
            var (success, length) = Base64Decoder.DecodeToRentedBuffer(base64 ?? "");
            return Results.Ok(new { success, decodedBytes = length });
        })
        .WithName("DecodeBase64");

        // Simple token parsing (hands-on exercise) - legacy vs Span
        g.MapGet("/tokens/legacy/{tokens}", (string tokens) =>
        {
            var items = TokenParserService.ParseLegacy(tokens);
            return Results.Ok(new { count = items.Length, items });
        })
        .WithName("ParseTokensLegacy");

        g.MapGet("/tokens/optimized/{tokens}", (string tokens) =>
        {
            var items = TokenParserService.ParseWithSpan(tokens);
            return Results.Ok(new { count = items.Length, items });
        })
        .WithName("ParseTokensOptimized");
    }
}

public record OrderParseRequest(string Lines);
