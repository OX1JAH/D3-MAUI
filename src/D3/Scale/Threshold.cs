// Port of d3-scale/src/threshold.js
namespace D3Net;

/// <summary>
/// A threshold scale (JS <c>d3.scaleThreshold</c>): like a quantize scale, except it maps arbitrary subsets of the
/// domain to discrete values in the range. The domain values (of type <typeparamref name="TDomain"/>, any orderable
/// type: numbers, strings, dates…) are the thresholds, compared with JS <c>&lt;</c> semantics.
/// </summary>
public sealed class ScaleThreshold<TDomain, TRange>
{
    // export default function threshold() {
    //   var domain = [0.5],
    //       range = [0, 1],
    //       unknown,
    //       n = 1;
    private TDomain[] domain = [ScaleValue.FromNumber<TDomain>(0.5)];
    private TRange[] range = [ScaleValue.FromNumber<TRange>(0), ScaleValue.FromNumber<TRange>(1)];
    private TRange unknown = ScaleValue.Undefined<TRange>();
    private int n = 1;

    internal ScaleThreshold() { }

    //   function scale(x) {
    //     return x != null && x <= x ? range[bisect(domain, x, 0, n)] : unknown;
    //   }
    /// <summary>
    /// Given a value in the input domain, returns the corresponding value in the output range (JS <c>scale(value)</c>);
    /// null or unorderable (NaN) input returns <see cref="Unknown()"/>.
    /// </summary>
    public TRange Invoke(TDomain value) =>
        value is not null && ArrayJs.Le(value, value) ? ScaleValue.At(range, D3.Bisect(domain, value, 0, n)) : unknown;

    //   scale.domain = function(_) {
    //     return arguments.length ? (domain = Array.from(_), n = Math.min(domain.length, range.length - 1), scale) : domain.slice();
    //   };
    /// <summary>Returns a copy of the domain (JS <c>scale.domain()</c>).</summary>
    public TDomain[] Domain() => (TDomain[])domain.Clone();

    /// <summary>
    /// Sets the thresholds (JS <c>scale.domain(domain)</c>): values in ascending order; with N thresholds the range
    /// should have N + 1 values.
    /// </summary>
    public ScaleThreshold<TDomain, TRange> Domain(IEnumerable<TDomain> domain)
    {
        this.domain = ScaleValue.ArrayFrom(domain);
        n = Math.Min(this.domain.Length, range.Length - 1);
        return this;
    }

    //   scale.range = function(_) {
    //     return arguments.length ? (range = Array.from(_), n = Math.min(domain.length, range.length - 1), scale) : range.slice();
    //   };
    /// <summary>Returns a copy of the range (JS <c>scale.range()</c>).</summary>
    public TRange[] Range() => (TRange[])range.Clone();

    /// <summary>Sets the range (JS <c>scale.range(range)</c>).</summary>
    public ScaleThreshold<TDomain, TRange> Range(IEnumerable<TRange> range)
    {
        this.range = ScaleValue.ArrayFrom(range);
        n = Math.Min(domain.Length, this.range.Length - 1);
        return this;
    }

    //   scale.invertExtent = function(y) {
    //     var i = range.indexOf(y);
    //     return [domain[i - 1], domain[i]];
    //   };
    /// <summary>
    /// Returns the extent of values in the domain [x0, x1] for the corresponding value in the range (JS
    /// <c>scale.invertExtent(value)</c>); an undefined bound (outside the thresholds) is JS undefined (NaN for a
    /// double domain, null for a reference type).
    /// </summary>
    public TDomain[] InvertExtent(TRange value)
    {
        var i = ScaleValue.IndexOf(range, value);
        return [ScaleValue.At(domain, i - 1), ScaleValue.At(domain, i)];
    }

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the output for undefined/unorderable input (JS <c>scale.unknown()</c>).</summary>
    public TRange Unknown() => unknown;

    /// <summary>Sets the output for undefined/unorderable input (JS <c>scale.unknown(value)</c>).</summary>
    public ScaleThreshold<TDomain, TRange> Unknown(TRange value)
    {
        unknown = value;
        return this;
    }

    //   scale.copy = function() {
    //     return threshold()
    //         .domain(domain)
    //         .range(range)
    //         .unknown(unknown);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleThreshold<TDomain, TRange> Copy() => new ScaleThreshold<TDomain, TRange>()
        .Domain(domain)
        .Range(range)
        .Unknown(unknown);

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<TDomain, TRange>(ScaleThreshold<TDomain, TRange> scale) => scale.Invoke;
}

public static partial class D3
{
    //   return initRange.apply(scale, arguments);

    /// <summary>Constructs a new threshold scale with the domain [0.5] and the range [0, 1] (JS <c>d3.scaleThreshold()</c>).</summary>
    public static ScaleThreshold<double, double> ScaleThreshold() => new();

    /// <summary>Constructs a new threshold scale with thresholds of type TDomain and range values of type TRange.</summary>
    public static ScaleThreshold<TDomain, TRange> ScaleThreshold<TDomain, TRange>() => new();

    /// <summary>JS <c>d3.scaleThreshold(range)</c>.</summary>
    public static ScaleThreshold<TDomain, TRange> ScaleThreshold<TDomain, TRange>(IEnumerable<TRange> range) =>
        new D3Net.ScaleThreshold<TDomain, TRange>().Range(range);

    /// <summary>JS <c>d3.scaleThreshold(domain, range)</c>.</summary>
    public static ScaleThreshold<TDomain, TRange> ScaleThreshold<TDomain, TRange>(IEnumerable<TDomain> domain, IEnumerable<TRange> range) =>
        new D3Net.ScaleThreshold<TDomain, TRange>().Range(range).Domain(domain);
}
