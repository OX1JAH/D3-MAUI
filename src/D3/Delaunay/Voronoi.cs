// Port of d3-delaunay/src/voronoi.js
namespace D3Net;

/// <summary>
/// A cell polygon yielded by <see cref="Voronoi.CellPolygons"/>: the closed polygon plus the index of its input point
/// (JS: the polygon array with an <c>index</c> property).
/// </summary>
public sealed class VoronoiCellPolygon : List<double[]>
{
    /// <summary>Creates a cell polygon holding the given points.</summary>
    public VoronoiCellPolygon(IEnumerable<double[]> points, int index) : base(points) { Index = index; }

    /// <summary>The index of the input point of this cell (JS <c>polygon.index</c>).</summary>
    public int Index { get; set; }
}

/// <summary>
/// The Voronoi diagram of a <see cref="D3Net.Delaunay"/> triangulation, clipped to a rectangle (d3.Voronoi).
/// </summary>
public class Voronoi
{
    /// <summary>The Voronoi diagram's associated Delaunay triangulation.</summary>
    public Delaunay Delaunay { get; }

    private readonly double[] _circumcenters;

    /// <summary>
    /// The circumcenters of the Delaunay triangles as an array [cx0, cy0, cx1, cy1, …]. Each contiguous pair of
    /// coordinates cx, cy is the circumcenter for the corresponding triangle.
    /// </summary>
    public double[] Circumcenters { get; private set; }

    /// <summary>
    /// An array [vx0, vy0, wx0, wy0, …] where each non-zero quadruple describes an open (infinite) cell on the outer
    /// hull, giving the directions of two open half-lines.
    /// </summary>
    public double[] Vectors { get; }

    /// <summary>The bounds of the viewport [xmin, ymin, xmax, ymax] for rendering the Voronoi diagram.</summary>
    public double Xmax { get; }

    /// <inheritdoc cref="Xmax"/>
    public double Xmin { get; }

    /// <inheritdoc cref="Xmax"/>
    public double Ymax { get; }

    /// <inheritdoc cref="Xmax"/>
    public double Ymin { get; }

    /// <summary>
    /// Creates the Voronoi diagram of the given triangulation, clipped to bounds [xmin, ymin, xmax, ymax]
    /// (default [0, 0, 960, 500]). Throws "invalid bounds" unless xmax ≥ xmin and ymax ≥ ymin.
    /// </summary>
    public Voronoi(Delaunay delaunay, IReadOnlyList<double>? bounds = null)
    {
        ArgumentNullException.ThrowIfNull(delaunay);
        bounds ??= [0, 0, 960, 500];
        // [xmin, ymin, xmax, ymax] destructuring: a missing element is undefined (NaN)
        double xmin = Elem(bounds, 0), ymin = Elem(bounds, 1), xmax = Elem(bounds, 2), ymax = Elem(bounds, 3);
        if (!(xmax >= xmin) || !(ymax >= ymin)) throw new ArgumentException("invalid bounds");
        Delaunay = delaunay;
        _circumcenters = new double[delaunay.Points.Length * 2];
        Vectors = new double[delaunay.Points.Length * 2];
        Xmax = xmax; Xmin = xmin;
        Ymax = ymax; Ymin = ymin;
        Circumcenters = [];
        _init();
    }

    private static double Elem(IReadOnlyList<double> a, int i) => i < a.Count ? a[i] : double.NaN;

    // JS array read: out of range is undefined (NaN in arithmetic; never === a number).
    private static double At(List<double> a, int i) => (uint)i < (uint)a.Count ? a[i] : double.NaN;

    /// <summary>
    /// Updates the Voronoi diagram and underlying triangulation after the points have been modified in place.
    /// </summary>
    public Voronoi Update()
    {
        Delaunay.Update();
        _init();
        return this;
    }

