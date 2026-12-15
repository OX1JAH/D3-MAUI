// Port of d3-scale/src/sequentialQuantile.js
namespace D3Net;

/// <summary>
/// A sequential quantile scale (JS <c>d3.scaleSequentialQuantile</c>): maps a sampled numeric domain to the
/// interpolator's [0, 1] by the p-quantile of the input value within the sorted domain. NaN (or undefined) input
/// returns JS undefined (NaN for double output, null for reference types); there is no unknown setter.
/// </summary>
public sealed class ScaleSequentialQuantile<T>
{
    // export default function sequentialQuantile() {
    //   var domain = [],
    //       interpolator = identity;
    private double[] domain = [];
    private Func<double, T> interpolator = ScaleInterpolator<T>.Identity;

    internal ScaleSequentialQuantile() { }

    //   function scale(x) {
    //     if (x != null && !isNaN(x = +x)) return interpolator((bisect(domain, x, 1) - 1) / (domain.length - 1));
    //   }
    /// <summary>Returns the interpolated value for the quantile of the given value (JS <c>scale(value)</c>).</summary>
    public T Invoke(double value) =>
        !double.IsNaN(value) ? interpolator((double)(D3.Bisect(domain, value, 1) - 1) / (domain.Length - 1)) : ScaleValue.Undefined<T>();

    /// <summary>Like <see cref="Invoke(double)"/> with JS coercion of the input (null = undefined).</summary>
    public T Invoke(object? value) => value is not null ? Invoke(ScaleValue.ToNumber(value)) : ScaleValue.Undefined<T>();

    //   scale.domain = function(_) {
    //     if (!arguments.length) return domain.slice();
    //     domain = [];
    //     for (let d of _) if (d != null && !isNaN(d = +d)) domain.push(d);
    //     domain.sort(ascending);
    //     return scale;
    //   };
    /// <summary>Returns a copy of the (sorted) domain (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => (double[])domain.Clone();

    /// <summary>Sets the domain to the given sample values; NaN values are ignored and the values sorted (JS <c>scale.domain(domain)</c>).</summary>
    public ScaleSequentialQuantile<T> Domain(IEnumerable<double> domain) => SetDomain(domain.Where(d => !double.IsNaN(d)));

    /// <summary>Sets the domain; null values and values that coerce (<c>+x</c>) to NaN are ignored.</summary>
    public ScaleSequentialQuantile<T> Domain(IEnumerable<object?> domain) =>
        SetDomain(domain.Where(d => d is not null).Select(ScaleValue.ToNumber).Where(d => !double.IsNaN(d)));

    private ScaleSequentialQuantile<T> SetDomain(IEnumerable<double> values)
    {
        var list = values.ToList();
        Js.StableSort(list, D3.Ascending);
        domain = [.. list];
        return this;
    }

    //   scale.interpolator = function(_) {
    //     return arguments.length ? (interpolator = _, scale) : interpolator;
    //   };
    /// <summary>Returns the interpolator (JS <c>scale.interpolator()</c>).</summary>
    public Func<double, T> Interpolator() => interpolator;

    /// <summary>Sets the interpolator (JS <c>scale.interpolator(interpolator)</c>).</summary>
    public ScaleSequentialQuantile<T> Interpolator(Func<double, T> interpolator)
    {
        this.interpolator = interpolator;
        return this;
    }

    //   scale.range = function() {
    //     return domain.map((d, i) => interpolator(i / (domain.length - 1)));
    //   };
    /// <summary>Returns the interpolator applied to i / (n − 1) for each domain index i (JS <c>scale.range()</c>).</summary>
    public T[] Range() => domain.Select((d, i) => interpolator((double)i / (domain.Length - 1))).ToArray();

    //   scale.quantiles = function(n) {
    //     return Array.from({length: n + 1}, (_, i) => quantile(domain, i / n));
    //   };
    /// <summary>
    /// Returns an array of n + 1 quantiles of the domain (JS <c>scale.quantiles(n)</c>); an undefined quantile (empty
    /// domain) is NaN.
    /// </summary>
    public double[] Quantiles(int n)
    {
        if (n + 1 < 0) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        return Enumerable.Range(0, n + 1).Select(i => D3.Quantile(domain, (double)i / n) ?? double.NaN).ToArray();
    }

    //   scale.copy = function() {
    //     return sequentialQuantile(interpolator).domain(domain);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleSequentialQuantile<T> Copy() => new ScaleSequentialQuantile<T>().Interpolator(interpolator).Domain(domain);

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, T>(ScaleSequentialQuantile<T> scale) => scale.Invoke;
}

public static partial class D3
{
    //   return initInterpolator.apply(scale, arguments);
    //
    // C#: initInterpolator(range) calls scale.range(range), which for this scale ignores its argument (it is a
    // getter only), so the range overloads are no-ops in JS and are not provided here.

    /// <summary>Constructs a new sequential quantile scale with an empty domain and the identity interpolator (JS <c>d3.scaleSequentialQuantile()</c>).</summary>
    public static ScaleSequentialQuantile<double> ScaleSequentialQuantile() => new();

    /// <summary>Constructs a new sequential quantile scale whose output is of type T.</summary>
    public static ScaleSequentialQuantile<T> ScaleSequentialQuantile<T>() => new();

    /// <summary>JS <c>d3.scaleSequentialQuantile(interpolator)</c>.</summary>
    public static ScaleSequentialQuantile<T> ScaleSequentialQuantile<T>(Func<double, T> interpolator) =>
        new D3Net.ScaleSequentialQuantile<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialQuantile(domain, interpolator)</c>.</summary>
    public static ScaleSequentialQuantile<T> ScaleSequentialQuantile<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleSequentialQuantile<T>().Domain(domain).Interpolator(interpolator);
}
