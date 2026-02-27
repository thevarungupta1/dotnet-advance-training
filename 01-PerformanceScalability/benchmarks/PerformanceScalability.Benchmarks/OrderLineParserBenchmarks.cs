using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Benchmarks;

/// <summary>Benchmarks for realistic order line parsing: "SKU|Qty|Price" per line.</summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class OrderLineParserBenchmarks
{
    private string _input = "";

    [Params(5, 20, 50)]
    public int LineCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var lines = new List<string>(LineCount);
        for (var i = 0; i < LineCount; i++)
            lines.Add($"SKU-{i:D5}|{i + 1}|{10.99m + i}");
        _input = string.Join("\n", lines);
    }

    [Benchmark(Baseline = true)]
    public object ParseLegacy() => OrderLineParser.ParseLegacy(_input);

    [Benchmark]
    public object ParseWithSpan() => OrderLineParser.ParseWithSpan(_input.AsSpan());
}
