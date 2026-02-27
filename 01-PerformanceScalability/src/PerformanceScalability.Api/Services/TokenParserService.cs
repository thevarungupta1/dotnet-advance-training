using System.Buffers;
using System.Runtime.CompilerServices;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// Demonstrates allocation patterns: legacy (substring allocations) vs Span/Memory (minimal allocations).
/// Used by API endpoints and by BenchmarkDotNet for validation.
/// </summary>
public static class TokenParserService
{
    private const char Separator = '|';

    /// <summary>
    /// LEGACY: Parses "a|b|c" into string[]. Allocates a new string per token (high allocation).
    /// Use this as the "before" when profiling and benchmarking.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ParseLegacy(string input)
    {
        if (string.IsNullOrEmpty(input))
            return Array.Empty<string>();

        var parts = input.Split(Separator);
        var result = new string[parts.Length];
        for (var i = 0; i < parts.Length; i++)
            result[i] = parts[i].Trim();
        return result;
    }

    /// <summary>
    /// OPTIMIZED: Parses using Span&lt;char&gt;. Only allocates the final string[] and one string per token;
    /// avoids intermediate substring allocations. Use ArrayPool for the buffer to reduce GC pressure.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string[] ParseWithSpan(ReadOnlySpan<char> input)
    {
        if (input.IsEmpty)
            return Array.Empty<string>();

        // Count segments to allocate array once
        var count = 1;
        foreach (var c in input)
            if (c == Separator) count++;

        var result = new string[count];
        var index = 0;
        while (true)
        {
            var next = input.IndexOf(Separator);
            if (next < 0)
            {
                result[index++] = input.Trim().ToString();
                break;
            }
            var segment = input.Slice(0, next).Trim();
            result[index++] = segment.ToString();
            input = input.Slice(next + 1);
        }
        return result;
    }

    /// <summary>
    /// Decode base64 to bytes without allocating a new byte[] when possible (using shared buffer).
    /// Returns (success, decodedLength). Demonstrates Memory/Span for byte operations.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static (bool success, int decodedLength) DecodeBase64ToSpan(string base64)
    {
        if (string.IsNullOrEmpty(base64))
            return (false, 0);
        try
        {
            var maxDecodedLength = (base64.Length * 3 + 3) / 4; // Max bytes for base64 decoded output
            var buffer = ArrayPool<byte>.Shared.Rent(maxDecodedLength);
            try
            {
                if (!Convert.TryFromBase64Chars(base64.AsSpan(), buffer, out var bytesWritten))
                    return (false, 0);
                return (true, bytesWritten);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }
        catch
        {
            return (false, 0);
        }
    }
}
