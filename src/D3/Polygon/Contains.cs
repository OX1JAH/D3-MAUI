// Port of d3-polygon/src/contains.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns true if and only if the specified point <c>[x, y]</c> is inside the specified polygon
    /// (a list of <c>[x, y]</c> points).
    /// </summary>
    /// <exception cref="IndexOutOfRangeException">If the polygon is empty (JS throws a TypeError reading undefined).</exception>
    public static bool PolygonContains(IReadOnlyList<double[]> polygon, double[] point)
    {
        int n = polygon.Count;
        if (n == 0) throw new IndexOutOfRangeException("Cannot read properties of undefined (reading '0')");
        double[] p = polygon[n - 1];
        double x = point[0], y = point[1],
            x0 = p[0], y0 = p[1],
            x1, y1;
        bool inside = false;

        for (var i = 0; i < n; ++i)
        {
            p = polygon[i]; x1 = p[0]; y1 = p[1];
            if (((y1 > y) != (y0 > y)) && (x < (x0 - x1) * (y - y1) / (y0 - y1) + x1)) inside = !inside;
            x0 = x1; y0 = y1;
        }

        return inside;
    }
}
