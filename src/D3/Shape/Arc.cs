// Port of d3-shape/src/arc.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>The radii of an arc datum, read by the default <see cref="Arc{T}"/> radius accessors.</summary>
public interface IArcRadii
{
    /// <summary>The inner radius (JS <c>d.innerRadius</c>).</summary>
    double InnerRadius { get; }

    /// <summary>The outer radius (JS <c>d.outerRadius</c>).</summary>
    double OuterRadius { get; }
}

/// <summary>
/// The angles of an arc datum, read by the default <see cref="Arc{T}"/> angle accessors. Implemented by
/// <see cref="PieArc{T}"/> (the output of <see cref="Pie{T}"/>) and <see cref="ArcDatum"/>.
/// </summary>
public interface IArcAngles
{
    /// <summary>The start angle in radians, 0 at -y (12 o’clock), clockwise (JS <c>d.startAngle</c>).</summary>
    double StartAngle { get; }

    /// <summary>The end angle in radians (JS <c>d.endAngle</c>).</summary>
    double EndAngle { get; }

    /// <summary>The pad angle in radians (JS <c>d.padAngle</c>).</summary>
    double PadAngle { get; }
}

/// <summary>
/// The default datum of <see cref="D3.Arc()"/>: an object with the fields read by the default arc accessors
/// (JS <c>{innerRadius, outerRadius, startAngle, endAngle, padAngle}</c>).
/// </summary>
public class ArcDatum : IArcRadii, IArcAngles
{
    /// <inheritdoc/>
    public double InnerRadius { get; set; }

    /// <inheritdoc/>
    public double OuterRadius { get; set; }

    /// <inheritdoc/>
    public double StartAngle { get; set; }

    /// <inheritdoc/>
    public double EndAngle { get; set; }

    /// <summary>The pad angle in radians (optional in JS; 0 here behaves exactly like an absent value).</summary>
    public double PadAngle { get; set; }
}

/// <summary>Internal helpers of arc.js: the default accessors, <c>intersect</c> and <c>cornerTangents</c>.</summary>
internal static class ShapeArc
{
    // JS d.field on an arbitrary datum: undefined (NaN) when the datum lacks it; a TypeError when d is undefined.
    private static InvalidOperationException Undefined(string field) =>
        new($"Cannot read properties of undefined (reading '{field}')");

    // function arcInnerRadius(d) { return d.innerRadius; }
    internal static double InnerRadius(object? d) =>
        d is IArcRadii a ? a.InnerRadius : d is null ? throw Undefined("innerRadius") : double.NaN;

    // function arcOuterRadius(d) { return d.outerRadius; }
    internal static double OuterRadius(object? d) =>
        d is IArcRadii a ? a.OuterRadius : d is null ? throw Undefined("outerRadius") : double.NaN;

    // function arcStartAngle(d) { return d.startAngle; }
    internal static double StartAngle(object? d) =>
        d is IArcAngles a ? a.StartAngle : d is null ? throw Undefined("startAngle") : double.NaN;

    // function arcEndAngle(d) { return d.endAngle; }
    internal static double EndAngle(object? d) =>
        d is IArcAngles a ? a.EndAngle : d is null ? throw Undefined("endAngle") : double.NaN;

    // function arcPadAngle(d) { return d && d.padAngle; // Note: optional! }
    internal static double PadAngle(object? d) =>
        d is IArcAngles a ? a.PadAngle : double.NaN;

    internal static double[]? Intersect(double x0, double y0, double x1, double y1, double x2, double y2, double x3, double y3)
    {
        double x10 = x1 - x0, y10 = y1 - y0,
            x32 = x3 - x2, y32 = y3 - y2,
            t = y32 * x10 - x32 * y10;
        if (t * t < ShapeMath.Epsilon) return null;
        t = (x32 * (y0 - y2) - y32 * (x0 - x2)) / t;
        return [x0 + t * x10, y0 + t * y10];
    }

    internal readonly record struct Tangents(double Cx, double Cy, double X01, double Y01, double X11, double Y11);

