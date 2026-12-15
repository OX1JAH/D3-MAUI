// Port of d3-scale/src/diverging.js
namespace D3Net;

/// <summary>
/// Base class of the diverging scales (JS <c>transformer()</c> of diverging.js): a three-value numeric domain
/// [x0, x1, x2] mapped through a transform to [0, 0.5, 1] and then through an interpolator to an output of type
/// <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="TSelf">The concrete scale type, returned by the setters for chaining.</typeparam>
/// <typeparam name="T">The output type of the interpolator.</typeparam>
public abstract class DivergingScaleBase<TSelf, T> where TSelf : DivergingScaleBase<TSelf, T>
{
    // function transformer() {
    //   var x0 = 0,
    //       x1 = 0.5,
    //       x2 = 1,
    //       s = 1,
    //       t0,
    //       t1,
    //       t2,
    //       k10,
    //       k21,
    //       interpolator = identity,
    //       transform,
    //       clamp = false,
    //       unknown;
    private double x0 = 0, x1 = 0.5, x2 = 1, s = 1;
    private double t0, t1, t2, k10, k21;
    private Func<double, T> interpolator = ScaleInterpolator<T>.Identity;
    private Func<double, double> transform = ScaleContinuous.Identity;
    private bool clamp;
    private T unknown = ScaleValue.Undefined<T>();

    private protected DivergingScaleBase() => SetTransform(ScaleContinuous.Identity);

    private protected TSelf This => (TSelf)this;

    //   function scale(x) {
    //     return x == null || isNaN(x = +x) ? unknown : (x = 0.5 + ((x = +transform(x)) - t1) * (s * x < s * t1 ? k10 : k21), interpolator(clamp ? Math.max(0, Math.min(1, x)) : x));
    //   }
    /// <summary>
    /// Given a value from the domain, returns the corresponding value from the output range (JS <c>scale(value)</c>);
    /// NaN returns <see cref="Unknown()"/>.
    /// </summary>
    public T Invoke(double value)
    {
        if (double.IsNaN(value)) return unknown;
        var x = transform(value);
        x = 0.5 + (x - t1) * (s * x < s * t1 ? k10 : k21);
        return interpolator(clamp ? Js.Max(0, Js.Min(1, x)) : x);
    }

    /// <summary>Like <see cref="Invoke(double)"/> with JS coercion of the input; null returns <see cref="Unknown()"/>.</summary>
    public T Invoke(object? value) => value is null ? unknown : Invoke(ScaleValue.ToNumber(value));

    //   scale.domain = function(_) {
    //     return arguments.length ? ([x0, x1, x2] = _, t0 = transform(x0 = +x0), t1 = transform(x1 = +x1), t2 = transform(x2 = +x2), k10 = t0 === t1 ? 0 : 0.5 / (t1 - t0), k21 = t1 === t2 ? 0 : 0.5 / (t2 - t1), s = t1 < t0 ? -1 : 1, scale) : [x0, x1, x2];
    //   };
    /// <summary>Returns the domain [x0, x1, x2] (JS <c>scale.domain()</c>).</summary>
    public double[] Domain() => [x0, x1, x2];

    /// <summary>Sets the domain to the first three values of the given numbers (JS <c>scale.domain(domain)</c>).</summary>
    public TSelf Domain(IEnumerable<double> domain)
    {
        SetDomain(ScaleValue.Destructure(domain, 3));
        OnDomainChanged();
        return This;
    }

    /// <summary>Sets the domain to the first three values, coerced with JS <c>+x</c>.</summary>
    public TSelf Domain(IEnumerable<object?> domain)
    {
        SetDomain(ScaleValue.Destructure(domain, 3).Select(ScaleValue.ToNumber).ToArray());
        OnDomainChanged();
        return This;
    }

    private protected void SetDomain(double[] d)
    {
        t0 = transform(x0 = d[0]);
        t1 = transform(x1 = d[1]);
        t2 = transform(x2 = d[2]);
        k10 = t0 == t1 ? 0 : 0.5 / (t1 - t0);
        k21 = t1 == t2 ? 0 : 0.5 / (t2 - t1);
        s = t1 < t0 ? -1 : 1;
    }

