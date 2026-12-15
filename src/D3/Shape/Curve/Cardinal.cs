// Port of d3-shape/src/curve/cardinal.js
namespace D3Net;

/// <summary>The state shared by the cardinal curves and the exported <c>point(that, x, y)</c> of cardinal.js.</summary>
internal abstract class CardinalBase(IPathContext context, double tension)
{
    protected readonly IPathContext _context = context;
    protected readonly double _k = (1 - tension) / 6;
    protected double _x0, _x1, _x2, _y0, _y1, _y2;

    // export function point(that, x, y)
    internal static void CardinalPoint(CardinalBase that, double x, double y)
    {
        that._context.BezierCurveTo(
            that._x1 + that._k * (that._x2 - that._x0),
            that._y1 + that._k * (that._y2 - that._y0),
            that._x2 + that._k * (that._x1 - x),
            that._y2 + that._k * (that._y1 - y),
            that._x2,
            that._y2
        );
    }
}

// export function Cardinal(context, tension)
internal sealed class CardinalCurve(IPathContext context, double tension) : CardinalBase(context, tension), ICurve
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
        switch (_point)
        {
            case 2: _context.LineTo(_x2, _y2); break;
            case 3: CardinalPoint(this, _x1, _y1); break;
        }
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; _x1 = x; _y1 = y; break;
            case 2: _point = 3; goto default; // falls through
            default: CardinalPoint(this, x, y); break;
        }
        _x0 = _x1; _x1 = _x2; _x2 = x;
        _y0 = _y1; _y1 = _y2; _y2 = y;
    }
}

/// <summary>The <c>curveCardinal</c> factory, with <see cref="Tension"/> (default 0).</summary>
public sealed class CurveCardinalFactory : CurveFactory
{
    private readonly double _tension;

    internal CurveCardinalFactory(double tension) => _tension = tension;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) => new CardinalCurve(context, _tension);

    /// <summary>Returns a cardinal curve with the specified tension, which should be in the range [0, 1]. The tension determines the length of the tangents: a tension of one yields all zero tangents, equivalent to curveLinear; a tension of zero produces a uniform Catmull–Rom spline.</summary>
    public CurveCardinalFactory Tension(double tension) => new(tension);
}

/// <summary>Holder of the <c>curveCardinal</c> factory instance.</summary>
internal static class ShapeCurveCardinal
{
    internal static readonly CurveCardinalFactory Instance = new(0);
}

public static partial class D3
{
    /// <summary>Produces a cubic cardinal spline using the specified control points, with one-sided differences used for the first and last piece. The default tension is 0.</summary>
    public static CurveCardinalFactory CurveCardinal => ShapeCurveCardinal.Instance;
}
