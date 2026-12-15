// Port of d3-shape/src/curve/monotone.js
namespace D3Net;

// function MonotoneX(context)
internal class MonotoneXCurve(IPathContext context) : ICurve
{
    protected readonly IPathContext _context = context;
    private double _line = double.NaN; // JS: initially undefined
    private int _point;
    private double _x0, _x1, _y0, _y1, _t0;

    private static double Sign(double x) => x < 0 ? -1 : 1;

    // Calculate the slopes of the tangents (Hermite-type interpolation) based on
    // the following paper: Steffen, M. 1990. A Simple Method for Monotonic
    // Interpolation in One Dimension. Astronomy and Astrophysics, Vol. 239, NO.
    // NOV(II), P. 443, 1990.
    private static double Slope3(MonotoneXCurve that, double x2, double y2)
    {
        double h0 = that._x1 - that._x0,
            h1 = x2 - that._x1,
            // (h0 || h1 < 0 && -0): h0 when truthy, otherwise -0 when h1 < 0, otherwise false (→ +0)
            s0 = (that._y1 - that._y0) / (Js.Truthy(h0) ? h0 : h1 < 0 ? -0.0 : 0.0),
            s1 = (y2 - that._y1) / (Js.Truthy(h1) ? h1 : h0 < 0 ? -0.0 : 0.0),
            p = (s0 * h1 + s1 * h0) / (h0 + h1);
        double r = (Sign(s0) + Sign(s1)) * Js.Min(Math.Abs(s0), Math.Abs(s1), 0.5 * Math.Abs(p));
        return Js.Truthy(r) ? r : 0; // … || 0
    }

    // Calculate a one-sided slope.
    private static double Slope2(MonotoneXCurve that, double t)
    {
        double h = that._x1 - that._x0;
        return Js.Truthy(h) ? (3 * (that._y1 - that._y0) / h - t) / 2 : t;
    }

    // According to https://en.wikipedia.org/wiki/Cubic_Hermite_spline#Representations
    // "you can express cubic Hermite interpolation in terms of cubic Bézier curves
    // with respect to the four values p0, p0 + m0 / 3, p1 - m1 / 3, p1".
    private static void Point(MonotoneXCurve that, double t0, double t1)
    {
        double x0 = that._x0,
            y0 = that._y0,
            x1 = that._x1,
            y1 = that._y1,
            dx = (x1 - x0) / 3;
        that._context.BezierCurveTo(x0 + dx, y0 + dx * t0, x1 - dx, y1 - dx * t1, x1, y1);
    }

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x0 = _x1 =
        _y0 = _y1 =
        _t0 = double.NaN;
        _point = 0;
    }

    public void LineEnd()
    {
        switch (_point)
        {
            case 2: _context.LineTo(_x1, _y1); break;
            case 3: Point(this, _t0, Slope2(this, _t0)); break;
        }
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        _line = 1 - _line;
    }

    public virtual void Point(double x, double y) => PointX(x, y);

    // MonotoneX.prototype.point
    protected void PointX(double x, double y)
    {
        double t1 = double.NaN;

        if (x == _x1 && y == _y1) return; // Ignore coincident points.
        switch (_point)
        {
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; break;
            case 2: _point = 3; Point(this, Slope2(this, t1 = Slope3(this, x, y)), t1); break;
            default: Point(this, _t0, t1 = Slope3(this, x, y)); break;
        }

        _x0 = _x1; _x1 = x;
        _y0 = _y1; _y1 = y;
        _t0 = t1;
    }
}

// function MonotoneY(context) { this._context = new ReflectContext(context); }
internal sealed class MonotoneYCurve(IPathContext context) : MonotoneXCurve(new MonotoneReflectContext(context))
{
    // MonotoneY.prototype.point = function(x, y) { MonotoneX.prototype.point.call(this, y, x); };
    public override void Point(double x, double y) => PointX(y, x);
}

// function ReflectContext(context) — only moveTo, closePath, lineTo and bezierCurveTo exist in JS.
internal sealed class MonotoneReflectContext(IPathContext context) : IPathContext
{
    private readonly IPathContext _context = context;

    public void MoveTo(double x, double y) => _context.MoveTo(y, x);

    public void ClosePath() => _context.ClosePath();

    public void LineTo(double x, double y) => _context.LineTo(y, x);

    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) =>
        _context.BezierCurveTo(y1, x1, y2, x2, y, x);

    public void QuadraticCurveTo(double x1, double y1, double x, double y) =>
        throw new InvalidOperationException("this._context.quadraticCurveTo is not a function");

    public void ArcTo(double x1, double y1, double x2, double y2, double r) =>
        throw new InvalidOperationException("this._context.arcTo is not a function");

    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) =>
        throw new InvalidOperationException("this._context.arc is not a function");

    public void Rect(double x, double y, double w, double h) =>
        throw new InvalidOperationException("this._context.rect is not a function");
}

/// <summary>Holders of the monotone curve factory instances.</summary>
internal static class ShapeCurveMonotone
{
    // export function monotoneX(context)
    internal static readonly CurveFactory X = new(context => new MonotoneXCurve(context));

    // export function monotoneY(context)
    internal static readonly CurveFactory Y = new(context => new MonotoneYCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a cubic spline that preserves monotonicity in y, assuming monotonicity in x, as proposed by Steffen in A simple method for monotonic interpolation in one dimension.</summary>
    public static CurveFactory CurveMonotoneX => ShapeCurveMonotone.X;

    /// <summary>Produces a cubic spline that preserves monotonicity in x, assuming monotonicity in y.</summary>
    public static CurveFactory CurveMonotoneY => ShapeCurveMonotone.Y;
}
