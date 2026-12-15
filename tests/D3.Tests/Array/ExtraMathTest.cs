// Extra tests (not in upstream, added in Cleanup 2): the d3-array functions that call Math.log / Math.exp /
// Math.cbrt / Math.pow (thresholdSturges, thresholdScott, thresholdFreedmanDiaconis, quickselect's sampling branch)
// must agree with V8 exactly, which needs Core's Js.Log/Js.Exp/Js.Cbrt/Js.Pow rather than System.Math.
// expected value from node d3@7.9.2 (generator: .work/Cleanup2/array-extra.mjs, run with cwd d3-main;
// data: tests/D3.Tests/Array/data/cleanup2-extra.json).
using System.Text.Json;

namespace D3Net.Tests;

public class ArrayExtraMathTest
{
    private static readonly Lazy<JsonElement> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Array", "data", "cleanup2-extra.json"))).RootElement);

    // The same deterministic dataset as the generator: v[i] = ((i * 7919 + s * 104729) % 1009) / 13.
    private static double[] Dataset(int c, int s)
    {
        var v = new double[c];
        for (int i = 0; i < c; i++) v[i] = (double)(((long)i * 7919 + (long)s * 104729) % 1009) / 13;
        return v;
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ThresholdSturgesMatchesNodeForCountsUpTo4100AndAroundPowersOfTwo()
    {
        var ns = Data.Value.GetProperty("sturgesN").EnumerateArray().Select(e => e.GetInt32()).ToArray();
        var expected = Data.Value.GetProperty("sturges").EnumerateArray().Select(e => e.GetDouble()).ToArray();
        Assert.Equal(ns.Length, expected.Length);
        for (int i = 0; i < ns.Length; i++)
            Assert.True(expected[i] == D3.ThresholdSturges(Enumerable.Repeat(1.0, ns[i])), $"n={ns[i]}: expected {expected[i]}");
        // log(4096) / LN2 is exactly 12 in V8: Sturges gives 13 for 4096 values and 14 for 4097.
        Assert.Equal(13, D3.ThresholdSturges(Enumerable.Repeat(1.0, 4096)));
        Assert.Equal(14, D3.ThresholdSturges(Enumerable.Repeat(1.0, 4097)));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ThresholdScottMatchesNodeOn400Datasets()
    {
        foreach (var row in Data.Value.GetProperty("scott").EnumerateArray())
        {
            int c = row[0].GetInt32(), s = row[1].GetInt32();
            var v = Dataset(c, s);
            var (lo, hi) = (v.Min(), v.Max());
            Assert.True(row[2].GetDouble() == D3.ThresholdScott(v, lo, hi), $"c={c} s={s}");
        }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void ThresholdFreedmanDiaconisMatchesNodeOn400Datasets()
    {
        foreach (var row in Data.Value.GetProperty("fd").EnumerateArray())
        {
            int c = row[0].GetInt32(), s = row[1].GetInt32();
            var v = Dataset(c, s);
            var (lo, hi) = (v.Min(), v.Max());
            Assert.True(row[2].GetDouble() == D3.ThresholdFreedmanDiaconis(v, lo, hi), $"c={c} s={s}");
        }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void QuickselectOnLargeArraysLeavesTheSameOrderAsNode()
    {
        foreach (var c in Data.Value.GetProperty("quickselect").EnumerateArray())
        {
            int n = c.GetProperty("n").GetInt32();
            double k = c.GetProperty("k").GetDouble(), left = c.GetProperty("left").GetDouble();
            double right = c.GetProperty("right").ValueKind == JsonValueKind.Null ? double.PositiveInfinity : c.GetProperty("right").GetDouble();
            var a = new double[n];
            for (int i = 0; i < n; i++) a[i] = (double)((long)i * 7919 % 10007) + (double)(i * 31 % 7) / 8;
            D3.Quickselect(a, k, left, right);
            var expected = c.GetProperty("result").EnumerateArray().Select(e => e.GetDouble()).ToArray();
            Assert.Equal(expected, a);
        }
    }
}
