// Port of delaunator/index.js (v5.1.0)
using static D3Net.RobustPredicates;

namespace D3Net;

/// <summary>
/// An incredibly fast and robust library for Delaunay triangulation of 2D points (port of the delaunator package
/// v5.1.0 by Vladimir Agafonkin / Mapbox).
/// </summary>
/// <remarks>
/// In degenerate input (NaN or infinite coordinates) the JS code indexes its typed arrays with NaN (the angular hash
/// key) and then with <c>undefined</c> (the value read back). JS never throws there: NaN/out-of-range reads give
/// undefined and writes are ignored, while the key <c>undefined</c> becomes an ordinary object property. This port
/// reproduces those semantics exactly (<see cref="Undefined"/>, <see cref="NaNKey"/>, <see cref="JsUint32Array"/>,
/// <c>Set</c>, <c>X</c>/<c>Y</c>), so garbage-in gives the same garbage-out as JS instead of an exception. For
/// finite input none of this changes anything.
/// </remarks>
public class Delaunator
{
    private static readonly double EPSILON = Js.Pow(2, -52);

    // JS: const EDGE_STACK = new Uint32Array(512) (module-level). One per thread here so concurrent triangulations
    // don't share the scratch stack.
    [ThreadStatic] private static uint[]? edgeStack;
    private static uint[] EDGE_STACK => edgeStack ??= new uint[512];

    /// <summary>Stands for the JS value <c>undefined</c> held in an index variable (never a valid index or -1).</summary>
    internal const int Undefined = int.MinValue;

    /// <summary>Stands for a NaN result of <see cref="_hashKey"/> (a numeric, always-invalid typed-array index).</summary>
    internal const int NaNKey = int.MinValue + 1;

    /// <summary>
    /// Constructs a delaunay triangulation object given an array of points (<c>[x, y]</c> by default).
    /// </summary>
    public static Delaunator From(IReadOnlyList<double[]> points) => From(points, defaultGetX, defaultGetY);

    /// <summary>
    /// Constructs a delaunay triangulation object given an array of points. <paramref name="getX"/> and
    /// <paramref name="getY"/> are functions of the form <c>(point) =&gt; value</c> for custom point formats.
    /// </summary>
    public static Delaunator From<P>(IReadOnlyList<P> points, Func<P, double> getX, Func<P, double> getY)
    {
        var n = points.Count;
        var coords = new double[n * 2];

        for (var i = 0; i < n; i++)
        {
            var p = points[i];
            coords[2 * i] = getX(p);
            coords[2 * i + 1] = getY(p);
        }

        return new Delaunator(coords);
    }

    /// <summary>The flat point coordinates <c>[x0, y0, x1, y1, ...]</c> (the array passed in, not a copy).</summary>
    public double[] Coords => coords;

    /// <summary>
    /// Indices that reference points on the convex hull of the input data, counterclockwise (assuming the y axis
    /// points down).
    /// </summary>
    public uint[] Hull => hull;

    /// <summary>
    /// Triangle vertex indices (each group of three numbers forms a triangle). All triangles are directed
    /// counterclockwise, assuming the y axis points down.
    /// </summary>
    public uint[] Triangles => triangles;

    /// <summary>
    /// Triangle half-edge indices that allow you to traverse the triangulation. The i-th half-edge in the array
    /// corresponds to vertex <c>Triangles[i]</c> the half-edge is coming from. <c>Halfedges[i]</c> is the index of a
    /// twin half-edge in an adjacent triangle (or -1 for outer half-edges on the convex hull).
    /// </summary>
    public int[] Halfedges => halfedges;

    internal readonly double[] coords;

    // arrays that will store the triangulation graph
    internal readonly uint[] _triangles;
    internal readonly int[] _halfedges;

    // temporary arrays for tracking the edges of the advancing convex hull
    internal readonly int _hashSize;
    internal readonly JsUint32Array _hullPrev; // edge to prev edge
    internal readonly JsUint32Array _hullNext; // edge to next edge
    internal readonly JsUint32Array _hullTri; // edge to adjacent triangle
    internal readonly int[] _hullHash; // angular edge hash

    // temporary arrays for sorting points
    internal readonly uint[] _ids;
    internal readonly double[] _dists;

