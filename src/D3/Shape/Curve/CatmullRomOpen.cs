// Port of d3-shape/src/curve/catmullRomOpen.js
namespace D3Net;

// function CatmullRomOpen(context, alpha)
internal sealed class CatmullRomOpenCurve(IPathContext context, double alpha) : CatmullRomBase(context, alpha), ICurve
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
        if (CurveState.T(_line) || (_line != 0 && _point == 3)) _context.ClosePath();
        _line = 1 - _line;
    }

    public void Point(double x, double y)
    {
        UpdateL23(x, y);

        switch (_point)
        {
            case 0: _point = 1; break;
            case 1: _point = 2; break;
            case 2: _point = 3; if (CurveState.T(_line)) _context.LineTo(_x2, _y2); else _context.MoveTo(_x2, _y2); break;
            case 3: _point = 4; goto default; // falls through
            default: CatmullRomPoint(this, x, y); break;
        }

        Shift(x, y);
    }
}

/// <summary>The <c>curveCatmullRomOpen</c> factory, with <see cref="Alpha"/> (default 0.5).</summary>
public sealed class CurveCatmullRomOpenFactory : CurveFactory
{
    private readonly double _alpha;

    internal CurveCatmullRomOpenFactory(double alpha) => _alpha = alpha;

    /// <inheritdoc/>
    public override ICurve Invoke(IPathContext context) =>
        Js.Truthy(_alpha) ? new CatmullRomOpenCurve(context, _alpha) : new CardinalOpenCurve(context, 0);

    /// <summary>Returns an open cubic Catmull–Rom curve with the specified alpha.</summary>
    public CurveCatmullRomOpenFactory Alpha(double alpha) => new(alpha);
}

/// <summary>Holder of the <c>curveCatmullRomOpen</c> factory instance.</summary>
internal static class ShapeCurveCatmullRomOpen
{
    internal static readonly CurveCatmullRomOpenFactory Instance = new(0.5);
}

public static partial class D3
{
    /// <summary>Produces a cubic Catmull–Rom spline using the specified control points and the parameter alpha (default 0.5). Unlike curveCatmullRom, one-sided differences are not used for the first and last piece, and thus the curve starts at the second point and ends at the penultimate point.</summary>
    public static CurveCatmullRomOpenFactory CurveCatmullRomOpen => ShapeCurveCatmullRomOpen.Instance;
}
