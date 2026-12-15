// Port of d3-shape/test/asserts.js, plus helpers shared by the d3-shape tests.
using System.Text.RegularExpressions;

namespace D3Net.Tests;

/// <summary>Assertions and fixtures shared by the d3-shape tests.</summary>
public static class ShapeAssert
{
    /// <summary>
    /// JS <c>assertPathEqual(actual, expected)</c> of d3-shape/test/asserts.js: compares two path strings after
    /// normalizing every number (within 1e-6 of an integer → that integer, otherwise <c>toFixed(3)</c>; note that
    /// d3-path’s helper uses 6 digits, d3-shape’s uses 3). JS <c>actual + ""</c> turns null into "null".
    /// </summary>
    public static void AssertPathEqual(object? actual, object? expected) =>
        Assert.Equal(NormalizePath(Js.ToJsString(expected)), NormalizePath(Js.ToJsString(actual)));

    private static readonly Regex ReNumber =
        new(@"[-+]?(?:\d+\.\d+|\d+\.|\.\d+|\d+)(?:[eE][-]?\d+)?", RegexOptions.ECMAScript);

    /// <summary>JS <c>normalizePath(path)</c> of d3-shape/test/asserts.js.</summary>
    public static string NormalizePath(string path) => ReNumber.Replace(path, m => FormatNumber(m.Value));

    // function formatNumber(s) { return Math.abs((s = +s) - Math.round(s)) < 1e-6 ? Math.round(s) : s.toFixed(3); }
    private static string FormatNumber(string str)
    {
        double s = Js.ToNumber(str);
        return Math.Abs(s - Js.Round(s)) < 1e-6 ? Js.NumberToString(Js.Round(s)) : Js.ToFixed(s, 3);
    }

    /// <summary>JS <c>assertInDelta(actual, expected, delta = 1e-6)</c> for numbers.</summary>
    public static void AssertInDelta(double actual, double expected, double delta = 1e-6) =>
        Assert.True(actual >= expected - delta && actual <= expected + delta, $"{Js.NumberToString(actual)} should be within {Js.NumberToString(delta)} of {Js.NumberToString(expected)}");

    /// <summary>JS <c>reflect(p)</c> of the monotoneY tests, mapped over the points: [p[1], p[0]].</summary>
    public static double[][] Reflect(double[][] points) => points.Select(p => new[] { p[1], p[0] }).ToArray();

    /// <summary>JS <c>Math.round(x * 1e6) / 1e6</c>.</summary>
    public static double Round6(double x) => Js.Round(x * 1e6) / 1e6;

    /// <summary>Builds JS-style raw series (arrays of [y0, y1] points) for the offset/order tests.</summary>
    public static SeriesPoint[][] Series(double[][][] series) =>
        series.Select(s => s.Select(p => new SeriesPoint(p[0], p[1])).ToArray()).ToArray();

    /// <summary>Converts series back to plain number arrays (for deep comparison).</summary>
    public static double[][][] ToArrays(IEnumerable<IEnumerable<SeriesPoint>> series) =>
        series.Select(s => s.Select(p => new[] { p[0], p[1] }).ToArray()).ToArray();

    /// <summary>JS <c>assert.deepStrictEqual</c> for nested number arrays (NaN equals NaN, -0 differs from +0).</summary>
    public static void DeepEqual(double[][][] expected, double[][][] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (int i = 0; i < expected.Length; ++i)
        {
            Assert.Equal(expected[i].Length, actual[i].Length);
            for (int j = 0; j < expected[i].Length; ++j)
            {
                Assert.Equal(expected[i][j].Length, actual[i][j].Length);
                for (int k = 0; k < expected[i][j].Length; ++k)
                    Assert.True(Js.ObjectIs(expected[i][j][k], actual[i][j][k]),
                        $"[{i}][{j}][{k}]: expected {Js.NumberToString(expected[i][j][k])}, actual {Js.NumberToString(actual[i][j][k])}");
            }
        }
    }

    /// <summary>
    /// JS <c>assert.deepStrictEqual(pie(...), [{data, value, index, startAngle, endAngle, padAngle}, …])</c>
    /// (numbers compared with Object.is, so NaN equals NaN).
    /// </summary>
    public static void PieEqual<T>(IReadOnlyList<(T data, double value, int index, double startAngle, double endAngle, double padAngle)> expected, IReadOnlyList<PieArc<T>> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; ++i)
        {
            var e = expected[i];
            var a = actual[i];
            Assert.Equal(e.data, a.Data);
            Assert.True(Js.ObjectIs(e.value, a.Value), $"[{i}].value: expected {Js.NumberToString(e.value)}, actual {Js.NumberToString(a.Value)}");
            Assert.Equal(e.index, a.Index);
            Assert.True(Js.ObjectIs(e.startAngle, a.StartAngle), $"[{i}].startAngle: expected {Js.NumberToString(e.startAngle)}, actual {Js.NumberToString(a.StartAngle)}");
            Assert.True(Js.ObjectIs(e.endAngle, a.EndAngle), $"[{i}].endAngle: expected {Js.NumberToString(e.endAngle)}, actual {Js.NumberToString(a.EndAngle)}");
            Assert.True(Js.ObjectIs(e.padAngle, a.PadAngle), $"[{i}].padAngle: expected {Js.NumberToString(e.padAngle)}, actual {Js.NumberToString(a.PadAngle)}");
        }
    }
}

/// <summary>A context that ignores every call (the JS tests’ dummy <c>context = {}</c>).</summary>
public sealed class ShapeDummyContext : IPathContext
{
    /// <inheritdoc/>
    public void MoveTo(double x, double y) { }
    /// <inheritdoc/>
    public void ClosePath() { }
    /// <inheritdoc/>
    public void LineTo(double x, double y) { }
    /// <inheritdoc/>
    public void QuadraticCurveTo(double x1, double y1, double x, double y) { }
    /// <inheritdoc/>
    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) { }
    /// <inheritdoc/>
    public void ArcTo(double x1, double y1, double x2, double y2, double r) { }
    /// <inheritdoc/>
    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) { }
    /// <inheritdoc/>
    public void Rect(double x, double y, double w, double h) { }
}
