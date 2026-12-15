// Port of d3-delaunay/src/path.js
// The module's own minimal SVG path serializer (not d3-path). Named DelaunayPath to avoid clashing with d3-path's Path.
namespace D3Net;

/// <summary>Minimal SVG path-data serializer used by d3-delaunay when no context is passed to a render method.</summary>
internal sealed class DelaunayPath : IPathContext
{
    private const double epsilon = 1e-6;

    // start of current subpath / end of current subpath (JS null until the first command)
    private double? _x0, _y0, _x1, _y1;
    private string _ = "";

    private static string S(double x) => Js.NumberToString(x);

    public void MoveTo(double x, double y)
    {
        // this._ += `M${this._x0 = this._x1 = +x},${this._y0 = this._y1 = +y}`;
        _x0 = _x1 = x;
        _y0 = _y1 = y;
        _ += "M" + S(x) + "," + S(y);
    }

    public void ClosePath()
    {
        if (_x1 != null)
        {
            _x1 = _x0; _y1 = _y0;
            _ += "Z";
        }
    }

    public void LineTo(double x, double y)
    {
        // this._ += `L${this._x1 = +x},${this._y1 = +y}`;
        _x1 = x;
        _y1 = y;
        _ += "L" + S(x) + "," + S(y);
    }

    // Upstream path.js has no quadraticCurveTo/bezierCurveTo/arcTo: d3-delaunay never calls them, and calling them
    // on the JS object would throw a TypeError ("... is not a function"). They exist here only because IPathContext
    // (the port-wide drawing context) requires them, so they are implemented explicitly and throw.
    void IPathContext.QuadraticCurveTo(double x1, double y1, double x, double y) =>
        throw new NotSupportedException("d3-delaunay's internal path has no quadraticCurveTo");

    void IPathContext.BezierCurveTo(double x1, double y1, double x2, double y2, double x, double y) =>
        throw new NotSupportedException("d3-delaunay's internal path has no bezierCurveTo");

    void IPathContext.ArcTo(double x1, double y1, double x2, double y2, double r) =>
        throw new NotSupportedException("d3-delaunay's internal path has no arcTo");

    /// <summary>
    /// JS <c>arc(x, y, r)</c>: the start and end angles and the direction are ignored (always a full circle).
    /// </summary>
    public void Arc(double x, double y, double r, double a0 = 0, double a1 = 0, bool ccw = false)
    {
        var x0 = x + r;
        var y0 = y;
        if (r < 0) throw new ArgumentException("negative radius");
        if (_x1 == null) _ += "M" + S(x0) + "," + S(y0);
        else if (Math.Abs(_x1.Value - x0) > epsilon || Math.Abs(_y1!.Value - y0) > epsilon) _ += "L" + S(x0) + "," + S(y0);
        if (r == 0 || double.IsNaN(r)) return; // if (!r) return;
        // this._ += `A${r},${r},0,1,1,${x - r},${y}A${r},${r},0,1,1,${this._x1 = x0},${this._y1 = y0}`;
        _x1 = x0;
        _y1 = y0;
        _ += "A" + S(r) + "," + S(r) + ",0,1,1," + S(x - r) + "," + S(y) + "A" + S(r) + "," + S(r) + ",0,1,1," + S(x0) + "," + S(y0);
    }

    public void Rect(double x, double y, double w, double h)
    {
        // this._ += `M${this._x0 = this._x1 = +x},${this._y0 = this._y1 = +y}h${+w}v${+h}h${-w}Z`;
        _x0 = _x1 = x;
        _y0 = _y1 = y;
        _ += "M" + S(x) + "," + S(y) + "h" + S(w) + "v" + S(h) + "h" + S(-w) + "Z";
    }

    /// <summary>The path string, or null if empty (JS <c>this._ || null</c>).</summary>
    public string? Value() => _.Length > 0 ? _ : null;
}