    internal int trianglesLen;
    internal double _cx;
    internal double _cy;
    internal int _hullStart;

    private uint[] hull;
    private uint[] triangles;
    private int[] halfedges;

    /// <summary>
    /// Constructs a delaunay triangulation object given an array of point coordinates of the form
    /// <c>[x0, y0, x1, y1, ...]</c>. Duplicate points are skipped.
    /// </summary>
    public Delaunator(double[] coords)
    {
        ArgumentNullException.ThrowIfNull(coords);
        var n = coords.Length >> 1;
        // JS: if (n > 0 && typeof coords[0] !== 'number') throw new Error('Expected coords to contain numbers.');
        // (always numbers in C#)

        this.coords = coords;

        // arrays that will store the triangulation graph
        var maxTriangles = Math.Max(2 * n - 5, 0);
        _triangles = new uint[maxTriangles * 3];
        _halfedges = new int[maxTriangles * 3];

        // temporary arrays for tracking the edges of the advancing convex hull
        _hashSize = (int)Math.Ceiling(Math.Sqrt(n));
        _hullPrev = new JsUint32Array(n); // edge to prev edge
        _hullNext = new JsUint32Array(n); // edge to next edge
        _hullTri = new JsUint32Array(n); // edge to adjacent triangle
        _hullHash = new int[_hashSize]; // angular edge hash

        // temporary arrays for sorting points
        _ids = new uint[n];
        _dists = new double[n];

        trianglesLen = 0;
        _cx = 0;
        _cy = 0;
        _hullStart = 0;

        hull = _triangles;
        triangles = _triangles;
        halfedges = _halfedges;

        Update();
    }

