// Port of d3-scale/src/sequential.js
namespace D3Net;

/// <summary>
/// Base class of the sequential scales (JS <c>transformer()</c> of sequential.js): a two-value numeric domain mapped
/// through a transform to [0, 1] and then through an interpolator to an output of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="TSelf">The concrete scale type, returned by the setters for chaining.</typeparam>
/// <typeparam name="T">The output type of the interpolator.</typeparam>
public abstract class SequentialScaleBase<TSelf, T> where TSelf : SequentialScaleBase<TSelf, T>
{
    // function transformer() {
    //   var x0 = 0,
    //       x1 = 1,
    //       t0,
    //       t1,
    //       k10,
    //       transform,
    //       interpolator = identity,
    //       clamp = false,
    //       unknown;
    private protected double X0 = 0, X1 = 1;
    private double t0, t1, k10;
    private Func<double, double> transform = ScaleContinuous.Identity;
    private Func<double, T> interpolator = ScaleInterpolator<T>.Identity;
    private bool clamp;
    private T unknown = ScaleValue.Undefined<T>();

    private protected SequentialScaleBase() => SetTransform(ScaleContinuous.Identity);

    private protected TSelf This => (TSelf)this;

    //   function scale(x) {
    //     return x == null || isNaN(x = +x) ? unknown : interpolator(k10 === 0 ? 0.5 : (x = (transform(x) - t0) * k10, clamp ? Math.max(0, Math.min(1, x)) : x));
    //   }
    /// <summary>
    /// Given a value from the domain, returns the corresponding value from the output range (JS <c>scale(value)</c>);
    /// NaN returns <see cref="Unknown()"/>.
    /// </summary>
    public T Invoke(double value)
    {
        if (double.IsNaN(value)) return unknown;
        double x;
        if (k10 == 0) x = 0.5;
        else
        {
            x = (transform(value) - t0) * k10;
            if (clamp) x = Js.Max(0, Js.Min(1, x));
        }
        return interpolator(x);
    }

    /// <summary>Like <see cref="Invoke(double)"/> with JS coercion of the input; null returns <see cref="Unknown()"/>.</summary>
    public T Invoke(object? value) => value is null ? unknown : Invoke(ScaleValue.ToNumber(value));

    //   scale.domain = function(_) {
    //     return arguments.length ? ([x0, x1] = _, t0 = transform(x0 = +x0), t1 = transform(x1 = +x1), k10 = t0 === t1 ? 0 : 1 / (t1 - t0), scale) : [x0, x1];
    //   };
    /// <summary>Returns the domain [x0, x1] (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => [X0, X1];

    /// <summary>Sets the domain to the first two values of the given numbers (JS <c>scale.domain(domain)</c>).</summary>
    public TSelf Domain(IEnumerable<double> domain)
    {
        SetDomain(ScaleValue.Destructure(domain, 2));
        OnDomainChanged();
        return This;
    }

    /// <summary>Sets the domain to the first two values, coerced with JS <c>+x</c>.</summary>
    public TSelf Domain(IEnumerable<object?> domain)
    {
        SetDomain(ScaleValue.Destructure(domain, 2).Select(ScaleValue.ToNumber).ToArray());
        OnDomainChanged();
        return This;
    }

    private protected void SetDomain(double[] d)
    {
        t0 = transform(X0 = d[0]);
        t1 = transform(X1 = d[1]);
        k10 = t0 == t1 ? 0 : 1 / (t1 - t0);
    }

    /// <summary>The domain as numbers (for the mixins).</summary>
    private protected double[] DomainValues() => [X0, X1];

    private protected virtual void OnDomainChanged() { }

    //   scale.clamp = function(_) {
    //     return arguments.length ? (clamp = !!_, scale) : clamp;
    //   };
    /// <summary>Returns whether clamping is enabled (JS <c>scale.clamp()</c>).</summary>
    public bool Clamp() => clamp;

    /// <summary>Enables or disables clamping of the interpolator's input to [0, 1] (JS <c>scale.clamp(clamp)</c>).</summary>
    public TSelf Clamp(bool clamp)
    {
        this.clamp = clamp;
        return This;
    }

    /// <summary>
    /// Like <see cref="Clamp(bool)"/> with a dynamically typed flag, coerced with JS truthiness (JS <c>scale.clamp("true")</c>,
    /// <c>clamp(1)</c>, <c>clamp("")</c>, <c>clamp(null)</c>…: <c>!!_</c>).
    /// </summary>
    public TSelf Clamp(object? clamp) => Clamp(Js.Truthy(clamp));

