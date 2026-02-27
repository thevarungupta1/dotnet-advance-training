using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace PerformanceScalability.Api.Services;

/// <summary>
/// CPU-bound work for profiling: demonstrates high CPU usage vs I/O-bound endpoints.
/// Use with dotnet-counters / dotnet-trace to compare CPU vs I/O bottlenecks.
/// </summary>
public static class CpuBoundService
{
    /// <summary>CPU-intensive: many SHA256 iterations. Profile to see CPU spike.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static string ComputeHashWithIterations(int iterations = 50_000)
    {
        var data = new byte[64];
        Random.Shared.NextBytes(data);
        var hash = data;
        for (var i = 0; i < iterations; i++)
            hash = SHA256.HashData(hash);
        return Convert.ToHexString(hash.AsSpan(0, 8));
    }
}