    /// <summary>
    /// Updates the triangulation if you modified <see cref="Coords"/> values in place, avoiding expensive memory
    /// allocations. Useful for iterative relaxation algorithms such as Lloyd's.
    /// </summary>
    public void Update()
    {
        var (coords, hullPrev, hullNext, hullTri, hullHash) = (this.coords, _hullPrev, _hullNext, _hullTri, _hullHash);
        var n = coords.Length >> 1;

        // populate an array of point indices; calculate input data bbox
        var minX = double.PositiveInfinity;
        var minY = double.PositiveInfinity;
        var maxX = double.NegativeInfinity;
        var maxY = double.NegativeInfinity;

        for (var i = 0; i < n; i++)
        {
            var x = coords[2 * i];
            var y = coords[2 * i + 1];
            if (x < minX) minX = x;
            if (y < minY) minY = y;
            if (x > maxX) maxX = x;
            if (y > maxY) maxY = y;
            _ids[i] = (uint)i;
        }
        var cx = (minX + maxX) / 2;
        var cy = (minY + maxY) / 2;

        int i0 = 0, i1 = 0, i2 = 0;

        // pick a seed point close to the center
        {
            var minDist = double.PositiveInfinity;
            for (var i = 0; i < n; i++)
            {
                var d = dist(cx, cy, coords[2 * i], coords[2 * i + 1]);
                if (d < minDist)
                {
                    i0 = i;
                    minDist = d;
                }
            }
        }
        var i0x = coords.Length > 2 * i0 ? coords[2 * i0] : double.NaN;
        var i0y = coords.Length > 2 * i0 + 1 ? coords[2 * i0 + 1] : double.NaN;

        // find the point closest to the seed
        {
            var minDist = double.PositiveInfinity;
            for (var i = 0; i < n; i++)
            {
                if (i == i0) continue;
                var d = dist(i0x, i0y, coords[2 * i], coords[2 * i + 1]);
                if (d < minDist && d > 0)
                {
                    i1 = i;
                    minDist = d;
                }
            }
        }
        var i1x = coords.Length > 2 * i1 ? coords[2 * i1] : double.NaN;
        var i1y = coords.Length > 2 * i1 + 1 ? coords[2 * i1 + 1] : double.NaN;

        var minRadius = double.PositiveInfinity;

        // find the third point which forms the smallest circumcircle with the first two
        for (var i = 0; i < n; i++)
        {
            if (i == i0 || i == i1) continue;
            var r = circumradius(i0x, i0y, i1x, i1y, coords[2 * i], coords[2 * i + 1]);
            if (r < minRadius)
            {
                i2 = i;
                minRadius = r;
            }
        }
        var i2x = coords.Length > 2 * i2 ? coords[2 * i2] : double.NaN;
        var i2y = coords.Length > 2 * i2 + 1 ? coords[2 * i2 + 1] : double.NaN;

        if (minRadius == double.PositiveInfinity)
        {
            // order collinear points by dx (or dy if all x are identical)
            // and return the list as a hull
            for (var i = 0; i < n; i++)
            {
                _dists[i] = Or(coords[2 * i] - coords[0], coords[2 * i + 1] - coords[1]);
            }
            quicksort(_ids, _dists, 0, n - 1);
            var hull = new uint[n];
            var j = 0;
            var d0 = double.NegativeInfinity;
            for (var i = 0; i < n; i++)
            {
                var id = _ids[i];
                var d = _dists[id];
                if (d > d0)
                {
                    hull[j++] = id;
                    d0 = d;
                }
            }
            this.hull = hull[..j]; // JS: hull.subarray(0, j)
            this.triangles = [];
            this.halfedges = [];
            return;
        }

        // swap the order of the seed points for counter-clockwise orientation
        if (Orient2D(i0x, i0y, i1x, i1y, i2x, i2y) < 0)
        {
            var i = i1;
            var x = i1x;
            var y = i1y;
            i1 = i2;
            i1x = i2x;
            i1y = i2y;
            i2 = i;
            i2x = x;
            i2y = y;
        }

        var center = circumcenter(i0x, i0y, i1x, i1y, i2x, i2y);
        _cx = center.x;
        _cy = center.y;

        for (var i = 0; i < n; i++)
        {
            _dists[i] = dist(coords[2 * i], coords[2 * i + 1], center.x, center.y);
        }

        // sort the points by distance from the seed triangle circumcenter
        quicksort(_ids, _dists, 0, n - 1);

        // set up the seed triangle as the starting hull
        _hullStart = i0;
        var hullSize = 3;

        hullNext[i0] = hullPrev[i2] = i1;
        hullNext[i1] = hullPrev[i0] = i2;
        hullNext[i2] = hullPrev[i1] = i0;

        hullTri[i0] = 0;
        hullTri[i1] = 1;
        hullTri[i2] = 2;

        System.Array.Fill(hullHash, -1);
        Set(hullHash, _hashKey(i0x, i0y), i0);
        Set(hullHash, _hashKey(i1x, i1y), i1);
        Set(hullHash, _hashKey(i2x, i2y), i2);

        trianglesLen = 0;
        _addTriangle(i0, i1, i2, -1, -1, -1);

        double xp = 0, yp = 0;
        for (var k = 0; k < _ids.Length; k++)
        {
            var i = (int)_ids[k];
            var x = coords[2 * i];
            var y = coords[2 * i + 1];

            // skip near-duplicate points
            if (k > 0 && Math.Abs(x - xp) <= EPSILON && Math.Abs(y - yp) <= EPSILON) continue;
            xp = x;
            yp = y;

            // skip seed triangle points
            if (i == i0 || i == i1 || i == i2) continue;

            // find a visible edge on the convex hull using edge hash
            var start = 0;
            for (int j = 0, key = _hashKey(x, y); j < _hashSize; j++)
            {
                start = key == NaNKey ? Undefined : hullHash[(key + j) % _hashSize]; // hullHash[NaN] is undefined
                if (start != -1 && start != hullNext[start]) break;
            }

            start = hullPrev[start];
            int e = start, q;
            while (true) // JS: while (q = hullNext[e], orient2d(x, y, coords[2 * e], ..., coords[2 * q + 1]) >= 0)
            {
                q = hullNext[e];
                if (!(Orient2D(x, y, X(e), Y(e), X(q), Y(q)) >= 0)) break;
                e = q;
                if (e == start)
                {
                    e = -1;
                    break;
                }
            }
            if (e == -1) continue; // likely a near-duplicate point; skip it

            // add the first triangle from the point
            var t = _addTriangle(e, i, hullNext[e], -1, -1, hullTri[e]);

            // recursively flip triangles from the point until they satisfy the Delaunay condition
            hullTri[i] = _legalize(t + 2);
            hullTri[e] = t; // keep track of boundary triangles on the hull
            hullSize++;

            // walk forward through the hull, adding more triangles and flipping recursively
            var n2 = hullNext[e]; // JS: let n (shadows the outer n)
            while (true) // JS: while (q = hullNext[n], orient2d(x, y, coords[2 * n], ..., coords[2 * q + 1]) < 0)
            {
                q = hullNext[n2];
                if (!(Orient2D(x, y, X(n2), Y(n2), X(q), Y(q)) < 0)) break;
                t = _addTriangle(n2, i, q, hullTri[i], -1, hullTri[n2]);
                hullTri[i] = _legalize(t + 2);
                hullNext[n2] = n2; // mark as removed
                hullSize--;
                n2 = q;
            }

            // walk backward from the other side, adding more triangles and flipping
            if (e == start)
            {
                while (true) // JS: while (q = hullPrev[e], orient2d(x, y, coords[2 * q], ..., coords[2 * e + 1]) < 0)
                {
                    q = hullPrev[e];
                    if (!(Orient2D(x, y, X(q), Y(q), X(e), Y(e)) < 0)) break;
                    t = _addTriangle(q, i, e, -1, hullTri[e], hullTri[q]);
                    _legalize(t + 2);
                    hullTri[q] = t;
                    hullNext[e] = e; // mark as removed
                    hullSize--;
                    e = q;
                }
            }

            // update the hull indices
            _hullStart = hullPrev[i] = e;
            hullNext[e] = hullPrev[n2] = i;
            hullNext[i] = n2;

            // save the two new edges in the hash table
            Set(hullHash, _hashKey(x, y), i);
            Set(hullHash, _hashKey(X(e), Y(e)), e);
        }

        this.hull = new uint[hullSize];
        for (int i = 0, e = _hullStart; i < hullSize; i++)
        {
            Set(this.hull, i, e);
            e = hullNext[e];
        }

        // trim typed triangle mesh arrays
        // JS: subarray views over _triangles/_halfedges; here copies (see report)
        this.triangles = _triangles[..Math.Min(trianglesLen, _triangles.Length)];
        this.halfedges = _halfedges[..Math.Min(trianglesLen, _halfedges.Length)];
    }