    //   scale.interpolator = function(_) {
    //     return arguments.length ? (interpolator = _, scale) : interpolator;
    //   };
    /// <summary>Returns the interpolator (JS <c>scale.interpolator()</c>).</summary>
    public Func<double, T> Interpolator() => interpolator;

    /// <summary>Sets the interpolator, a function of t in [0, 1] (JS <c>scale.interpolator(interpolator)</c>).</summary>
    public TSelf Interpolator(Func<double, T> interpolator)
    {
        this.interpolator = interpolator;
        return This;
    }

    //   function range(interpolate) {
    //     return function(_) {
    //       var r0, r1;
    //       return arguments.length ? ([r0, r1] = _, interpolator = interpolate(r0, r1), scale) : [interpolator(0), interpolator(1)];
    //     };
    //   }
    //
    //   scale.range = range(interpolate);
    //
    //   scale.rangeRound = range(interpolateRound);
    /// <summary>Returns [interpolator(0), interpolator(1)] (JS <c>scale.range()</c>).</summary>
    public T[] Range() => [interpolator(0), interpolator(1)];

    /// <summary>Sets the interpolator to <c>D3.Interpolate(r0, r1)</c> of the first two values (JS <c>scale.range(range)</c>).</summary>
    public TSelf Range(IEnumerable<T> range)
    {
        var r = ScaleValue.Destructure(range, 2);
        interpolator = ScaleInterpolator<T>.Value(r[0], r[1]);
        return This;
    }

    /// <summary>Sets the interpolator to <c>D3.InterpolateRound(r0, r1)</c> of the first two values (JS <c>scale.rangeRound(range)</c>).</summary>
    public TSelf RangeRound(IEnumerable<T> range)
    {
        var r = ScaleValue.Destructure(range, 2);
        interpolator = ScaleInterpolator<T>.Round(r[0], r[1]);
        return This;
    }

    //   scale.unknown = function(_) {
    //     return arguments.length ? (unknown = _, scale) : unknown;
    //   };
    /// <summary>Returns the output for undefined/NaN input (JS <c>scale.unknown()</c>).</summary>
    public T Unknown() => unknown;

    /// <summary>Sets the output for undefined/NaN input (JS <c>scale.unknown(value)</c>).</summary>
    public TSelf Unknown(T value)
    {
        unknown = value;
        return This;
    }

    //   return function(t) {
    //     transform = t, t0 = t(x0), t1 = t(x1), k10 = t0 === t1 ? 0 : 1 / (t1 - t0);
    //     return scale;
    //   };
    private protected void SetTransform(Func<double, double> t)
    {
        transform = t;
        t0 = t(X0);
        t1 = t(X1);
        k10 = t0 == t1 ? 0 : 1 / (t1 - t0);
    }

    /// <summary>The transformer as JS <c>transform(t, u)</c> (the untransform is ignored by sequential scales).</summary>
    private protected void SetTransform(Func<double, double> t, Func<double, double> _) => SetTransform(t);

    /// <summary>Returns an exact copy of this scale.</summary>
    public abstract TSelf Copy();

    // export function copy(source, target) {
    //   return target
    //       .domain(source.domain())
    //       .interpolator(source.interpolator())
    //       .clamp(source.clamp())
    //       .unknown(source.unknown());
    // }
    private protected TTarget CopyTo<TTarget>(TTarget target) where TTarget : SequentialScaleBase<TTarget, T> =>
        target
            .Domain(Domain())
            .Interpolator(Interpolator())
            .Clamp(Clamp())
            .Unknown(Unknown());

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, T>(SequentialScaleBase<TSelf, T> scale) => scale.Invoke;
}

/// <summary>
/// A sequential scale (JS <c>d3.scaleSequential</c>): like a linear scale, except its output is defined by an
/// interpolator function (for example <c>D3.InterpolateRainbow</c>) instead of a range.
/// </summary>
public sealed class ScaleSequential<T> : SequentialScaleBase<ScaleSequential<T>, T>
{
    internal ScaleSequential() { }

    /// <summary>Returns approximately count representative values from the domain (JS <c>sequential.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>sequential.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>sequential.nice(count)</c>).</summary>
    public ScaleSequential<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, sequential());
    // };
    /// <inheritdoc />
    public override ScaleSequential<T> Copy() => CopyTo(new ScaleSequential<T>());
}

