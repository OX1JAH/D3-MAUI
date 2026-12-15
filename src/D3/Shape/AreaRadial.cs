// Port of d3-shape/src/areaRadial.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A radial area generator (JS <c>d3.areaRadial()</c>): like <see cref="Area{T}"/>, except x is replaced by
/// angle (radians, 0 at -y / 12 o’clock) and y by radius: x → <see cref="Angle()"/>, x0 → <see cref="StartAngle()"/>,
/// x1 → <see cref="EndAngle()"/>, y → <see cref="Radius()"/>, y0 → <see cref="InnerRadius()"/>,
/// y1 → <see cref="OuterRadius()"/>.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
public sealed class AreaRadial<T>
{
    private readonly Area<T> _a;

    internal AreaRadial(Area<T> a) => _a = a;

    /// <summary>Generates a radial area for the given data (see <see cref="Area{T}.Invoke"/>).</summary>
    public string? Invoke(IEnumerable<T> data) => _a.Invoke(data);

    /// <summary>Returns the current start angle accessor (JS <c>angle()</c> getter = x0).</summary>
    public Func<T, int, IReadOnlyList<T>, double> Angle() => _a.X();

    /// <summary>Sets the start angle to the given accessor, sets the end angle to null and returns this generator.</summary>
    public AreaRadial<T> Angle(Func<T, int, IReadOnlyList<T>, double> angle) { _a.X(angle); return this; }

    /// <summary>Sets the start angle to the given accessor, sets the end angle to null and returns this generator.</summary>
    public AreaRadial<T> Angle(Func<T, int, double> angle) { _a.X(angle); return this; }

    /// <summary>Sets the start angle to the given accessor, sets the end angle to null and returns this generator.</summary>
    public AreaRadial<T> Angle(Func<T, double> angle) { _a.X(angle); return this; }

    /// <summary>Sets the start angle to a constant, sets the end angle to null and returns this generator.</summary>
    public AreaRadial<T> Angle(double angle) { _a.X(angle); return this; }

    /// <summary>Returns the current start angle accessor, which defaults to <c>d =&gt; d[0]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> StartAngle() => _a.X0();

    /// <summary>Sets the start angle accessor and returns this generator.</summary>
    public AreaRadial<T> StartAngle(Func<T, int, IReadOnlyList<T>, double> angle) { _a.X0(angle); return this; }

    /// <summary>Sets the start angle accessor and returns this generator.</summary>
    public AreaRadial<T> StartAngle(Func<T, int, double> angle) { _a.X0(angle); return this; }

    /// <summary>Sets the start angle accessor and returns this generator.</summary>
    public AreaRadial<T> StartAngle(Func<T, double> angle) { _a.X0(angle); return this; }

    /// <summary>Sets the start angle to a constant and returns this generator.</summary>
    public AreaRadial<T> StartAngle(double angle) { _a.X0(angle); return this; }

    /// <summary>Returns the current end angle accessor, which defaults to null (shares the start angle).</summary>
    public Func<T, int, IReadOnlyList<T>, double>? EndAngle() => _a.X1();

    /// <summary>Sets the end angle accessor (null: reuse the start angle) and returns this generator.</summary>
    [OverloadResolutionPriority(1)]
    public AreaRadial<T> EndAngle(Func<T, int, IReadOnlyList<T>, double>? angle) { _a.X1(angle); return this; }

    /// <summary>Sets the end angle accessor and returns this generator.</summary>
    public AreaRadial<T> EndAngle(Func<T, int, double> angle) { _a.X1(angle); return this; }

    /// <summary>Sets the end angle accessor and returns this generator.</summary>
    public AreaRadial<T> EndAngle(Func<T, double> angle) { _a.X1(angle); return this; }

    /// <summary>Sets the end angle to a constant and returns this generator.</summary>
    public AreaRadial<T> EndAngle(double angle) { _a.X1(angle); return this; }

    /// <summary>Returns the current inner radius accessor (JS <c>radius()</c> getter = y0).</summary>
    public Func<T, int, IReadOnlyList<T>, double> Radius() => _a.Y();

    /// <summary>Sets the inner radius to the given accessor, sets the outer radius to null and returns this generator.</summary>
    public AreaRadial<T> Radius(Func<T, int, IReadOnlyList<T>, double> radius) { _a.Y(radius); return this; }

    /// <summary>Sets the inner radius to the given accessor, sets the outer radius to null and returns this generator.</summary>
    public AreaRadial<T> Radius(Func<T, int, double> radius) { _a.Y(radius); return this; }

    /// <summary>Sets the inner radius to the given accessor, sets the outer radius to null and returns this generator.</summary>
    public AreaRadial<T> Radius(Func<T, double> radius) { _a.Y(radius); return this; }

    /// <summary>Sets the inner radius to a constant, sets the outer radius to null and returns this generator.</summary>
    public AreaRadial<T> Radius(double radius) { _a.Y(radius); return this; }

    /// <summary>Returns the current inner radius accessor, which defaults to the constant 0.</summary>
    public Func<T, int, IReadOnlyList<T>, double> InnerRadius() => _a.Y0();