    /// <summary>Calculate an angle-based key for the edge hash used for advancing convex hull.</summary>
    internal int _hashKey(double x, double y)
    {
        var key = Math.Floor(pseudoAngle(x - _cx, y - _cy) * _hashSize) % _hashSize;
        return double.IsNaN(key) ? NaNKey : (int)key;
    }

    /// <summary>Flip an edge in a pair of triangles if it doesn't satisfy the Delaunay condition.</summary>
    internal int _legalize(int a)
    {
        var (triangles, halfedges, coords) = (_triangles, _halfedges, this.coords);
        var EDGE_STACK = Delaunator.EDGE_STACK;

        var i = 0;
        var ar = 0;

        // recursion eliminated with a fixed-size stack
        while (true)
        {
            var b = halfedges[a];

            /* if the pair of triangles doesn't satisfy the Delaunay condition
             * (p1 is inside the circumcircle of [p0, pl, pr]), flip them,
             * then do the same check/flip recursively for the new pair of triangles
             *
             *           pl                    pl
             *          /||\                  /  \
             *       al/ || \bl            al/    \a
             *        /  ||  \              /      \
             *       /  a||b  \    flip    /___ar___\
             *     p0\   ||   /p1   =>   p0\---bl---/p1
             *        \  ||  /              \      /
             *       ar\ || /br             b\    /br
             *          \||/                  \  /
             *           pr                    pr
             */
            var a0 = a - a % 3;
            ar = a0 + (a + 2) % 3;

            if (b == -1)
            { // convex hull edge
                if (i == 0) break;
                a = (int)EDGE_STACK[--i];
                continue;
            }

            var b0 = b - b % 3;
            var al = a0 + (a + 1) % 3;
            var bl = b0 + (b + 2) % 3;

            var p0 = triangles[ar];
            var pr = triangles[a];
            var pl = triangles[al];
            var p1 = triangles[bl];

            var illegal = inCircle(
                coords[2 * p0], coords[2 * p0 + 1],
                coords[2 * pr], coords[2 * pr + 1],
                coords[2 * pl], coords[2 * pl + 1],
                coords[2 * p1], coords[2 * p1 + 1]);

            if (illegal)
            {
                triangles[a] = p1;
                triangles[b] = p0;

                var hbl = halfedges[bl];

                // edge swapped on the other side of the hull (rare); fix the half-edge reference
                if (hbl == -1)
                {
                    var e = _hullStart;
                    do
                    {
                        if (_hullTri[e] == bl)
                        {
                            _hullTri[e] = a;
                            break;
                        }
                        e = _hullPrev[e];
                    } while (e != _hullStart);
                }
                _link(a, hbl);
                _link(b, halfedges[ar]);
                _link(ar, bl);

                var br = b0 + (b + 1) % 3;

                // don't worry about hitting the cap: it can only happen on extremely degenerate input
                if (i < EDGE_STACK.Length)
                {
                    EDGE_STACK[i++] = (uint)br;
                }
            }
            else
            {
                if (i == 0) break;
                a = (int)EDGE_STACK[--i];
            }
        }

        return ar;
    }