    // Compute perpendicular offset line of length rc.
    // http://mathworld.wolfram.com/Circle-LineIntersection.html
    internal static Tangents CornerTangents(double x0, double y0, double x1, double y1, double r1, double rc, bool cw)
    {
        double x01 = x0 - x1,
            y01 = y0 - y1,
            lo = (cw ? rc : -rc) / Math.Sqrt(x01 * x01 + y01 * y01),
            ox = lo * y01,
            oy = -lo * x01,
            x11 = x0 + ox,
            y11 = y0 + oy,
            x10 = x1 + ox,
            y10 = y1 + oy,
            x00 = (x11 + x10) / 2,
            y00 = (y11 + y10) / 2,
            dx = x10 - x11,
            dy = y10 - y11,
            d2 = dx * dx + dy * dy,
            r = r1 - rc,
            D = x11 * y10 - x10 * y11,
            d = (dy < 0 ? -1 : 1) * Math.Sqrt(Js.Max(0, r * r * d2 - D * D)),
            cx0 = (D * dy - dx * d) / d2,
            cy0 = (-D * dx - dy * d) / d2,
            cx1 = (D * dy + dx * d) / d2,
            cy1 = (-D * dx + dy * d) / d2,
            dx0 = cx0 - x00,
            dy0 = cy0 - y00,
            dx1 = cx1 - x00,
            dy1 = cy1 - y00;

        // Pick the closer of the two intersection points.
        // TODO Is there a faster way to determine which intersection to use?
        if (dx0 * dx0 + dy0 * dy0 > dx1 * dx1 + dy1 * dy1) { cx0 = cx1; cy0 = cy1; }

        return new Tangents(
            Cx: cx0,
            Cy: cy0,
            X01: -ox,
            Y01: -oy,
            X11: cx0 * (r1 / r - 1),
            Y11: cy0 * (r1 / r - 1)
        );
    }
}

/// <summary>Shared default accessor delegates of <see cref="Arc{T}"/> (one instance per datum type).</summary>
internal static class ShapeArc<T>
{
    internal static readonly Func<T, int, double> InnerRadius = (d, _) => ShapeArc.InnerRadius(d);
    internal static readonly Func<T, int, double> OuterRadius = (d, _) => ShapeArc.OuterRadius(d);
    internal static readonly Func<T, int, double> StartAngle = (d, _) => ShapeArc.StartAngle(d);
    internal static readonly Func<T, int, double> EndAngle = (d, _) => ShapeArc.EndAngle(d);
    internal static readonly Func<T, int, double> PadAngle = (d, _) => ShapeArc.PadAngle(d);
}

/// <summary>
/// An arc generator (JS <c>d3.arc()</c>): produces a circular or annular sector, as in a pie or donut chart.
/// Create one with <see cref="D3.Arc()"/> (datum <see cref="ArcDatum"/>) or <see cref="D3.Arc{T}()"/> (e.g.
/// <c>D3.Arc&lt;PieArc&lt;MyRow&gt;&gt;()</c> to draw the output of a <see cref="Pie{T}"/>), then call
/// <see cref="Invoke(T, int)"/>.
/// </summary>
/// <typeparam name="T">The datum type.</typeparam>
/// <remarks>
/// Angles are in radians, with 0 at -y (12 o’clock) and positive angles proceeding clockwise. JS passes all the
/// generator’s arguments (and <c>this</c>) through to the accessors; in C# the accessors receive <c>(d, i)</c>, the
/// datum and index given to <see cref="Invoke(T, int)"/> (i defaults to 0); there is no <c>this</c>.
/// The default accessors read <see cref="IArcRadii"/> / <see cref="IArcAngles"/> from the datum (NaN, like JS
/// <c>undefined</c>, if the datum does not implement them).
/// </remarks>
public sealed class Arc<T>
{
    private Func<T, int, double> _innerRadius = ShapeArc<T>.InnerRadius,
        _outerRadius = ShapeArc<T>.OuterRadius,
        _cornerRadius = ShapeConstant.Of2<T, double>(0),
        _startAngle = ShapeArc<T>.StartAngle,
        _endAngle = ShapeArc<T>.EndAngle,
        _padAngle = ShapeArc<T>.PadAngle;
    private Func<T, int, double>? _padRadius;
    private IPathContext? _context;
    private double? _digits = ShapePath.DefaultDigits;

