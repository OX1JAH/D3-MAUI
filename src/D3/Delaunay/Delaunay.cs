// Port of d3-delaunay/src/delaunay.js
namespace D3Net;

/// <summary>
/// The Delaunay triangulation of a set of points (d3.Delaunay). Wraps <see cref="Delaunator"/> and adds neighbor
/// queries, nearest-point search, rendering, and the Voronoi diagram (<see cref="Voronoi(IReadOnlyList{double}?)"/>).
/// </summary>
public class Delaunay
{
    private const double tau = 2 * Math.PI;

    private static double pow(double x, double y) => Js.Pow(x, y);

    private static double pointX(double[] p) => p.Length > 0 ? p[0] : double.NaN;

    private static double pointY(double[] p) => p.Length > 1 ? p[1] : double.NaN;

    // A triangulation is collinear if all its triangles have a null area
    private static bool collinear(Delaunator d)
    {
        var (triangles, coords) = (d.Triangles, d.Coords);
        for (var i = 0; i < triangles.Length; i += 3)
        {
            long a = 2L * triangles[i],
                 b = 2L * triangles[i + 1],
                 c = 2L * triangles[i + 2];
            var cross = (At(coords, c) - At(coords, a)) * (At(coords, b + 1) - At(coords, a + 1))
                      - (At(coords, b) - At(coords, a)) * (At(coords, c + 1) - At(coords, a + 1));
            if (cross > 1e-10) return false;
        }
        return true;
    }

    private static double[] jitter(double x, double y, double r)
    {
        return [x + Js.Sin(x + y) * r, y + Js.Cos(x - y) * r];
    }

    /// <summary>JS typed-array read: an out-of-range index reads <c>undefined</c>, which becomes NaN in arithmetic.</summary>
    internal static double At(double[] a, long i) => (ulong)i < (ulong)a.Length ? a[i] : double.NaN;

    /// <summary>JS <c>a || b</c> on numbers (0 and NaN are falsy).</summary>
    private static double Or(double a, double b) => a != 0 && !double.IsNaN(a) ? a : b;

    private Delaunator _delaunator;

    /// <summary>The coordinates of the points as an array [x0, y0, x1, y1, …] (shared with the triangulator).</summary>
    public double[] Points { get; }

    /// <summary>
    /// The halfedge indexes as an Int32Array [j0, j1, …]. For each index 0 ≤ i &lt; halfedges.length, there is a
    /// halfedge from triangle vertex j = halfedges[i] to triangle vertex i. If j = -1, the halfedge is on the hull.
    /// </summary>
    public int[] Halfedges { get; private set; }

    /// <summary>An array of point indexes that form the convex hull in counterclockwise order.</summary>
    public int[] Hull { get; private set; }

    /// <summary>
    /// The triangle vertex indexes as an array [i0, j0, k0, i1, j1, k1, …]. In the degenerate case of 1 or 2 distinct
    /// points it is [h0, -1, -1] or [h0, h1, h1].
    /// </summary>
    public int[] Triangles { get; private set; }

    /// <summary>
    /// The incoming halfedge indexes as an Int32Array [e0, e1, e2, …]. For each point i, inedges[i] is the halfedge
    /// index e of an incoming halfedge; -1 for coincident points.
    /// </summary>
    public int[] Inedges { get; }

    internal readonly int[] _hullIndex;

    /// <summary>
    /// When all points are collinear: the point indexes sorted by x then y (JS <c>delaunay.collinear</c>);
    /// otherwise null (JS undefined).
    /// </summary>
    public int[]? Collinear { get; private set; }

    /// <summary>
    /// Returns the Delaunay triangulation for the given array of [x, y] points (JS <c>Delaunay.from(points)</c>).
    /// </summary>
    public static Delaunay From(IEnumerable<double[]> points) =>
        From(points, (p, _, _) => pointX(p), (p, _, _) => pointY(p));

    /// <summary>
    /// Returns the Delaunay triangulation for the given points, using fx and fy to read each point's coordinates
    /// (JS <c>Delaunay.from(points, fx, fy)</c>).
    /// </summary>
    public static Delaunay From<T>(IEnumerable<T> points, Func<T, double> fx, Func<T, double> fy) =>
        From(points, (p, _, _) => fx(p), (p, _, _) => fy(p));

