// Port of d3-shape/src/curve/catmullRomClosed.js
namespace D3Net;

// function CatmullRomClosed(context, alpha)
internal sealed class CatmullRomClosedCurve(IPathContext context, double alpha) : CatmullRomBase(context, alpha), ICurve
{
    private double _x3, _x4, _x5, _y3, _y4, _y5;

    public void AreaStart() => ShapeNoop.Noop();

    public void AreaEnd() => ShapeNoop.Noop();

    public void LineStart()
    {
        _x0 = _x1 = _x2 = _x3 = _x4 = _x5 =
        _y0 = _y1 = _y2 = _y3 = _y4 = _y5 = double.NaN;
        _l01_a = _l12_a = _l23_a =
        _l01_2a = _l12_2a = _l23_2a =
        _point = 0;
    }

    public void LineEnd()
    {
        switch (_point)
        {
            case 1:
            {
                _context.MoveTo(_x3, _y3);
                _context.ClosePath();
                break;
            }
            case 2:
            {
                _context.LineTo(_x3, _y3);
                _context.ClosePath();
                break;
            }
            case 3:
            {
                Point(_x3, _y3);
                Point(_x4, _y4);
                Point(_x5, _y5);
                break;
            }
        }
    }

    public void Point(double x, double y)
    {
        UpdateL23(x, y);

        switch (_point)
        {
            case 0: _point = 1; _x3 = x; _y3 = y; break;
            case 1: _point = 2; _context.MoveTo(_x4 = x, _y4 = y); break;
            case 2: _point = 3; _x5 = x; _y5 = y; break;
            default: CatmullRomPoint(this, x, y); break;
        }

        Shift(x, y);
    }
}

/// <summary>The <c>curveCatmullRomClosed</c> factory, with <see cref="Alpha"/> (default 0.5).</summary>
public sealed class CurveCatmullRomClosedFactory : CurveFactory
{
    private readonly double _alpha;

    internal CurveCatmullRomClosedFactory(double alpha) => _alpha = alpha;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) =>
        Js.Truthy(_alpha) ? new CatmullRomClosedCurve(context, _alpha) : new CardinalClosedCurve(context, 0);

    /// <summary>Returns a closed cubic Catmull–Rom curve with the specified alpha.</summary>
    public CurveCatmullRomClosedFactory Alpha(double alpha) => new(alpha);
}

/// <summary>Holder of the <c>curveCatmullRomClosed</c> factory instance.</summary>
internal static class ShapeCurveCatmullRomClosed
{
    internal static readonly CurveCatmullRomClosedFactory Instance = new(0.5);
}

public static partial class D3
{
    /// <summary>Produces a closed cubic Catmull–Rom spline using the specified control points and the parameter alpha (default 0.5). When a line segment ends, the first three control points are repeated, producing a closed loop.</summary>
    public static CurveCatmullRomClosedFactory CurveCatmullRomClosed => ShapeCurveCatmullRomClosed.Instance;
}
