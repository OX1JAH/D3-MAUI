// Port of d3-delaunay/src/polygon.js
// Named DelaunayPolygon to avoid clashing with other modules' polygon types.
namespace D3Net;

/// <summary>Collects the points drawn by a render method into a polygon (array of [x, y] points).</summary>
internal sealed class DelaunayPolygon : IPathContext
{
    private readonly List<double[]> _ = [];

    public void MoveTo(double x, double y)
    {
        _.Add([x, y]);
    }

    public void ClosePath()
    {
        // JS: this._.push(this._[0].slice()); throws a TypeError when the polygon is empty.
        if (_.Count == 0) throw new InvalidOperationException("Cannot read properties of undefined (reading 'slice')");
        _.Add((double[])_[0].Clone());
    }

    public void LineTo(double x, double y)
    {
        _.Add([x, y]);
    }

    // JS Polygon has no arc/rect methods: calling them throws a TypeError ("... is not a function").
    void IPathContext.Arc(double x, double y, double r, double a0, double a1, bool ccw) =>
        throw new InvalidOperationException("context.arc is not a function");

    void IPathContext.Rect(double x, double y, double w, double h) =>
        throw new InvalidOperationException("context.rect is not a function");

    // Upstream polygon.js has no quadraticCurveTo/bezierCurveTo/arcTo either: d3-delaunay never calls them. They exist
    // here only because IPathContext (the port-wide drawing context) requires them, so they are explicit and throw.
    void IPathContext.QuadraticCurveTo(double x1, double y1, double x, double y) =>
        throw new NotSupportedException("d3-delaunay's internal polygon has no quadraticCurveTo");

    void IPathContext.BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) =>
        throw new NotSupportedException("d3-delaunay's internal polygon has no bezierCurveTo");

    void IPathContext.ArcTo(double x1, double y1, double x2, double y2, double r) =>
        throw new NotSupportedException("d3-delaunay's internal polygon has no arcTo");

    /// <summary>The polygon, or null if empty.</summary>
    public List<double[]>? Value() => _.Count > 0 ? _ : null;
}
