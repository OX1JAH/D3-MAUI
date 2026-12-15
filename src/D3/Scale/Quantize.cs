// Port of d3-scale/src/quantize.js
namespace D3Net;

/// <summary>
/// A quantize scale (JS <c>d3.scaleQuantize</c>): like a linear scale, except it uses a discrete rather than
/// continuous range. The continuous input domain is divided into uniform segments based on the number of values in
/// the output range. Undefined/NaN input returns <see cref="Unknown()"/>.
/// </summary>
public sealed class ScaleQuantize<TRange>
{
    // export default function quantize() {
    //   var x0 = 0,
    //       x1 = 1,
    //       n = 1,
    //       domain = [0.5],
    //       range = [0, 1],
    //       unknown;
    private double x0 = 0, x1 = 1;
    private int n = 1;
    private double[] domain = [0.5];
    private TRange[] range = [ScaleValue.FromNumber<TRange>(0), ScaleValue.FromNumber<TRange>(1)];
    private TRange unknown = ScaleValue.Undefined<TRange>();

    internal ScaleQuantize() { }

    //   function scale(x) {
    //     return x != null && x <= x ? range[bisect(domain, x, 0, n)] : unknown;
    //   }
    /// <summary>Given a value in the input domain, returns the corresponding value in the output range (JS <c>scale(value)</c>).</summary>
    public TRange Invoke(double value) => !double.IsNaN(value) ? ScaleValue.At(range, D3.Bisect(domain, value, 0, n)) : unknown;

    /// <summary>
    /// Like <see cref="Invoke(double)"/> for a dynamically typed input: JS <c>x != null &amp;&amp; x &lt;= x</c>, then
    /// the bisection compares it as a number.
    /// </summary>
    public TRange Invoke(object? value) =>
        value is not null && ArrayJs.Le(value, value) ? ScaleValue.At(range, D3.Bisect(domain, ScaleValue.ToNumber(value), 0, n)) : unknown;

    //   function rescale() {
    //     var i = -1;
    //     domain = new Array(n);
    //     while (++i < n) domain[i] = ((i + 1) * x1 - (i - n) * x0) / (n + 1);
    //     return scale;
    //   }
    private ScaleQuantize<TRange> Rescale()
    {
        var i = -1;
        if (n < 0) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        domain = new double[n];
        while (++i < n) domain[i] = ((i + 1) * x1 - (double)(i - n) * x0) / (n + 1);
        return this;
    }

    //   scale.domain = function(_) {
    //     return arguments.length ? ([x0, x1] = _, x0 = +x0, x1 = +x1, rescale()) : [x0, x1];
    //   };
    /// <summary>Returns the domain [x0, x1] (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => [x0, x1];

    /// <summary>Sets the domain to the first two values of the given numbers (JS <c>scale.domain(domain)</c>).</summary>
    public ScaleQuantize<TRange> Domain(IEnumerable<double> domain)
    {
        var d = ScaleValue.Destructure(domain, 2);
        x0 = d[0];
        x1 = d[1];
        return Rescale();
    }

    /// <summary>Sets the domain to the first two values, coerced with JS <c>+x</c>.</summary>
    public ScaleQuantize<TRange> Domain(IEnumerable<object?> domain)
    {
        var d = ScaleValue.Destructure(domain, 2);
        x0 = ScaleValue.ToNumber(d[0]);
        x1 = ScaleValue.ToNumber(d[1]);
        return Rescale();
    }

    //   scale.range = function(_) {
    //     return arguments.length ? (n = (range = Array.from(_)).length - 1, rescale()) : range.slice();
    //   };
    /// <summary>Returns a copy of the range (JS <c>scale.range()</c>).</summary>
    public TRange[] Range() => (TRange[])range.Clone();

    /// <summary>Sets the discrete values of the range (JS <c>scale.range(range)</c>).</summary>
    public ScaleQuantize<TRange> Range(IEnumerable<TRange> range)
    {
        n = (this.range = ScaleValue.ArrayFrom(range)).Length - 1;
        return Rescale();
    }

    //   scale.invertExtent = function(y) {
    //     var i = range.indexOf(y);
    //     return i < 0 ? [NaN, NaN]
    //         : i < 1 ? [x0, domain[0]]
    //         : i >= n ? [domain[n - 1], x1]
    //         : [domain[i - 1], domain[i]];
    //   };
    /// <summary>
    /// Returns the extent of values in the domain [x0, x1] for the corresponding value in the range (JS
    /// <c>scale.invertExtent(value)</c>); [NaN, NaN] if the value is not in the range.
    /// </summary>
    public double[] InvertExtent(TRange value)
    {
        var i = ScaleValue.IndexOf(range, value);
        return i < 0 ? [double.NaN, double.NaN]
            : i < 1 ? [x0, ScaleValue.At(domain, 0)]
            : i >= n ? [ScaleValue.At(domain, n - 1), x1]
            : [domain[i - 1], domain[i]];
    }

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : scale;
    //   };
    /// <summary>
    /// Returns the output for undefined/NaN input (JS <c>scale.unknown()</c>). Note: d3-scale 4.0.3's getter returns
    /// the scale itself (a bug); the C# getter returns the unknown value, as documented by d3.
    /// </summary>
    public TRange Unknown() => unknown;

    /// <summary>Sets the output for undefined/NaN input (JS <c>scale.unknown(value)</c>).</summary>
    public ScaleQuantize<TRange> Unknown(TRange value)
    {
        unknown = value;
        return this;
    }

    //   scale.thresholds = function() {
    //     return domain.slice();
    //   };
    /// <summary>Returns the computed thresholds within the domain (JS <c>scale.thresholds()</c>).</summary>
    public double[] Thresholds() => (double[])domain.Clone();

    //   scale.copy = function() {
    //     return quantize()
    //         .domain([x0, x1])
    //         .range(range)
    //         .unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleQuantize<TRange> Copy() => new ScaleQuantize<TRange>()
        .Domain([x0, x1])
        .Range(range)
        .Unknown(unknown);

    //   return initRange.apply(linearish(scale), arguments);
    /// <summary>Returns approximately count representative values from the domain (JS <c>quantize.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(Domain(), count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>quantize.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(Domain(), count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>quantize.nice(count)</c>).</summary>
    public ScaleQuantize<TRange> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, TRange>(ScaleQuantize<TRange> scale) => scale.Invoke;
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new quantize scale with the domain [0, 1] and the range [0, 1] (JS <c>d3.scaleQuantize()</c>).
    /// </summary>
    public static ScaleQuantize<double> ScaleQuantize() => new();

    /// <summary>Constructs a new quantize scale whose range values are of type T (default range [0, 1] converted to T).</summary>
    public static ScaleQuantize<T> ScaleQuantize<T>() => new();

    /// <summary>JS <c>d3.scaleQuantize(range)</c>.</summary>
    public static ScaleQuantize<T> ScaleQuantize<T>(IEnumerable<T> range) => new D3Net.ScaleQuantize<T>().Range(range);

    /// <summary>JS <c>d3.scaleQuantize(domain, range)</c>.</summary>
    public static ScaleQuantize<T> ScaleQuantize<T>(IEnumerable<double> domain, IEnumerable<T> range) =>
        new D3Net.ScaleQuantize<T>().Range(range).Domain(domain);
}
