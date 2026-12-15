// Port of d3-chord/src/ribbon.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new ribbon generator with the default settings, for data such as <see cref="D3Net.Chord"/> or
    /// <see cref="D3Net.Ribbon"/> (anything implementing <see cref="IRibbon{TSubgroup}"/>). Port of <c>d3.ribbon()</c>.
    /// </summary>
    public static RibbonGenerator<IRibbon<IRibbonSubgroup>, IRibbonSubgroup> Ribbon() => new();

    /// <summary>
    /// Creates a new ribbon generator for custom datum and subgroup types; set <c>Source</c>/<c>Target</c> and the
    /// subgroup accessors when the types do not implement <see cref="IRibbon{TSubgroup}"/>/<see cref="IRibbonSubgroup"/>.
    /// </summary>
    public static RibbonGenerator<TDatum, TSubgroup> Ribbon<TDatum, TSubgroup>() => new();

    /// <summary>
    /// Creates a new arrow ribbon generator with the default settings (head radius 10). Port of
    /// <c>d3.ribbonArrow()</c>.
    /// </summary>
    public static RibbonArrowGenerator<IRibbon<IRibbonSubgroup>, IRibbonSubgroup> RibbonArrow() => new();

    /// <summary>Creates a new arrow ribbon generator for custom datum and subgroup types.</summary>
    public static RibbonArrowGenerator<TDatum, TSubgroup> RibbonArrow<TDatum, TSubgroup>() => new();
}

/// <summary>A ribbon datum with a source and a target subgroup (JS duck type <c>{source, target}</c>).</summary>
public interface IRibbon<out TSubgroup>
{
    /// <summary>The source subgroup.</summary>
    TSubgroup Source { get; }

    /// <summary>The target subgroup.</summary>
    TSubgroup Target { get; }
}

/// <summary>A ribbon subgroup (JS duck type <c>{startAngle, endAngle, radius}</c>), read by the default accessors.</summary>
public interface IRibbonSubgroup
{
    /// <summary>The start angle in radians.</summary>
    double StartAngle { get; }

    /// <summary>The end angle in radians.</summary>
    double EndAngle { get; }

    /// <summary>The radius (NaN when the object has none, as JS undefined).</summary>
    double Radius { get; }
}

/// <summary>A plain ribbon subgroup <c>{startAngle, endAngle, radius}</c>.</summary>
public sealed class RibbonSubgroup : IRibbonSubgroup
{
    /// <summary>The start angle in radians.</summary>
    public double StartAngle { get; set; } = double.NaN;

    /// <summary>The end angle in radians.</summary>
    public double EndAngle { get; set; } = double.NaN;

    /// <summary>The radius.</summary>
    public double Radius { get; set; } = double.NaN;
}

/// <summary>A plain ribbon datum <c>{source, target}</c>.</summary>
public sealed class Ribbon : IRibbon<RibbonSubgroup>
{
    /// <summary>The source subgroup.</summary>
    public RibbonSubgroup Source { get; set; } = new();

    /// <summary>The target subgroup.</summary>
    public RibbonSubgroup Target { get; set; } = new();
}

/// <summary>Default accessors of d3-chord's ribbon.</summary>
internal static class RibbonDefaults
{
    // function defaultSource(d) { return d.source; }
    public static TSubgroup Source<TDatum, TSubgroup>(TDatum d, int i) =>
        d is IRibbon<TSubgroup> r ? r.Source : d is null ? throw new NullReferenceException("Cannot read properties of null (reading 'source')") : default!;

    // function defaultTarget(d) { return d.target; }
    public static TSubgroup Target<TDatum, TSubgroup>(TDatum d, int i) =>
        d is IRibbon<TSubgroup> r ? r.Target : d is null ? throw new NullReferenceException("Cannot read properties of null (reading 'target')") : default!;

    // function defaultRadius(d) { return d.radius; }
    public static double Radius<TSubgroup>(TSubgroup d, int i) =>
        d is IRibbonSubgroup s ? s.Radius : d is null ? throw new NullReferenceException("Cannot read properties of undefined (reading 'radius')") : double.NaN;

    // function defaultStartAngle(d) { return d.startAngle; }
    public static double StartAngle<TSubgroup>(TSubgroup d, int i) =>
        d is IRibbonSubgroup s ? s.StartAngle : d is null ? throw new NullReferenceException("Cannot read properties of undefined (reading 'startAngle')") : double.NaN;

