// Port of d3-scale/src/continuous.js
namespace D3Net;

/// <summary>The module-level functions of continuous.js (identity, normalize, clamper, bimap, polymap).</summary>
internal static class ScaleContinuous
{
    // var unit = [0, 1];

    // export function identity(x) {
    //   return x;
    // }
    public static double Identity(double x) => x;

    // function normalize(a, b) {
    //   return (b -= (a = +a))
    //       ? function(x) { return (x - a) / b; }
    //       : constant(isNaN(b) ? NaN : 0.5);
    // }
    public static Func<double, double> Normalize(double a, double b)
    {
        return Js.Truthy(b -= a)
            ? x => (x - a) / b
            : ScaleConstant.Constant(double.IsNaN(b) ? double.NaN : 0.5);
    }

    // function clamper(a, b) {
    //   var t;
    //   if (a > b) t = a, a = b, b = t;
    //   return function(x) { return Math.max(a, Math.min(b, x)); };
    // }
    public static Func<double, double> Clamper(double a, double b)
    {
        if (a > b) (a, b) = (b, a);
        return x => Js.Max(a, Js.Min(b, x));
    }

    // normalize(a, b)(x) takes a domain value x in [a,b] and returns the corresponding parameter t in [0,1].
    // interpolate(a, b)(t) takes a parameter t in [0,1] and returns the corresponding range value x in [a,b].
    // function bimap(domain, range, interpolate) {
    //   var d0 = domain[0], d1 = domain[1], r0 = range[0], r1 = range[1];
    //   if (d1 < d0) d0 = normalize(d1, d0), r0 = interpolate(r1, r0);
    //   else d0 = normalize(d0, d1), r0 = interpolate(r0, r1);
    //   return function(x) { return r0(d0(x)); };
    // }
    //
    // C#: generic over the "domain" element type TD (double for the forward mapping; the range type for invert,
    // whose values are compared with JS `<` and coerced with `+`), with `lt` = JS `<` and `num` = JS `+x`.
    public static Func<TD, TO> Bimap<TD, TR, TO>(IReadOnlyList<TD> domain, IReadOnlyList<TR> range,
        Func<TR, TR, Func<double, TO>> interpolate, Func<TD, TD, bool> lt, Func<TD, double> num)
    {
        TD d0 = ScaleValue.At(domain, 0), d1 = ScaleValue.At(domain, 1);
        TR r0 = ScaleValue.At(range, 0), r1 = ScaleValue.At(range, 1);
        Func<double, double> n;
        Func<double, TO> r;
        if (lt(d1, d0)) { n = Normalize(num(d1), num(d0)); r = interpolate(r1, r0); }
        else { n = Normalize(num(d0), num(d1)); r = interpolate(r0, r1); }
        return x => r(n(num(x)));
    }

    // function polymap(domain, range, interpolate) {
    //   var j = Math.min(domain.length, range.length) - 1,
    //       d = new Array(j),
    //       r = new Array(j),
    //       i = -1;
    //
    //   // Reverse descending domains.
    //   if (domain[j] < domain[0]) {
    //     domain = domain.slice().reverse();
    //     range = range.slice().reverse();
    //   }
    //
    //   while (++i < j) {
    //     d[i] = normalize(domain[i], domain[i + 1]);
    //     r[i] = interpolate(range[i], range[i + 1]);
    //   }
    //
    //   return function(x) {
    //     var i = bisect(domain, x, 1, j) - 1;
    //     return r[i](d[i](x));
    //   };
    // }
    public static Func<TD, TO> Polymap<TD, TR, TO>(IReadOnlyList<TD> domain, IReadOnlyList<TR> range,
        Func<TR, TR, Func<double, TO>> interpolate, Func<TD, TD, bool> lt, Func<TD, double> num)
    {
        int j = Math.Min(domain.Count, range.Count) - 1,
            i = -1;
        var d = new Func<double, double>[j];
        var r = new Func<double, TO>[j];

        // Reverse descending domains.
        if (lt(domain[j], domain[0]))
        {
            domain = Enumerable.Reverse(domain).ToArray();
            range = Enumerable.Reverse(range).ToArray();
        }

        while (++i < j)
        {
            d[i] = Normalize(num(domain[i]), num(domain[i + 1]));
            r[i] = interpolate(range[i], range[i + 1]);
        }

        var dom = domain;
        return x =>
        {
            var k = D3.Bisect(dom, x, 1, j) - 1;
            return r[k](d[k](num(x)));
        };
    }

    /// <summary>JS <c>a &lt; b</c> on numbers.</summary>
    public static bool NumberLt(double a, double b) => a < b;

    /// <summary>JS <c>a &lt; b</c> on arbitrary values.</summary>
    public static bool ValueLt(object? a, object? b) => ArrayJs.Lt(a, b);
}