    internal Arc()
    {
    }

    /// <summary>Generates an arc for an absent datum (JS <c>arc()</c>; useful when every accessor is a constant).</summary>
    public string? Invoke() => Invoke(default!, 0);

    /// <summary>
    /// Generates an arc for the given datum and index. Returns the SVG path data string, or null if the generator
    /// has a context (the arc is then rendered to the context).
    /// </summary>
    public string? Invoke(T d, int i = 0)
    {
        const double epsilon = ShapeMath.Epsilon, pi = ShapeMath.Pi, tau = ShapeMath.Tau, halfPi = ShapeMath.HalfPi;
        D3Net.Path? buffer = null;
        double r,
            r0 = _innerRadius(d, i),
            r1 = _outerRadius(d, i),
            a0 = _startAngle(d, i) - halfPi,
            a1 = _endAngle(d, i) - halfPi,
            da = Math.Abs(a1 - a0);
        bool cw = a1 > a0;

        IPathContext context = _context ??= buffer = ShapePath.NewPath(_digits);

        // Ensure that the outer radius is always larger than the inner radius.
        if (r1 < r0) { r = r1; r1 = r0; r0 = r; }

        // Is it a point?
        if (!(r1 > epsilon)) context.MoveTo(0, 0);

        // Or is it a circle or annulus?
        else if (da > tau - epsilon)
        {
            context.MoveTo(r1 * Js.Cos(a0), r1 * Js.Sin(a0));
            context.Arc(0, 0, r1, a0, a1, !cw);
            if (r0 > epsilon)
            {
                context.MoveTo(r0 * Js.Cos(a1), r0 * Js.Sin(a1));
                context.Arc(0, 0, r0, a1, a0, cw);
            }
        }

        // Or is it a circular or annular sector?
        else
        {
            double a01 = a0,
                a11 = a1,
                a00 = a0,
                a10 = a1,
                da0 = da,
                da1 = da,
                ap = _padAngle(d, i) / 2,
                // (ap > epsilon) && (padRadius ? +padRadius.apply(this, arguments) : sqrt(r0 * r0 + r1 * r1)):
                // false (→ 0 in the comparison below) when ap ≤ epsilon.
                rp = ap > epsilon ? (_padRadius != null ? _padRadius(d, i) : Math.Sqrt(r0 * r0 + r1 * r1)) : 0,
                rc = Js.Min(Math.Abs(r1 - r0) / 2, _cornerRadius(d, i)),
                rc0 = rc,
                rc1 = rc;
            ShapeArc.Tangents t0,
                t1;

            // Apply padding? Note that since r1 ≥ r0, da1 ≥ da0.
            if (rp > epsilon)
            {
                double p0 = ShapeMath.Asin(rp / r0 * Js.Sin(ap)),
                    p1 = ShapeMath.Asin(rp / r1 * Js.Sin(ap));
                if ((da0 -= p0 * 2) > epsilon) { p0 *= cw ? 1 : -1; a00 += p0; a10 -= p0; }
                else { da0 = 0; a00 = a10 = (a0 + a1) / 2; }
                if ((da1 -= p1 * 2) > epsilon) { p1 *= cw ? 1 : -1; a01 += p1; a11 -= p1; }
                else { da1 = 0; a01 = a11 = (a0 + a1) / 2; }
            }

            double x01 = r1 * Js.Cos(a01),
                y01 = r1 * Js.Sin(a01),
                x10 = r0 * Js.Cos(a10),
                y10 = r0 * Js.Sin(a10);

            // JS declares these with var inside the if below; they stay undefined (NaN) when rc ≤ epsilon, but are
            // then never read.
            double x11 = double.NaN, y11 = double.NaN, x00 = double.NaN, y00 = double.NaN;

            // Apply rounded corners?
            if (rc > epsilon)
            {
                x11 = r1 * Js.Cos(a11);
                y11 = r1 * Js.Sin(a11);
                x00 = r0 * Js.Cos(a00);
                y00 = r0 * Js.Sin(a00);
                double[]? oc;

                // Restrict the corner radius according to the sector angle. If this
                // intersection fails, it’s probably because the arc is too small, so
                // disable the corner radius entirely.
                if (da < pi)
                {
                    if ((oc = ShapeArc.Intersect(x01, y01, x00, y00, x11, y11, x10, y10)) != null)
                    {
                        double ax = x01 - oc[0],
                            ay = y01 - oc[1],
                            bx = x11 - oc[0],
                            by = y11 - oc[1],
                            kc = 1 / Js.Sin(ShapeMath.Acos((ax * bx + ay * by) / (Math.Sqrt(ax * ax + ay * ay) * Math.Sqrt(bx * bx + by * by))) / 2),
                            lc = Math.Sqrt(oc[0] * oc[0] + oc[1] * oc[1]);
                        rc0 = Js.Min(rc, (r0 - lc) / (kc - 1));
                        rc1 = Js.Min(rc, (r1 - lc) / (kc + 1));
                    }
                    else
                    {
                        rc0 = rc1 = 0;
                    }
                }
            }

            // Is the sector collapsed to a line?
            if (!(da1 > epsilon)) context.MoveTo(x01, y01);

            // Does the sector’s outer ring have rounded corners?
            else if (rc1 > epsilon)
            {
                t0 = ShapeArc.CornerTangents(x00, y00, x01, y01, r1, rc1, cw);
                t1 = ShapeArc.CornerTangents(x11, y11, x10, y10, r1, rc1, cw);

                context.MoveTo(t0.Cx + t0.X01, t0.Cy + t0.Y01);

                // Have the corners merged?
                if (rc1 < rc) context.Arc(t0.Cx, t0.Cy, rc1, Js.Atan2(t0.Y01, t0.X01), Js.Atan2(t1.Y01, t1.X01), !cw);

                // Otherwise, draw the two corners and the ring.
                else
                {
                    context.Arc(t0.Cx, t0.Cy, rc1, Js.Atan2(t0.Y01, t0.X01), Js.Atan2(t0.Y11, t0.X11), !cw);
                    context.Arc(0, 0, r1, Js.Atan2(t0.Cy + t0.Y11, t0.Cx + t0.X11), Js.Atan2(t1.Cy + t1.Y11, t1.Cx + t1.X11), !cw);
                    context.Arc(t1.Cx, t1.Cy, rc1, Js.Atan2(t1.Y11, t1.X11), Js.Atan2(t1.Y01, t1.X01), !cw);
                }
            }

            // Or is the outer ring just a circular arc?
            else { context.MoveTo(x01, y01); context.Arc(0, 0, r1, a01, a11, !cw); }

            // Is there no inner ring, and it’s a circular sector?
            // Or perhaps it’s an annular sector collapsed due to padding?
            if (!(r0 > epsilon) || !(da0 > epsilon)) context.LineTo(x10, y10);

            // Does the sector’s inner ring (or point) have rounded corners?
            else if (rc0 > epsilon)
            {
                t0 = ShapeArc.CornerTangents(x10, y10, x11, y11, r0, -rc0, cw);
                t1 = ShapeArc.CornerTangents(x01, y01, x00, y00, r0, -rc0, cw);

                context.LineTo(t0.Cx + t0.X01, t0.Cy + t0.Y01);

                // Have the corners merged?
                if (rc0 < rc) context.Arc(t0.Cx, t0.Cy, rc0, Js.Atan2(t0.Y01, t0.X01), Js.Atan2(t1.Y01, t1.X01), !cw);

                // Otherwise, draw the two corners and the ring.
                else
                {
                    context.Arc(t0.Cx, t0.Cy, rc0, Js.Atan2(t0.Y01, t0.X01), Js.Atan2(t0.Y11, t0.X11), !cw);
                    context.Arc(0, 0, r0, Js.Atan2(t0.Cy + t0.Y11, t0.Cx + t0.X11), Js.Atan2(t1.Cy + t1.Y11, t1.Cx + t1.X11), cw);
                    context.Arc(t1.Cx, t1.Cy, rc0, Js.Atan2(t1.Y11, t1.X11), Js.Atan2(t1.Y01, t1.X01), !cw);
                }
            }

            // Or is the inner ring just a circular arc?
            else context.Arc(0, 0, r0, a10, a00, cw);
        }

        context.ClosePath();

        if (buffer != null)
        {
            _context = null;
            return ShapePath.Result(buffer);
        }
        return null;
    }