    /// <summary>Link two half-edges to each other.</summary>
    internal void _link(int a, int b)
    {
        Set(_halfedges, a, b);
        if (b != -1) Set(_halfedges, b, a);
    }

    /// <summary>Add a new triangle given vertex indices and adjacent half-edge ids.</summary>
    internal int _addTriangle(int i0, int i1, int i2, int a, int b, int c)
    {
        var t = trianglesLen;

        Set(_triangles, t, i0);
        Set(_triangles, t + 1, i1);
        Set(_triangles, t + 2, i2);

        _link(t, a);
        _link(t + 1, b);
        _link(t + 2, c);

        trianglesLen += 3;

        return t;
    }

    // ---- JS typed-array semantics for indices that may be undefined (see class remarks) ----

    /// <summary>JS <c>arr[i] = v</c> on a Uint32Array: ignored for an invalid index; undefined stores 0 (ToUint32).</summary>
    private static void Set(uint[] arr, int i, int v)
    {
        if (i >= 0 && i < arr.Length) arr[i] = v == Undefined ? 0u : unchecked((uint)v);
    }

    /// <summary>
    /// JS <c>arr[i] = v</c> on an Int32Array: ignored for an invalid index; undefined stores 0 (ToInt32). (For
    /// <c>_halfedges[undefined] = a</c> JS creates an "undefined" property that is never read, so ignoring it is
    /// equivalent; <c>_hullHash</c> is only ever indexed by hash keys, which are numbers or NaN.)
    /// </summary>
    private static void Set(int[] arr, int i, int v)
    {
        if (i >= 0 && i < arr.Length) arr[i] = v == Undefined ? 0 : v;
    }

    /// <summary>JS <c>coords[2 * i]</c>: NaN (undefined) when i is undefined or out of range.</summary>
    private double X(int i) => i >= 0 && 2L * i < coords.Length ? coords[2 * i] : double.NaN;

    /// <summary>JS <c>coords[2 * i + 1]</c>: NaN (undefined) when i is undefined or out of range.</summary>
    private double Y(int i) => i >= 0 && 2L * i + 1 < coords.Length ? coords[2 * i + 1] : double.NaN;

    /// <summary>JS <c>a || b</c> on numbers: a unless it is 0 or NaN.</summary>
    private static double Or(double a, double b) => a != 0 && !double.IsNaN(a) ? a : b;

    /// <summary>
    /// A JS <c>Uint32Array</c> as this code uses it, indexed by JS numbers that may be <c>undefined</c>
    /// (<see cref="Undefined"/>). A valid index reads/writes the element (undefined is stored as 0). Any other number
    /// (-1, NaN, out of range) is a canonical numeric key: reads give undefined and writes are ignored. The key
    /// <c>undefined</c> however is not numeric: JS stores it as an ordinary "undefined" property of the array object,
    /// which later reads return (and which survives <see cref="Update"/>, as the arrays are reused).
    /// </summary>
    internal sealed class JsUint32Array(int length)
    {
        internal readonly uint[] array = new uint[length];
        private int undefinedProperty = Undefined;

        internal int this[int i]
        {
            get => i >= 0 && i < array.Length ? (int)array[i] : i == Undefined ? undefinedProperty : Undefined;
            set
            {
                if (i >= 0 && i < array.Length) array[i] = value == Undefined ? 0u : unchecked((uint)value);
                else if (i == Undefined) undefinedProperty = value;
            }
        }
    }

