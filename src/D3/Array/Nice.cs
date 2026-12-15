// Port of d3-array/src/nice.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a new interval [niceStart, niceStop] covering the given interval [start, stop] and where niceStart and
    /// niceStop are guaranteed to align with the corresponding tick step (see <see cref="TickIncrement"/>).
    /// </summary>
    public static double[] Nice(double start, double stop, double count)
    {
        double? prestep = null;
        while (true)
        {
            var step = TickIncrement(start, stop, count);
            if (step == prestep || step == 0 || !double.IsFinite(step))
            {
                return new[] { start, stop };
            }
            else if (step > 0)
            {
                var i = Math.Ceiling(start / step);
                var j = Math.Floor(stop / step);
                start = (i - (i * step > start ? 1 : 0)) * step;
                stop = (j + (j * step < stop ? 1 : 0)) * step;
            }
            else if (step < 0)
            {
                var s = -step;
                var i = Math.Ceiling(start * s);
                var j = Math.Floor(stop * s);
                start = (i - (i / s > start ? 1 : 0)) / s;
                stop = (j + (j / s < stop ? 1 : 0)) / s;
            }
            prestep = step;
        }
    }
}