/// <summary>
/// The closure state of JS <c>transformer()</c>: domain (numbers), range (values of TRange), interpolate, transform /
/// untransform, unknown, clamp, and the cached piecewise output/input functions, with <c>rescale</c>,
/// <c>scale(x)</c> and <c>scale.invert(y)</c>.
/// </summary>
internal sealed class ContinuousTransformer<TRange, TOutput>
{
    //   var domain = unit,
    //       range = unit,
    //       interpolate = interpolateValue,
    //       transform,
    //       untransform,
    //       unknown,
    //       clamp = identity,
    //       piecewise,
    //       output,
    //       input;
    internal double[] Domain = [0, 1];
    internal TRange[] Range = [ScaleValue.FromNumber<TRange>(0), ScaleValue.FromNumber<TRange>(1)];
    internal Func<TRange, TRange, Func<double, TOutput>> Interpolate = ScaleInterpolate<TRange, TOutput>.Value;
    private Func<double, double> transform = ScaleContinuous.Identity;
    private Func<double, double> untransform = ScaleContinuous.Identity;
    internal TOutput Unknown = ScaleValue.Undefined<TOutput>();
    internal bool ClampEnabled; // clamp !== identity
    private Func<double, double> clamp = ScaleContinuous.Identity;
    private bool poly; // piecewise = polymap (else bimap)
    private Func<double, TOutput>? output;
    private Func<double, double>? input;
    private Func<object?, double>? inputValues;

    // function rescale() {
    //   var n = Math.min(domain.length, range.length);
    //   if (clamp !== identity) clamp = clamper(domain[0], domain[n - 1]);
    //   piecewise = n > 2 ? polymap : bimap;
    //   output = input = null;
    //   return scale;
    // }
    internal void Rescale()
    {
        var n = Math.Min(Domain.Length, Range.Length);
        if (ClampEnabled) clamp = ScaleContinuous.Clamper(ScaleValue.At(Domain, 0), ScaleValue.At(Domain, n - 1));
        else clamp = ScaleContinuous.Identity;
        poly = n > 2;
        output = null;
        input = null;
        inputValues = null;
    }

    // function scale(x) {
    //   return x == null || isNaN(x = +x) ? unknown : (output || (output = piecewise(domain.map(transform), range, interpolate)))(transform(clamp(x)));
    // }
    internal TOutput Scale(double x)
    {
        if (double.IsNaN(x)) return Unknown;
        output ??= Piecewise(Domain.Select(transform).ToArray(), Range, Interpolate, ScaleContinuous.NumberLt, ScaleContinuous.Identity);
        return output(transform(clamp(x)));
    }

    internal TOutput Scale(object? x) => x is null ? Unknown : Scale(ScaleValue.ToNumber(x));

    // scale.invert = function(y) {
    //   return clamp(untransform((input || (input = piecewise(range, domain.map(transform), interpolateNumber)))(y)));
    // };
    internal double Invert(double y)
    {
        if (typeof(TRange) == typeof(double))
        {
            input ??= Piecewise((double[])(object)Range, Domain.Select(transform).ToArray(), D3.InterpolateNumber,
                ScaleContinuous.NumberLt, ScaleContinuous.Identity);
            return clamp(untransform(input(y)));
        }
        return Invert((object?)y);
    }

    internal double Invert(object? y)
    {
        if (typeof(TRange) == typeof(double)) return Invert(ScaleValue.ToNumber(y));
        inputValues ??= Piecewise(Range.Select(ScaleValue.Box).ToArray(), Domain.Select(transform).ToArray(), D3.InterpolateNumber,
            ScaleContinuous.ValueLt, ScaleValue.ToNumber);
        return clamp(untransform(inputValues(y)));
    }

    private Func<TD, TO> Piecewise<TD, TR, TO>(IReadOnlyList<TD> domain, IReadOnlyList<TR> range,
        Func<TR, TR, Func<double, TO>> interpolate, Func<TD, TD, bool> lt, Func<TD, double> num) =>
        poly
            ? ScaleContinuous.Polymap(domain, range, interpolate, lt, num)
            : ScaleContinuous.Bimap(domain, range, interpolate, lt, num);

    // scale.clamp = function(_) {
    //   return arguments.length ? (clamp = _ ? true : identity, rescale()) : clamp !== identity;
    // };
    internal void SetClamp(bool value)
    {
        ClampEnabled = value;
        Rescale();
    }

    // return function(t, u) {
    //   transform = t, untransform = u;
    //   return rescale();
    // };
    internal void SetTransform(Func<double, double> t, Func<double, double> u)
    {
        transform = t;
        untransform = u;
        Rescale();
    }
}

