// Port of d3-random/test/lcg-test.js
using static D3Net.Tests.RandomAsserts;

namespace D3Net.Tests;

public class RandomLcgTest
{
    // it("lcg is the expected deterministic PRNG")
    [Fact]
    public void LcgIsTheExpectedDeterministicPrng()
    {
        const double R1 = 0.6678668977692723;
        var lcg1 = D3.RandomLcg(0);
        lcg1(); lcg1(); lcg1();
        AssertInDelta(lcg1(), R1, 1e-16);
        var lcg2 = D3.RandomLcg(0);
        lcg2(); lcg2(); lcg2();
        AssertInDelta(lcg2(), R1, 1e-16);
    }

    // it("lcg is seeded")
    [Fact]
    public void LcgIsSeeded()
    {
        const double seed = 0.42;
        const double R42 = 0.6760216606780887;
        var lcg = D3.RandomLcg(seed);
        lcg(); lcg(); lcg();
        AssertInDelta(lcg(), R42, 1e-16);
    }

    // it("lcg is well-distributed")
    [Fact]
    public void LcgIsWellDistributed()
    {
        const double seed = 0.2; // 1…11 are ok
        var lcg = D3.RandomLcg(seed);
        // Float32Array.from({length: 10000}, lcg): each value rounded to float32, read back as a double.
        var run = new double[10000];
        for (var i = 0; i < run.Length; ++i) run[i] = (float)lcg();
        AssertInDelta(D3.Mean(run), 1.0 / 2, 1e-2);
        AssertInDelta(D3.Deviation(run), Math.Sqrt(1.0 / 12), 1e-2);
        var histogram = D3.Rollup(run, v => v.Count, d => Math.Floor(d * 10));
        foreach (var h in histogram) AssertInDelta(h.Value, 1000, 120);
    }

    // it("lcg with small fractional seeds is well-distributed")
    [Fact]
    public void LcgWithSmallFractionalSeedsIsWellDistributed()
    {
        var G = D3.Range(100).Select(i => D3.RandomLcg(i / 100)).ToArray();
        var means = new List<double?>();
        var variances = new List<double?>();
        for (var i = 0; i < 10; i++)
        {
            var M = G.Select(d => d()).ToArray();
            means.Add(D3.Mean(M));
            variances.Add(D3.Variance(M));
        }
        AssertInDelta(D3.Mean(means), 0.5, 0.02);
        Assert.True(D3.Min(variances) > 0.75 / 12);
    }
}
