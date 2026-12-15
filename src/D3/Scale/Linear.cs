// Port of d3-scale/src/linear.js
namespace D3Net;

/// <summary>
/// JS <c>linearish(scale)</c>: ticks, tickFormat and nice computed from a scale's (untransformed) domain. The C#
/// scales that JS makes "linearish" call these with their domain getter/setter.
/// </summary>
internal static class ScaleLinearish
{
    // scale.ticks = function(count) {
    //   var d = domain();
    //   return ticks(d[0], d[d.length - 1], count == null ? 10 : count);
    // };
    public static double[] Ticks(double[] d, double? count) =>
        D3.Ticks(ScaleValue.At(d, 0), ScaleValue.At(d, d.Length - 1), count ?? 10);

    // scale.tickFormat = function(count, specifier) {
    //   var d = domain();
    //   return tickFormat(d[0], d[d.length - 1], count == null ? 10 : count, specifier);
    // };
    public static NumberFormat TickFormat(double[] d, double? count, string? specifier) =>
        ScaleTickFormat.TickFormat(ScaleValue.At(d, 0), ScaleValue.At(d, d.Length - 1), count ?? 10, specifier);

    // scale.nice = function(count) {
    //   if (count == null) count = 10;
    //
    //   var d = domain();
    //   var i0 = 0;
    //   var i1 = d.length - 1;
    //   var start = d[i0];
    //   var stop = d[i1];
    //   var prestep;
    //   var step;
    //   var maxIter = 10;
    //
    //   if (stop < start) {
    //     step = start, start = stop, stop = step;
    //     step = i0, i0 = i1, i1 = step;
    //   }
    //
    //   while (maxIter-- > 0) {
    //     step = tickIncrement(start, stop, count);
    //     if (step === prestep) {
    //       d[i0] = start
    //       d[i1] = stop
    //       return domain(d);
    //     } else if (step > 0) {
    //       start = Math.floor(start / step) * step;
    //       stop = Math.ceil(stop / step) * step;
    //     } else if (step < 0) {
    //       start = Math.ceil(start * step) / step;
    //       stop = Math.floor(stop * step) / step;
    //     } else {
    //       break;
    //     }
    //     prestep = step;
    //   }
    //
    //   return scale;
    // };
    /// <summary>Returns the niced domain to set, or null when JS returns the scale unchanged.</summary>
    public static double[]? Nice(double[] d, double? countOrNull)
    {
        var count = countOrNull ?? 10;

        var i0 = 0;
        var i1 = d.Length - 1;
        var start = ScaleValue.At(d, i0);
        var stop = ScaleValue.At(d, i1);
        double? prestep = null;
        double step;
        var maxIter = 10;

        if (stop < start)
        {
            (start, stop) = (stop, start);
            (i0, i1) = (i1, i0);
        }

        while (maxIter-- > 0)
        {
            step = D3.TickIncrement(start, stop, count);
            if (prestep is { } p && step == p)
            {
                d[i0] = start;
                d[i1] = stop;
                return d;
            }
            else if (step > 0)
            {
                start = Math.Floor(start / step) * step;
                stop = Math.Ceiling(stop / step) * step;
            }
            else if (step < 0)
            {
                start = Math.Ceiling(start * step) / step;
                stop = Math.Floor(stop * step) / step;
            }
            else
            {
                break;
            }
            prestep = step;
        }

        return null;
    }
}

/// <summary>
/// A linear scale (JS <c>d3.scaleLinear</c>): a continuous scale <c>y = mx + b</c> from a numeric domain to a
/// range of <typeparamref name="TRange"/> values interpolated to <typeparamref name="TOutput"/>.
/// <c>D3.ScaleLinear()</c> is numeric (<c>ScaleLinear&lt;double, double&gt;</c>);
/// <c>D3.ScaleLinear&lt;string&gt;()</c> maps to colors or strings.
/// </summary>
public sealed class ScaleLinear<TRange, TOutput> : QuantitativeScale<ScaleLinear<TRange, TOutput>, TRange, TOutput>
{
    internal ScaleLinear() { }

    /// <summary>
    /// Returns approximately <paramref name="count"/> representative values from the scale's domain (default 10).
    /// The returned tick values are uniformly spaced, have human-readable values (such as multiples of powers of
    /// 10), and are guaranteed to be within the extent of the domain (JS <c>linear.ticks(count)</c>).
    /// </summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(Core.Domain, count);

    /// <summary>
    /// Returns a number format function suitable for displaying a tick value, automatically computing the
    /// appropriate precision based on the fixed interval between tick values (JS <c>linear.tickFormat(count, specifier)</c>).
    /// </summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(Core.Domain, count, specifier);

    /// <summary>
    /// Extends the domain so that it starts and ends on nice round values (JS <c>linear.nice(count)</c>). Only the
    /// first and last values of the domain are changed.
    /// </summary>
    public ScaleLinear<TRange, TOutput> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, linear());
    // };
    /// <inheritdoc />
    public override ScaleLinear<TRange, TOutput> Copy() => CopyTo(new ScaleLinear<TRange, TOutput>());
}

public static partial class D3
{
    // export default function linear() {
    //   var scale = continuous();
    //   scale.copy = function() { return copy(scale, linear()); };
    //   initRange.apply(scale, arguments);
    //   return linearish(scale);
    // }

    /// <summary>
    /// Constructs a new linear scale with the domain [0, 1], the range [0, 1], the default interpolator and clamping
    /// disabled (JS <c>d3.scaleLinear()</c>). The range and output are numbers.
    /// </summary>
    public static ScaleLinear<double, double> ScaleLinear() => new();

    /// <summary>Constructs a linear scale whose range values and outputs are of type T (e.g. string colors).</summary>
    public static ScaleLinear<T, T> ScaleLinear<T>() => new();

    /// <summary>Constructs a linear scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScaleLinear<TRange, TOutput> ScaleLinear<TRange, TOutput>() => new();

    /// <summary>JS <c>d3.scaleLinear(range)</c>.</summary>
    public static ScaleLinear<double, double> ScaleLinear(IEnumerable<double> range) => new ScaleLinear<double, double>().Range(range);

    /// <summary>JS <c>d3.scaleLinear(range)</c> with a range of strings (colors…).</summary>
    public static ScaleLinear<string, string> ScaleLinear(IEnumerable<string> range) => new ScaleLinear<string, string>().Range(range);

    /// <summary>JS <c>d3.scaleLinear(range)</c> with a dynamically typed range.</summary>
    public static ScaleLinear<object?, object?> ScaleLinear(IEnumerable<object?> range) => new ScaleLinear<object?, object?>().Range(range);

    /// <summary>JS <c>d3.scaleLinear(domain, range)</c>.</summary>
    public static ScaleLinear<double, double> ScaleLinear(IEnumerable<double> domain, IEnumerable<double> range) =>
        new ScaleLinear<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleLinear(domain, range)</c> with a range of strings (colors…).</summary>
    public static ScaleLinear<string, string> ScaleLinear(IEnumerable<double> domain, IEnumerable<string> range) =>
        new ScaleLinear<string, string>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleLinear(domain, range)</c> with a dynamically typed range.</summary>
    public static ScaleLinear<object?, object?> ScaleLinear(IEnumerable<double> domain, IEnumerable<object?> range) =>
        new ScaleLinear<object?, object?>().Range(range).Domain(domain);
}
