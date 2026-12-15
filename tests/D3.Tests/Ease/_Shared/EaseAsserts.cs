// Port of d3-ease/test/asserts.js
namespace D3Net.Tests;

/// <summary>Assertion helpers used by the d3-ease tests.</summary>
public static class EaseAsserts
{
    /// <summary>Asserts expected - 1e-6 &lt; actual &lt; expected + 1e-6 (JS assertInDelta).</summary>
    public static void AssertInDelta(double actual, double expected)
    {
        Assert.True(expected - 1e-6 < actual && actual < expected + 1e-6,
            $"expected {expected:R} ± 1e-6, actual {actual:R}");
    }
}
