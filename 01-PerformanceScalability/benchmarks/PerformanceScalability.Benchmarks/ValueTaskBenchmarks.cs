using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace PerformanceScalability.Benchmarks;

/// <summary>
/// ValueTask vs Task: when the result is often already available (e.g. cached),
/// ValueTask avoids heap allocation for the Task.
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net80)]
public class ValueTaskBenchmarks
{
    private const string CachedResult = "cached";

    [Benchmark(Baseline = true)]
    public async Task<string> TaskFromResult()
    {
        return await Task.FromResult(CachedResult);
    }

    [Benchmark]
    public async ValueTask<string> ValueTaskFromResult()
    {
        return await ValueTask.FromResult(CachedResult);
    }
}