    /// <summary>Monotonically increases with real angle, but doesn't need expensive trigonometry.</summary>
    private static double pseudoAngle(double dx, double dy)
    {
        var p = dx / Or(Math.Abs(dx) + Math.Abs(dy), 1);
        return (dy > 0 ? 3 - p : 1 + p) / 4; // [0..1]
    }

    /// <summary>Squared distance between two points.</summary>
    private static double dist(double ax, double ay, double bx, double by)
    {
        var dx = ax - bx;
        var dy = ay - by;
        return dx * dx + dy * dy;
    }

    /// <summary>Check whether point P is inside a circle formed by points A, B, C.</summary>
    private static bool inCircle(double ax, double ay, double bx, double by, double cx, double cy, double px, double py)
    {
        var dx = ax - px;
        var dy = ay - py;
        var ex = bx - px;
        var ey = by - py;
        var fx = cx - px;
        var fy = cy - py;

        var ap = dx * dx + dy * dy;
        var bp = ex * ex + ey * ey;
        var cp = fx * fx + fy * fy;

        return dx * (ey * cp - bp * fy) -
               dy * (ex * cp - bp * fx) +
               ap * (ex * fy - ey * fx) < 0;
    }

    /// <summary>Squared radius of the circle formed by points A, B, C.</summary>
    private static double circumradius(double ax, double ay, double bx, double by, double cx, double cy)
    {
        var dx = bx - ax;
        var dy = by - ay;
        var ex = cx - ax;
        var ey = cy - ay;

        var bl = dx * dx + dy * dy;
        var cl = ex * ex + ey * ey;
        var d = 0.5 / (dx * ey - dy * ex);

        var x = (ey * bl - dy * cl) * d;
        var y = (dx * cl - ex * bl) * d;

        return x * x + y * y;
    }

    /// <summary>Get coordinates of a circumcenter for points A, B, C.</summary>
    private static (double x, double y) circumcenter(double ax, double ay, double bx, double by, double cx, double cy)
    {
        var dx = bx - ax;
        var dy = by - ay;
        var ex = cx - ax;
        var ey = cy - ay;

        var bl = dx * dx + dy * dy;
        var cl = ex * ex + ey * ey;
        var d = 0.5 / (dx * ey - dy * ex);

        var x = ax + (ey * bl - dy * cl) * d;
        var y = ay + (dx * cl - ex * bl) * d;

        return (x, y);
    }

    /// <summary>Sort points by distance via an array of point indices and an array of calculated distances.</summary>
    private static void quicksort(uint[] ids, double[] dists, int left, int right)
    {
        if (right - left <= 20)
        {
            for (var i = left + 1; i <= right; i++)
            {
                var temp = ids[i];
                var tempDist = dists[temp];
                var j = i - 1;
                while (j >= left && dists[ids[j]] > tempDist) ids[j + 1] = ids[j--];
                ids[j + 1] = temp;
            }
        }
        else
        {
            var median = (left + right) >> 1;
            var i = left + 1;
            var j = right;
            swap(ids, median, i);
            if (dists[ids[left]] > dists[ids[right]]) swap(ids, left, right);
            if (dists[ids[i]] > dists[ids[right]]) swap(ids, i, right);
            if (dists[ids[left]] > dists[ids[i]]) swap(ids, left, i);

            var temp = ids[i];
            var tempDist = dists[temp];
            while (true)
            {
                do i++; while (dists[ids[i]] < tempDist);
                do j--; while (dists[ids[j]] > tempDist);
                if (j < i) break;
                swap(ids, i, j);
            }
            ids[left + 1] = ids[j];
            ids[j] = temp;

            if (right - i + 1 >= j - left)
            {
                quicksort(ids, dists, i, right);
                quicksort(ids, dists, left, j - 1);
            }
            else
            {
                quicksort(ids, dists, left, j - 1);
                quicksort(ids, dists, i, right);
            }
        }
    }

    private static void swap(uint[] arr, int i, int j)
    {
        var tmp = arr[i];
        arr[i] = arr[j];
        arr[j] = tmp;
    }

    private static double defaultGetX(double[] p) => p[0];

    private static double defaultGetY(double[] p) => p[1];
}