/// <summary>
/// Base class of the continuous scales (linear, pow, sqrt, log, symlog, time, utc): a port of JS
/// <c>transformer()</c>/<c>continuous()</c>. The scale maps a continuous numeric input (the domain) to a
/// continuous output (the range, of type <typeparamref name="TRange"/>, interpolated to
/// <typeparamref name="TOutput"/>). Call it with <see cref="Invoke(double)"/>.
/// </summary>
/// <typeparam name="TSelf">The concrete scale type, returned by the setters for chaining.</typeparam>
/// <typeparam name="TRange">The type of the range values (double for numbers, string for colors, …).</typeparam>
/// <typeparam name="TOutput">The type of the interpolated output values.</typeparam>
public abstract class ContinuousScale<TSelf, TRange, TOutput>
    where TSelf : ContinuousScale<TSelf, TRange, TOutput>
{
    private protected readonly ContinuousTransformer<TRange, TOutput> Core = new();

    private protected ContinuousScale() { }

    private protected TSelf This => (TSelf)this;

    /// <summary>
    /// Given a value from the domain, returns the corresponding value from the range. NaN returns
    /// <see cref="Unknown()"/>. If clamping is disabled and the value is outside the domain, the mapping may
    /// extrapolate. (JS <c>scale(value)</c>.)
    /// </summary>
    public TOutput Invoke(double value) => Core.Scale(value);

    /// <summary>
    /// Like <see cref="Invoke(double)"/> with JS coercion <c>+value</c> of a dynamically typed input (strings, dates,
    /// <see cref="IValueOf"/>…); null (JS undefined/null) and values that coerce to NaN return <see cref="Unknown()"/>.
    /// </summary>
    public TOutput Invoke(object? value) => Core.Scale(value);

    /// <summary>Returns a copy of the scale's range (JS <c>scale.range()</c>).</summary>
    public TRange[] Range() => (TRange[])Core.Range.Clone();

    /// <summary>
    /// Sets the scale's range to the specified array of values. The values are not coerced; they are passed to the
    /// interpolator (JS <c>scale.range(range)</c>).
    /// </summary>
    public TSelf Range(IEnumerable<TRange> range)
    {
        Core.Range = ScaleValue.ArrayFrom(range);
        Core.Rescale();
        return This;
    }

    /// <summary>
    /// Sets the scale's range and sets the interpolator to <see cref="D3.InterpolateRound(double, double)"/>
    /// (JS <c>scale.rangeRound(range)</c>). For non-numeric output types the rounded numbers are converted to the
    /// output type (e.g. to strings).
    /// </summary>
    public TSelf RangeRound(IEnumerable<TRange> range)
    {
        Core.Range = ScaleValue.ArrayFrom(range);
        Core.Interpolate = ScaleInterpolate<TRange, TOutput>.Round;
        Core.Rescale();
        return This;
    }

    /// <summary>Returns whether clamping is enabled (JS <c>scale.clamp()</c>).</summary>
    public bool Clamp() => Core.ClampEnabled;

    /// <summary>
    /// Enables or disables clamping. With clamping, the return value of the scale is always within the scale's range
    /// (and <c>Invert</c>'s within the domain) (JS <c>scale.clamp(clamp)</c>).
    /// </summary>
    public TSelf Clamp(bool clamp)
    {
        Core.SetClamp(clamp);
        return This;
    }

    /// <summary>
    /// Like <see cref="Clamp(bool)"/> with a dynamically typed flag, coerced with JS truthiness (JS <c>scale.clamp("true")</c>,
    /// <c>clamp(1)</c>, <c>clamp("")</c>, <c>clamp(null)</c>…: <c>_ ? true : …</c>).
    /// </summary>
    public TSelf Clamp(object? clamp) => Clamp(Js.Truthy(clamp));

    /// <summary>Returns the scale's current interpolator factory (JS <c>scale.interpolate()</c>).</summary>
    public Func<TRange, TRange, Func<double, TOutput>> Interpolate() => Core.Interpolate;

    /// <summary>
    /// Sets the scale's range interpolator factory, used to create interpolators for each adjacent pair of values from
    /// the range (JS <c>scale.interpolate(interpolate)</c>), e.g. <c>D3.InterpolateHcl</c> or
    /// <c>D3.InterpolateRound</c>.
    /// </summary>
    public TSelf Interpolate(Func<TRange, TRange, Func<double, TOutput>> interpolate)
    {
        Core.Interpolate = interpolate;
        Core.Rescale();
        return This;
    }

    /// <summary>
    /// Returns the value returned for undefined or NaN input (JS <c>scale.unknown()</c>); by default JS undefined,
    /// i.e. NaN for a double output, null for reference/nullable outputs.
    /// </summary>
    public TOutput Unknown() => Core.Unknown;

    /// <summary>Sets the output value of the scale for undefined (or NaN) input values (JS <c>scale.unknown(value)</c>).</summary>
    public TSelf Unknown(TOutput value)
    {
        Core.Unknown = value;
        return This;
    }

    /// <summary>Returns an exact copy of this scale. Changes to this scale will not affect the returned scale, and vice versa.</summary>
    public abstract TSelf Copy();

    // export function copy(source, target) {
    //   return target
    //       .domain(source.domain())
    //       .range(source.range())
    //       .interpolate(source.interpolate())
    //       .clamp(source.clamp())
    //       .unknown(source.unknown());
    // }
    private protected TTarget CopyTo<TTarget>(TTarget target)
        where TTarget : ContinuousScale<TTarget, TRange, TOutput>
    {
        target.Core.Domain = (double[])Core.Domain.Clone();
        target.OnDomainChanged();
        target.Core.Rescale();
        return target
            .Range(Range())
            .Interpolate(Interpolate())
            .Clamp(Clamp())
            .Unknown(Unknown());
    }

    /// <summary>Hook run after the numeric domain is set through the public setter (loggish rescale).</summary>
    private protected virtual void OnDomainChanged() { }

    /// <summary>The scale as a function (JS: the scale itself is a function).</summary>
    public static implicit operator Func<double, TOutput>(ContinuousScale<TSelf, TRange, TOutput> scale) => scale.Invoke;
}

