// Port of d3-shape/src/curve/catmullRom.js
namespace D3Net;

/// <summary>The state shared by the Catmull–Rom curves and the exported <c>point(that, x, y)</c> of catmullRom.js.</summary>
internal abstract class CatmullRomBase(IPathContext context, double alpha)
{
    protected readonly IPathContext _context = context;
    protected readonly double _alpha = alpha;
    protected double _x0, _x1, _x2, _y0, _y1, _y2;
    protected double _l01_a, _l12_a, _l23_a, _l01_2a, _l12_2a, _l23_2a;
    protected int _point;

    // export function point(that, x, y)
    internal static void CatmullRomPoint(CatmullRomBase that, double x, double y)
    {
        double x1 = that._x1,
            y1 = that._y1,
            x2 = that._x2,
            y2 = that._y2;

        if (that._l01_a > ShapeMath.Epsilon)
        {
            double a = 2 * that._l01_2a + 3 * that._l01_a * that._l12_a + that._l12_2a,
                n = 3 * that._l01_a * (that._l01_a + that._l12_a);
            x1 = (x1 * a - that._x0 * that._l12_2a + that._x2 * that._l01_2a) / n;
            y1 = (y1 * a - that._y0 * that._l12_2a + that._y2 * that._l01_2a) / n;
        }

        if (that._l23_a > ShapeMath.Epsilon)
        {
            double b = 2 * that._l23_2a + 3 * that._l23_a * that._l12_a + that._l12_2a,
                m = 3 * that._l23_a * (that._l23_a + that._l12_a);
            x2 = (x2 * b + that._x1 * that._l23_2a - x * that._l12_2a) / m;
            y2 = (y2 * b + that._y1 * that._l23_2a - y * that._l12_2a) / m;
        }

        that._context.BezierCurveTo(x1, y1, x2, y2, that._x2, that._y2);
    }

    // The first part of every point(x, y): if (this._point) { … this._l23_a = Math.sqrt(this._l23_2a = Math.pow(…)); }
    protected void UpdateL23(double x, double y)
    {
        if (_point != 0)
        {
            double x23 = _x2 - x,
                y23 = _y2 - y;
            _l23_a = Math.Sqrt(_l23_2a = Js.Pow(x23 * x23 + y23 * y23, _alpha));
        }
    }

    // The last part of every point(x, y).
    protected void Shift(double x, double y)
    {
        _l01_a = _l12_a; _l12_a = _l23_a;
        _l01_2a = _l12_2a; _l12_2a = _l23_2a;
        _x0 = _x1; _x1 = _x2; _x2 = x;
        _y0 = _y1; _y1 = _y2; _y2 = y;
    }
}

// function CatmullRom(context, alpha)
internal sealed class CatmullRomCurve(IPathContext context, double alpha) : CatmullRomBase(context, alpha), ICurve
{
    private double _line = double.NaN; // JS: initially undefined

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x0 = _x1 = _x2 =
        _y0 = _y1 = _y2 = double.NaN;
        _l01_a = _l12_a = _l23_a =
        _l01_2a = _l12_2a = _l23_2a =
        _point = 0;
    }

    public void LineEnd()
    {
        switch (_point)
        {
            case 2: _context.LineTo(_x2, _y2); break;
            case 3: Point(_x2, _y2); break;
        }
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        UpdateL23(x, y);

        switch (_point)
        {
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; break;
            case 2: _point = 3; goto default; // falls through
            default: CatmullRomPoint(this, x, y); break;
        }

        Shift(x, y);
    }
}

/// <summary>The <c>curveCatmullRom</c> factory, with <see cref="Alpha"/> (default 0.5).</summary>
public sealed class CurveCatmullRomFactory : CurveFactory
{
    private readonly double _alpha;

    internal CurveCatmullRomFactory(double alpha) => _alpha = alpha;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) =>
        Js.Truthy(_alpha) ? new CatmullRomCurve(context, _alpha) : new CardinalCurve(context, 0);

    /// <summary>Returns a cubic Catmull–Rom curve with the specified alpha. If alpha is zero, produces a uniform spline, equivalent to curveCardinal with a tension of zero; if alpha is one, produces a chordal spline; if alpha is 0.5, produces a centripetal spline.</summary>
    public CurveCatmullRomFactory Alpha(double alpha) => new(alpha);
}

/// <summary>Holder of the <c>curveCatmullRom</c> factory instance.</summary>
internal static class ShapeCurveCatmullRom
{
    internal static readonly CurveCatmullRomFactory Instance = new(0.5);
}

public static partial class D3
{
    /// <summary>Produces a cubic Catmull–Rom spline using the specified control points and the parameter alpha (default 0.5), as proposed by Yuksel et al. in On the Parameterization of Catmull–Rom Curves, with one-sided differences used for the first and last piece.</summary>
    public static CurveCatmullRomFactory CurveCatmullRom => ShapeCurveCatmullRom.Instance;
}
