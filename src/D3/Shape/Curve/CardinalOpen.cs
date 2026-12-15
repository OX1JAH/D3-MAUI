// Port of d3-shape/src/curve/cardinalOpen.js
namespace D3Net;

// export function CardinalOpen(context, tension)
internal sealed class CardinalOpenCurve(IPathContext context, double tension) : CardinalBase(context, tension), ICurve
{
    private double _line = double.NaN; // JS: initially undefined
    private int _point;

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x0 = _x1 = _x2 =
        _y0 = _y1 = _y2 = double.NaN;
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
            case 2: _point = 3; if (CurveState.T(_line)) _context.LineTo(_x2, _y2); else _context.MoveTo(_x2, _y2); break;
            case 3: _point = 4; goto default; // falls through
            default: CardinalPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = _x2; _x2 = x;
        _y0 = _y1; _y1 = _y2; _y2 = y;
    }
}

/// <summary>The <c>curveCardinalOpen</c> factory, with <see cref="Tension"/> (default 0).</summary>
public sealed class CurveCardinalOpenFactory : CurveFactory
{
    private readonly double _tension;

    internal CurveCardinalOpenFactory(double tension) => _tension = tension;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) => new CardinalOpenCurve(context, _tension);

    /// <summary>Returns an open cardinal curve with the specified tension, which should be in the range [0, 1].</summary>
    public CurveCardinalOpenFactory Tension(double tension) => new(tension);
}

/// <summary>Holder of the <c>curveCardinalOpen</c> factory instance.</summary>
internal static class ShapeCurveCardinalOpen
{
    internal static readonly CurveCardinalOpenFactory Instance = new(0);
}

public static partial class D3
{
    /// <summary>Produces a cubic cardinal spline using the specified control points. Unlike curveCardinal, one-sided differences are not used for the first and last piece, and thus the curve starts at the second point and ends at the penultimate point. The default tension is 0.</summary>
    public static CurveCardinalOpenFactory CurveCardinalOpen => ShapeCurveCardinalOpen.Instance;
}
