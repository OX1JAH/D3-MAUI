// Port of d3-path/src/path.js (and d3-path/src/index.js, which only re-exports it)
using System.Text;

namespace D3Net;

/// <summary>Internal constants and helpers of d3-path/src/path.js.</summary>
internal static class PathConstants
{
    internal const double Pi = Math.PI,
        Tau = 2 * Pi,
        Epsilon = 1e-6,
        TauEpsilon = Tau - Epsilon;
}

/// <summary>
/// A path serializer that implements <see cref="IPathContext"/> (the CanvasRenderingContext2D path methods) and
/// produces an SVG path data string, available via <see cref="ToString"/>. Port of d3-path's <c>Path</c> class.
/// </summary>
/// <remarks>
/// Create one with <see cref="D3.Path"/> (full precision) or <see cref="D3.PathRound"/> (fixed number of fractional
/// digits). Numbers are serialized exactly as JavaScript's <c>String(number)</c>, so the output is
/// character-identical to d3-path's.
/// </remarks>
public class Path : IPathContext
{
    // start of current subpath (JS null = no current point)
    private double? _x0, _y0;
    // end of current subpath
    private double? _x1, _y1;
    // the path data string (JS this._)
    private readonly StringBuilder _ = new();
    // JS this._append: null = append (no rounding); otherwise the rounding factor k = 10 ** d of appendRound
    private readonly double? _appendK;
    // JS this._equal: null = equal; otherwise the factor k = 10 ** d of equalRound
    private readonly double? _equalK;

    /// <summary>
    /// Constructs a new path. If <paramref name="digits"/> is null (JS <c>undefined</c>/<c>null</c>), numbers are
    /// serialized at full precision; otherwise they are rounded to that many fractional digits (see
    /// <see cref="D3.PathRound"/>).
    /// </summary>
    /// <exception cref="ArgumentException"><c>invalid digits: …</c> if <paramref name="digits"/> is NaN or negative.</exception>
    public Path(double? digits = null)
    {
        _x0 = _y0 = // start of current subpath
        _x1 = _y1 = null; // end of current subpath
        if (digits is double dd)
        {
            _appendK = AppendRound(dd);
            _equalK = EqualRound(dd);
        }
    }

    // function appendRound(digits) — returns the factor k, or null for plain append (d > 15).
    private static double? AppendRound(double digits)
    {
        double d = Math.Floor(digits);
        if (!(d >= 0)) throw new ArgumentException($"invalid digits: {Js.NumberToString(digits)}");
        if (d > 15) return null;
        return Js.Pow(10, d);
    }

    // function equalRound(digits) — returns the factor k, or null for plain equal (d > 15).
    private static double? EqualRound(double digits)
    {
        double d = Math.Floor(digits);
        if (!(d <= 15)) return null;
        return Js.Pow(10, d);
    }

    // One interpolated value of the tagged template: `${value}` for append, Math.round(value * k) / k for appendRound.
    private string F(double value) =>
        _appendK is double k ? Js.NumberToString(Js.Round(value * k) / k) : Js.NumberToString(value);

    // this._equal(x0, y0, x1, y1)
    private bool Equal(double x0, double y0, double x1, double y1)
    {
        if (_equalK is double k)
        {
            return R(x0) == R(x1) && R(y0) == R(y1);
            double R(double value) => Js.Round(value * k);
        }
        return x0 == x1 && y0 == y1;
    }

    /// <summary>Move to the specified point ⟨x, y⟩. Equivalent to <c>context.moveTo</c> and SVG’s “moveto” command.</summary>
    public void MoveTo(double x, double y)
    {
        _x0 = _x1 = x;
        _y0 = _y1 = y;
        _.Append('M').Append(F(x)).Append(',').Append(F(y));
    }

    /// <summary>
    /// Ends the current subpath and causes an automatic straight line to be drawn from the current point to the
    /// initial point of the current subpath. Equivalent to <c>context.closePath</c> and SVG’s “closepath” command.
    /// Does nothing if the path is empty.
    /// </summary>
    public void ClosePath()
    {
        if (_x1 != null)
        {
            _x1 = _x0;
            _y1 = _y0;
            _.Append('Z');
        }
    }

    /// <summary>
    /// Draws a straight line from the current point to the specified point ⟨x, y⟩. Equivalent to <c>context.lineTo</c>
    /// and SVG’s “lineto” command.
    /// </summary>
    public void LineTo(double x, double y)
    {
        _x1 = x;
        _y1 = y;
        _.Append('L').Append(F(x)).Append(',').Append(F(y));
    }

    /// <summary>
    /// Draws a quadratic Bézier segment from the current point to the specified point ⟨x, y⟩, with the specified
    /// control point ⟨x1, y1⟩. Equivalent to <c>context.quadraticCurveTo</c> and SVG’s quadratic Bézier curve commands.
    /// </summary>
    public void QuadraticCurveTo(double x1, double y1, double x, double y)
    {
        string s1 = F(x1), s2 = F(y1);
        _x1 = x;
        _y1 = y;
        _.Append('Q').Append(s1).Append(',').Append(s2).Append(',').Append(F(x)).Append(',').Append(F(y));
    }