    /// <summary>Computes the midpoint [x, y] of the center line of the arc for an absent datum (JS <c>arc.centroid()</c>).</summary>
    public double[] Centroid() => Centroid(default!, 0);

    /// <summary>
    /// Computes the midpoint [x, y] of the center line of the arc that would be generated by the given datum:
    /// ((innerRadius + outerRadius) / 2, (startAngle + endAngle) / 2). Useful to position labels.
    /// </summary>
    public double[] Centroid(T d, int i = 0)
    {
        double r = (_innerRadius(d, i) + _outerRadius(d, i)) / 2,
            a = (_startAngle(d, i) + _endAngle(d, i)) / 2 - ShapeMath.Pi / 2;
        return [Js.Cos(a) * r, Js.Sin(a) * r];
    }

    /// <summary>Returns the current inner radius accessor, which defaults to reading <see cref="IArcRadii.InnerRadius"/>.</summary>
    public Func<T, int, double> InnerRadius() => _innerRadius;

    /// <summary>Sets the inner radius accessor and returns this arc generator.</summary>
    public Arc<T> InnerRadius(Func<T, int, double> innerRadius) { _innerRadius = innerRadius; return this; }

    /// <summary>Sets the inner radius accessor and returns this arc generator.</summary>
    public Arc<T> InnerRadius(Func<T, double> innerRadius) => InnerRadius((d, _) => innerRadius(d));