    private void _init()
    {
        var (points, hull, triangles) = (Delaunay.Points, Delaunay.Hull, Delaunay.Triangles);
        var vectors = Vectors;
        double bx = 0, by = 0; // lazily computed barycenter of the hull
        var bComputed = false;

        // Compute circumcenters.
        // this.circumcenters = this._circumcenters.subarray(0, triangles.length / 3 * 2): a copy here, not a view.
        var circumcenters = Circumcenters = new double[Math.Min(triangles.Length / 3 * 2, _circumcenters.Length)];
        double x, y;
        for (int i = 0, j = 0, n = triangles.Length; i < n; i += 3, j += 2)
        {
            var t1 = triangles[i] * 2L;
            var t2 = triangles[i + 1] * 2L;
            var t3 = triangles[i + 2] * 2L;
            var x1 = Delaunay.At(points, t1);
            var y1 = Delaunay.At(points, t1 + 1);
            var x2 = Delaunay.At(points, t2);
            var y2 = Delaunay.At(points, t2 + 1);
            var x3 = Delaunay.At(points, t3);
            var y3 = Delaunay.At(points, t3 + 1);

            var dx = x2 - x1;
            var dy = y2 - y1;
            var ex = x3 - x1;
            var ey = y3 - y1;
            var ab = (dx * ey - dy * ex) * 2;

            if (Math.Abs(ab) < 1e-9)
            {
                // For a degenerate triangle, the circumcenter is at the infinity, in a
                // direction orthogonal to the halfedge and away from the “center” of
                // the diagram <bx, by>, defined as the hull’s barycenter.
                if (!bComputed)
                {
                    bComputed = true;
                    bx = by = 0;
                    foreach (var h in hull) { bx += points[h * 2]; by += points[h * 2 + 1]; }
                    bx /= hull.Length; by /= hull.Length;
                }
                var a = 1e9 * Js.Sign((bx - x1) * ey - (by - y1) * ex);
                x = (x1 + x3) / 2 - a * ey;
                y = (y1 + y3) / 2 + a * ex;
            }
            else
            {
                var d = 1 / ab;
                var bl = dx * dx + dy * dy;
                var cl = ex * ex + ey * ey;
                x = x1 + (ey * bl - dy * cl) * d;
                y = y1 + (dx * cl - ex * bl) * d;
            }
            if (j + 1 < circumcenters.Length)
            {
                circumcenters[j] = x;
                circumcenters[j + 1] = y;
            }
        }

        // Compute exterior cell rays.
        System.Array.Fill(vectors, 0);
        if (hull.Length == 0) return; // (with an empty hull the JS loop below does not run)
        var hh = hull[^1];
        int p0, p1 = hh * 4;
        double x0, x1_ = points[2 * hh];
        double y0, y1_ = points[2 * hh + 1];
        for (var i = 0; i < hull.Length; ++i)
        {
            hh = hull[i];
            p0 = p1; x0 = x1_; y0 = y1_;
            p1 = hh * 4; x1_ = points[2 * hh]; y1_ = points[2 * hh + 1];
            vectors[p0 + 2] = vectors[p1] = y0 - y1_;
            vectors[p0 + 3] = vectors[p1 + 1] = x1_ - x0;
        }
    }

    /// <summary>
    /// Renders the mesh of Voronoi cells to the specified context; with no context, returns an SVG path string.
    /// Returns null when the hull has at most one point, or when a context is given.
    /// </summary>
    public string? Render(IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var (halfedges, inedges, hull) = (Delaunay.Halfedges, Delaunay.Inedges, Delaunay.Hull);
        var (circumcenters, vectors) = (Circumcenters, Vectors);
        if (hull.Length <= 1) return null;
        for (int i = 0, n = halfedges.Length; i < n; ++i)
        {
            var j = halfedges[i];
            if (j < i) continue;
            var ti = i / 3 * 2;
            var tj = j / 3 * 2;
            var xi = circumcenters[ti];
            var yi = circumcenters[ti + 1];
            var xj = circumcenters[tj];
            var yj = circumcenters[tj + 1];
            _renderSegment(xi, yi, xj, yj, context);
        }
        int h0, h1 = hull[^1];
        for (var i = 0; i < hull.Length; ++i)
        {
            h0 = h1; h1 = hull[i];
            var t = inedges[h1] / 3 * 2;
            var x = circumcenters[t];
            var y = circumcenters[t + 1];
            var v = h0 * 4;
            var p = _project(x, y, vectors[v + 2], vectors[v + 3]);
            if (p != null) _renderSegment(x, y, p[0], p[1], context);
        }
        return buffer?.Value();
    }

    /// <summary>
    /// Renders the viewport extent to the specified context; with no context, returns an SVG path string.
    /// </summary>
    public string? RenderBounds(IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        context.Rect(Xmin, Ymin, Xmax - Xmin, Ymax - Ymin);
        return buffer?.Value();
    }

