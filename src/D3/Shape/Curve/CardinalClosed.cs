// Port of d3-shape/src/curve/cardinalClosed.js
namespace D3Net;

// export function CardinalClosed(context, tension)
internal sealed class CardinalClosedCurve(IPathContext context, double tension) : CardinalBase(context, tension), ICurve
{
    private double _x3, _x4, _x5, _y3, _y4, _y5;
    private int _point;

    public void AreaStart() => ShapeNoop.Noop();

    public void AreaEnd() => ShapeNoop.Noop();

    public void LineStart()
    {
        _x0 = _x1 = _x2 = _x3 = _x4 = _x5 =
        _y0 = _y1 = _y2 = _y3 = _y4 = _y5 = double.NaN;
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
        switch (_point)
        {
            case 0: _point = 1; _x3 = x; _y3 = y; break;
            case 1: _point = 2; _context.MoveTo(_x4 = x, _y4 = y); break;
            case 2: _point = 3; _x5 = x; _y5 = y; break;
            default: CardinalPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = _x2; _x2 = x;
        _y0 = _y1; _y1 = _y2; _y2 = y;
    }
}

/// <summary>The <c>curveCardinalClosed</c> factory, with <see cref="Tension"/> (default 0).</summary>
public sealed class CurveCardinalClosedFactory : CurveFactory
{
    private readonly double _tension;

    internal CurveCardinalClosedFactory(double tension) => _tension = tension;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) => new CardinalClosedCurve(context, _tension);

    /// <summary>Returns a closed cardinal curve with the specified tension, which should be in the range [0, 1].</summary>
    public CurveCardinalClosedFactory Tension(double tension) => new(tension);
}

/// <summary>Holder of the <c>curveCardinalClosed</c> factory instance.</summary>
internal static class ShapeCurveCardinalClosed
{
    internal static readonly CurveCardinalClosedFactory Instance = new(0);
}

public static partial class D3
{
    /// <summary>Produces a closed cubic cardinal spline using the specified control points. When a line segment ends, the first three control points are repeated, producing a closed loop. The default tension is 0.</summary>
    public static CurveCardinalClosedFactory CurveCardinalClosed => ShapeCurveCardinalClosed.Instance;
}
