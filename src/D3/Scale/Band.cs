// Port of d3-scale/src/band.js
namespace D3Net;

/// <summary>
/// The closure state of JS <c>band()</c> shared by <see cref="ScaleBand{TDomain}"/> and
/// <see cref="ScalePoint{TDomain}"/>.
/// </summary>
internal sealed class BandCore<TDomain>
{
    // var scale = ordinal().unknown(undefined),
    //     domain = scale.domain,
    //     ordinalRange = scale.range,
    //     r0 = 0,
    //     r1 = 1,
    //     step,
    //     bandwidth,
    //     round = false,
    //     paddingInner = 0,
    //     paddingOuter = 0,
    //     align = 0.5;
    //
    // delete scale.unknown;
    internal readonly ScaleOrdinal<TDomain, double?> Ordinal = new ScaleOrdinal<TDomain, double?>().Unknown((double?)null);
    internal double R0 = 0, R1 = 1;
    internal double Step, Bandwidth;
    internal bool Round;
    internal double PaddingInner = 0, PaddingOuter = 0, Align = 0.5;

    // function rescale() {
    //   var n = domain().length,
    //       reverse = r1 < r0,
    //       start = reverse ? r1 : r0,
    //       stop = reverse ? r0 : r1;
    //   step = (stop - start) / Math.max(1, n - paddingInner + paddingOuter * 2);
    //   if (round) step = Math.floor(step);
    //   start += (stop - start - step * (n - paddingInner)) * align;
    //   bandwidth = step * (1 - paddingInner);
    //   if (round) start = Math.round(start), bandwidth = Math.round(bandwidth);
    //   var values = sequence(n).map(function(i) { return start + step * i; });
    //   return ordinalRange(reverse ? values.reverse() : values);
    // }
    internal void Rescale()
    {
        double n = Ordinal.Domain().Length;
        bool reverse = R1 < R0;
        double start = reverse ? R1 : R0,
            stop = reverse ? R0 : R1;
        Step = (stop - start) / Js.Max(1, n - PaddingInner + PaddingOuter * 2);
        if (Round) Step = Math.Floor(Step);
        start += (stop - start - Step * (n - PaddingInner)) * Align;
        Bandwidth = Step * (1 - PaddingInner);
        if (Round)
        {
            start = Js.Round(start);
            Bandwidth = Js.Round(Bandwidth);
        }
        var step = Step;
        var values = D3.Range(n).Select(i => (double?)(start + step * i)).ToArray();
        if (reverse) System.Array.Reverse(values);
        Ordinal.Range(values);
    }

    internal void SetRange(double[] r)
    {
        // [r0, r1] = _, r0 = +r0, r1 = +r1
        R0 = ScaleValue.At(r, 0);
        R1 = ScaleValue.At(r, 1);
    }
}

/// <summary>
/// A band scale (JS <c>d3.scaleBand</c>): like an ordinal scale except the output range is continuous and numeric;
/// the range is divided into uniform bands. Commonly used for bar charts with an ordinal or categorical dimension.
/// Values outside the domain return null (JS undefined).
/// </summary>
public sealed class ScaleBand<TDomain>
{
    private readonly BandCore<TDomain> core = new();

    internal ScaleBand() => core.Rescale();

    /// <summary>
    /// Given a value in the input domain, returns the start of the corresponding band derived from the output range,
    /// or null (JS undefined) if the value is not in the domain (JS <c>scale(value)</c>).
    /// </summary>
    public double? Invoke(TDomain value) => core.Ordinal.Invoke(value);

    //   scale.domain = function(_) {
    //     return arguments.length ? (domain(_), rescale()) : domain();
    //   };
    /// <summary>Returns a copy of the domain (JS <c>band.domain()</c>).</summary>
    public TDomain[] Domain() => core.Ordinal.Domain();

