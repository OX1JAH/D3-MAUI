// Port of d3-shape/src/curve/bump.js
namespace D3Net;

// class Bump
internal sealed class BumpCurve(IPathContext context, bool x) : ICurve
{
    private readonly IPathContext _context = context;
    private readonly bool _x = x;
    private double _line = double.NaN; // JS: initially undefined
    private int _point;
    private double _x0, _y0;

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart() => _point = 0;

    public void LineEnd()
    {
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0:
            {
                _point = 1;
                if (CurveState.T(_line)) _context.LineTo(x, y);
                else _context.MoveTo(x, y);
                break;
            }
            case 1: _point = 2; goto default; // falls through
            default:
            {
                if (_x) _context.BezierCurveTo(_x0 = (_x0 + x) / 2, _y0, _x0, y, x, y);
                else _context.BezierCurveTo(_x0, _y0 = (_y0 + y) / 2, x, _y0, x, y);
                break;
            }
        }
        _x0 = x; _y0 = y;
    }
}

// class BumpRadial (only used by linkRadial; it has no areaStart/areaEnd in JS)
internal sealed class BumpRadialCurve(IPathContext context) : ICurve
{
    private readonly IPathContext _context = context;
    private int _point;
    private double _x0, _y0;

    public void AreaStart() => throw new InvalidOperationException("output.areaStart is not a function");

    public void AreaEnd() => throw new InvalidOperationException("output.areaEnd is not a function");

    public void LineStart() => _point = 0;

    public void LineEnd() { }

    public void Point(double x, double y)
    {
        if (_point == 0)
        {
            _point = 1;
        }
        else
        {
            double[] p0 = D3.PointRadial(_x0, _y0);
            double[] p1 = D3.PointRadial(_x0, _y0 = (_y0 + y) / 2);
            double[] p2 = D3.PointRadial(x, _y0);
            double[] p3 = D3.PointRadial(x, y);
            _context.MoveTo(p0[0], p0[1]);
            _context.BezierCurveTo(p1[0], p1[1], p2[0], p2[1], p3[0], p3[1]);
        }
        _x0 = x; _y0 = y;
    }
}

/// <summary>Holders of the bump curve factory instances.</summary>
internal static class ShapeCurveBump
{
    // export function bumpX(context)
    internal static readonly CurveFactory X = new(context => new BumpCurve(context, true));

    // export function bumpY(context)
    internal static readonly CurveFactory Y = new(context => new BumpCurve(context, false));

    // export function bumpRadial(context)
    internal static readonly CurveFactory Radial = new(context => new BumpRadialCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a Bézier curve between each pair of points, with horizontal tangents at each point.</summary>
    public static CurveFactory CurveBumpX => ShapeCurveBump.X;

    /// <summary>Produces a Bézier curve between each pair of points, with vertical tangents at each point.</summary>
    public static CurveFactory CurveBumpY => ShapeCurveBump.Y;
}