    /// <summary>Sets the inner radius accessor and returns this generator.</summary>
    public AreaRadial<T> InnerRadius(Func<T, int, IReadOnlyList<T>, double> radius) { _a.Y0(radius); return this; }

    /// <summary>Sets the inner radius accessor and returns this generator.</summary>
    public AreaRadial<T> InnerRadius(Func<T, int, double> radius) { _a.Y0(radius); return this; }

    /// <summary>Sets the inner radius accessor and returns this generator.</summary>
    public AreaRadial<T> InnerRadius(Func<T, double> radius) { _a.Y0(radius); return this; }

    /// <summary>Sets the inner radius to a constant and returns this generator.</summary>
    public AreaRadial<T> InnerRadius(double radius) { _a.Y0(radius); return this; }

    /// <summary>Returns the current outer radius accessor, which defaults to <c>d =&gt; d[1]</c> (null: shares the inner radius).</summary>
    public Func<T, int, IReadOnlyList<T>, double>? OuterRadius() => _a.Y1();

    /// <summary>Sets the outer radius accessor (null: reuse the inner radius) and returns this generator.</summary>
    [OverloadResolutionPriority(1)]
    public AreaRadial<T> OuterRadius(Func<T, int, IReadOnlyList<T>, double>? radius) { _a.Y1(radius); return this; }

    /// <summary>Sets the outer radius accessor and returns this generator.</summary>
    public AreaRadial<T> OuterRadius(Func<T, int, double> radius) { _a.Y1(radius); return this; }

    /// <summary>Sets the outer radius accessor and returns this generator.</summary>
    public AreaRadial<T> OuterRadius(Func<T, double> radius) { _a.Y1(radius); return this; }

    /// <summary>Sets the outer radius to a constant and returns this generator.</summary>
    public AreaRadial<T> OuterRadius(double radius) { _a.Y1(radius); return this; }

    /// <summary>Returns a new radial line generator that has this generator’s defined accessor, curve and context; its angle is the start angle and its radius the inner radius.</summary>
    public LineRadial<T> LineStartAngle() => new(_a.LineX0());

    /// <summary>Returns a new radial line generator; its angle is the end angle and its radius the inner radius.</summary>
    public LineRadial<T> LineEndAngle() => new(_a.LineX1());

    /// <summary>Returns a new radial line generator; its angle is the start angle and its radius the inner radius.</summary>
    public LineRadial<T> LineInnerRadius() => new(_a.LineY0());

    /// <summary>Returns a new radial line generator; its angle is the start angle and its radius the outer radius.</summary>
    public LineRadial<T> LineOuterRadius() => new(_a.LineY1());

    /// <summary>Returns the current defined accessor.</summary>
    public Func<T, int, IReadOnlyList<T>, bool> Defined() => _a.Defined();

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public AreaRadial<T> Defined(Func<T, int, IReadOnlyList<T>, bool> defined) { _a.Defined(defined); return this; }

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public AreaRadial<T> Defined(Func<T, int, bool> defined) { _a.Defined(defined); return this; }

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public AreaRadial<T> Defined(Func<T, bool> defined) { _a.Defined(defined); return this; }

    /// <summary>Sets the defined accessor to a constant and returns this generator.</summary>
    public AreaRadial<T> Defined(bool defined) { _a.Defined(defined); return this; }

    /// <summary>Returns the current curve factory (default <see cref="D3.CurveLinear"/>), unwrapped from its radial transform.</summary>
    public CurveFactory Curve() => ((CurveRadialFactory)_a.Curve()).Curve;

    /// <summary>Sets the curve factory and returns this generator.</summary>
    public AreaRadial<T> Curve(CurveFactory curve) { _a.Curve(ShapeCurveRadial.CurveRadial(curve)); return this; }

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _a.Context();

    /// <summary>Sets the rendering context (null: return path strings) and returns this generator.</summary>
    [OverloadResolutionPriority(1)]
    public AreaRadial<T> Context(IPathContext? context) { _a.Context(context); return this; }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _a.Digits();

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this generator.</summary>
    public AreaRadial<T> Digits(double? digits) { _a.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the data (JS: the generator is itself a function).</summary>
    public static implicit operator Func<IEnumerable<T>, string?>(AreaRadial<T> area) => area.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new radial area generator with the default settings, for data points <c>double[]</c> [angle, radius].</summary>
    public static AreaRadial<double[]> AreaRadial() => AreaRadial<double[]>();

    /// <summary>Constructs a new radial area generator with the default settings for datum type <typeparamref name="T"/>.</summary>
    public static AreaRadial<T> AreaRadial<T>() =>
        new(new Area<T>(null, null, null).Curve(ShapeCurveRadial.Linear));

    /// <summary>Deprecated alias for <see cref="AreaRadial()"/>.</summary>
    public static AreaRadial<double[]> RadialArea() => AreaRadial();

    /// <summary>Deprecated alias for <see cref="AreaRadial{T}()"/>.</summary>
    public static AreaRadial<T> RadialArea<T>() => AreaRadial<T>();
}
