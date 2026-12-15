// Port of d3-shape/src/curve/linearClosed.js
namespace D3Net;

internal sealed class LinearClosedCurve(IPathContext context) : ICurve
{
    private readonly IPathContext _context = context;
    private int _point;

    public void AreaStart() => ShapeNoop.Noop();

    public void AreaEnd() => ShapeNoop.Noop();

    public void LineStart() => _point = 0;

    public void LineEnd()
    {
        if (_point != 0) _context.ClosePath();
    }

    public void Point(double x, double y)
    {
        if (_point != 0) _context.LineTo(x, y);
        else { _point = 1; _context.MoveTo(x, y); }
    }
}

/// <summary>Holder of the <c>curveLinearClosed</c> factory instance.</summary>
internal static class ShapeCurveLinearClosed
{
    internal static readonly CurveFactory Instance = new(context => new LinearClosedCurve(context));
}

public static partial class D3
{
    /// <summary>Produces a closed polygon through the specified points by repeating the first point when the line segment ends.</summary>
    public static CurveFactory CurveLinearClosed => ShapeCurveLinearClosed.Instance;
}