    /// <summary>
    /// Renders the cell of point i to the specified context; with no context, returns an SVG path string.
    /// Returns null (JS undefined) for coincident points or empty cells, or when a context is given.
    /// </summary>
    public string? RenderCell(int i, IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var points = _clip(i);
        if (points == null || points.Count == 0) return null;
        context.MoveTo(points[0], points[1]);
        var n = points.Count;
        // while (points[0] === points[n-2] && points[1] === points[n-1] && n > 1) n -= 2;
        while (points[0] == At(points, n - 2) && points[1] == At(points, n - 1) && n > 1) n -= 2;
        for (var k = 2; k < n; k += 2)
        {
            if (points[k] != points[k - 2] || points[k + 1] != points[k - 1])
                context.LineTo(points[k], points[k + 1]);
        }
        context.ClosePath();
        return buffer?.Value();
    }

    /// <summary>
    /// Returns an iterable over the non-empty polygons for each cell, with the cell index as
    /// <see cref="VoronoiCellPolygon.Index"/>.
    /// </summary>
    public IEnumerable<VoronoiCellPolygon> CellPolygons()
    {
        var points = Delaunay.Points;
        for (int i = 0, n = points.Length / 2; i < n; ++i)
        {
            var cell = CellPolygon(i);
            if (cell != null) yield return new VoronoiCellPolygon(cell, i);
        }
    }

    /// <summary>
    /// Returns the convex, closed polygon [[x0, y0], [x1, y1], …, [x0, y0]] of the cell for point i, or null if the
    /// cell is empty.
    /// </summary>
    public List<double[]>? CellPolygon(int i)
    {
        var polygon = new DelaunayPolygon();
        RenderCell(i, polygon);
        return polygon.Value();
    }

    private void _renderSegment(double x0, double y0, double x1, double y1, IPathContext context)
    {
        double[]? S;
        var c0 = _regioncode(x0, y0);
        var c1 = _regioncode(x1, y1);
        if (c0 == 0 && c1 == 0)
        {
            context.MoveTo(x0, y0);
            context.LineTo(x1, y1);
        }
        else if ((S = _clipSegment(x0, y0, x1, y1, c0, c1)) != null)
        {
            context.MoveTo(S[0], S[1]);
            context.LineTo(S[2], S[3]);
        }
    }

    /// <summary>
    /// Returns true if the cell for point i contains ⟨x, y⟩ (i.e. point i is the closest input point).
    /// </summary>
    public bool Contains(int i, double x, double y)
    {
        if (double.IsNaN(x) || double.IsNaN(y)) return false;
        return Delaunay._step(i, x, y) == i;
    }

    /// <summary>
    /// Returns the indexes of the cells that share a common edge with cell i (after clipping).
    /// </summary>
    public IEnumerable<int> Neighbors(int i)
    {
        var ci = _clip(i);
        if (ci != null) foreach (var j in Delaunay.Neighbors(i))
        {
            var cj = _clip(j);
            // find the common edge
            if (cj != null && CommonEdge(ci, cj)) yield return j;
        }
    }

