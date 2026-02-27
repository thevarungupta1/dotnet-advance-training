using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Benchmarks;

/// <summary>
/// Validates improvements from Span/Memory optimization (Session 5 hands-on).
/// Run: dotnet run -c Release --project benchmarks/PerformanceScalability.Benchmarks
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class TokenParserBenchmarks
{
    private string _tokens = "alpha|beta|gamma|delta|epsilon|zeta|eta|theta";

    [Params(3, 8, 20)]
    public int TokenCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var parts = new List<string>(TokenCount);
        for (var i = 0; i < TokenCount; i++)
            parts.Add($"token_{i}");
        _tokens = string.Join("|", parts);
    }

    [Benchmark(Baseline = true)]
    public string[] ParseLegacy() => TokenParserService.ParseLegacy(_tokens);

    [Benchmark]
    public string[] ParseWithSpan() => TokenParserService.ParseWithSpan(_tokens);
}
