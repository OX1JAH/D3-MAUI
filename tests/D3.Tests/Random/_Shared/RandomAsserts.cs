// Port of d3-random/test/asserts.js (plus a small helper for `range(n).map(generator)`)
using Xunit.Sdk;

namespace D3Net.Tests;

/// <summary>Assertions shared by the d3-random tests.</summary>
public static class RandomAsserts
{
    /// <summary>
    /// JS <c>assertInDelta(actual, expected, delta)</c>: <c>expected - delta &lt;= actual &amp;&amp; actual &lt;= expected + delta</c>.
    /// A null actual (JS undefined) fails, like NaN.
    /// </summary>
    public static void AssertInDelta(double? actual, double expected, double delta)
    {
        var a = actual ?? double.NaN;
        if (!(expected - delta <= a && a <= expected + delta))
            throw new XunitException($"{(actual is null ? "undefined" : Js.NumberToString(a))} should be within {Js.NumberToString(delta)} of {Js.NumberToString(expected)}");
    }

    /// <summary>
    /// JS <c>array.map(generator)</c> where the generator ignores its arguments: calls <paramref name="generator"/>
    /// once per element, in order, and returns the results.
    /// </summary>
    public static double[] MapEach(this double[] array, Func<double> generator)
    {
        var result = new double[array.Length];
        for (var i = 0; i < array.Length; ++i) result[i] = generator();
        return result;
    }
}
