// Port of d3-quadtree/test/benchmark.js (a manual benchmark script upstream, not a vitest `it` case).
// Ported as a single test that runs the same workload and reports timings; it asserts only that the tree stays
// consistent (size unchanged after the remove/add update loop).
using System.Diagnostics;
using Xunit.Abstractions;

namespace D3Net.Tests;

public class QuadtreeBenchmark(ITestOutputHelper output)
{
    [Fact]
    [Trait("Category", "Benchmark")]
    public void Benchmark()
    {
        const int n = 1000000;
        var points1 = new double[n][];
        var points2 = new double[n][];
        var random = System.Random.Shared;

        for (int j = 0; j < n; ++j)
        {
            points1[j] = [random.NextDouble() * 99, random.NextDouble() * 99];
        }

        for (int j = 0; j < n; ++j)
        {
            points2[j] = [points1[j][0] + random.NextDouble(), points1[j][1] + random.NextDouble()];
        }

        void time(string message, Action run)
        {
            var sw = Stopwatch.StartNew();
            run();
            output.WriteLine($"{message} {sw.ElapsedMilliseconds}");
        }

        Quadtree<double[]> root = null!;

        time("create", () =>
        {
            root = D3.Quadtree().Extent([[0, 0], [100, 100]]).AddAll(points1);
        });

        time("iterate", () =>
        {
            root.Visit((_, _, _, _, _) => { });
        });

        time("update", () =>
        {
            for (int j = 0; j < n; ++j)
            {
                root.Remove(points1[j]);
                root.Add(points2[j]);
            }
        });

        Assert.Equal(n, root.Size());
    }
}