    /// <summary>
    /// Returns the Delaunay triangulation for the given points; fx and fy receive (d, i).
    /// </summary>
    public static Delaunay From<T>(IEnumerable<T> points, Func<T, int, double> fx, Func<T, int, double> fy) =>
        From(points, (p, i, _) => fx(p, i), (p, i, _) => fy(p, i));

    /// <summary>
    /// Returns the Delaunay triangulation for the given points; fx and fy receive (d, i, points).
    /// </summary>
    public static Delaunay From<T>(IEnumerable<T> points, Func<T, int, IEnumerable<T>, double> fx, Func<T, int, IEnumerable<T>, double> fy)
    {
        ArgumentNullException.ThrowIfNull(points);
        return new Delaunay(points is IReadOnlyList<T> list
            ? flatArray(list, fx, fy)
            : flatIterable(points, fx, fy).ToArray());
    }

    /// <summary>
    /// Returns the Delaunay triangulation for the given flat array [x0, y0, x1, y1, …] of points. The array is used
    /// (and, for collinear input, modified) in place.
    /// </summary>
    public Delaunay(double[] points)
    {
        ArgumentNullException.ThrowIfNull(points);
        _delaunator = new Delaunator(points);
        Inedges = new int[points.Length / 2];
        _hullIndex = new int[points.Length / 2];
        Points = _delaunator.Coords;
        Halfedges = [];
        Hull = [];
        Triangles = [];
        _init();
    }

    /// <summary>
    /// Recomputes the triangulation after the points have been modified in place.
    /// </summary>
    public Delaunay Update()
    {
        _delaunator.Update();
        _init();
        return this;
    }

    private void _init()
    {
        var d = _delaunator;
        var points = Points;

        // check for collinear
        if (d.Hull != null && d.Hull.Length > 2 && collinear(d))
        {
            var c = new int[points.Length / 2];
            for (var i = 0; i < c.Length; ++i) c[i] = i;
            Js.StableSort(c, (i, j) => Or(points[2 * i] - points[2 * j], points[2 * i + 1] - points[2 * j + 1])); // for exact neighbors
            Collinear = c;
            int e = Collinear[0], f = Collinear[^1];
            double[] bounds = [points[2 * e], points[2 * e + 1], points[2 * f], points[2 * f + 1]];
            var r = 1e-8 * Js.Hypot(bounds[3] - bounds[1], bounds[2] - bounds[0]);
            for (int i = 0, n = points.Length / 2; i < n; ++i)
            {
                var p = jitter(points[2 * i], points[2 * i + 1], r);
                points[2 * i] = p[0];
                points[2 * i + 1] = p[1];
            }
            _delaunator = new Delaunator(points);
        }
        else
        {
            Collinear = null;
        }

        var halfedges = Halfedges = _delaunator.Halfedges;
        var hull = Hull = ToInt(_delaunator.Hull);
        var triangles = Triangles = ToInt(_delaunator.Triangles);
        var inedges = Inedges;
        System.Array.Fill(inedges, -1);
        var hullIndex = _hullIndex;
        System.Array.Fill(hullIndex, -1);

        // Compute an index from each point to an (arbitrary) incoming halfedge
        // Used to give the first neighbor of each point; for this reason,
        // on the hull we give priority to exterior halfedges
        for (int e = 0, n = halfedges.Length; e < n; ++e)
        {
            var p = triangles[e % 3 == 2 ? e - 2 : e + 1];
            if (halfedges[e] == -1 || inedges[p] == -1) inedges[p] = e;
        }
        for (int i = 0, n = hull.Length; i < n; ++i)
        {
            hullIndex[hull[i]] = i;
        }

        // degenerate case: 1 or 2 (distinct) points
        if (hull.Length <= 2 && hull.Length > 0)
        {
            Triangles = [-1, -1, -1];
            Halfedges = [-1, -1, -1];
            Triangles[0] = hull[0];
            inedges[hull[0]] = 1;
            if (hull.Length == 2)
            {
                inedges[hull[1]] = 0;
                Triangles[1] = hull[1];
                Triangles[2] = hull[1];
            }
        }
    }

    private static int[] ToInt(uint[] a)
    {
        var r = new int[a.Length];
        for (var i = 0; i < a.Length; ++i) r[i] = (int)a[i];
        return r;
    }

