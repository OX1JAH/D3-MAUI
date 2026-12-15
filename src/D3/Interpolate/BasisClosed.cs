// Port of d3-interpolate/src/basisClosed.js
namespace D3Net;

internal static class InterpolateBasisClosedHelpers
{
    public static Func<double, double> BasisClosed(IReadOnlyList<double> values)
    {
        double n = values.Count;
        return t =>
        {
            if ((t %= 1) < 0) ++t;
            double i = Math.Floor(t * n),
                v0 = InterpolateValue.At(values, (i + n - 1) % n),
                v1 = InterpolateValue.At(values, i % n),
                v2 = InterpolateValue.At(values, (i + 1) % n),
                v3 = InterpolateValue.At(values, (i + 2) % n);
            return InterpolateBasisHelpers.Basis((t - i / n) * n, v0, v1, v2, v3);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a uniform nonrational B-spline interpolator through the specified array of values, which are treated
    /// as a closed loop (t wraps around modulo 1). (JS <c>d3.interpolateBasisClosed(values)</c>.)
    /// </summary>
    public static Func<double, double> InterpolateBasisClosed(IReadOnlyList<double> values) =>
        InterpolateBasisClosedHelpers.BasisClosed(values);
}