    // function defaultEndAngle(d) { return d.endAngle; }
    public static double EndAngle<TSubgroup>(TSubgroup d, int i) =>
        d is IRibbonSubgroup s ? s.EndAngle : d is null ? throw new NullReferenceException("Cannot read properties of undefined (reading 'endAngle')") : double.NaN;

    // function defaultPadAngle() { return 0; }
    public static double PadAngle<TDatum>(TDatum d, int i) => 0;

    // function defaultArrowheadRadius() { return 10; }
    public static double ArrowheadRadius<TDatum>(TDatum d, int i) => 10;
}

/// <summary>
/// Shared implementation of <see cref="RibbonGenerator{TDatum, TSubgroup}"/> and
/// <see cref="RibbonArrowGenerator{TDatum, TSubgroup}"/> (JS: the inner <c>ribbon(headRadius)</c> closure).
/// <typeparamref name="TSelf"/> is the concrete generator type, returned by the setters for chaining.
/// </summary>
/// <remarks>
/// JS passes all of the generator's arguments to every accessor (with the first replaced by the subgroup for the
/// subgroup accessors). In C# the generator takes <c>(datum, index)</c>; accessors receive <c>(datum, index)</c> or
/// <c>(subgroup, index)</c>. <see cref="Invoke(TDatum)"/> passes index 0.
/// </remarks>
public abstract class RibbonGeneratorBase<TSelf, TDatum, TSubgroup>
    where TSelf : RibbonGeneratorBase<TSelf, TDatum, TSubgroup>
{
    private Func<TDatum, int, TSubgroup> source = RibbonDefaults.Source<TDatum, TSubgroup>;
    private Func<TDatum, int, TSubgroup> target = RibbonDefaults.Target<TDatum, TSubgroup>;
    private Func<TSubgroup, int, double> sourceRadius = RibbonDefaults.Radius;
    private Func<TSubgroup, int, double> targetRadius = RibbonDefaults.Radius;
    private Func<TSubgroup, int, double> startAngle = RibbonDefaults.StartAngle;
    private Func<TSubgroup, int, double> endAngle = RibbonDefaults.EndAngle;
    private Func<TDatum, int, double> padAngle = RibbonDefaults.PadAngle;
    private IPathContext? context;

    /// <summary>The arrowhead radius accessor, or null for a plain ribbon (JS <c>headRadius</c> parameter).</summary>
    private protected Func<TDatum, int, double>? headRadius;

    private protected RibbonGeneratorBase() { }

    private TSelf Self => (TSelf)this;

    /// <summary>Generates a ribbon for the given datum (index 0).</summary>
    /// <returns>The SVG path data string, or null when a <see cref="Context()"/> is set (the ribbon is drawn into it).</returns>
    public string? Invoke(TDatum d) => Invoke(d, 0);

    /// <summary>Generates a ribbon for the given datum and index.</summary>
    /// <returns>The SVG path data string, or null when a <see cref="Context()"/> is set (the ribbon is drawn into it).</returns>
    public string? Invoke(TDatum d, int i)
    {
        D3Net.Path? buffer = null;
        var s = source(d, i);
        var t = target(d, i);
        var ap = padAngle(d, i) / 2;
        var sr = sourceRadius(s, i);
        var sa0 = startAngle(s, i) - ChordMath.HalfPi;
        var sa1 = endAngle(s, i) - ChordMath.HalfPi;
        var tr = targetRadius(t, i);
        var ta0 = startAngle(t, i) - ChordMath.HalfPi;
        var ta1 = endAngle(t, i) - ChordMath.HalfPi;

        var ctx = context ?? (buffer = new D3Net.Path());

        if (ap > ChordMath.Epsilon)
        {
            if (Math.Abs(sa1 - sa0) > ap * 2 + ChordMath.Epsilon) { if (sa1 > sa0) { sa0 += ap; sa1 -= ap; } else { sa0 -= ap; sa1 += ap; } }
            else sa0 = sa1 = (sa0 + sa1) / 2;
            if (Math.Abs(ta1 - ta0) > ap * 2 + ChordMath.Epsilon) { if (ta1 > ta0) { ta0 += ap; ta1 -= ap; } else { ta0 -= ap; ta1 += ap; } }
            else ta0 = ta1 = (ta0 + ta1) / 2;
        }

        ctx.MoveTo(sr * Js.Cos(sa0), sr * Js.Sin(sa0));
        ctx.Arc(0, 0, sr, sa0, sa1);
        if (sa0 != ta0 || sa1 != ta1)
        {
            if (headRadius != null)
            {
                double hr = headRadius(d, i), tr2 = tr - hr, ta2 = (ta0 + ta1) / 2;
                ctx.QuadraticCurveTo(0, 0, tr2 * Js.Cos(ta0), tr2 * Js.Sin(ta0));
                ctx.LineTo(tr * Js.Cos(ta2), tr * Js.Sin(ta2));
                ctx.LineTo(tr2 * Js.Cos(ta1), tr2 * Js.Sin(ta1));
            }
            else
            {
                ctx.QuadraticCurveTo(0, 0, tr * Js.Cos(ta0), tr * Js.Sin(ta0));
                ctx.Arc(0, 0, tr, ta0, ta1);
            }
        }
        ctx.QuadraticCurveTo(0, 0, sr * Js.Cos(sa0), sr * Js.Sin(sa0));
        ctx.ClosePath();

        if (buffer != null)
        {
            var str = buffer.ToString();
            return str.Length != 0 ? str : null;
        }
        return null;
    }

    /// <summary>Returns the source and target radius accessor (the source radius accessor). Defaults to <c>d =&gt; d.radius</c>.</summary>
    public Func<TSubgroup, int, double> Radius() => sourceRadius;

    /// <summary>Sets both the source and target radius to a constant.</summary>
    public TSelf Radius(double radius) => Radius(ChordConstant.Of<TSubgroup>(radius));

    /// <summary>Sets both the source and target radius accessor.</summary>
    public TSelf Radius(Func<TSubgroup, double> radius) => Radius((d, _) => radius(d));

    /// <summary>Sets both the source and target radius accessor <c>(subgroup, index)</c>.</summary>
    public TSelf Radius(Func<TSubgroup, int, double> radius)
    {
        sourceRadius = targetRadius = radius;
        return Self;
    }

    /// <summary>Returns the source radius accessor.</summary>
    public Func<TSubgroup, int, double> SourceRadius() => sourceRadius;

    /// <summary>Sets the source radius to a constant.</summary>
    public TSelf SourceRadius(double radius) => SourceRadius(ChordConstant.Of<TSubgroup>(radius));

    /// <summary>Sets the source radius accessor.</summary>
    public TSelf SourceRadius(Func<TSubgroup, double> radius) => SourceRadius((d, _) => radius(d));

    /// <summary>Sets the source radius accessor <c>(subgroup, index)</c>.</summary>
    public TSelf SourceRadius(Func<TSubgroup, int, double> radius)
    {
        sourceRadius = radius;
        return Self;
    }

    /// <summary>Returns the target radius accessor.</summary>
    public Func<TSubgroup, int, double> TargetRadius() => targetRadius;

    /// <summary>Sets the target radius to a constant.</summary>
    public TSelf TargetRadius(double radius) => TargetRadius(ChordConstant.Of<TSubgroup>(radius));

    /// <summary>Sets the target radius accessor.</summary>
    public TSelf TargetRadius(Func<TSubgroup, double> radius) => TargetRadius((d, _) => radius(d));

    /// <summary>Sets the target radius accessor <c>(subgroup, index)</c>.</summary>
    public TSelf TargetRadius(Func<TSubgroup, int, double> radius)
    {
        targetRadius = radius;
        return Self;
    }

    /// <summary>Returns the start angle accessor. Defaults to <c>d =&gt; d.startAngle</c>.</summary>
    public Func<TSubgroup, int, double> StartAngle() => startAngle;

    /// <summary>Sets the start angle to a constant (radians).</summary>
    public TSelf StartAngle(double angle) => StartAngle(ChordConstant.Of<TSubgroup>(angle));

    /// <summary>Sets the start angle accessor.</summary>
    public TSelf StartAngle(Func<TSubgroup, double> angle) => StartAngle((d, _) => angle(d));

    /// <summary>Sets the start angle accessor <c>(subgroup, index)</c>.</summary>
    public TSelf StartAngle(Func<TSubgroup, int, double> angle)
    {
        startAngle = angle;
        return Self;
    }

    /// <summary>Returns the end angle accessor. Defaults to <c>d =&gt; d.endAngle</c>.</summary>
    public Func<TSubgroup, int, double> EndAngle() => endAngle;

    /// <summary>Sets the end angle to a constant (radians).</summary>
    public TSelf EndAngle(double angle) => EndAngle(ChordConstant.Of<TSubgroup>(angle));

    /// <summary>Sets the end angle accessor.</summary>
    public TSelf EndAngle(Func<TSubgroup, double> angle) => EndAngle((d, _) => angle(d));

    /// <summary>Sets the end angle accessor <c>(subgroup, index)</c>.</summary>
    public TSelf EndAngle(Func<TSubgroup, int, double> angle)
    {
        endAngle = angle;
        return Self;
    }

    /// <summary>Returns the pad angle accessor. Defaults to <c>() =&gt; 0</c>.</summary>
    public Func<TDatum, int, double> PadAngle() => padAngle;

    /// <summary>Sets the pad angle to a constant (radians).</summary>
    public TSelf PadAngle(double angle) => PadAngle(ChordConstant.Of<TDatum>(angle));

    /// <summary>Sets the pad angle accessor (called with the ribbon datum).</summary>
    public TSelf PadAngle(Func<TDatum, double> angle) => PadAngle((d, _) => angle(d));

    /// <summary>Sets the pad angle accessor <c>(datum, index)</c>.</summary>
    public TSelf PadAngle(Func<TDatum, int, double> angle)
    {
        padAngle = angle;
        return Self;
    }

    /// <summary>Returns the source accessor. Defaults to <c>d =&gt; d.source</c>.</summary>
    public Func<TDatum, int, TSubgroup> Source() => source;

    /// <summary>Sets the source accessor.</summary>
    public TSelf Source(Func<TDatum, TSubgroup> value) => Source((d, _) => value(d));

    /// <summary>Sets the source accessor <c>(datum, index)</c>.</summary>
    public TSelf Source(Func<TDatum, int, TSubgroup> value)
    {
        source = value;
        return Self;
    }

    /// <summary>Returns the target accessor. Defaults to <c>d =&gt; d.target</c>.</summary>
    public Func<TDatum, int, TSubgroup> Target() => target;

    /// <summary>Sets the target accessor.</summary>
    public TSelf Target(Func<TDatum, TSubgroup> value) => Target((d, _) => value(d));

    /// <summary>Sets the target accessor <c>(datum, index)</c>.</summary>
    public TSelf Target(Func<TDatum, int, TSubgroup> value)
    {
        target = value;
        return Self;
    }

    /// <summary>Returns the rendering context, or null (the default: <see cref="Invoke(TDatum)"/> returns a path string).</summary>
    public IPathContext? Context() => context;

    /// <summary>Sets the rendering context; null means generate SVG path strings.</summary>
    public TSelf Context(IPathContext? value)
    {
        context = value;
        return Self;
    }
}

