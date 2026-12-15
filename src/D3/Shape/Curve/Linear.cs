// Port of d3-shape/src/curve/linear.js
namespace D3Net;

internal sealed class LinearCurve(IPathContext context) : ICurve
{
    private readonly IPathContext _context = context;
    private double _line = double.NaN; // JS: initially undefined (behaves like NaN everywhere it is used)
    private int _point;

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
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; goto default; // falls through
            default: _context.LineTo(x, y); break;
        }
    }
}

/// <summary>Holder of the <c>curveLinear</c> factory instance.</summary>
internal static class ShapeCurveLinear
{
    internal static readonly CurveFactory Instance = new(context => new LinearCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a polyline through the specified points.</summary>
    public static CurveFactory CurveLinear => ShapeCurveLinear.Instance;
}