/// <summary>A sequential scale with a logarithmic transform (JS <c>d3.scaleSequentialLog</c>).</summary>
public sealed class ScaleSequentialLog<T> : SequentialScaleBase<ScaleSequentialLog<T>, T>
{
    private readonly ScaleLoggish loggish;

    internal ScaleSequentialLog()
    {
        loggish = new ScaleLoggish(DomainValues, SetDomain, SetTransform);
        // var scale = loggish(transformer()).domain([1, 10]);
        Domain([1.0, 10.0]);
    }

    private protected override void OnDomainChanged() => loggish.Rescale();

    /// <summary>Returns the base (default 10) (JS <c>sequentialLog.base()</c>).</summary>
    public double Base() => loggish.Base;

    /// <summary>Sets the base of the logarithm (JS <c>sequentialLog.base(base)</c>).</summary>
    public ScaleSequentialLog<T> Base(double @base)
    {
        loggish.SetBase(@base);
        return this;
    }

    /// <summary>Returns log ticks (JS <c>sequentialLog.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => loggish.Ticks(count);

    /// <summary>Returns a filtered tick format (JS <c>sequentialLog.tickFormat(count, specifier)</c>).</summary>
    public Func<double, string> TickFormat(double? count = null, string? specifier = null) => loggish.TickFormat(count, specifier);

    /// <summary>JS <c>sequentialLog.tickFormat(count, specifier)</c> with a format function.</summary>
    public Func<double, string> TickFormat(double? count, Func<double, string> specifier) => loggish.TickFormat(count, specifier);

    /// <summary>Extends the domain to integer powers of base (JS <c>sequentialLog.nice()</c>).</summary>
    public ScaleSequentialLog<T> Nice()
    {
        loggish.Nice();
        return this;
    }

    // scale.copy = function() {
    //   return copy(scale, sequentialLog()).base(scale.base());
    // };
    /// <inheritdoc />
    public override ScaleSequentialLog<T> Copy() => CopyTo(new ScaleSequentialLog<T>()).Base(Base());
}

/// <summary>A sequential scale with a symmetric log transform (JS <c>d3.scaleSequentialSymlog</c>).</summary>
public sealed class ScaleSequentialSymlog<T> : SequentialScaleBase<ScaleSequentialSymlog<T>, T>
{
    private readonly ScaleSymlogish symlogish;

    internal ScaleSequentialSymlog() => symlogish = new ScaleSymlogish(SetTransform);

    /// <summary>Returns the symlog constant (JS <c>sequentialSymlog.constant()</c>).</summary>
    public double Constant() => symlogish.C;

    /// <summary>Sets the symlog constant (JS <c>sequentialSymlog.constant(constant)</c>).</summary>
    public ScaleSequentialSymlog<T> Constant(double constant)
    {
        symlogish.SetConstant(constant);
        return this;
    }

    /// <summary>Returns linear ticks (JS <c>sequentialSymlog.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a tick format (JS <c>sequentialSymlog.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Nices the domain (JS <c>sequentialSymlog.nice(count)</c>).</summary>
    public ScaleSequentialSymlog<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, sequentialSymlog()).constant(scale.constant());
    // };
    /// <inheritdoc />
    public override ScaleSequentialSymlog<T> Copy() => CopyTo(new ScaleSequentialSymlog<T>()).Constant(Constant());
}

/// <summary>A sequential scale with a power transform (JS <c>d3.scaleSequentialPow</c> / <c>d3.scaleSequentialSqrt</c>).</summary>
public sealed class ScaleSequentialPow<T> : SequentialScaleBase<ScaleSequentialPow<T>, T>
{
    private readonly ScalePowish powish;

    internal ScaleSequentialPow() => powish = new ScalePowish(SetTransform);

    /// <summary>Returns the exponent (JS <c>sequentialPow.exponent()</c>).</summary>
    public double Exponent() => powish.Exponent;

    /// <summary>Sets the exponent (JS <c>sequentialPow.exponent(exponent)</c>).</summary>
    public ScaleSequentialPow<T> Exponent(double exponent)
    {
        powish.SetExponent(exponent);
        return this;
    }

    /// <summary>Returns linear ticks (JS <c>sequentialPow.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a tick format (JS <c>sequentialPow.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Nices the domain (JS <c>sequentialPow.nice(count)</c>).</summary>
    public ScaleSequentialPow<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    // scale.copy = function() {
    //   return copy(scale, sequentialPow()).exponent(scale.exponent());
    // };
    /// <inheritdoc />
    public override ScaleSequentialPow<T> Copy() => CopyTo(new ScaleSequentialPow<T>()).Exponent(Exponent());
}

