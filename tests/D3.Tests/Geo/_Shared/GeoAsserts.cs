// Port of d3-geo/test/asserts.js
using System.Collections;
using System.Text.RegularExpressions;

namespace D3Net.Tests;

/// <summary>Assertions of d3-geo's tests (test/asserts.js).</summary>
public static class GeoAsserts
{
    /// <summary>JS <c>assertPathEqual(actual, expected)</c>: compares path strings after normalizing numbers (3 decimals).</summary>
    public static void AssertPathEqual(string? actual, string? expected)
    {
        Assert.Equal(NormalizePath(actual ?? "null"), NormalizePath(expected ?? "null"));
    }

    private static readonly Regex ReNumber =
        new(@"[-+]?(?:\d+\.\d+|\d+\.|\.\d+|\d+)(?:[eE][-]?\d+)?", RegexOptions.ECMAScript);

    private static string NormalizePath(string path) => ReNumber.Replace(path, m => FormatNumber(m.Value));

    private static string FormatNumber(string str)
    {
        double s = Js.ToNumber(str);
        return Math.Abs(s - Js.Round(s)) < 1e-6 ? Js.NumberToString(Js.Round(s)) : Js.ToFixed(s, 3);
    }

    /// <summary>
    /// JS <c>assertInDelta(actual, expected, delta = 1e-6)</c>: numbers, or (nested) arrays/lists of numbers. Also
    /// accepts GeoJSON coordinate lists (<c>List&lt;double[]&gt;</c>…).
    /// </summary>
    public static void AssertInDelta(object? actual, object? expected, double delta = 1e-6)
    {
        Assert.True(InDelta(actual, expected, delta), $"{Show(actual)} should be within {Js.NumberToString(delta)} of {Show(expected)}");
    }

    private static bool InDelta(object? actual, object? expected, double delta) =>
        expected is IEnumerable e && expected is not string ? InDeltaArray(actual, e, delta) : InDeltaNumber(actual, expected, delta);

    private static bool InDeltaArray(object? actual, IEnumerable expected, double delta)
    {
        if (actual is not IEnumerable a || actual is string) return false;
        var ea = expected.Cast<object?>().ToList();
        var aa = a.Cast<object?>().ToList();
        int n = ea.Count, i = -1;
        if (aa.Count != n) return false;
        while (++i < n) if (!InDelta(aa[i], ea[i], delta)) return false;
        return true;
    }

    private static bool InDeltaNumber(object? actual, object? expected, double delta)
    {
        double a = ToNumber(actual), e = ToNumber(expected);
        return a >= e - delta && a <= e + delta;
    }

    private static double ToNumber(object? x) => x switch
    {
        null => double.NaN,
        double d => d,
        int i => i,
        float f => f,
        long l => l,
        _ => double.NaN
    };

    /// <summary>JS <c>assert.strictEqual(actual, expected)</c> on numbers: SameValue (<c>Object.is</c>), so -0 differs from +0 and NaN equals NaN.</summary>
    public static void StrictEqual(double expected, double actual)
    {
        Assert.True(Js.ObjectIs(expected, actual), $"Expected {Js.NumberToString(expected)}{(Js.IsNegativeZero(expected) ? " (-0)" : "")}, actual {Js.NumberToString(actual)}{(Js.IsNegativeZero(actual) ? " (-0)" : "")}");
    }

    /// <summary>Formats a value (number or nested arrays) like JS String(x).</summary>
    public static string Show(object? x) => x switch
    {
        null => "undefined",
        double d => Js.NumberToString(d),
        IEnumerable e when x is not string => "[" + string.Join(",", e.Cast<object?>().Select(Show)) + "]",
        _ => x.ToString() ?? ""
    };
}

/// <summary>Port of d3-geo/test/projection/asserts.js.</summary>
public static class GeoProjectionAsserts
{
    /// <summary>JS <c>assertProjectionEqual(projection, location, point, delta)</c>.</summary>
    public static void AssertProjectionEqual(IGeoProjection projection, double[] location, double[] point, double delta = 0)
    {
        var d = delta != 0 ? delta : 1e-6;
        var di = delta != 0 ? delta : 1e-3;
        Assert.True(PlanarEqual(projection.Invoke(location), point, d)
            && SphericalEqual(projection.Invert(point), location, di),
            $"{GeoAsserts.Show(projection.Invert(point))},{GeoAsserts.Show(projection.Invoke(location))} should be projected equivalents; expected: {GeoAsserts.Show(location)},{GeoAsserts.Show(point)}");
    }

    private static bool PlanarEqual(double[]? actual, double[] expected, double delta) =>
        actual != null
        && actual.Length == 2
        && InDelta(actual[0], expected[0], delta)
        && InDelta(actual[1], expected[1], delta);

    private static bool SphericalEqual(double[]? actual, double[] expected, double delta) =>
        actual != null
        && actual.Length == 2
        && LongitudeEqual(actual[0], expected[0], delta)
        && InDelta(actual[1], expected[1], delta);

    private static bool LongitudeEqual(double actual, double expected, double delta)
    {
        actual = Math.Abs(actual - expected) % 360;
        return actual <= delta || actual >= 360 - delta;
    }

    private static bool InDelta(double actual, double expected, double delta) => Math.Abs(actual - expected) <= delta;
}