    /// <summary>Sets the inner radius to a constant and returns this arc generator.</summary>
    public Arc<T> InnerRadius(double innerRadius) => InnerRadius(ShapeConstant.Of2<T, double>(innerRadius));

    /// <summary>Returns the current outer radius accessor, which defaults to reading <see cref="IArcRadii.OuterRadius"/>.</summary>
    public Func<T, int, double> OuterRadius() => _outerRadius;

    /// <summary>Sets the outer radius accessor and returns this arc generator.</summary>
    public Arc<T> OuterRadius(Func<T, int, double> outerRadius) { _outerRadius = outerRadius; return this; }

    /// <summary>Sets the outer radius accessor and returns this arc generator.</summary>
    public Arc<T> OuterRadius(Func<T, double> outerRadius) => OuterRadius((d, _) => outerRadius(d));

    /// <summary>Sets the outer radius to a constant and returns this arc generator.</summary>
    public Arc<T> OuterRadius(double outerRadius) => OuterRadius(ShapeConstant.Of2<T, double>(outerRadius));

    /// <summary>Returns the current corner radius accessor, which defaults to the constant 0.</summary>
    public Func<T, int, double> CornerRadius() => _cornerRadius;

    /// <summary>Sets the corner radius accessor (rounded corners) and returns this arc generator. The corner radius may not be larger than (outerRadius - innerRadius) / 2.</summary>
    public Arc<T> CornerRadius(Func<T, int, double> cornerRadius) { _cornerRadius = cornerRadius; return this; }

    /// <summary>Sets the corner radius accessor and returns this arc generator.</summary>
    public Arc<T> CornerRadius(Func<T, double> cornerRadius) => CornerRadius((d, _) => cornerRadius(d));

    /// <summary>Sets the corner radius to a constant and returns this arc generator.</summary>
    public Arc<T> CornerRadius(double cornerRadius) => CornerRadius(ShapeConstant.Of2<T, double>(cornerRadius));

    /// <summary>Returns the current pad radius accessor, which defaults to null (sqrt(innerRadius² + outerRadius²)).</summary>
    public Func<T, int, double>? PadRadius() => _padRadius;

    /// <summary>Sets the pad radius accessor (null: automatic) and returns this arc generator.</summary>
    [OverloadResolutionPriority(1)]
    public Arc<T> PadRadius(Func<T, int, double>? padRadius) { _padRadius = padRadius; return this; }

    /// <summary>Sets the pad radius accessor and returns this arc generator.</summary>
    public Arc<T> PadRadius(Func<T, double> padRadius) => PadRadius((d, _) => padRadius(d));

