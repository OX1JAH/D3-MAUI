// Port of d3-delaunay/test/context.js
namespace D3Net.Tests;

/// <summary>A recording context: serializes moveTo/lineTo/closePath like the JS test Context.</summary>
public sealed class DelaunayTestContext : IPathContext
{
    private string _string = "";

    public void MoveTo(double x, double y) => _string += "M" + Js.NumberToString(x) + "," + Js.NumberToString(y);

    public void LineTo(double x, double y) => _string += "L" + Js.NumberToString(x) + "," + Js.NumberToString(y);

    public void ClosePath() => _string += "Z";

    // The JS test Context has no arc/rect: calling them would throw a TypeError.
    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) => throw new InvalidOperationException("context.arc is not a function");

    public void Rect(double x, double y, double w, double h) => throw new InvalidOperationException("context.rect is not a function");

    // Nor quadraticCurveTo/bezierCurveTo/arcTo (never called by d3-delaunay); required by IPathContext only.
    public void QuadraticCurveTo(double x1, double y1, double x, double y) => throw new NotSupportedException("context.quadraticCurveTo is not a function");

    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) => throw new NotSupportedException("context.bezierCurveTo is not a function");

    public void ArcTo(double x1, double y1, double x2, double y2, double r) => throw new NotSupportedException("context.arcTo is not a function");

    public override string ToString()
    {
        var s = _string;
        _string = "";
        return s;
    }
}