    /// <summary>Sets the domain (JS <c>band.domain(domain)</c>); duplicates are ignored.</summary>
    public ScaleBand<TDomain> Domain(IEnumerable<TDomain> domain)
    {
        core.Ordinal.Domain(domain);
        core.Rescale();
        return this;
    }

    //   scale.range = function(_) {
    //     return arguments.length ? ([r0, r1] = _, r0 = +r0, r1 = +r1, rescale()) : [r0, r1];
    //   };
    /// <summary>Returns the range [r0, r1] (JS <c>band.range()</c>).</summary>
    public double[] Range() => [core.R0, core.R1];

    /// <summary>Sets the range to the two-element array of numbers (JS <c>band.range(range)</c>).</summary>
    public ScaleBand<TDomain> Range(IEnumerable<double> range)
    {
        core.SetRange(ScaleValue.Destructure(range, 2));
        core.Rescale();
        return this;
    }

    /// <summary>Sets the range, coercing the two values with JS <c>+x</c>.</summary>
    public ScaleBand<TDomain> Range(IEnumerable<object?> range)
    {
        core.SetRange(ScaleValue.Destructure(range, 2).Select(ScaleValue.ToNumber).ToArray());
        core.Rescale();
        return this;
    }

    //   scale.rangeRound = function(_) {
    //     return [r0, r1] = _, r0 = +r0, r1 = +r1, round = true, rescale();
    //   };
    /// <summary>Sets the range and enables rounding (JS <c>band.rangeRound(range)</c>).</summary>
    public ScaleBand<TDomain> RangeRound(IEnumerable<double> range)
    {
        core.SetRange(ScaleValue.Destructure(range, 2));
        core.Round = true;
        core.Rescale();
        return this;
    }

    /// <summary>Sets the range (coerced with <c>+x</c>) and enables rounding.</summary>
    public ScaleBand<TDomain> RangeRound(IEnumerable<object?> range)
    {
        core.SetRange(ScaleValue.Destructure(range, 2).Select(ScaleValue.ToNumber).ToArray());
        core.Round = true;
        core.Rescale();
        return this;
    }

    /// <summary>Returns the width of each band (JS <c>band.bandwidth()</c>).</summary>
    public double Bandwidth() => core.Bandwidth;

    /// <summary>Returns the distance between the starts of adjacent bands (JS <c>band.step()</c>).</summary>
    public double Step() => core.Step;

    /// <summary>Returns whether rounding is enabled (JS <c>band.round()</c>).</summary>
    public bool Round() => core.Round;

    /// <summary>Enables or disables rounding of band positions and widths to integers (JS <c>band.round(round)</c>).</summary>
    public ScaleBand<TDomain> Round(bool round)
    {
        core.Round = round;
        core.Rescale();
        return this;
    }

    //   scale.padding = function(_) {
    //     return arguments.length ? (paddingInner = Math.min(1, paddingOuter = +_), rescale()) : paddingInner;
    //   };
    /// <summary>Returns the inner padding (JS <c>band.padding()</c>).</summary>
    public double Padding() => core.PaddingInner;

    /// <summary>Sets the inner and outer padding to the same value (JS <c>band.padding(padding)</c>).</summary>
    public ScaleBand<TDomain> Padding(double padding)
    {
        core.PaddingInner = Js.Min(1, core.PaddingOuter = padding);
        core.Rescale();
        return this;
    }

    //   scale.paddingInner = function(_) {
    //     return arguments.length ? (paddingInner = Math.min(1, _), rescale()) : paddingInner;
    //   };
    /// <summary>Returns the inner padding (JS <c>band.paddingInner()</c>).</summary>
    public double PaddingInner() => core.PaddingInner;

    /// <summary>Sets the inner padding, a number ≤ 1 (JS <c>band.paddingInner(padding)</c>).</summary>
    public ScaleBand<TDomain> PaddingInner(double padding)
    {
        core.PaddingInner = Js.Min(1, padding);
        core.Rescale();
        return this;
    }