    /// <summary>The domain as numbers (for the mixins).</summary>
    private protected double[] DomainValues() => [x0, x1, x2];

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
    //       var r0, r1, r2;
    //       return arguments.length ? ([r0, r1, r2] = _, interpolator = piecewise(interpolate, [r0, r1, r2]), scale) : [interpolator(0), interpolator(0.5), interpolator(1)];
    //     };
    //   }
    //
    //   scale.range = range(interpolate);
    //
    //   scale.rangeRound = range(interpolateRound);
    /// <summary>Returns [interpolator(0), interpolator(0.5), interpolator(1)] (JS <c>scale.range()</c>).</summary>
    public T[] Range() => [interpolator(0), interpolator(0.5), interpolator(1)];

    /// <summary>
    /// Sets the interpolator to <c>D3.Piecewise(D3.Interpolate, [r0, r1, r2])</c> of the first three values (JS
    /// <c>scale.range(range)</c>).
    /// </summary>
    public TSelf Range(IEnumerable<T> range)
    {
        interpolator = D3.Piecewise(ScaleInterpolator<T>.Value, ScaleValue.Destructure(range, 3));
        return This;
    }

    /// <summary>Sets the interpolator to <c>D3.Piecewise(D3.InterpolateRound, [r0, r1, r2])</c> (JS <c>scale.rangeRound(range)</c>).</summary>
    public TSelf RangeRound(IEnumerable<T> range)
    {
        interpolator = D3.Piecewise(ScaleInterpolator<T>.Round, ScaleValue.Destructure(range, 3));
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
    //     transform = t, t0 = t(x0), t1 = t(x1), t2 = t(x2), k10 = t0 === t1 ? 0 : 0.5 / (t1 - t0), k21 = t1 === t2 ? 0 : 0.5 / (t2 - t1), s = t1 < t0 ? -1 : 1;
    //     return scale;
    //   };
    private protected void SetTransform(Func<double, double> t)
    {
        transform = t;
        t0 = t(x0);
        t1 = t(x1);
        t2 = t(x2);
        k10 = t0 == t1 ? 0 : 0.5 / (t1 - t0);
        k21 = t1 == t2 ? 0 : 0.5 / (t2 - t1);
        s = t1 < t0 ? -1 : 1;
    }

    /// <summary>The transformer as JS <c>transform(t, u)</c> (the untransform is ignored by diverging scales).</summary>
    private protected void SetTransform(Func<double, double> t, Func<double, double> _) => SetTransform(t);

    /// <summary>Returns an exact copy of this scale.</summary>
    public abstract TSelf Copy();

    // import {copy} from "./sequential.js";
    private protected TTarget CopyTo<TTarget>(TTarget target) where TTarget : DivergingScaleBase<TTarget, T> =>
        target
            .Domain(Domain())
            .Interpolator(Interpolator())
            .Clamp(Clamp())
            .Unknown(Unknown());

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<double, T>(DivergingScaleBase<TSelf, T> scale) => scale.Invoke;
}

/// <summary>
/// A diverging scale (JS <c>d3.scaleDiverging</c>): like a sequential scale, but with a three-value domain whose
/// middle value maps to the interpolator's 0.5 (for example <c>D3.InterpolateRdBu</c>).
/// </summary>
public sealed class ScaleDiverging<T> : DivergingScaleBase<ScaleDiverging<T>, T>
{
    internal ScaleDiverging() { }

    /// <summary>Returns approximately count representative values from the domain extent (JS <c>diverging.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a number format function suitable for displaying a tick value (JS <c>diverging.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Extends the domain so that it starts and ends on nice round values (JS <c>diverging.nice(count)</c>).</summary>
    public ScaleDiverging<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <inheritdoc />
    public override ScaleDiverging<T> Copy() => CopyTo(new ScaleDiverging<T>());
}

/// <summary>A diverging scale with a logarithmic transform (JS <c>d3.scaleDivergingLog</c>).</summary>
public sealed class ScaleDivergingLog<T> : DivergingScaleBase<ScaleDivergingLog<T>, T>
{
    private readonly ScaleLoggish loggish;

    internal ScaleDivergingLog()
    {
        loggish = new ScaleLoggish(DomainValues, SetDomain, SetTransform);
        // var scale = loggish(transformer()).domain([0.1, 1, 10]);
        Domain([0.1, 1.0, 10.0]);
    }

    private protected override void OnDomainChanged() => loggish.Rescale();

    /// <summary>Returns the base (JS <c>divergingLog.base()</c>).</summary>
    public double Base() => loggish.Base;

