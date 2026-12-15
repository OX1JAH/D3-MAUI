// Port of d3-scale/src/pow.js
namespace D3Net;

/// <summary>The module-level functions of pow.js and the JS <c>powish(transform)</c> mixin state.</summary>
internal sealed class ScalePowish
{
    // function transformPow(exponent) {
    //   return function(x) {
    //     return x < 0 ? -Math.pow(-x, exponent) : Math.pow(x, exponent);
    //   };
    // }
    public static Func<double, double> TransformPow(double exponent) =>
        x => x < 0 ? -Js.Pow(-x, exponent) : Js.Pow(x, exponent);

    // function transformSqrt(x) {
    //   return x < 0 ? -Math.sqrt(-x) : Math.sqrt(x);
    // }
    public static double TransformSqrt(double x) => x < 0 ? -Js.Sqrt(-x) : Js.Sqrt(x);

    // function transformSquare(x) {
    //   return x < 0 ? -x * x : x * x;
    // }
    public static double TransformSquare(double x) => x < 0 ? -x * x : x * x;

    // export function powish(transform) {
    //   var scale = transform(identity, identity),
    //       exponent = 1;
    private readonly Action<Func<double, double>, Func<double, double>> transform;
    internal double Exponent = 1;

    public ScalePowish(Action<Func<double, double>, Func<double, double>> transform)
    {
        this.transform = transform;
        transform(ScaleContinuous.Identity, ScaleContinuous.Identity);
    }

    //   function rescale() {
    //     return exponent === 1 ? transform(identity, identity)
    //         : exponent === 0.5 ? transform(transformSqrt, transformSquare)
    //         : transform(transformPow(exponent), transformPow(1 / exponent));
    //   }
    private void Rescale()
    {
        if (Exponent == 1) transform(ScaleContinuous.Identity, ScaleContinuous.Identity);
        else if (Exponent == 0.5) transform(TransformSqrt, TransformSquare);
        else transform(TransformPow(Exponent), TransformPow(1 / Exponent));
    }

    //   scale.exponent = function(_) {
    //     return arguments.length ? (exponent = +_, rescale()) : exponent;
    //   };
    public void SetExponent(double value)
    {
        Exponent = value;
        Rescale();
    }
}

/// <summary>
/// A power scale (JS <c>d3.scalePow</c> / <c>d3.scaleSqrt</c>): like a linear scale, except that an exponential
/// transform is applied to the input domain value before the output range value is computed: <c>y = mx^k + b</c>.
/// Negative domain values are supported (the input and output are negated).
/// </summary>
public sealed class ScalePow<TRange, TOutput> : QuantitativeScale<ScalePow<TRange, TOutput>, TRange, TOutput>
{
    private readonly ScalePowish powish;

    internal ScalePow() => powish = new ScalePowish(Core.SetTransform);

    /// <summary>Returns the current exponent (default 1) (JS <c>pow.exponent()</c>).</summary>
    public double Exponent() => powish.Exponent;

    /// <summary>Sets the exponent (JS <c>pow.exponent(exponent)</c>).</summary>
    public ScalePow<TRange, TOutput> Exponent(double exponent)
    {
        powish.SetExponent(exponent);
        return this;
    }

    /// <summary>Returns approximately count representative values from the domain (JS <c>pow.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(Core.Domain, count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>pow.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(Core.Domain, count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>pow.nice(count)</c>).</summary>
    public ScalePow<TRange, TOutput> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, pow()).exponent(scale.exponent());
    // };
    /// <inheritdoc />
    public override ScalePow<TRange, TOutput> Copy() => CopyTo(new ScalePow<TRange, TOutput>()).Exponent(Exponent());
}

public static partial class D3
{
    // export default function pow() {
    //   var scale = powish(transformer());
    //   scale.copy = function() { return copy(scale, pow()).exponent(scale.exponent()); };
    //   initRange.apply(scale, arguments);
    //   return scale;
    // }
    //
    // export function sqrt() {
    //   return pow.apply(null, arguments).exponent(0.5);
    // }

    /// <summary>
    /// Constructs a new power scale with the domain [0, 1], the range [0, 1], the exponent 1, the default
    /// interpolator and clamping disabled (JS <c>d3.scalePow()</c>).
    /// </summary>
    public static ScalePow<double, double> ScalePow() => new();

    /// <summary>Constructs a power scale whose range values and outputs are of type T.</summary>
    public static ScalePow<T, T> ScalePow<T>() => new();

    /// <summary>Constructs a power scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScalePow<TRange, TOutput> ScalePow<TRange, TOutput>() => new();

    /// <summary>JS <c>d3.scalePow(range)</c>.</summary>
    public static ScalePow<double, double> ScalePow(IEnumerable<double> range) => new ScalePow<double, double>().Range(range);

    /// <summary>JS <c>d3.scalePow(range)</c> with a range of strings.</summary>
    public static ScalePow<string, string> ScalePow(IEnumerable<string> range) => new ScalePow<string, string>().Range(range);

    /// <summary>JS <c>d3.scalePow(range)</c> with a dynamically typed range.</summary>
    public static ScalePow<object?, object?> ScalePow(IEnumerable<object?> range) => new ScalePow<object?, object?>().Range(range);

    /// <summary>JS <c>d3.scalePow(domain, range)</c>.</summary>
    public static ScalePow<double, double> ScalePow(IEnumerable<double> domain, IEnumerable<double> range) =>
        new ScalePow<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scalePow(domain, range)</c> with a range of strings.</summary>
    public static ScalePow<string, string> ScalePow(IEnumerable<double> domain, IEnumerable<string> range) =>
        new ScalePow<string, string>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scalePow(domain, range)</c> with a dynamically typed range.</summary>
    public static ScalePow<object?, object?> ScalePow(IEnumerable<double> domain, IEnumerable<object?> range) =>
        new ScalePow<object?, object?>().Range(range).Domain(domain);

    /// <summary>
    /// Constructs a new power scale with the exponent 0.5 (JS <c>d3.scaleSqrt()</c>, i.e. <c>scalePow().exponent(0.5)</c>).
    /// </summary>
    public static ScalePow<double, double> ScaleSqrt() => ScalePow().Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt()</c> whose range values and outputs are of type T.</summary>
    public static ScalePow<T, T> ScaleSqrt<T>() => ScalePow<T>().Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt()</c> with range values of type TRange interpolated to TOutput.</summary>
    public static ScalePow<TRange, TOutput> ScaleSqrt<TRange, TOutput>() => ScalePow<TRange, TOutput>().Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(range)</c>.</summary>
    public static ScalePow<double, double> ScaleSqrt(IEnumerable<double> range) => ScalePow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(range)</c> with a range of strings.</summary>
    public static ScalePow<string, string> ScaleSqrt(IEnumerable<string> range) => ScalePow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(range)</c> with a dynamically typed range.</summary>
    public static ScalePow<object?, object?> ScaleSqrt(IEnumerable<object?> range) => ScalePow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(domain, range)</c>.</summary>
    public static ScalePow<double, double> ScaleSqrt(IEnumerable<double> domain, IEnumerable<double> range) => ScalePow(domain, range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(domain, range)</c> with a range of strings.</summary>
    public static ScalePow<string, string> ScaleSqrt(IEnumerable<double> domain, IEnumerable<string> range) => ScalePow(domain, range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSqrt(domain, range)</c> with a dynamically typed range.</summary>
    public static ScalePow<object?, object?> ScaleSqrt(IEnumerable<double> domain, IEnumerable<object?> range) => ScalePow(domain, range).Exponent(0.5);
}