/// <summary>
/// A continuous scale with a numeric domain (linear, pow, sqrt, log, symlog): adds <see cref="Domain()"/> and
/// <see cref="Invert(double)"/> to <see cref="ContinuousScale{TSelf, TRange, TOutput}"/>.
/// </summary>
public abstract class QuantitativeScale<TSelf, TRange, TOutput> : ContinuousScale<TSelf, TRange, TOutput>, IZoomScale<TSelf>
    where TSelf : QuantitativeScale<TSelf, TRange, TOutput>
{
    private protected QuantitativeScale() { }

    /// <summary>Returns a copy of the scale's domain (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => (double[])Core.Domain.Clone();

    /// <summary>
    /// Sets the scale's domain to the specified array of numbers. The array must contain two or more elements; with
    /// more (a "polylinear" scale) the range must have the same number of elements (JS <c>scale.domain(domain)</c>).
    /// </summary>
    public TSelf Domain(IEnumerable<double> domain)
    {
        // scale.domain = function(_) {
        //   return arguments.length ? (domain = Array.from(_, number), rescale()) : domain.slice();
        // };
        SetDomain(ScaleValue.ArrayFrom(domain));
        OnDomainChanged();
        return This;
    }

    /// <summary>Like <see cref="Domain(IEnumerable{double})"/>, coercing each value with JS <c>+x</c> (strings, dates…).</summary>
    public TSelf Domain(IEnumerable<object?> domain)
    {
        SetDomain(ScaleValue.Numbers(domain));
        OnDomainChanged();
        return This;
    }

    private protected void SetDomain(double[] domain)
    {
        Core.Domain = domain;
        Core.Rescale();
    }

    /// <summary>
    /// Given a value from the range, returns the corresponding value from the domain (JS <c>scale.invert(value)</c>).
    /// The range values are coerced to numbers.
    /// </summary>
    public double Invert(double value) => Core.Invert(value);

    /// <summary>Like <see cref="Invert(double)"/> with JS coercion of the input (<c>+value</c>).</summary>
    public double Invert(object? value) => Core.Invert(value);

    internal void SetTransform(Func<double, double> t, Func<double, double> u) => Core.SetTransform(t, u);

    // d3-zoom transform.rescaleX/rescaleY: x.copy().domain(x.range().map(this.invertX, this).map(x.invert, x)).
    // Copy() and Domain(IEnumerable<object?>) implement the interface implicitly.
    /// <summary>The range coerced with JS <c>+x</c>, as <c>invertX</c>/<c>invertY</c> do (for d3-zoom's rescaleX/rescaleY).</summary>
    IReadOnlyList<double> IZoomScale<TSelf>.Range() => ScaleZoom.Numbers(Core.Range);

    /// <summary>The boxed <see cref="Invert(double)"/> (for d3-zoom's rescaleX/rescaleY).</summary>
    object? IZoomScale<TSelf>.Invert(double value) => Invert(value);
}

/// <summary>Helpers for the <see cref="IZoomScale{TScale}"/> implementations of the scales.</summary>
internal static class ScaleZoom
{
    /// <summary>JS <c>range.map(v => +v)</c> (the coercion done by <c>invertX</c>/<c>invertY</c>).</summary>
    public static double[] Numbers<T>(T[] range)
    {
        var result = new double[range.Length];
        for (var i = 0; i < range.Length; i++) result[i] = ScaleValue.ToNumber(range[i]);
        return result;
    }
}