    //   scale.paddingOuter = function(_) {
    //     return arguments.length ? (paddingOuter = +_, rescale()) : paddingOuter;
    //   };
    /// <summary>Returns the outer padding (JS <c>band.paddingOuter()</c>).</summary>
    public double PaddingOuter() => core.PaddingOuter;

    /// <summary>Sets the outer padding (JS <c>band.paddingOuter(padding)</c>).</summary>
    public ScaleBand<TDomain> PaddingOuter(double padding)
    {
        core.PaddingOuter = padding;
        core.Rescale();
        return this;
    }

    //   scale.align = function(_) {
    //     return arguments.length ? (align = Math.max(0, Math.min(1, _)), rescale()) : align;
    //   };
    /// <summary>Returns the alignment (JS <c>band.align()</c>).</summary>
    public double Align() => core.Align;

    /// <summary>Sets the alignment, clamped to [0, 1] (JS <c>band.align(align)</c>).</summary>
    public ScaleBand<TDomain> Align(double align)
    {
        core.Align = Js.Max(0, Js.Min(1, align));
        core.Rescale();
        return this;
    }

    //   scale.copy = function() {
    //     return band(domain(), [r0, r1])
    //         .round(round)
    //         .paddingInner(paddingInner)
    //         .paddingOuter(paddingOuter)
    //         .align(align);
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScaleBand<TDomain> Copy() => new ScaleBand<TDomain>().Range([core.R0, core.R1]).Domain(Domain())
        .Round(core.Round)
        .PaddingInner(core.PaddingInner)
        .PaddingOuter(core.PaddingOuter)
        .Align(core.Align);

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<TDomain, double?>(ScaleBand<TDomain> scale) => scale.Invoke;
}

/// <summary>
/// A point scale (JS <c>d3.scalePoint</c>): a variant of a band scale with the bandwidth fixed to zero (inner padding
/// 1). Commonly used for scatterplots with an ordinal or categorical dimension. It has no paddingInner/paddingOuter;
/// <see cref="Padding(double)"/> sets the outer padding.
/// </summary>
public sealed class ScalePoint<TDomain>
{
    private readonly ScaleBand<TDomain> band;

    internal ScalePoint(ScaleBand<TDomain> band) => this.band = band;

    /// <summary>Returns the point for the given domain value, or null (JS undefined) if it is not in the domain.</summary>
    public double? Invoke(TDomain value) => band.Invoke(value);

    /// <summary>Returns a copy of the domain (JS <c>point.domain()</c>).</summary>
    public TDomain[] Domain() => band.Domain();

    /// <summary>Sets the domain (JS <c>point.domain(domain)</c>).</summary>
    public ScalePoint<TDomain> Domain(IEnumerable<TDomain> domain) { band.Domain(domain); return this; }

    /// <summary>Returns the range [r0, r1] (JS <c>point.range()</c>).</summary>
    public double[] Range() => band.Range();

    /// <summary>Sets the range (JS <c>point.range(range)</c>).</summary>
    public ScalePoint<TDomain> Range(IEnumerable<double> range) { band.Range(range); return this; }

    /// <summary>Sets the range, coercing the two values with JS <c>+x</c>.</summary>
    public ScalePoint<TDomain> Range(IEnumerable<object?> range) { band.Range(range); return this; }

    /// <summary>Sets the range and enables rounding (JS <c>point.rangeRound(range)</c>).</summary>
    public ScalePoint<TDomain> RangeRound(IEnumerable<double> range) { band.RangeRound(range); return this; }

    /// <summary>Sets the range (coerced with <c>+x</c>) and enables rounding.</summary>
    public ScalePoint<TDomain> RangeRound(IEnumerable<object?> range) { band.RangeRound(range); return this; }

    /// <summary>Returns zero (JS <c>point.bandwidth()</c>).</summary>
    public double Bandwidth() => band.Bandwidth();

