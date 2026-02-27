using System.Buffers;
using System.Runtime.CompilerServices;
using PerformanceScalability.Api.Models;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// Parses pipe-delimited order lines: "SKU|Qty|Price" (e.g. "WIDGET-001|5|29.99").
/// Demonstrates Span/Memory for realistic parsing scenarios.
/// </summary>
public static class OrderLineParser
{
    private const char Separator = '|';

    /// <summary>LEGACY: Split + Parse. Allocates substrings per field.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static OrderLine[] ParseLegacy(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Array.Empty<OrderLine>();
        var lines = input.Split('\n');
        var result = new List<OrderLine>();
        foreach (var line in lines)
        {
            var parts = line.Trim().Split(Separator);
            if (parts.Length >= 3 && int.TryParse(parts[1], out var qty) && decimal.TryParse(parts[2], out var price))
                result.Add(new OrderLine(parts[0].Trim(), qty, price));
        }
        return result.ToArray();
    }

    /// <summary>OPTIMIZED: Span-based parsing. Fewer allocations, single pass.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static OrderLine[] ParseWithSpan(ReadOnlySpan<char> input)
    {
        if (input.IsEmpty) return Array.Empty<OrderLine>();
        var list = new List<OrderLine>();
        foreach (var line in input.EnumerateLines())
        {
            var trimmed = line.Trim();
            if (trimmed.IsEmpty) continue;
            var sep1 = trimmed.IndexOf(Separator);
            if (sep1 < 0) continue;
            var sep2 = trimmed.Slice(sep1 + 1).IndexOf(Separator);
            if (sep2 < 0) continue;
            var sku = trimmed.Slice(0, sep1).Trim();
            var qtySpan = trimmed.Slice(sep1 + 1, sep2).Trim();
            var priceSpan = trimmed.Slice(sep1 + 1 + sep2 + 1).Trim();
            if (int.TryParse(qtySpan, out var qty) && decimal.TryParse(priceSpan, out var price))
                list.Add(new OrderLine(sku.ToString(), qty, price));
        }
        return list.ToArray();
    }
}