    // The labelled `loop:` of voronoi.neighbors: true at the first common edge (then `yield j; break loop;`).
    private static bool CommonEdge(List<double> ci, List<double> cj)
    {
        for (int ai = 0, li = ci.Count; ai < li; ai += 2)
        {
            for (int aj = 0, lj = cj.Count; aj < lj; aj += 2)
            {
                if (ci[ai] == cj[aj]
                    && At(ci, ai + 1) == At(cj, aj + 1)
                    && At(ci, (ai + 2) % li) == At(cj, (aj + lj - 2) % lj)
                    && At(ci, (ai + 3) % li) == At(cj, (aj + lj - 1) % lj))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private List<double>? _cell(int i)
    {
        var (circumcenters, inedges, halfedges, triangles) = (Circumcenters, Delaunay.Inedges, Delaunay.Halfedges, Delaunay.Triangles);
        // An out-of-range i (e.g. the -1 that delaunay.neighbors yields for a single point) reads inedges[i] as
        // undefined in JS: the loop then pushes two undefined values and breaks (triangles[NaN] !== i).
        if ((uint)i >= (uint)inedges.Length) return [double.NaN, double.NaN];
        var e0 = inedges[i];
        if (e0 == -1) return null; // coincident point
        var points = new List<double>();
        var e = e0;
        do
        {
            var t = e / 3;
            points.Add(circumcenters[t * 2]);
            points.Add(circumcenters[t * 2 + 1]);
            e = e % 3 == 2 ? e - 2 : e + 1;
            if (triangles[e] != i) break; // bad triangulation
            e = halfedges[e];
        } while (e != e0 && e != -1);
        return points;
    }

    private List<double>? _clip(int i)
    {
        // degenerate case (1 valid point: return the box)
        if (i == 0 && Delaunay.Hull.Length == 1)
        {
            return [Xmax, Ymin, Xmax, Ymax, Xmin, Ymax, Xmin, Ymin];
        }
        var points = _cell(i);
        if (points == null) return null;
        var V = Vectors;
        var v = i * 4;
        return _simplify(Truthy(Delaunay.At(V, v)) || Truthy(Delaunay.At(V, v + 1))
            ? _clipInfinite(i, points, V[v], V[v + 1], V[v + 2], V[v + 3])
            : _clipFinite(i, points));
    }

    private static bool Truthy(double x) => x != 0 && !double.IsNaN(x);

    private List<double>? _clipFinite(int i, List<double> points)
    {
        var n = points.Count;
        List<double>? P = null;
        double x0, y0, x1 = points[n - 2], y1 = points[n - 1];
        int c0, c1 = _regioncode(x1, y1);
        int e0, e1 = 0;
        for (var j = 0; j < n; j += 2)
        {
            x0 = x1; y0 = y1; x1 = points[j]; y1 = points[j + 1];
            c0 = c1; c1 = _regioncode(x1, y1);
            if (c0 == 0 && c1 == 0)
            {
                e0 = e1; e1 = 0;
                if (P != null) { P.Add(x1); P.Add(y1); }
                else P = [x1, y1];
            }
            else
            {
                double[]? S;
                double sx0, sy0, sx1, sy1;
                if (c0 == 0)
                {
                    if ((S = _clipSegment(x0, y0, x1, y1, c0, c1)) == null) continue;
                    (sx0, sy0, sx1, sy1) = (S[0], S[1], S[2], S[3]);
                }
                else
                {
                    if ((S = _clipSegment(x1, y1, x0, y0, c1, c0)) == null) continue;
                    (sx1, sy1, sx0, sy0) = (S[0], S[1], S[2], S[3]);
                    e0 = e1; e1 = _edgecode(sx0, sy0);
                    if (e0 != 0 && e1 != 0) _edge(i, e0, e1, P!, P!.Count);
                    if (P != null) { P.Add(sx0); P.Add(sy0); }
                    else P = [sx0, sy0];
                }
                e0 = e1; e1 = _edgecode(sx1, sy1);
                if (e0 != 0 && e1 != 0) _edge(i, e0, e1, P!, P!.Count);
                if (P != null) { P.Add(sx1); P.Add(sy1); }
                else P = [sx1, sy1];
            }
        }
        if (P != null)
        {
            e0 = e1; e1 = _edgecode(P[0], P[1]);
            if (e0 != 0 && e1 != 0) _edge(i, e0, e1, P, P.Count);
        }
        else if (Contains(i, (Xmin + Xmax) / 2, (Ymin + Ymax) / 2))
        {
            return [Xmax, Ymin, Xmax, Ymax, Xmin, Ymax, Xmin, Ymin];
        }
        return P;
    }

    private double[]? _clipSegment(double x0, double y0, double x1, double y1, int c0, int c1)
    {
        // for more robustness, always consider the segment in the same order
        var flip = c0 < c1;
        if (flip) (x0, y0, x1, y1, c0, c1) = (x1, y1, x0, y0, c1, c0);
        while (true)
        {
            if (c0 == 0 && c1 == 0) return flip ? [x1, y1, x0, y0] : [x0, y0, x1, y1];
            if ((c0 & c1) != 0) return null;
            double x, y;
            var c = c0 != 0 ? c0 : c1;
            if ((c & 0b1000) != 0) { x = x0 + (x1 - x0) * (Ymax - y0) / (y1 - y0); y = Ymax; }
            else if ((c & 0b0100) != 0) { x = x0 + (x1 - x0) * (Ymin - y0) / (y1 - y0); y = Ymin; }
            else if ((c & 0b0010) != 0) { y = y0 + (y1 - y0) * (Xmax - x0) / (x1 - x0); x = Xmax; }
            else { y = y0 + (y1 - y0) * (Xmin - x0) / (x1 - x0); x = Xmin; }
            if (c0 != 0) { x0 = x; y0 = y; c0 = _regioncode(x0, y0); }
            else { x1 = x; y1 = y; c1 = _regioncode(x1, y1); }
        }
    }

    private List<double>? _clipInfinite(int i, List<double> points, double vx0, double vy0, double vxn, double vyn)
    {
        List<double>? P = [.. points];
        double[]? p;
        if ((p = _project(P[0], P[1], vx0, vy0)) != null) P.InsertRange(0, p);
        if ((p = _project(P[^2], P[^1], vxn, vyn)) != null) P.AddRange(p);
        if ((P = _clipFinite(i, P)) != null)
        {
            for (int j = 0, n = P.Count, c0, c1 = _edgecode(P[n - 2], P[n - 1]); j < n; j += 2)
            {
                c0 = c1; c1 = _edgecode(P[j], P[j + 1]);
                if (c0 != 0 && c1 != 0) { j = _edge(i, c0, c1, P, j); n = P.Count; }
            }
        }
        else if (Contains(i, (Xmin + Xmax) / 2, (Ymin + Ymax) / 2))
        {
            P = [Xmin, Ymin, Xmax, Ymin, Xmax, Ymax, Xmin, Ymax];
        }
        return P;
    }

    private int _edge(int i, int e0, int e1, List<double> P, int j)
    {
        while (e0 != e1)
        {
            double x = double.NaN, y = double.NaN; // JS: undefined unless a case below assigns them
            switch (e0)
            {
                case 0b0101: e0 = 0b0100; continue; // top-left
                case 0b0100: e0 = 0b0110; x = Xmax; y = Ymin; break; // top
                case 0b0110: e0 = 0b0010; continue; // top-right
                case 0b0010: e0 = 0b1010; x = Xmax; y = Ymax; break; // right
                case 0b1010: e0 = 0b1000; continue; // bottom-right
                case 0b1000: e0 = 0b1001; x = Xmin; y = Ymax; break; // bottom
                case 0b1001: e0 = 0b0001; continue; // bottom-left
                case 0b0001: e0 = 0b0101; x = Xmin; y = Ymin; break; // left
            }
            // Note: this implicitly checks for out of bounds: if P[j] or P[j+1] are
            // undefined, the conditional statement will be executed.
            if ((At(P, j) != x || At(P, j + 1) != y) && Contains(i, x, y))
            {
                P.InsertRange(j, [x, y]); j += 2;
            }
        }
        return j;
    }

    private double[]? _project(double x0, double y0, double vx, double vy)
    {
        double t = double.PositiveInfinity, c, x = double.NaN, y = double.NaN; // JS: x, y undefined until assigned
        if (vy < 0)
        { // top
            if (y0 <= Ymin) return null;
            if ((c = (Ymin - y0) / vy) < t) { y = Ymin; x = x0 + (t = c) * vx; }
        }
        else if (vy > 0)
        { // bottom
            if (y0 >= Ymax) return null;
            if ((c = (Ymax - y0) / vy) < t) { y = Ymax; x = x0 + (t = c) * vx; }
        }
        if (vx > 0)
        { // right
            if (x0 >= Xmax) return null;
            if ((c = (Xmax - x0) / vx) < t) { x = Xmax; y = y0 + (t = c) * vy; }
        }
        else if (vx < 0)
        { // left
            if (x0 <= Xmin) return null;
            if ((c = (Xmin - x0) / vx) < t) { x = Xmin; y = y0 + (t = c) * vy; }
        }
        return [x, y];
    }

    private int _edgecode(double x, double y)
    {
        return (x == Xmin ? 0b0001
            : x == Xmax ? 0b0010 : 0b0000)
            | (y == Ymin ? 0b0100
            : y == Ymax ? 0b1000 : 0b0000);
    }

    private int _regioncode(double x, double y)
    {
        return (x < Xmin ? 0b0001
            : x > Xmax ? 0b0010 : 0b0000)
            | (y < Ymin ? 0b0100
            : y > Ymax ? 0b1000 : 0b0000);
    }

    private static List<double>? _simplify(List<double>? P)
    {
        if (P != null && P.Count > 4)
        {
            for (var i = 0; i < P.Count; i += 2)
            {
                int j = (i + 2) % P.Count, k = (i + 4) % P.Count;
                if (P[i] == P[j] && P[j] == P[k] || P[i + 1] == P[j + 1] && P[j + 1] == P[k + 1])
                {
                    P.RemoveRange(j, 2); i -= 2;
                }
            }
            if (P.Count == 0) P = null;
        }
        return P;
    }
}
