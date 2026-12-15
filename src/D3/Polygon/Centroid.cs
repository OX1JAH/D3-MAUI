// Port of d3-polygon/src/centroid.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns the centroid <c>[x, y]</c> of the specified polygon (a list of <c>[x, y]</c> points).
    /// An empty polygon yields <c>[NaN, NaN]</c>, as in JS.
    /// </summary>
    public static double[] PolygonCentroid(IReadOnlyList<double[]> polygon)
    {
        int i = -1,
            n = polygon.Count;
        double x = 0,
            y = 0;
        double[] a,
            b = n > 0 ? polygon[n - 1] : null!; // JS: undefined, never read when n == 0
        double c,
            k = 0;

        while (++i < n)
        {
            a = b;
            b = polygon[i];
            k += c = a[0] * b[1] - b[0] * a[1];
            x += (a[0] + b[0]) * c;
            y += (a[1] + b[1]) * c;
        }

        k *= 3;
        return [x / k, y / k];
    }
}