public static partial class D3
{
    // export default function sequential() {
    //   var scale = linearish(transformer()(identity));
    //   scale.copy = function() { return copy(scale, sequential()); };
    //   return initInterpolator.apply(scale, arguments);
    // }

    /// <summary>
    /// Constructs a new sequential scale with the domain [0, 1], the identity interpolator and clamping disabled
    /// (JS <c>d3.scaleSequential()</c>).
    /// </summary>
    public static ScaleSequential<double> ScaleSequential() => new();

    /// <summary>Constructs a new sequential scale whose output is of type T (identity interpolator converted to T).</summary>
    public static ScaleSequential<T> ScaleSequential<T>() => new();

    /// <summary>JS <c>d3.scaleSequential(interpolator)</c>.</summary>
    public static ScaleSequential<T> ScaleSequential<T>(Func<double, T> interpolator) => new D3Net.ScaleSequential<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequential(range)</c>.</summary>
    public static ScaleSequential<double> ScaleSequential(IEnumerable<double> range) => new D3Net.ScaleSequential<double>().Range(range);

    /// <summary>JS <c>d3.scaleSequential(range)</c> with a range of strings (colors…).</summary>
    public static ScaleSequential<string> ScaleSequential(IEnumerable<string> range) => new D3Net.ScaleSequential<string>().Range(range);

    /// <summary>JS <c>d3.scaleSequential(range)</c> with a dynamically typed range.</summary>
    public static ScaleSequential<object?> ScaleSequential(IEnumerable<object?> range) => new D3Net.ScaleSequential<object?>().Range(range);