    /// <summary>Returns the distance between the starts of adjacent points (JS <c>point.step()</c>).</summary>
    public double Step() => band.Step();

    /// <summary>Returns whether rounding is enabled (JS <c>point.round()</c>).</summary>
    public bool Round() => band.Round();

    /// <summary>Enables or disables rounding (JS <c>point.round(round)</c>).</summary>
    public ScalePoint<TDomain> Round(bool round) { band.Round(round); return this; }

    //   scale.padding = scale.paddingOuter;
    /// <summary>Returns the outer padding (JS <c>point.padding()</c>, which is band's <c>paddingOuter</c>).</summary>
    public double Padding() => band.PaddingOuter();

    /// <summary>Sets the outer padding (JS <c>point.padding(padding)</c>).</summary>
    public ScalePoint<TDomain> Padding(double padding) { band.PaddingOuter(padding); return this; }

    /// <summary>Returns the alignment (JS <c>point.align()</c>).</summary>
    public double Align() => band.Align();

    /// <summary>Sets the alignment, clamped to [0, 1] (JS <c>point.align(align)</c>).</summary>
    public ScalePoint<TDomain> Align(double align) { band.Align(align); return this; }

    //   scale.copy = function() {
    //     return pointish(copy());
    //   };
    /// <summary>Returns an exact copy of this scale.</summary>
    public ScalePoint<TDomain> Copy() => new(band.Copy());

    /// <summary>The scale as a function.</summary>
    public static implicit operator Func<TDomain, double?>(ScalePoint<TDomain> scale) => scale.Invoke;
}

public static partial class D3
{
    //   return initRange.apply(rescale(), arguments);

    /// <summary>
    /// Constructs a new band scale with the empty domain, the unit range [0, 1], no padding, no rounding and center
    /// alignment, with dynamically typed (JS-like) domain values (JS <c>d3.scaleBand()</c>).
    /// </summary>
    public static ScaleBand<object?> ScaleBand() => new();

    /// <summary>Constructs a new band scale with domain values of type TDomain.</summary>
    public static ScaleBand<TDomain> ScaleBand<TDomain>() => new();

    /// <summary>JS <c>d3.scaleBand(range)</c>.</summary>
    public static ScaleBand<object?> ScaleBand(IEnumerable<double> range) => new D3Net.ScaleBand<object?>().Range(range);

    /// <summary>JS <c>d3.scaleBand(domain, range)</c>.</summary>
    public static ScaleBand<TDomain> ScaleBand<TDomain>(IEnumerable<TDomain> domain, IEnumerable<double> range) =>
        new D3Net.ScaleBand<TDomain>().Range(range).Domain(domain);

    // function pointish(scale) { … }
    // export function point() {
    //   return pointish(band.apply(null, arguments).paddingInner(1));
    // }

    /// <summary>Constructs a new point scale with the empty domain, the unit range [0, 1], no padding, no rounding and
    /// center alignment, with dynamically typed (JS-like) domain values (JS <c>d3.scalePoint()</c>).</summary>
    public static ScalePoint<object?> ScalePoint() => new(new D3Net.ScaleBand<object?>().PaddingInner(1));

    /// <summary>Constructs a new point scale with domain values of type TDomain.</summary>
    public static ScalePoint<TDomain> ScalePoint<TDomain>() => new(new D3Net.ScaleBand<TDomain>().PaddingInner(1));

    /// <summary>JS <c>d3.scalePoint(range)</c>.</summary>
    public static ScalePoint<object?> ScalePoint(IEnumerable<double> range) => new(ScaleBand(range).PaddingInner(1));

    /// <summary>JS <c>d3.scalePoint(domain, range)</c>.</summary>
    public static ScalePoint<TDomain> ScalePoint<TDomain>(IEnumerable<TDomain> domain, IEnumerable<double> range) =>
        new(ScaleBand(domain, range).PaddingInner(1));
}