    /// <summary>
    /// Returns the Voronoi diagram for this triangulation, clipped to bounds [xmin, ymin, xmax, ymax]
    /// (default [0, 0, 960, 500]).
    /// </summary>
    public D3Net.Voronoi Voronoi(IReadOnlyList<double>? bounds = null)
    {
        return new D3Net.Voronoi(this, bounds);
    }

    /// <summary>
    /// Returns the indexes of the points that share an edge of the triangulation with point i.
    /// </summary>
    public IEnumerable<int> Neighbors(int i)
    {
        var (inedges, hull, _hullIndex, halfedges, triangles, collinear) = (Inedges, Hull, this._hullIndex, Halfedges, Triangles, Collinear);

        // degenerate case with several collinear points
        if (collinear != null)
        {
            var l = System.Array.IndexOf(collinear, i);
            if (l > 0) yield return collinear[l - 1];
            if (l < collinear.Length - 1) yield return collinear[l + 1];
            yield break;
        }

        var e0 = inedges[i];
        if (e0 == -1) yield break; // coincident point
        int e = e0, p0 = -1;
        do
        {
            yield return p0 = triangles[e];
            e = e % 3 == 2 ? e - 2 : e + 1;
            if (triangles[e] != i) yield break; // bad triangulation
            e = halfedges[e];
            if (e == -1)
            {
                var p = hull[(_hullIndex[i] + 1) % hull.Length];
                if (p != p0) yield return p;
                yield break;
            }
        } while (e != e0);
    }

    /// <summary>
    /// Returns the index of the input point that is closest to ⟨x, y⟩, starting the walk at point i (default 0);
    /// -1 if x or y is NaN or there are no points.
    /// </summary>
    public int Find(double x, double y, int i = 0)
    {
        if (double.IsNaN(x) || double.IsNaN(y)) return -1;
        var i0 = i;
        int c;
        while ((c = _step(i, x, y)) >= 0 && c != i && c != i0) i = c;
        return c;
    }

    internal int _step(int i, double x, double y)
    {
        var (inedges, hull, _hullIndex, halfedges, triangles, points) = (Inedges, Hull, this._hullIndex, Halfedges, Triangles, Points);
        if (points.Length < 2) return -1;
        // JS: an out-of-range i reads inedges[i] as undefined; the walk below then reads only undefined values and
        // returns c = i.
        if ((uint)i >= (uint)inedges.Length) return i;
        if (inedges[i] == -1) return (i + 1) % (points.Length >> 1);
        var c = i;
        var dc = pow(x - points[i * 2], 2) + pow(y - points[i * 2 + 1], 2);
        var e0 = inedges[i];
        var e = e0;
        do
        {
            var t = triangles[e];
            var dt = pow(x - At(points, t * 2L), 2) + pow(y - At(points, t * 2L + 1), 2);
            if (dt < dc) { dc = dt; c = t; }
            e = e % 3 == 2 ? e - 2 : e + 1;
            if (triangles[e] != i) break; // bad triangulation
            e = halfedges[e];
            if (e == -1)
            {
                e = hull[(_hullIndex[i] + 1) % hull.Length];
                if (e != t)
                {
                    if (pow(x - points[e * 2], 2) + pow(y - points[e * 2 + 1], 2) < dc) return e;
                }
                break;
            }
        } while (e != e0);
        return c;
    }

    /// <summary>
    /// Renders the edges of the Delaunay triangulation to the specified context; with no context, returns an SVG
    /// path string (or null when empty). Returns null when a context is given.
    /// </summary>
    public string? Render(IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var (points, halfedges, triangles) = (Points, Halfedges, Triangles);
        for (int i = 0, n = halfedges.Length; i < n; ++i)
        {
            var j = halfedges[i];
            if (j < i) continue;
            var ti = triangles[i] * 2L;
            var tj = triangles[j] * 2L;
            context.MoveTo(At(points, ti), At(points, ti + 1));
            context.LineTo(At(points, tj), At(points, tj + 1));
        }
        RenderHull(context);
        return buffer?.Value();
    }

