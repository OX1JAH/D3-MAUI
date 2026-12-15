// Port of d3-shape/src/curve/basisClosed.js
namespace D3Net;

internal sealed class BasisClosedCurve(IPathContext context) : BasisBase(context), ICurve
{
    private double _x2, _x3, _x4, _y2, _y3, _y4;
    private int _point;

    public void AreaStart() => ShapeNoop.Noop();

    public void AreaEnd() => ShapeNoop.Noop();

    public void LineStart()
    {
        _x0 = _x1 = _x2 = _x3 = _x4 =
        _y0 = _y1 = _y2 = _y3 = _y4 = double.NaN;
        _point = 0;
    }

    public void LineEnd()
    {
        switch (_point)
        {
            case 1:
            {
                _context.MoveTo(_x2, _y2);
                _context.ClosePath();
                break;
            }
            case 2:
            {
                _context.MoveTo((_x2 + 2 * _x3) / 3, (_y2 + 2 * _y3) / 3);
                _context.LineTo((_x3 + 2 * _x2) / 3, (_y3 + 2 * _y2) / 3);
                _context.ClosePath();
                break;
            }
            case 3:
            {
                Point(_x2, _y2);
                Point(_x3, _y3);
                Point(_x4, _y4);
                break;
            }
        }
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0: _point = 1; _x2 = x; _y2 = y; break;
            case 1: _point = 2; _x3 = x; _y3 = y; break;
            case 2: _point = 3; _x4 = x; _y4 = y; _context.MoveTo((_x0 + 4 * _x1 + x) / 6, (_y0 + 4 * _y1 + y) / 6); break;
            default: BasisPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = x;
        _y0 = _y1; _y1 = y;
    }
}

/// <summary>Holder of the <c>curveBasisClosed</c> factory instance.</summary>
internal static class ShapeCurveBasisClosed
{
    internal static readonly CurveFactory Instance = new(context => new BasisClosedCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a closed cubic basis spline using the specified control points. When a line segment ends, the first three control points are repeated, producing a closed loop with C2 continuity.</summary>
    public static CurveFactory CurveBasisClosed => ShapeCurveBasisClosed.Instance;
}