    /// <summary>
    /// Draws a cubic Bézier segment from the current point to the specified point ⟨x, y⟩, with the specified control
    /// points ⟨x1, y1⟩ and ⟨x2, y2⟩. Equivalent to <c>context.bezierCurveTo</c> and SVG’s cubic Bézier curve commands.
    /// </summary>
    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y)
    {
        string s1 = F(x1), s2 = F(y1), s3 = F(x2), s4 = F(y2);
        _x1 = x;
        _y1 = y;
        _.Append('C').Append(s1).Append(',').Append(s2).Append(',').Append(s3).Append(',').Append(s4)
            .Append(',').Append(F(x)).Append(',').Append(F(y));
    }

    /// <summary>
    /// Draws a circular arc segment with the specified radius that starts tangent to the line between the current
    /// point and the specified point ⟨x1, y1⟩ and ends tangent to the line between the specified points ⟨x1, y1⟩ and
    /// ⟨x2, y2⟩. If the first tangent point is not equal to the current point, a straight line is drawn between the
    /// current point and the first tangent point. Equivalent to <c>context.arcTo</c> and uses SVG’s elliptical arc
    /// curve commands.
    /// </summary>
    /// <exception cref="ArgumentException"><c>negative radius: …</c> if <paramref name="r"/> is negative.</exception>
    public void ArcTo(double x1, double y1, double x2, double y2, double r)
    {
        // Is the radius negative? Error.
        if (r < 0) throw new ArgumentException($"negative radius: {Js.NumberToString(r)}");

        // JS: x0 = this._x1 (null coerces to 0 in arithmetic; only read when the path is not empty)
        double x0 = _x1 ?? 0,
            y0 = _y1 ?? 0,
            x21 = x2 - x1,
            y21 = y2 - y1,
            x01 = x0 - x1,
            y01 = y0 - y1,
            l01_2 = x01 * x01 + y01 * y01;

        // Is this path empty? Move to (x1,y1).
        if (_x1 == null)
        {
            _x1 = x1;
            _y1 = y1;
            _.Append('M').Append(F(x1)).Append(',').Append(F(y1));
        }

        // Or, is (x1,y1) coincident with (x0,y0)? Do nothing.
        else if (!(l01_2 > PathConstants.Epsilon))
        {
        }

        // Or, are (x0,y0), (x1,y1) and (x2,y2) collinear?
        // Equivalently, is (x1,y1) coincident with (x2,y2)?
        // Or, is the radius zero? Line to (x1,y1).
        else if (!(Math.Abs(y01 * x21 - y21 * x01) > PathConstants.Epsilon) || !Js.Truthy(r))
        {
            _x1 = x1;
            _y1 = y1;
            _.Append('L').Append(F(x1)).Append(',').Append(F(y1));
        }

        // Otherwise, draw an arc!
        else
        {
            double x20 = x2 - x0,
                y20 = y2 - y0,
                l21_2 = x21 * x21 + y21 * y21,
                l20_2 = x20 * x20 + y20 * y20,
                l21 = Math.Sqrt(l21_2),
                l01 = Math.Sqrt(l01_2),
                l = r * Js.Tan((PathConstants.Pi - Js.Acos((l21_2 + l01_2 - l20_2) / (2 * l21 * l01))) / 2),
                t01 = l / l01,
                t21 = l / l21;

            // If the start tangent is not coincident with (x0,y0), line to.
            if (Math.Abs(t01 - 1) > PathConstants.Epsilon)
            {
                _.Append('L').Append(F(x1 + t01 * x01)).Append(',').Append(F(y1 + t01 * y01));
            }

            string sr = F(r), sweep = F(y01 * x20 > x01 * y20 ? 1 : 0);
            double ex = x1 + t21 * x21, ey = y1 + t21 * y21;
            _x1 = ex;
            _y1 = ey;
            _.Append('A').Append(sr).Append(',').Append(sr).Append(",0,0,").Append(sweep)
                .Append(',').Append(F(ex)).Append(',').Append(F(ey));
        }
    }

    /// <summary>
    /// Draws a circular arc segment with the specified center ⟨x, y⟩, radius, startAngle and endAngle. If
    /// <paramref name="ccw"/> is true, the arc is drawn in the anticlockwise direction; otherwise, it is drawn in
    /// the clockwise direction. If the current point is not equal to the starting point of the arc, a straight line
    /// is drawn from the current point to the start of the arc. Equivalent to <c>context.arc</c> and uses SVG’s
    /// elliptical arc curve commands.
    /// </summary>
    /// <exception cref="ArgumentException"><c>negative radius: …</c> if <paramref name="r"/> is negative.</exception>
    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false)
    {
        // Is the radius negative? Error.
        if (r < 0) throw new ArgumentException($"negative radius: {Js.NumberToString(r)}");

        double dx = r * Js.Cos(a0),
            dy = r * Js.Sin(a0),
            x0 = x + dx,
            y0 = y + dy;
        int cw = 1 ^ (ccw ? 1 : 0);
        double da = ccw ? a0 - a1 : a1 - a0;

        // Is this path empty? Move to (x0,y0).
        if (_x1 == null)
        {
            _.Append('M').Append(F(x0)).Append(',').Append(F(y0));
        }

        // Or, is (x0,y0) not coincident with the previous point? Line to (x0,y0).
        else if (Math.Abs(_x1.Value - x0) > PathConstants.Epsilon || Math.Abs(_y1!.Value - y0) > PathConstants.Epsilon)
        {
            _.Append('L').Append(F(x0)).Append(',').Append(F(y0));
        }

        // Is this arc empty? We’re done.
        if (!Js.Truthy(r)) return;

        // Does the angle go the wrong way? Flip the direction.
        if (da < 0) da = da % PathConstants.Tau + PathConstants.Tau;

        string sr = F(r), scw = F(cw);

        // Is this a complete circle? Draw two arcs to complete the circle.
        if (da > PathConstants.TauEpsilon)
        {
            _.Append('A').Append(sr).Append(',').Append(sr).Append(",0,1,").Append(scw)
                .Append(',').Append(F(x - dx)).Append(',').Append(F(y - dy));
            _x1 = x0;
            _y1 = y0;
            _.Append('A').Append(sr).Append(',').Append(sr).Append(",0,1,").Append(scw)
                .Append(',').Append(F(x0)).Append(',').Append(F(y0));
        }

        // Is this arc non-empty? Draw an arc!
        else if (da > PathConstants.Epsilon)
        {
            // If the start and end points are coincident after rounding, we need to draw two consecutive arcs.
            double x1 = x + r * Js.Cos(a1);
            double y1 = y + r * Js.Sin(a1);
            if (da >= PathConstants.Pi && Equal(x0, y0, x1, y1))
            {
                da /= 2;
                double a00 = a0 + da;
                _.Append('A').Append(sr).Append(',').Append(sr).Append(",0,").Append(F(da >= PathConstants.Pi ? 1 : 0))
                    .Append(',').Append(scw).Append(',').Append(F(x + r * Js.Cos(a00))).Append(',').Append(F(y + r * Js.Sin(a00)));
            }
            _x1 = x1;
            _y1 = y1;
            _.Append('A').Append(sr).Append(',').Append(sr).Append(",0,").Append(F(da >= PathConstants.Pi ? 1 : 0))
                .Append(',').Append(scw).Append(',').Append(F(x1)).Append(',').Append(F(y1));
        }
    }

    /// <summary>
    /// <see cref="Arc(double, double, double, double, double, bool)"/> with a JS-truthy <paramref name="ccw"/>
    /// argument (JS <c>!!ccw</c>): e.g. <c>1</c>, <c>"1"</c> and <c>"string"</c> are true; <c>0</c>, <c>null</c>
    /// and <c>""</c> are false.
    /// </summary>
    public void Arc(double x, double y, double r, double a0, double a1, object? ccw) =>
        Arc(x, y, r, a0, a1, Js.Truthy(ccw));

    /// <summary>
    /// Creates a new subpath containing just the four points ⟨x, y⟩, ⟨x + w, y⟩, ⟨x + w, y + h⟩, ⟨x, y + h⟩, with those
    /// four points connected by straight lines, and then marks the subpath as closed. Equivalent to
    /// <c>context.rect</c> and uses SVG’s “lineto” commands.
    /// </summary>
    public void Rect(double x, double y, double w, double h)
    {
        _x0 = _x1 = x;
        _y0 = _y1 = y;
        _.Append('M').Append(F(x)).Append(',').Append(F(y)).Append('h').Append(F(w)).Append('v').Append(F(h))
            .Append('h').Append(F(-w)).Append('Z');
    }

    /// <summary>
    /// Returns the string representation of this path according to SVG’s path data specification.
    /// </summary>
    public override string ToString() => _.ToString();
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new path serializer that implements <see cref="IPathContext"/> (CanvasRenderingContext2D) and
    /// produces SVG path data at full precision.
    /// </summary>
    public static D3Net.Path Path() => new D3Net.Path();

    /// <summary>
    /// Like <see cref="Path"/>, except limits the precision of numbers to the given number of fractional
    /// <paramref name="digits"/> (default 3). Pass null for JS <c>pathRound(null)</c>, which (as <c>+null</c>) means 0.
    /// Digits greater than 15 mean full precision.
    /// </summary>
    /// <exception cref="ArgumentException"><c>invalid digits: …</c> if digits is NaN or negative.</exception>
    public static D3Net.Path PathRound(double? digits = 3) => new D3Net.Path(digits ?? 0); // JS: new Path(+digits)
}
