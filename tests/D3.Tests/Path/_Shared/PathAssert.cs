// Port of d3-path/test/asserts.js
using System.Text.RegularExpressions;

namespace D3Net.Tests;

/// <summary>Path assertions of d3-path's tests (reusable by d3-shape, d3-geo, d3-chord… tests).</summary>
public static class PathAssert
{
    /// <summary>
    /// JS <c>assertPathEqual(actual, expected)</c>: compares two path strings after normalizing every number
    /// (numbers within 1e-6 of an integer become that integer, others are printed with toFixed(6)).
    /// </summary>
    public static void AssertPathEqual(object? actual, object? expected)
    {
        Assert.Equal(NormalizePath(Js.ToJsString(actual)), NormalizePath(Js.ToJsString(expected)));
    }

    private static readonly Regex ReNumber =
        new(@"[-+]?(?:\d+\.\d+|\d+\.|\.\d+|\d+)(?:[eE][-]?\d+)?", RegexOptions.ECMAScript);

    /// <summary>JS <c>normalizePath(path)</c>.</summary>
    public static string NormalizePath(string path) => ReNumber.Replace(path, m => FormatNumber(m.Value));

    private static string FormatNumber(string str)
    {
        double s = Js.ToNumber(str);
        return Math.Abs(s - Js.Round(s)) < 1e-6 ? Js.NumberToString(Js.Round(s)) : Js.ToFixed(s, 6);
    }
}