    /// <summary>Sets the pad radius to a constant and returns this arc generator.</summary>
    public Arc<T> PadRadius(double padRadius) => PadRadius(ShapeConstant.Of2<T, double>(padRadius));

    /// <summary>Returns the current start angle accessor, which defaults to reading <see cref="IArcAngles.StartAngle"/>.</summary>
    public Func<T, int, double> StartAngle() => _startAngle;

    /// <summary>Sets the start angle accessor (radians) and returns this arc generator.</summary>
    public Arc<T> StartAngle(Func<T, int, double> startAngle) { _startAngle = startAngle; return this; }

    /// <summary>Sets the start angle accessor (radians) and returns this arc generator.</summary>
    public Arc<T> StartAngle(Func<T, double> startAngle) => StartAngle((d, _) => startAngle(d));

    /// <summary>Sets the start angle to a constant (radians) and returns this arc generator.</summary>
    public Arc<T> StartAngle(double startAngle) => StartAngle(ShapeConstant.Of2<T, double>(startAngle));

    /// <summary>Returns the current end angle accessor, which defaults to reading <see cref="IArcAngles.EndAngle"/>.</summary>
    public Func<T, int, double> EndAngle() => _endAngle;

    /// <summary>Sets the end angle accessor (radians) and returns this arc generator.</summary>
    public Arc<T> EndAngle(Func<T, int, double> endAngle) { _endAngle = endAngle; return this; }

    /// <summary>Sets the end angle accessor (radians) and returns this arc generator.</summary>
    public Arc<T> EndAngle(Func<T, double> endAngle) => EndAngle((d, _) => endAngle(d));

    /// <summary>Sets the end angle to a constant (radians) and returns this arc generator.</summary>
    public Arc<T> EndAngle(double endAngle) => EndAngle(ShapeConstant.Of2<T, double>(endAngle));

    /// <summary>Returns the current pad angle accessor, which defaults to reading <see cref="IArcAngles.PadAngle"/> (optional).</summary>
    public Func<T, int, double> PadAngle() => _padAngle;

    /// <summary>Sets the pad angle accessor (radians; the angular separation between adjacent arcs) and returns this arc generator.</summary>
    public Arc<T> PadAngle(Func<T, int, double> padAngle) { _padAngle = padAngle; return this; }

    /// <summary>Sets the pad angle accessor and returns this arc generator.</summary>
    public Arc<T> PadAngle(Func<T, double> padAngle) => PadAngle((d, _) => padAngle(d));

    /// <summary>Sets the pad angle to a constant and returns this arc generator.</summary>
    public Arc<T> PadAngle(double padAngle) => PadAngle(ShapeConstant.Of2<T, double>(padAngle));

    /// <summary>Returns the current rendering context, which defaults to null.</summary>
    public IPathContext? Context() => _context;

    /// <summary>Sets the rendering context (null: return path strings) and returns this arc generator.</summary>
    [OverloadResolutionPriority(1)]
    public Arc<T> Context(IPathContext? context) { _context = context; return this; }

    /// <summary>Returns the current maximum number of fractional digits (default 3; null = no rounding).</summary>
    public double? Digits() => _digits;

    /// <summary>Sets the maximum number of fractional digits (null disables rounding) and returns this arc generator.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public Arc<T> Digits(double? digits) { _digits = ShapePath.Digits(digits); return this; }

    /// <summary>Converts the generator to a function of the datum and index (JS: the generator is itself a function).</summary>
    public static implicit operator Func<T, int, string?>(Arc<T> arc) => arc.Invoke;
}

public static partial class D3
{
    /// <summary>Constructs a new arc generator with the default settings, for <see cref="ArcDatum"/> data.</summary>
    public static Arc<ArcDatum> Arc() => new();

    /// <summary>
    /// Constructs a new arc generator with the default settings for datum type <typeparamref name="T"/> (e.g.
    /// <c>PieArc&lt;TRow&gt;</c>; the default accessors read <see cref="IArcRadii"/> and <see cref="IArcAngles"/>).
    /// </summary>
    public static Arc<T> Arc<T>() => new();
}
