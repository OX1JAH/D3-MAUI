// Port of d3-shape/src/curve/basis.js
namespace D3Net;

/// <summary>The state shared by the basis curves and the exported <c>point(that, x, y)</c> of basis.js.</summary>
internal abstract class BasisBase(IPathContext context)
{
    protected readonly IPathContext _context = context;
    protected double _x0, _x1, _y0, _y1;

    // export function point(that, x, y)
    internal static void BasisPoint(BasisBase that, double x, double y)
    {
        that._context.BezierCurveTo(
            (2 * that._x0 + that._x1) / 3,
            (2 * that._y0 + that._y1) / 3,
            (that._x0 + 2 * that._x1) / 3,
            (that._y0 + 2 * that._y1) / 3,
            (that._x0 + 4 * that._x1 + x) / 6,
            (that._y0 + 4 * that._y1 + y) / 6
        );
    }
}

// export function Basis(context)
internal sealed class BasisCurve(IPathContext context) : BasisBase(context), ICurve
{
    private double _line = double.NaN; // JS: initially undefined
    private int _point;

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x0 = _x1 =
        _y0 = _y1 = double.NaN;
        _point = 0;
    }

    public void LineEnd()
    {
        switch (_point)
        {
            case 3: BasisPoint(this, _x1, _y1); goto case 2; // falls through
            case 2: _context.LineTo(_x1, _y1); break;
        }
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; break;
            case 2: _point = 3; _context.LineTo((5 * _x0 + _x1) / 6, (5 * _y0 + _y1) / 6); goto default; // falls through
            default: BasisPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = x;
        _y0 = _y1; _y1 = y;
    }
}

/// <summary>Holder of the <c>curveBasis</c> factory instance.</summary>
internal static class ShapeCurveBasis
{
    internal static readonly CurveFactory Instance = new(context => new BasisCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a cubic basis spline using the specified control points. The first and last points are triplicated such that the spline starts at the first point and ends at the last point, and is tangent to the line between the first and second points, and to the line between the penultimate and last points.</summary>
    public static CurveFactory CurveBasis => ShapeCurveBasis.Instance;
}
