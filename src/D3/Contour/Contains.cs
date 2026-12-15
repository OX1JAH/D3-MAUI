// Port of d3-contour/src/contains.js
namespace D3Net;

internal static class ContourContains
{
    /// <summary>
    /// Returns 1 if the ring contains the first vertex of hole that is not on the ring's boundary, -1 if it does not,
    /// or 0 if every vertex of hole lies on the ring's boundary.
    /// </summary>
    public static int Contains(List<double[]> ring, List<double[]> hole)
    {
        int i = -1, n = hole.Count, c;
        while (++i < n) if ((c = RingContains(ring, hole[i])) != 0) return c;
        return 0;
    }

    private static int RingContains(List<double[]> ring, double[] point)
    {
        double x = point[0], y = point[1];
        int contains = -1;
        for (int i = 0, n = ring.Count, j = n - 1; i < n; j = i++)
        {
            double[] pi = ring[i]; double xi = pi[0], yi = pi[1]; double[] pj = ring[j]; double xj = pj[0], yj = pj[1];
            if (SegmentContains(pi, pj, point)) return 0;
            if (((yi > y) != (yj > y)) && ((x < (xj - xi) * (y - yi) / (yj - yi) + xi))) contains = -contains;
        }
        return contains;
    }

    private static bool SegmentContains(double[] a, double[] b, double[] c)
    {
        int i; return Collinear(a, b, c) && Within(a[i = a[0] == b[0] ? 1 : 0], c[i], b[i]);
    }

    private static bool Collinear(double[] a, double[] b, double[] c)
    {
        return (b[0] - a[0]) * (c[1] - a[1]) == (c[0] - a[0]) * (b[1] - a[1]);
    }

    private static bool Within(double p, double q, double r)
    {
        return p <= q && q <= r || r <= q && q <= p;
    }
}