    /// <summary>Sets the base of the logarithm (JS <c>divergingLog.base(base)</c>).</summary>
    public ScaleDivergingLog<T> Base(double @base)
    {
        loggish.SetBase(@base);
        return this;
    }

    /// <summary>Returns log ticks (JS <c>divergingLog.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => loggish.Ticks(count);

    /// <summary>Returns a filtered tick format (JS <c>divergingLog.tickFormat(count, specifier)</c>).</summary>
    public Func<double, string> TickFormat(double? count = null, string? specifier = null) => loggish.TickFormat(count, specifier);

    /// <summary>JS <c>divergingLog.tickFormat(count, specifier)</c> with a format function.</summary>
    public Func<double, string> TickFormat(double? count, Func<double, string> specifier) => loggish.TickFormat(count, specifier);

    /// <summary>Extends the domain to integer powers of base (JS <c>divergingLog.nice()</c>).</summary>
    public ScaleDivergingLog<T> Nice()
    {
        loggish.Nice();
        return this;
    }

    // scale.copy = function() {
    //   return copy(scale, divergingLog()).base(scale.base());
    // };
    /// <inheritdoc />
    public override ScaleDivergingLog<T> Copy() => CopyTo(new ScaleDivergingLog<T>()).Base(Base());
}

/// <summary>A diverging scale with a symmetric log transform (JS <c>d3.scaleDivergingSymlog</c>).</summary>
public sealed class ScaleDivergingSymlog<T> : DivergingScaleBase<ScaleDivergingSymlog<T>, T>
{
    private readonly ScaleSymlogish symlogish;

    internal ScaleDivergingSymlog() => symlogish = new ScaleSymlogish(SetTransform);

    /// <summary>Returns the symlog constant (JS <c>divergingSymlog.constant()</c>).</summary>
    public double Constant() => symlogish.C;

    /// <summary>Sets the symlog constant (JS <c>divergingSymlog.constant(constant)</c>).</summary>
    public ScaleDivergingSymlog<T> Constant(double constant)
    {
        symlogish.SetConstant(constant);
        return this;
    }

    /// <summary>Returns linear ticks (JS <c>divergingSymlog.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a tick format (JS <c>divergingSymlog.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Nices the domain (JS <c>divergingSymlog.nice(count)</c>).</summary>
    public ScaleDivergingSymlog<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <inheritdoc />
    public override ScaleDivergingSymlog<T> Copy() => CopyTo(new ScaleDivergingSymlog<T>()).Constant(Constant());
}

/// <summary>A diverging scale with a power transform (JS <c>d3.scaleDivergingPow</c> / <c>d3.scaleDivergingSqrt</c>).</summary>
public sealed class ScaleDivergingPow<T> : DivergingScaleBase<ScaleDivergingPow<T>, T>
{
    private readonly ScalePowish powish;

    internal ScaleDivergingPow() => powish = new ScalePowish(SetTransform);

    /// <summary>Returns the exponent (JS <c>divergingPow.exponent()</c>).</summary>
    public double Exponent() => powish.Exponent;

    /// <summary>Sets the exponent (JS <c>divergingPow.exponent(exponent)</c>).</summary>
    public ScaleDivergingPow<T> Exponent(double exponent)
    {
        powish.SetExponent(exponent);
        return this;
    }

    /// <summary>Returns linear ticks (JS <c>divergingPow.ticks(count)</c>).</summary>
    public double[] Ticks(double? count = null) => ScaleLinearish.Ticks(DomainValues(), count);

    /// <summary>Returns a tick format (JS <c>divergingPow.tickFormat(count, specifier)</c>).</summary>
    public NumberFormat TickFormat(double? count = null, string? specifier = null) => ScaleLinearish.TickFormat(DomainValues(), count, specifier);

    /// <summary>Nices the domain (JS <c>divergingPow.nice(count)</c>).</summary>
    public ScaleDivergingPow<T> Nice(double? count = null)
    {
        var d = ScaleLinearish.Nice(Domain(), count);
        return d is null ? this : Domain(d);
    }

    /// <inheritdoc />
    public override ScaleDivergingPow<T> Copy() => CopyTo(new ScaleDivergingPow<T>()).Exponent(Exponent());
}

public static partial class D3
{
    // export default function diverging() {
    //   var scale = linearish(transformer()(identity));
    //   scale.copy = function() { return copy(scale, diverging()); };
    //   return initInterpolator.apply(scale, arguments);
    // }

