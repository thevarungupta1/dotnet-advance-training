using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;

namespace PerformanceScalability.Benchmarks;

public static class Program
{
    public static void Main(string[] args) =>
        BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
}
