// Port of d3-array/src/range.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns [0, 1, …, stop - 1] (stop need not be an integer); empty if stop ≤ 0 or NaN.</summary>
    public static double[] Range(double stop) => Range(0, stop, 1);

    /// <summary>Returns [start, start + 1, …] up to but excluding stop.</summary>
    public static double[] Range(double start, double stop) => Range(start, stop, 1);

    /// <summary>
    /// Returns an array containing an arithmetic progression start + i × step for i ≥ 0, up to but excluding stop
    /// (step may be negative or fractional). Empty if any argument is NaN, step is zero, or the progression is empty.
    /// </summary>
    public static double[] Range(double start, double stop, double step)
    {
        int i = -1,
            n = Js.ToInt32(Js.Max(0, Math.Ceiling((stop - start) / step)));
        // new Array(n) throws RangeError "Invalid array length" for a negative n, which `| 0` produces when
        // ceil((stop - start) / step) is in [2^31, 2^32) (mod 2^32), e.g. range(2 ** 31). JS RangeError →
        // ArgumentOutOfRangeException with the same message (paramName null).
        if (n < 0) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        var range = new double[n];

        while (++i < n)
        {
            range[i] = start + i * step;
        }

        return range;
    }
}