    /// <summary>
    /// Constructs a new diverging scale with the domain [0, 0.5, 1], the identity interpolator and clamping disabled
    /// (JS <c>d3.scaleDiverging()</c>).
    /// </summary>
    public static ScaleDiverging<double> ScaleDiverging() => new();

    /// <summary>Constructs a new diverging scale whose output is of type T.</summary>
    public static ScaleDiverging<T> ScaleDiverging<T>() => new();

    /// <summary>JS <c>d3.scaleDiverging(interpolator)</c>.</summary>
    public static ScaleDiverging<T> ScaleDiverging<T>(Func<double, T> interpolator) => new D3Net.ScaleDiverging<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDiverging(range)</c>.</summary>
    public static ScaleDiverging<double> ScaleDiverging(IEnumerable<double> range) => new D3Net.ScaleDiverging<double>().Range(range);

    /// <summary>JS <c>d3.scaleDiverging(range)</c> with a range of strings (colors…).</summary>
    public static ScaleDiverging<string> ScaleDiverging(IEnumerable<string> range) => new D3Net.ScaleDiverging<string>().Range(range);

    /// <summary>JS <c>d3.scaleDiverging(range)</c> with a dynamically typed range.</summary>
    public static ScaleDiverging<object?> ScaleDiverging(IEnumerable<object?> range) => new D3Net.ScaleDiverging<object?>().Range(range);

