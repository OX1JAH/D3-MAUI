// Port of d3-interpolate/src/basis.js
namespace D3Net;

internal static class InterpolateBasisHelpers
{
    // export function basis(t1, v0, v1, v2, v3)
    public static double Basis(double t1, double v0, double v1, double v2, double v3)
    {
        double t2 = t1 * t1, t3 = t2 * t1;
        return ((1 - 3 * t1 + 3 * t2 - t3) * v0
            + (4 - 6 * t2 + 3 * t3) * v1
            + (1 + 3 * t1 + 3 * t2 - 3 * t3) * v2
            + t3 * v3) / 6;
    }

    public static Func<double, double> Basis(IReadOnlyList<double> values)
    {
        double n = values.Count - 1;
        return t =>
        {
            double i;
            if (t <= 0) i = t = 0;
            else if (t >= 1) { t = 1; i = n - 1; }
            else i = Math.Floor(t * n);
            double v1 = InterpolateValue.At(values, i),
                v2 = InterpolateValue.At(values, i + 1),
                v0 = i > 0 ? InterpolateValue.At(values, i - 1) : 2 * v1 - v2,
                v3 = i < n - 1 ? InterpolateValue.At(values, i + 2) : 2 * v2 - v1;
            return Basis((t - i / n) * n, v0, v1, v2, v3);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a uniform nonrational B-spline interpolator through the specified array of values (the first and
    /// last values are the interpolator's ends; implicit control points make the spline start and end at them).
    /// t is clamped to [0, 1]. (JS <c>d3.interpolateBasis(values)</c>.)
    /// </summary>
    public static Func<double, double> InterpolateBasis(IReadOnlyList<double> values) => InterpolateBasisHelpers.Basis(values);
}