/// <summary>The ribbon generator returned by <see cref="D3.Ribbon()"/>.</summary>
public sealed class RibbonGenerator<TDatum, TSubgroup> : RibbonGeneratorBase<RibbonGenerator<TDatum, TSubgroup>, TDatum, TSubgroup>
{
    internal RibbonGenerator() { }
}

/// <summary>
/// The arrow ribbon generator returned by <see cref="D3.RibbonArrow()"/>: a ribbon whose target end is an arrowhead.
/// </summary>
public sealed class RibbonArrowGenerator<TDatum, TSubgroup> : RibbonGeneratorBase<RibbonArrowGenerator<TDatum, TSubgroup>, TDatum, TSubgroup>
{
    internal RibbonArrowGenerator() => headRadius = RibbonDefaults.ArrowheadRadius;

    /// <summary>Returns the arrowhead radius accessor. Defaults to <c>() =&gt; 10</c>.</summary>
    public Func<TDatum, int, double> HeadRadius() => headRadius!;

    /// <summary>Sets the arrowhead radius to a constant.</summary>
    public RibbonArrowGenerator<TDatum, TSubgroup> HeadRadius(double radius) => HeadRadius(ChordConstant.Of<TDatum>(radius));

    /// <summary>Sets the arrowhead radius accessor (called with the ribbon datum).</summary>
    public RibbonArrowGenerator<TDatum, TSubgroup> HeadRadius(Func<TDatum, double> radius) => HeadRadius((d, _) => radius(d));

    /// <summary>Sets the arrowhead radius accessor <c>(datum, index)</c>.</summary>
    public RibbonArrowGenerator<TDatum, TSubgroup> HeadRadius(Func<TDatum, int, double> radius)
    {
        headRadius = radius;
        return this;
    }
}
