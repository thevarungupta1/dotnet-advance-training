using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using PerformanceScalability.Api.Services;

namespace PerformanceScalability.Benchmarks;

/// <summary>Benchmarks for base64 decode using ArrayPool vs naive approach.</summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class Base64DecoderBenchmarks
{
    private string _base64 = "";

    [Params(100, 1000, 10000)]
    public int PayloadSize { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var bytes = new byte[PayloadSize];
        Random.Shared.NextBytes(bytes);
        _base64 = Convert.ToBase64String(bytes);
    }

    [Benchmark(Baseline = true)]
    public int NaiveDecode()
    {
        var bytes = Convert.FromBase64String(_base64);
        return bytes.Length;
    }

    [Benchmark]
    public (bool, int) ArrayPoolDecode() => Base64Decoder.DecodeToRentedBuffer(_base64);
}