    /// <summary>JS <c>d3.scaleDiverging(domain, interpolator)</c>.</summary>
    public static ScaleDiverging<T> ScaleDiverging<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleDiverging<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDiverging(domain, range)</c>.</summary>
    public static ScaleDiverging<double> ScaleDiverging(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleDiverging<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleDiverging(domain, range)</c> with a range of strings.</summary>
    public static ScaleDiverging<string> ScaleDiverging(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleDiverging<string>().Domain(domain).Range(range);

    /// <summary>Constructs a new diverging log scale with the domain [0.1, 1, 10] (JS <c>d3.scaleDivergingLog()</c>).</summary>
    public static ScaleDivergingLog<double> ScaleDivergingLog() => new();

    /// <summary>Constructs a new diverging log scale whose output is of type T.</summary>
    public static ScaleDivergingLog<T> ScaleDivergingLog<T>() => new();

    /// <summary>JS <c>d3.scaleDivergingLog(interpolator)</c>.</summary>
    public static ScaleDivergingLog<T> ScaleDivergingLog<T>(Func<double, T> interpolator) => new D3Net.ScaleDivergingLog<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingLog(range)</c>.</summary>
    public static ScaleDivergingLog<double> ScaleDivergingLog(IEnumerable<double> range) => new D3Net.ScaleDivergingLog<double>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingLog(range)</c> with a range of strings.</summary>
    public static ScaleDivergingLog<string> ScaleDivergingLog(IEnumerable<string> range) => new D3Net.ScaleDivergingLog<string>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingLog(domain, interpolator)</c>.</summary>
    public static ScaleDivergingLog<T> ScaleDivergingLog<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleDivergingLog<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingLog(domain, range)</c>.</summary>
    public static ScaleDivergingLog<double> ScaleDivergingLog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleDivergingLog<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleDivergingLog(domain, range)</c> with a range of strings.</summary>
    public static ScaleDivergingLog<string> ScaleDivergingLog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleDivergingLog<string>().Domain(domain).Range(range);

    /// <summary>Constructs a new diverging symlog scale (JS <c>d3.scaleDivergingSymlog()</c>).</summary>
    public static ScaleDivergingSymlog<double> ScaleDivergingSymlog() => new();

    /// <summary>Constructs a new diverging symlog scale whose output is of type T.</summary>
    public static ScaleDivergingSymlog<T> ScaleDivergingSymlog<T>() => new();

    /// <summary>JS <c>d3.scaleDivergingSymlog(interpolator)</c>.</summary>
    public static ScaleDivergingSymlog<T> ScaleDivergingSymlog<T>(Func<double, T> interpolator) => new D3Net.ScaleDivergingSymlog<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingSymlog(range)</c>.</summary>
    public static ScaleDivergingSymlog<double> ScaleDivergingSymlog(IEnumerable<double> range) => new D3Net.ScaleDivergingSymlog<double>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingSymlog(range)</c> with a range of strings.</summary>
    public static ScaleDivergingSymlog<string> ScaleDivergingSymlog(IEnumerable<string> range) => new D3Net.ScaleDivergingSymlog<string>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingSymlog(domain, interpolator)</c>.</summary>
    public static ScaleDivergingSymlog<T> ScaleDivergingSymlog<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleDivergingSymlog<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingSymlog(domain, range)</c>.</summary>
    public static ScaleDivergingSymlog<double> ScaleDivergingSymlog(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleDivergingSymlog<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleDivergingSymlog(domain, range)</c> with a range of strings.</summary>
    public static ScaleDivergingSymlog<string> ScaleDivergingSymlog(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleDivergingSymlog<string>().Domain(domain).Range(range);

    /// <summary>Constructs a new diverging power scale with the exponent 1 (JS <c>d3.scaleDivergingPow()</c>).</summary>
    public static ScaleDivergingPow<double> ScaleDivergingPow() => new();

    /// <summary>Constructs a new diverging power scale whose output is of type T.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingPow<T>() => new();

    /// <summary>JS <c>d3.scaleDivergingPow(interpolator)</c>.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingPow<T>(Func<double, T> interpolator) => new D3Net.ScaleDivergingPow<T>().Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingPow(range)</c>.</summary>
    public static ScaleDivergingPow<double> ScaleDivergingPow(IEnumerable<double> range) => new D3Net.ScaleDivergingPow<double>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingPow(range)</c> with a range of strings.</summary>
    public static ScaleDivergingPow<string> ScaleDivergingPow(IEnumerable<string> range) => new D3Net.ScaleDivergingPow<string>().Range(range);

    /// <summary>JS <c>d3.scaleDivergingPow(domain, interpolator)</c>.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingPow<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        new D3Net.ScaleDivergingPow<T>().Domain(domain).Interpolator(interpolator);

    /// <summary>JS <c>d3.scaleDivergingPow(domain, range)</c>.</summary>
    public static ScaleDivergingPow<double> ScaleDivergingPow(IEnumerable<double> domain, IEnumerable<double> range) =>
        new D3Net.ScaleDivergingPow<double>().Domain(domain).Range(range);

    /// <summary>JS <c>d3.scaleDivergingPow(domain, range)</c> with a range of strings.</summary>
    public static ScaleDivergingPow<string> ScaleDivergingPow(IEnumerable<double> domain, IEnumerable<string> range) =>
        new D3Net.ScaleDivergingPow<string>().Domain(domain).Range(range);

    // export function divergingSqrt() {
    //   return divergingPow.apply(null, arguments).exponent(0.5);
    // }

    /// <summary>Constructs a new diverging power scale with the exponent 0.5 (JS <c>d3.scaleDivergingSqrt()</c>).</summary>
    public static ScaleDivergingPow<double> ScaleDivergingSqrt() => ScaleDivergingPow().Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt()</c> whose output is of type T.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingSqrt<T>() => ScaleDivergingPow<T>().Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(interpolator)</c>.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingSqrt<T>(Func<double, T> interpolator) => ScaleDivergingPow(interpolator).Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(range)</c>.</summary>
    public static ScaleDivergingPow<double> ScaleDivergingSqrt(IEnumerable<double> range) => ScaleDivergingPow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(range)</c> with a range of strings.</summary>
    public static ScaleDivergingPow<string> ScaleDivergingSqrt(IEnumerable<string> range) => ScaleDivergingPow(range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(domain, interpolator)</c>.</summary>
    public static ScaleDivergingPow<T> ScaleDivergingSqrt<T>(IEnumerable<double> domain, Func<double, T> interpolator) =>
        ScaleDivergingPow(domain, interpolator).Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(domain, range)</c>.</summary>
    public static ScaleDivergingPow<double> ScaleDivergingSqrt(IEnumerable<double> domain, IEnumerable<double> range) =>
        ScaleDivergingPow(domain, range).Exponent(0.5);

    /// <summary>JS <c>d3.scaleDivergingSqrt(domain, range)</c> with a range of strings.</summary>
    public static ScaleDivergingPow<string> ScaleDivergingSqrt(IEnumerable<double> domain, IEnumerable<string> range) =>
        ScaleDivergingPow(domain, range).Exponent(0.5);
}
