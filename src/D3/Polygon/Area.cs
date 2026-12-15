// Port of d3-polygon/src/area.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the signed area of the specified polygon. If the vertices of the polygon are in counterclockwise
    /// order (assuming a coordinate system where the origin is in the top-left corner), the returned area is
    /// positive; otherwise it is negative, or zero. A polygon is a list of <c>[x, y]</c> points (open or closed).
    /// </summary>
    public static double PolygonArea(IReadOnlyList<double[]> polygon)
    {
        int i = -1,
            n = polygon.Count;
        double[] a,
            b = n > 0 ? polygon[n - 1] : null!; // JS: undefined, never read when n == 0
        double area = 0;

        while (++i < n)
        {
            a = b;
            b = polygon[i];
            area += a[1] * b[0] - a[0] * b[1];
        }

        return area / 2;
    }
}
