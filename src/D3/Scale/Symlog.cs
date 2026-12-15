// Port of d3-scale/src/symlog.js
namespace D3Net;

/// <summary>The module-level functions of symlog.js and the JS <c>symlogish(transform)</c> mixin state.</summary>
internal sealed class ScaleSymlogish
{
    // function transformSymlog(c) {
    //   return function(x) {
    //     return Math.sign(x) * Math.log1p(Math.abs(x / c));
    //   };
    // }
    public static Func<double, double> TransformSymlog(double c) => x => Js.Sign(x) * Js.Log1p(Math.Abs(x / c));

    // function transformSymexp(c) {
    //   return function(x) {
    //     return Math.sign(x) * Math.expm1(Math.abs(x)) * c;
    //   };
    // }
    public static Func<double, double> TransformSymexp(double c) => x => Js.Sign(x) * Js.Expm1(Math.Abs(x)) * c;

    // export function symlogish(transform) {
    //   var c = 1, scale = transform(transformSymlog(c), transformSymexp(c));
    private readonly Action<Func<double, double>, Func<double, double>> transform;
    internal double C = 1;

    public ScaleSymlogish(Action<Func<double, double>, Func<double, double>> transform)
    {
        this.transform = transform;
        transform(TransformSymlog(C), TransformSymexp(C));
    }

    //   scale.constant = function(_) {
    //     return arguments.length ? transform(transformSymlog(c = +_), transformSymexp(c)) : c;
    //   };
    public void SetConstant(double value)
    {
        transform(TransformSymlog(C = value), TransformSymexp(C));
    }
}

/// <summary>
/// A symmetric log scale (JS <c>d3.scaleSymlog</c>): a bi-symmetric log transformation for wide-range data
/// (Webber, 2012), linear near zero (within ±constant) and logarithmic farther out. It accepts domains spanning
/// zero.
/// </summary>
public sealed class ScaleSymlog<TRange, TOutput> : QuantitativeScale<ScaleSymlog<TRange, TOutput>, TRange, TOutput>
{
    private readonly ScaleSymlogish symlogish;

    internal ScaleSymlog() => symlogish = new ScaleSymlogish(Core.SetTransform);

    /// <summary>Returns the symlog constant (default 1) (JS <c>symlog.constant()</c>).</summary>
    public double Constant() => symlogish.C;

    /// <summary>Sets the symlog constant (JS <c>symlog.constant(constant)</c>).</summary>
    public ScaleSymlog<TRange, TOutput> Constant(double constant)
    {
        symlogish.SetConstant(constant);
        return this;
    }

    /// <summary>Returns approximately count representative values from the domain (JS <c>symlog.ticks(count)</c>, linear ticks).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(Core.Domain, count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>symlog.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(Core.Domain, count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>symlog.nice(count)</c>).</summary>
    public ScaleSymlog<TRange, TOutput> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, symlog()).constant(scale.constant());
    // };
    /// <inheritdoc />
    public override ScaleSymlog<TRange, TOutput> Copy() => CopyTo(new ScaleSymlog<TRange, TOutput>()).Constant(Constant());
}

public static partial class D3
{
    // export default function symlog() {
    //   var scale = symlogish(transformer());
    //   scale.copy = function() { return copy(scale, symlog()).constant(scale.constant()); };
    //   return initRange.apply(scale, arguments);
    // }

    /// <summary>
    /// Constructs a new continuous scale with the specified domain and range, the constant 1, the default
    /// interpolator and clamping disabled (JS <c>d3.scaleSymlog()</c>).
    /// </summary>
    public static ScaleSymlog<double, double> ScaleSymlog() => new();

    /// <summary>Constructs a symlog scale whose range values and outputs are of type T.</summary>
    public static ScaleSymlog<T, T> ScaleSymlog<T>() => new();

    /// <summary>Constructs a symlog scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScaleSymlog<TRange, TOutput> ScaleSymlog<TRange, TOutput>() => new();

    /// <summary>JS <c>d3.scaleSymlog(range)</c>.</summary>
    public static ScaleSymlog<double, double> ScaleSymlog(IEnumerable<double> range) => new ScaleSymlog<double, double>().Range(range);

    /// <summary>JS <c>d3.scaleSymlog(range)</c> with a range of strings.</summary>
    public static ScaleSymlog<string, string> ScaleSymlog(IEnumerable<string> range) => new ScaleSymlog<string, string>().Range(range);

    /// <summary>JS <c>d3.scaleSymlog(range)</c> with a dynamically typed range.</summary>
    public static ScaleSymlog<object?, object?> ScaleSymlog(IEnumerable<object?> range) => new ScaleSymlog<object?, object?>().Range(range);

    /// <summary>JS <c>d3.scaleSymlog(domain, range)</c>.</summary>
    public static ScaleSymlog<double, double> ScaleSymlog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new ScaleSymlog<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleSymlog(domain, range)</c> with a range of strings.</summary>
    public static ScaleSymlog<string, string> ScaleSymlog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new ScaleSymlog<string, string>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleSymlog(domain, range)</c> with a dynamically typed range.</summary>
    public static ScaleSymlog<object?, object?> ScaleSymlog(IEnumerable<double> domain, IEnumerable<object?> range) =>
        new ScaleSymlog<object?, object?>().Range(range).Domain(domain);
}
