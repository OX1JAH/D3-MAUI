// Port of d3-shape/test/polygonContext.js
namespace D3Net.Tests;

/// <summary>JS <c>polygonContext()</c>: a context that records the last polygon drawn and measures its area.</summary>
public sealed class ShapePolygonContext : IPathContext
{
    /// <summary>The recorded points (JS <c>points</c>).</summary>
    public List<double[]>? Points { get; private set; }

#if HAS_POLYGON
    /// <summary>JS <c>area() { return Math.abs(polygonArea(this.points)); }</c>.</summary>
    public double Area() => Math.Abs(D3.PolygonArea(Points!));
#endif

    /// <inheritdoc/>
    public void MoveTo(double x, double y) => Points = [[x, y]];

    /// <inheritdoc/>
    public void LineTo(double x, double y) => Points!.Add([x, y]);

    /// <inheritdoc/>
    public void Rect(double x, double y, double w, double h) => Points = [[x, y], [x + w, y], [x + w, y + h], [x, y + h]];

    /// <inheritdoc/>
    public void ClosePath() { }

    /// <inheritdoc/>
    public void QuadraticCurveTo(double x1, double y1, double x, double y) => throw new InvalidOperationException("quadraticCurveTo is not a function");

    /// <inheritdoc/>
    public void BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) => throw new InvalidOperationException("bezierCurveTo is not a function");

    /// <inheritdoc/>
    public void ArcTo(double x1, double y1, double x2, double y2, double r) => throw new InvalidOperationException("arcTo is not a function");

    /// <inheritdoc/>
    public void Arc(double x, double y, double r, double a0, double a1, bool ccw = false) => throw new InvalidOperationException("arc is not a function");
}