    /// <summary>JS <c>d3.scaleSequential(domain, interpolator)</c>.</summary>
    public static ScaleSequential<T> ScaleSequential<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleSequential<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequential(domain, range)</c>.</summary>
    public static ScaleSequential<double> ScaleSequential(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleSequential<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleSequential(domain, range)</c> with a range of strings.</summary>
    public static ScaleSequential<string> ScaleSequential(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleSequential<string>().Domain(domain).Range(range);

    // export function sequentialLog() {
    //   var scale = loggish(transformer()).domain([1, 10]);
    //   scale.copy = function() { return copy(scale, sequentialLog()).base(scale.base()); };
    //   return initInterpolator.apply(scale, arguments);
    // }

    /// <summary>Constructs a new sequential log scale with the domain [1, 10] (JS <c>d3.scaleSequentialLog()</c>).</summary>
    public static ScaleSequentialLog<double> ScaleSequentialLog() => new();

    /// <summary>Constructs a new sequential log scale whose output is of type T.</summary>
    public static ScaleSequentialLog<T> ScaleSequentialLog<T>() => new();

    /// <summary>JS <c>d3.scaleSequentialLog(interpolator)</c>.</summary>
    public static ScaleSequentialLog<T> ScaleSequentialLog<T>(Func<double, T> interpolator) => new D3Net.ScaleSequentialLog<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialLog(range)</c>.</summary>
    public static ScaleSequentialLog<double> ScaleSequentialLog(IEnumerable<double> range) => new D3Net.ScaleSequentialLog<double>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialLog(range)</c> with a range of strings.</summary>
    public static ScaleSequentialLog<string> ScaleSequentialLog(IEnumerable<string> range) => new D3Net.ScaleSequentialLog<string>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialLog(domain, interpolator)</c>.</summary>
    public static ScaleSequentialLog<T> ScaleSequentialLog<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleSequentialLog<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialLog(domain, range)</c>.</summary>
    public static ScaleSequentialLog<double> ScaleSequentialLog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleSequentialLog<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleSequentialLog(domain, range)</c> with a range of strings.</summary>
    public static ScaleSequentialLog<string> ScaleSequentialLog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleSequentialLog<string>().Domain(domain).Range(range);

    // export function sequentialSymlog() {
    //   var scale = symlogish(transformer());
    //   scale.copy = function() { return copy(scale, sequentialSymlog()).constant(scale.constant()); };
    //   return initInterpolator.apply(scale, arguments);
    // }

    /// <summary>Constructs a new sequential symlog scale (JS <c>d3.scaleSequentialSymlog()</c>).</summary>
    public static ScaleSequentialSymlog<double> ScaleSequentialSymlog() => new();

    /// <summary>Constructs a new sequential symlog scale whose output is of type T.</summary>
    public static ScaleSequentialSymlog<T> ScaleSequentialSymlog<T>() => new();

    /// <summary>JS <c>d3.scaleSequentialSymlog(interpolator)</c>.</summary>
    public static ScaleSequentialSymlog<T> ScaleSequentialSymlog<T>(Func<double, T> interpolator) => new D3Net.ScaleSequentialSymlog<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialSymlog(range)</c>.</summary>
    public static ScaleSequentialSymlog<double> ScaleSequentialSymlog(IEnumerable<double> range) => new D3Net.ScaleSequentialSymlog<double>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialSymlog(range)</c> with a range of strings.</summary>
    public static ScaleSequentialSymlog<string> ScaleSequentialSymlog(IEnumerable<string> range) => new D3Net.ScaleSequentialSymlog<string>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialSymlog(domain, interpolator)</c>.</summary>
    public static ScaleSequentialSymlog<T> ScaleSequentialSymlog<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleSequentialSymlog<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialSymlog(domain, range)</c>.</summary>
    public static ScaleSequentialSymlog<double> ScaleSequentialSymlog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleSequentialSymlog<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleSequentialSymlog(domain, range)</c> with a range of strings.</summary>
    public static ScaleSequentialSymlog<string> ScaleSequentialSymlog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleSequentialSymlog<string>().Domain(domain).Range(range);

    // export function sequentialPow() {
    //   var scale = powish(transformer());
    //   scale.copy = function() { return copy(scale, sequentialPow()).exponent(scale.exponent()); };
    //   return initInterpolator.apply(scale, arguments);
    // }

    /// <summary>Constructs a new sequential power scale with the exponent 1 (JS <c>d3.scaleSequentialPow()</c>).</summary>
    public static ScaleSequentialPow<double> ScaleSequentialPow() => new();

    /// <summary>Constructs a new sequential power scale whose output is of type T.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialPow<T>() => new();

    /// <summary>JS <c>d3.scaleSequentialPow(interpolator)</c>.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialPow<T>(Func<double, T> interpolator) => new D3Net.ScaleSequentialPow<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialPow(range)</c>.</summary>
    public static ScaleSequentialPow<double> ScaleSequentialPow(IEnumerable<double> range) => new D3Net.ScaleSequentialPow<double>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialPow(range)</c> with a range of strings.</summary>
    public static ScaleSequentialPow<string> ScaleSequentialPow(IEnumerable<string> range) => new D3Net.ScaleSequentialPow<string>().Range(range);

    /// <summary>JS <c>d3.scaleSequentialPow(domain, interpolator)</c>.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialPow<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleSequentialPow<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleSequentialPow(domain, range)</c>.</summary>
    public static ScaleSequentialPow<double> ScaleSequentialPow(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleSequentialPow<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleSequentialPow(domain, range)</c> with a range of strings.</summary>
    public static ScaleSequentialPow<string> ScaleSequentialPow(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleSequentialPow<string>().Domain(domain).Range(range);

    // export function sequentialSqrt() {
    //   return sequentialPow.apply(null, arguments).exponent(0.5);
    // }

    /// <summary>Constructs a new sequential power scale with the exponent 0.5 (JS <c>d3.scaleSequentialSqrt()</c>).</summary>
    public static ScaleSequentialPow<double> ScaleSequentialSqrt() => ScaleSequentialPow().Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt()</c> whose output is of type T.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialSqrt<T>() => ScaleSequentialPow<T>().Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(interpolator)</c>.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialSqrt<T>(Func<double, T> interpolator) => ScaleSequentialPow(interpolator).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(range)</c>.</summary>
    public static ScaleSequentialPow<double> ScaleSequentialSqrt(IEnumerable<double> range) => ScaleSequentialPow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(range)</c> with a range of strings.</summary>
    public static ScaleSequentialPow<string> ScaleSequentialSqrt(IEnumerable<string> range) => ScaleSequentialPow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(domain, interpolator)</c>.</summary>
    public static ScaleSequentialPow<T> ScaleSequentialSqrt<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        ScaleSequentialPow(domain, interpolator).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(domain, range)</c>.</summary>
    public static ScaleSequentialPow<double> ScaleSequentialSqrt(IEnumerable<double> domain, IEnumerable<double> range) =>
        ScaleSequentialPow(domain, range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleSequentialSqrt(domain, range)</c> with a range of strings.</summary>
    public static ScaleSequentialPow<string> ScaleSequentialSqrt(IEnumerable<double> domain, IEnumerable<string> range) =>
        ScaleSequentialPow(domain, range).Exponent(0.5);
}
