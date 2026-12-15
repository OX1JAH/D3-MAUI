// Port of d3-scale/test/asserts.js and d3-scale/test/roundEpsilon.js (test/date.js is TimeTestDate in Time/_Shared).
namespace D3Net.Tests;

/// <summary>The d3-scale test helpers.</summary>
public static class ScaleAssert
{
    // export function assertInDelta(actual, expected, delta = 1e-6) {
    //   assert(inDelta(actual, expected, delta), `${actual} should be within ${delta} of ${expected}`);
    // }
    /// <summary>assertInDelta(actual, expected, delta) for a number.</summary>
    public static void InDelta(double actual, double expected, double delta = 1e-6)
    {
        if (!InDeltaNumber(actual, expected, delta))
            throw new Xunit.Sdk.XunitException($"{Js.NumberToString(actual)} should be within {Js.NumberToString(delta)} of {Js.NumberToString(expected)}");
    }

    /// <summary>assertInDelta(actual, expected, delta) for an array of numbers.</summary>
    public static void InDelta(IReadOnlyList<double> actual, IReadOnlyList<double> expected, double delta = 1e-6)
    {
        var ok = actual.Count == expected.Count;
        for (int i = 0; ok && i < expected.Count; i++) ok = InDeltaNumber(actual[i], expected[i], delta);
        if (!ok)
            throw new Xunit.Sdk.XunitException($"[{Js.Join(actual)}] should be within {Js.NumberToString(delta)} of [{Js.Join(expected)}]");
    }

    // function inDeltaNumber(actual, expected, delta) {
    //   return actual >= expected - delta && actual <= expected + delta;
    // }
    private static bool InDeltaNumber(double actual, double expected, double delta) =>
        actual >= expected - delta && actual <= expected + delta;

    // export function roundEpsilon(x) {
    //   return Math.round(x * 1e12) / 1e12;
    // }
    /// <summary>roundEpsilon(x).</summary>
    public static double RoundEpsilon(double x) => Js.Round(x * 1e12) / 1e12;

    /// <summary>assert.strictEqual for doubles (Object.is semantics: NaN equals NaN, +0 differs from −0).</summary>
    public static void StrictEqual(double expected, double actual) => ArrayAssert.StrictEqual(expected, actual);

    /// <summary>assert.deepStrictEqual for arrays of doubles (Object.is per element).</summary>
    public static void DeepEqual(IReadOnlyList<double> expected, IReadOnlyList<double> actual) => ArrayAssert.DeepStrictEqual(expected, actual);
}