    /// <summary>
    /// Renders the input points as circles of radius r (default 2) to the specified context; with no context,
    /// returns an SVG path string. (JS <c>renderPoints(r)</c> form: see <see cref="RenderPoints(double)"/>.)
    /// </summary>
    public string? RenderPoints(IPathContext? context = null, double? r = null)
    {
        // if (r === undefined && (!context || typeof context.moveTo !== "function")) r = context, context = null;
        // (the JS renderPoints(r) form is the RenderPoints(double) overload)
        var rr = r ?? 2;
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var points = Points;
        for (int i = 0, n = points.Length & ~1; i < n; i += 2) // round down if points has odd length
        {
            double x = points[i], y = points[i + 1];
            context.MoveTo(x + rr, y);
            context.Arc(x, y, rr, 0, tau);
        }
        return buffer?.Value();
    }

    /// <summary>
    /// Returns an SVG path string drawing the input points as circles of radius r (JS <c>renderPoints(r)</c>).
    /// </summary>
    public string? RenderPoints(double r) => RenderPoints(null, r);

    /// <summary>
    /// Renders the convex hull to the specified context; with no context, returns an SVG path string.
    /// </summary>
    public string? RenderHull(IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var (hull, points) = (Hull, Points);
        // const h = hull[0] * 2 (NaN for an empty hull, then points[NaN] is undefined)
        long h0 = hull.Length > 0 ? hull[0] * 2L : -1;
        var n = hull.Length;
        context.MoveTo(At(points, h0), At(points, h0 + 1));
        for (var i = 1; i < n; ++i)
        {
            var h = 2L * hull[i];
            context.LineTo(At(points, h), At(points, h + 1));
        }
        context.ClosePath();
        return buffer?.Value();
    }

    /// <summary>Returns the closed polygon [[x0, y0], [x1, y1], …, [x0, y0]] of the convex hull.</summary>
    public List<double[]>? HullPolygon()
    {
        var polygon = new DelaunayPolygon();
        RenderHull(polygon);
        return polygon.Value();
    }

    /// <summary>
    /// Renders triangle i to the specified context; with no context, returns an SVG path string.
    /// </summary>
    public string? RenderTriangle(int i, IPathContext? context = null)
    {
        DelaunayPath? buffer = null;
        if (context == null) context = buffer = new DelaunayPath();
        var (points, triangles) = (Points, Triangles);
        i *= 3;
        var t0 = TriangleAt(triangles, i) * 2;
        var t1 = TriangleAt(triangles, i + 1) * 2;
        var t2 = TriangleAt(triangles, i + 2) * 2;
        context.MoveTo(At(points, t0), At(points, t0 + 1));
        context.LineTo(At(points, t1), At(points, t1 + 1));
        context.LineTo(At(points, t2), At(points, t2 + 1));
        context.ClosePath();
        return buffer?.Value();
    }

    // triangles[i] for an out-of-range i is undefined → points[NaN] is undefined; -1 maps to an out-of-range index.
    private static long TriangleAt(int[] triangles, int i) => (uint)i < (uint)triangles.Length ? triangles[i] : -1;

    /// <summary>Returns an iterable over the polygons of each triangle, in order.</summary>
    public IEnumerable<List<double[]>?> TrianglePolygons()
    {
        var triangles = Triangles;
        for (int i = 0, n = triangles.Length / 3; i < n; ++i)
        {
            yield return TrianglePolygon(i);
        }
    }

    /// <summary>Returns the closed polygon [[x0, y0], [x1, y1], [x2, y2], [x0, y0]] of triangle i.</summary>
    public List<double[]>? TrianglePolygon(int i)
    {
        var polygon = new DelaunayPolygon();
        RenderTriangle(i, polygon);
        return polygon.Value();
    }

    private static double[] flatArray<T>(IReadOnlyList<T> points, Func<T, int, IEnumerable<T>, double> fx, Func<T, int, IEnumerable<T>, double> fy)
    {
        var n = points.Count;
        var array = new double[n * 2];
        for (var i = 0; i < n; ++i)
        {
            var p = points[i];
            array[i * 2] = fx(p, i, points);
            array[i * 2 + 1] = fy(p, i, points);
        }
        return array;
    }

    private static IEnumerable<double> flatIterable<T>(IEnumerable<T> points, Func<T, int, IEnumerable<T>, double> fx, Func<T, int, IEnumerable<T>, double> fy)
    {
        var i = 0;
        foreach (var p in points)
        {
            yield return fx(p, i, points);
            yield return fy(p, i, points);
            ++i;
        }
    }
}
