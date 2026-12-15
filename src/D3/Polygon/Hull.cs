// Port of d3-polygon/src/hull.js
namespace D3Net;

/// <summary>Internal helpers of d3-polygon's hull (d3-polygon/src/hull.js).</summary>
internal static class PolygonHullImpl
{
    public static double LexicographicOrder(double[] a, double[] b)
    {
        // JS: a[0] - b[0] || a[1] - b[1]  (0 and NaN are falsy)
        double d = a[0] - b[0];
        return d != 0 && !double.IsNaN(d) ? d : a[1] - b[1];
    }

    // Computes the upper convex hull per the monotone chain algorithm.
    // Assumes points.length >= 3, is sorted by x, unique in y.
    // Returns an array of indices into points in left-to-right order.
    public static int[] ComputeUpperHullIndexes(double[][] points)
    {
        int n = points.Length;
        var indexes = new int[n < 2 ? 2 : n];
        indexes[0] = 0; indexes[1] = 1;
        int size = 2, i;

        for (i = 2; i < n; ++i)
        {
            while (size > 1 && PolygonCross.Cross(points[indexes[size - 2]], points[indexes[size - 1]], points[i]) <= 0) --size;
            indexes[size++] = i;
        }

        return indexes[..size]; // remove popped points
    }

    /// <summary>
    /// Stable sort with a JS comparator (as Array.prototype.sort: a NaN comparator result counts as 0).
    /// </summary>
    public static void StableSort(double[][] array, Func<double[], double[], double> compare)
    {
        var sorted = array
            .Select((v, i) => (v, i))
            .OrderBy(e => e, Comparer<(double[] v, int i)>.Create((p, q) =>
            {
                double c = compare(p.v, q.v);
                return c < 0 ? -1 : c > 0 ? 1 : p.i.CompareTo(q.i);
            }))
            .Select(e => e.v)
            .ToArray();
        sorted.CopyTo(array, 0);
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns the convex hull of the specified points (a list of <c>[x, y]</c> points) using Andrew's monotone
    /// chain algorithm. The returned hull is a list of the input point instances, in counterclockwise order
    /// (assuming a top-left origin). Returns null if points has fewer than three elements.
    /// </summary>
    public static List<double[]>? PolygonHull(IReadOnlyList<double[]> points)
    {
        int n;
        if ((n = points.Count) < 3) return null;

        int i;
        double[][] sortedPoints = new double[n][],
            flippedPoints = new double[n][];

        for (i = 0; i < n; ++i) sortedPoints[i] = [+points[i][0], +points[i][1], i];
        PolygonHullImpl.StableSort(sortedPoints, PolygonHullImpl.LexicographicOrder);
        for (i = 0; i < n; ++i) flippedPoints[i] = [sortedPoints[i][0], -sortedPoints[i][1]];

        int[] upperIndexes = PolygonHullImpl.ComputeUpperHullIndexes(sortedPoints),
            lowerIndexes = PolygonHullImpl.ComputeUpperHullIndexes(flippedPoints);

        // Construct the hull polygon, removing possible duplicate endpoints.
        bool skipLeft = lowerIndexes[0] == upperIndexes[0],
            skipRight = lowerIndexes[lowerIndexes.Length - 1] == upperIndexes[upperIndexes.Length - 1];
        var hull = new List<double[]>();

        // Add upper hull in right-to-l order.
        // Then add lower hull in left-to-right order.
        for (i = upperIndexes.Length - 1; i >= 0; --i) hull.Add(points[(int)sortedPoints[upperIndexes[i]][2]]);
        for (i = skipLeft ? 1 : 0; i < lowerIndexes.Length - (skipRight ? 1 : 0); ++i) hull.Add(points[(int)sortedPoints[lowerIndexes[i]][2]]);

        return hull;
    }
}
