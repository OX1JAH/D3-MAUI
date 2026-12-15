// Port of d3-shape/src/lineRadial.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// A radial line generator (JS <c>d3.lineRadial()</c>): like <see cref="Line{T}"/>, except the x accessor is
/// replaced by <see cref="Angle()"/> (radians, 0 at -y / 12 o’clock) and the y accessor by <see cref="Radius()"/>.
/// Radial lines are positioned relative to the origin; use a transform to change the origin.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>
/// In JS, <c>lineRadial(l)</c> renames <c>l.x</c>/<c>l.y</c> of a line in place; in C# this class wraps that line
/// and forwards to it. <see cref="Curve()"/> returns the curve as set (the generator internally wraps it with the
/// radial transform).
/// </remarks>
public sealed class LineRadial<T>
{
    private readonly Line<T> _l;

    // export function lineRadial(l) — does not change l's curve.
    internal LineRadial(Line<T> l) => _l = l;

    /// <summary>Generates a radial line for the given data (see <see cref="Line{T}.Invoke"/>).</summary>
    public string? Invoke(IEnumerable<T> data) => _l.Invoke(data);

    /// <summary>Returns the current angle accessor, which defaults to <c>d =&gt; d[0]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> Angle() => _l.X();

    /// <summary>Sets the angle accessor (radians) and returns this generator.</summary>
    public LineRadial<T> Angle(Func<T, int, IReadOnlyList<T>, double> angle) { _l.X(angle); return this; }

    /// <summary>Sets the angle accessor (radians) and returns this generator.</summary>
    public LineRadial<T> Angle(Func<T, int, double> angle) { _l.X(angle); return this; }

    /// <summary>Sets the angle accessor (radians) and returns this generator.</summary>
    public LineRadial<T> Angle(Func<T, double> angle) { _l.X(angle); return this; }

    /// <summary>Sets the angle to a constant (radians) and returns this generator.</summary>
    public LineRadial<T> Angle(double angle) { _l.X(angle); return this; }

    /// <summary>Returns the current radius accessor, which defaults to <c>d =&gt; d[1]</c>.</summary>
    public Func<T, int, IReadOnlyList<T>, double> Radius() => _l.Y();

    /// <summary>Sets the radius accessor and returns this generator.</summary>
    public LineRadial<T> Radius(Func<T, int, IReadOnlyList<T>, double> radius) { _l.Y(radius); return this; }

    /// <summary>Sets the radius accessor and returns this generator.</summary>
    public LineRadial<T> Radius(Func<T, int, double> radius) { _l.Y(radius); return this; }

    /// <summary>Sets the radius accessor and returns this generator.</summary>
    public LineRadial<T> Radius(Func<T, double> radius) { _l.Y(radius); return this; }

    /// <summary>Sets the radius to a constant and returns this generator.</summary>
    public LineRadial<T> Radius(double radius) { _l.Y(radius); return this; }

    /// <summary>Returns the current defined accessor.</summary>
    public Func<T, int, IReadOnlyList<T>, bool> Defined() => _l.Defined();

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public LineRadial<T> Defined(Func<T, int, IReadOnlyList<T>, bool> defined) { _l.Defined(defined); return this; }

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public LineRadial<T> Defined(Func<T, int, bool> defined) { _l.Defined(defined); return this; }

    /// <summary>Sets the defined accessor and returns this generator.</summary>
    public LineRadial<T> Defined(Func<T, bool> defined) { _l.Defined(defined); return this; }

    /// <summary>Sets the defined accessor to a constant and returns this generator.</summary>
    public LineRadial<T> Defined(bool defined) { _l.Defined(defined); return this; }

    /// <summary>Returns the current curve factory (default <see cref="D3.CurveLinear"/>), unwrapped from its radial transform (JS <c>c()._curve</c>).</summary>
    public CurveFactory Curve() => ((CurveRadialFactory)_l.Curve()).Curve;

    /// <summary>Sets the curve factory and returns this generator (JS <c>c(curveRadial(_))</c>).</summary>
    public LineRadial<T> Curve(CurveFactory curve) { _l.Curve(ShapeCurveRadial.CurveRadial(curve)); return this; }

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _l.Context();

    /// <summary>Sets the rendering context (null: return path strings) and returns this generator.</summary>
    [OverloadResolutionPriority(1)]
    public LineRadial<T> Context(IPathContext? context) { _l.Context(context); return this; }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _l.Digits();

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this generator.</summary>
    public LineRadial<T> Digits(double? digits) { _l.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the data (JS: the generator is itself a function).</summary>
    public static implicit operator Func<IEnumerable<T>, string?>(LineRadial<T> line) => line.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new radial line generator with the default settings, for data points <c>double[]</c> [angle, radius].</summary>
    public static LineRadial<double[]> LineRadial() => LineRadial<double[]>();

    /// <summary>Constructs a new radial line generator with the default settings for datum type <typeparamref name="T"/>.</summary>
    public static LineRadial<T> LineRadial<T>() =>
        new(new Line<T>(null, null).Curve(ShapeCurveRadial.Linear));

    /// <summary>Deprecated alias for <see cref="LineRadial()"/>.</summary>
    public static LineRadial<double[]> RadialLine() => LineRadial();

    /// <summary>Deprecated alias for <see cref="LineRadial{T}()"/>.</summary>
    public static LineRadial<T> RadialLine<T>() => LineRadial<T>();
}
