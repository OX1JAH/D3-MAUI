// Port of d3-polygon/src/length.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Returns the length of the perimeter of the specified polygon (a list of <c>[x, y]</c> points).</summary>
    /// <exception cref="IndexOutOfRangeException">If the polygon is empty (JS throws a TypeError reading undefined).</exception>
    public static double PolygonLength(IReadOnlyList<double[]> polygon)
    {
        int i = -1,
            n = polygon.Count;
        if (n == 0) throw new IndexOutOfRangeException("Cannot read properties of undefined (reading '0')");
        double[] b = polygon[n - 1];
        double xa,
            ya,
            xb = b[0],
            yb = b[1],
            perimeter = 0;

        while (++i < n)
        {
            xa = xb;
            ya = yb;
            b = polygon[i];
            xb = b[0];
            yb = b[1];
            xa -= xb;
            ya -= yb;
            perimeter += Js.Hypot(xa, ya);
        }

        return perimeter;
    }
}
