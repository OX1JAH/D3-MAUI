// Port of d3-force/test/asserts.js
namespace D3Net.Tests;

public static class ForceAsserts
{
    /// <summary>The expected node of <c>assertNodeEqual</c> (JS object literal; omitted fx/fy = undefined).</summary>
    public sealed record ExpectedNode(int Index, double X, double Y, double Vx, double Vy, double? Fx = null, double? Fy = null);

    public static void AssertNodeEqual(IForceNode actual, ExpectedNode expected, double delta = 1e-6)
    {
        Assert.True(NodeEqual(actual, expected, delta),
            $"{{index: {actual.Index}, x: {Js.NumberToString(actual.X)}, y: {Js.NumberToString(actual.Y)}, vx: {Js.NumberToString(actual.Vx)}, vy: {Js.NumberToString(actual.Vy)}}} and {expected} should be similar");
    }

    private static bool NodeEqual(IForceNode actual, ExpectedNode expected, double delta)
    {
        // JS: Math.abs(undefined - x) is NaN, and !(NaN > delta) is true, so an absent fx/fy always passes.
        double afx = actual.Fx ?? double.NaN, afy = actual.Fy ?? double.NaN;
        double efx = expected.Fx ?? double.NaN, efy = expected.Fy ?? double.NaN;
        return actual.Index == expected.Index
            && Math.Abs(actual.X - expected.X) < delta
            && Math.Abs(actual.Vx - expected.Vx) < delta
            && Math.Abs(actual.Y - expected.Y) < delta
            && Math.Abs(actual.Vy - expected.Vy) < delta
            && !(Math.Abs(afx - efx) > delta)
            && !(Math.Abs(afy - efy) > delta);
    }
}
