// Port of d3-scale/src/quantile.js
namespace D3Net;

/// <summary>
/// A quantile scale (JS <c>d3.scaleQuantile</c>): maps a sampled input domain (a discrete set of numbers) to a
/// discrete range of <typeparamref name="TRange"/> values; the number of range values determines the number of
/// quantiles computed. Undefined/NaN input returns <see cref="Unknown()"/> (default JS undefined: NaN for double,
/// null for reference types).
/// </summary>
public sealed class ScaleQuantile<TRange>
{
    // export default function quantile() {
    //   var domain = [],
    //       range = [],
    //       thresholds = [],
    //       unknown;
    private double[] domain = [];
    private TRange[] range = [];
    private double[] thresholds = [];
    private TRange unknown = ScaleValue.Undefined<TRange>();

    internal ScaleQuantile() { }

    //   function rescale() {
    //     var i = 0, n = Math.max(1, range.length);
    //     thresholds = new Array(n - 1);
    //     while (++i < n) thresholds[i - 1] = threshold(domain, i / n);
    //     return scale;
    //   }
    private ScaleQuantile<TRange> Rescale()
    {
        int i = 0, n = Math.Max(1, range.Length);
        thresholds = new double[n - 1];
        while (++i < n) thresholds[i - 1] = D3.QuantileSorted(domain, (double)i / n) ?? double.NaN;
        return this;
    }

    //   function scale(x) {
    //     return x == null || isNaN(x = +x) ? unknown : range[bisect(thresholds, x)];
    //   }
    /// <summary>Given a value in the input domain, returns the corresponding value in the output range (JS <c>scale(value)</c>).</summary>
    public TRange Invoke(double value) => double.IsNaN(value) ? unknown : ScaleValue.At(range, D3.Bisect(thresholds, value));

    /// <summary>Like <see cref="Invoke(double)"/> with JS coercion of the input; null returns <see cref="Unknown()"/>.</summary>
    public TRange Invoke(object? value) => value is null ? unknown : Invoke(ScaleValue.ToNumber(value));

    //   scale.invertExtent = function(y) {
    //     var i = range.indexOf(y);
    //     return i < 0 ? [NaN, NaN] : [
    //       i > 0 ? thresholds[i - 1] : domain[0],
    //       i < thresholds.length ? thresholds[i] : domain[domain.length - 1]
    //     ];
    //   };
    /// <summary>
    /// Returns the extent of values in the domain [x0, x1] for the corresponding value in the range: the inverse
    /// mapping from range to domain (JS <c>scale.invertExtent(value)</c>). [NaN, NaN] if the value is not in the range.
    /// </summary>
    public double[] InvertExtent(TRange value)
    {
        var i = ScaleValue.IndexOf(range, value);
        return i < 0 ? [double.NaN, double.NaN] : [
            i > 0 ? thresholds[i - 1] : ScaleValue.At(domain, 0),
            i < thresholds.Length ? thresholds[i] : ScaleValue.At(domain, domain.Length - 1)
        ];
    }

    //   scale.domain = function(_) {
    //     if (!arguments.length) return domain.slice();
    //     domain = [];
    //     for (let d of _) if (d != null && !isNaN(d = +d)) domain.push(d);
    //     domain.sort(ascending);
    //     return rescale();
    //   };
    /// <summary>Returns a copy of the (sorted) domain (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => (double[])domain.Clone();

    /// <summary>
    /// Sets the domain to the given collection of sample values; NaN values are ignored and the values are sorted
    /// (JS <c>scale.domain(domain)</c>).
    /// </summary>
    public ScaleQuantile<TRange> Domain(IEnumerable<double> domain) => SetDomain(domain.Where(d => !double.IsNaN(d)));

    /// <summary>Sets the domain; null values and values that coerce (<c>+x</c>) to NaN are ignored.</summary>
    public ScaleQuantile<TRange> Domain(IEnumerable<object?> domain) =>
        SetDomain(domain.Where(d => d is not null).Select(ScaleValue.ToNumber).Where(d => !double.IsNaN(d)));

    private ScaleQuantile<TRange> SetDomain(IEnumerable<double> values)
    {
        var list = values.ToList();
        Js.StableSort(list, D3.Ascending);
        domain = [.. list];
        return Rescale();
    }

    //   scale.range = function(_) {
    //     return arguments.length ? (range = Array.from(_), rescale()) : range.slice();
    //   };
    /// <summary>Returns a copy of the range (JS <c>scale.range()</c>).</summary>
    public TRange[] Range() => (TRange[])range.Clone();

    /// <summary>Sets the discrete values in the range (JS <c>scale.range(range)</c>).</summary>
    public ScaleQuantile<TRange> Range(IEnumerable<TRange> range)
    {
        this.range = ScaleValue.ArrayFrom(range);
        return Rescale();
    }

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the output for undefined/NaN input (JS <c>scale.unknown()</c>).</summary>
    public TRange Unknown() => unknown;

    /// <summary>Sets the output for undefined/NaN input (JS <c>scale.unknown(value)</c>).</summary>
    public ScaleQuantile<TRange> Unknown(TRange value)
    {
        unknown = value;
        return this;
    }

    //   scale.quantiles = function() {
    //     return thresholds.slice();
    //   };
    /// <summary>Returns the quantile thresholds (JS <c>scale.quantiles()</c>).</summary>
    public double[] Quantiles() => (double[])thresholds.Clone();

    //   scale.copy = function() {
    //     return quantile()
    //         .domain(domain)
    //         .range(range)
    //         .unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleQuantile<TRange> Copy() => new ScaleQuantile<TRange>()
        .Domain(domain)
        .Range(range)
        .Unknown(unknown);

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, TRange>(ScaleQuantile<TRange> scale) => scale.Invoke;
}

public static partial class D3
{
    //   return initRange.apply(scale, arguments);

    /// <summary>Constructs a new quantile scale with an empty domain and an empty range (JS <c>d3.scaleQuantile()</c>).</summary>
    public static ScaleQuantile<double> ScaleQuantile() => new();

    /// <summary>Constructs a new quantile scale whose range values are of type T.</summary>
    public static ScaleQuantile<T> ScaleQuantile<T>() => new();

    /// <summary>JS <c>d3.scaleQuantile(range)</c>.</summary>
    public static ScaleQuantile<T> ScaleQuantile<T>(IEnumerable<T> range) => new D3Net.ScaleQuantile<T>().Range(range);

    /// <summary>JS <c>d3.scaleQuantile(domain, range)</c>.</summary>
    public static ScaleQuantile<T> ScaleQuantile<T>(IEnumerable<double> domain, IEnumerable<T> range) =>
        new D3Net.ScaleQuantile<T>().Range(range).Domain(domain);
}
