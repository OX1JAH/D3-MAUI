using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>Compares paths by their flattened geometry.</summary>
public static class PathAssert
{
    /// <summary>Asserts that every point along each path lies within <paramref name="tolerance"/> of the other path,
    /// and that both have the same subpaths (count, closed flags, start points).</summary>
    public static void SameGeometry(PathF expected, PathF actual, float tolerance = 0.02f)
    {
        var a = PathFlattener.Flatten(expected, 0.005f);
        var b = PathFlattener.Flatten(actual, 0.005f);
        Assert.True(a.Count == b.Count, $"subpath count: expected {a.Count}, actual {b.Count}");
        for (int i = 0; i < a.Count; i++)
        {
            Assert.True(a[i].Closed == b[i].Closed, $"subpath {i} closed: expected {a[i].Closed}, actual {b[i].Closed}");
            var sa = a[i].Points[0];
            var sb = b[i].Points[0];
            Assert.True(Dist(sa, sb) <= tolerance, $"subpath {i} start: expected {sa}, actual {sb}");
            AllNear(a[i], b[i], tolerance, $"subpath {i}: expected point not on actual");
            AllNear(b[i], a[i], tolerance, $"subpath {i}: actual point not on expected");
        }
    }

    private static void AllNear(Polyline from, Polyline to, float tol, string message)
    {
        foreach (var p in Samples(from))
        {
            float best = float.MaxValue;
            var pts = to.Points;
            if (pts.Count == 1) best = Dist(pts[0], p);
            for (int k = 1; k < pts.Count; k++) best = Math.Min(best, SegDist(pts[k - 1], pts[k], p));
            if (to.Closed && pts.Count > 1) best = Math.Min(best, SegDist(pts[^1], pts[0], p));
            Assert.True(best <= tol, $"{message}: {p} is {best} away");
        }
    }

    private static IEnumerable<PointF> Samples(Polyline poly)
    {
        var pts = poly.Points;
        yield return pts[0];
        for (int k = 1; k < pts.Count; k++)
        {
            var a = pts[k - 1];
            var b = pts[k];
            int n = Math.Max(1, (int)(Dist(a, b) / 0.5f));
            for (int j = 1; j <= n; j++) yield return new PointF(a.X + (b.X - a.X) * j / n, a.Y + (b.Y - a.Y) * j / n);
        }
    }

    private static float Dist(PointF a, PointF b) => MathF.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));

    private static float SegDist(PointF a, PointF b, PointF p)
    {
        float dx = b.X - a.X, dy = b.Y - a.Y, len2 = dx * dx + dy * dy;
        float t = len2 == 0 ? 0 : Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / len2, 0, 1);
        return Dist(new PointF(a.X + t * dx, a.Y + t * dy), p);
    }

    /// <summary>The path as text: segment types and rounded points (for exact segment assertions).</summary>
    public static string Describe(PathF path, int digits = 3)
    {
        var pts = path.Points.ToArray();
        var sb = new System.Text.StringBuilder();
        int pi = 0;
        foreach (var op in path.SegmentTypes)
        {
            int n = op switch { PathOperation.Move or PathOperation.Line => 1, PathOperation.Quad => 2, PathOperation.Cubic => 3, PathOperation.Arc => 2, _ => 0 };
            sb.Append(op switch { PathOperation.Move => "M", PathOperation.Line => "L", PathOperation.Quad => "Q", PathOperation.Cubic => "C", PathOperation.Close => "Z", _ => "A" });
            for (int k = 0; k < n; k++, pi++)
            {
                if (k > 0) sb.Append(' ');
                sb.Append(Fmt(pts[pi].X, digits)).Append(',').Append(Fmt(pts[pi].Y, digits));
            }
        }
        return sb.ToString();
    }

    private static string Fmt(float v, int digits)
    {
        var r = Math.Round((double)v, digits);
        if (r == 0) r = 0;
        return r.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }
}
