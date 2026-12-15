// Port of d3-array/src/ticks.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns an array of approximately count + 1 uniformly-spaced, nicely-rounded values between start and stop
    /// (inclusive). Each value is a power of ten multiplied by 1, 2 or 5. Ticks are in the order of start → stop.
    /// </summary>
    public static double[] Ticks(double start, double stop, double count)
    {
        if (!(count > 0)) return [];
        if (start == stop) return [start];
        var reverse = stop < start;
        var (i1, i2, inc) = reverse ? ArrayTicks.TickSpec(stop, start, count) : ArrayTicks.TickSpec(start, stop, count);
        if (!(i2 >= i1)) return [];
        // const n = i2 - i1 + 1, ticks = new Array(n);
        // new Array(n) throws RangeError "Invalid array length" unless n is an array length, i.e. an integer in
        // [0, 2^32 - 1]: e.g. ticks(1, 2, Infinity) gives i1 = i2 = Infinity and n = NaN, and ticks(0, 1, 1e10) a
        // length above 2^32 - 1. JS RangeError → ArgumentOutOfRangeException with the same message (paramName null).
        // A valid length beyond Array.MaxLength makes .NET throw OutOfMemoryException (JS runs out of memory).
        var length = i2 - i1 + 1;
        if (length != Js.ToUint32(length)) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        var ticks = new double[(long)length];
        var n = ticks.Length;
        if (reverse)
        {
            if (inc < 0) for (var i = 0; i < n; ++i) ticks[i] = (i2 - i) / -inc;
            else for (var i = 0; i < n; ++i) ticks[i] = (i2 - i) * inc;
        }
        else
        {
            if (inc < 0) for (var i = 0; i < n; ++i) ticks[i] = (i1 + i) / -inc;
            else for (var i = 0; i < n; ++i) ticks[i] = (i1 + i) * inc;
        }
        return ticks;
    }

    /// <summary>
    /// Like <see cref="TickStep"/>, except requires that start is always less than or equal to stop, and if the tick
    /// step for the given start, stop and count would be less than one, returns the negative inverse tick step
    /// instead. This always returns an integer (exact in floating point).
    /// </summary>
    public static double TickIncrement(double start, double stop, double count)
    {
        return ArrayTicks.TickSpec(start, stop, count).Inc;
    }

    /// <summary>
    /// Returns the difference between adjacent tick values if the same arguments were passed to
    /// <see cref="Ticks"/>: a nicely-rounded value that is a power of ten multiplied by 1, 2 or 5.
    /// </summary>
    public static double TickStep(double start, double stop, double count)
    {
        var reverse = stop < start;
        var inc = reverse ? TickIncrement(stop, start, count) : TickIncrement(start, stop, count);
        return (reverse ? -1 : 1) * (inc < 0 ? 1 / -inc : inc);
    }
}

internal static class ArrayTicks
{
    private static readonly double E10 = Math.Sqrt(50),
        E5 = Math.Sqrt(10),
        E2 = Math.Sqrt(2);

    public static (double I1, double I2, double Inc) TickSpec(double start, double stop, double count)
    {
        double step = (stop - start) / Js.Max(0, count),
            power = Math.Floor(Js.Log10(step)),
            error = step / Js.Pow(10, power),
            factor = error >= E10 ? 10 : error >= E5 ? 5 : error >= E2 ? 2 : 1;
        double i1, i2, inc;
        if (power < 0)
        {
            inc = Js.Pow(10, -power) / factor;
            i1 = Js.Round(start * inc);
            i2 = Js.Round(stop * inc);
            if (i1 / inc < start) ++i1;
            if (i2 / inc > stop) --i2;
            inc = -inc;
        }
        else
        {
            inc = Js.Pow(10, power) * factor;
            i1 = Js.Round(start / inc);
            i2 = Js.Round(stop / inc);
            if (i1 * inc < start) ++i1;
            if (i2 * inc > stop) --i2;
        }
        if (i2 < i1 && 0.5 <= count && count < 2) return TickSpec(start, stop, count * 2);
        return (i1, i2, inc);
    }
}
