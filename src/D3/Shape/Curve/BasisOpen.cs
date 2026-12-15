// Port of d3-shape/src/curve/basisOpen.js
namespace D3Net;

internal sealed class BasisOpenCurve(IPathContext context) : BasisBase(context), ICurve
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
        if (CurveState.T(_line) || (_line != 0 && _point == 3)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0: _point = 1; break;
            case 1: _point = 2; break;
            case 2:
                _point = 3;
                double x0 = (_x0 + 4 * _x1 + x) / 6, y0 = (_y0 + 4 * _y1 + y) / 6;
                if (CurveState.T(_line)) _context.LineTo(x0, y0); else _context.MoveTo(x0, y0);
                break;
            case 3: _point = 4; goto default; // falls through
            default: BasisPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = x;
        _y0 = _y1; _y1 = y;
    }
}

/// <summary>Holder of the <c>curveBasisOpen</c> factory instance.</summary>
internal static class ShapeCurveBasisOpen
{
    internal static readonly CurveFactory Instance = new(context => new BasisOpenCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a cubic basis spline using the specified control points. Unlike basis, the first and last points are not repeated, and thus the curve typically does not intersect these points.</summary>
    public static CurveFactory CurveBasisOpen => ShapeCurveBasisOpen.Instance;
}
