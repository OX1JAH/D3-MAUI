using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Point-in-path and point-near-stroke tests on flattened paths.</summary>
internal static class HitTesting
{
    /// <summary>Whether <paramref name="p"/> is inside the filled area (subpaths implicitly closed).</summary>
    public static bool Inside(List<Polyline> polys, PointF p, WindingMode rule)
    {
        int winding = 0, crossings = 0;
        foreach (var poly in polys)
        {
            var pts = poly.Points;
            int n = pts.Count;
            if (n < 3) continue;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                var a = pts[j];
                var b = pts[i];
                if (a.Y <= p.Y)
                {
                    if (b.Y > p.Y && Cross(a, b, p) > 0) { winding++; crossings++; }
                }
                else if (b.Y <= p.Y && Cross(a, b, p) < 0)
                {
                    winding--;
                    crossings++;
                }
            }
        }
        return rule == WindingMode.EvenOdd ? (crossings & 1) == 1 : winding != 0;
    }

    /// <summary>Whether <paramref name="p"/> is within <paramref name="halfWidth"/> of any segment.</summary>
    public static bool NearStroke(List<Polyline> polys, PointF p, float halfWidth)
    {
        float hw2 = halfWidth * halfWidth;
        foreach (var poly in polys)
        {
            var pts = poly.Points;
            if (pts.Count == 1 && Dist2(pts[0], p) <= hw2) return true;
            for (int i = 1; i < pts.Count; i++)
                if (SegDist2(pts[i - 1], pts[i], p) <= hw2) return true;
            if (poly.Closed && pts.Count > 2 && SegDist2(pts[^1], pts[0], p) <= hw2) return true;
        }
        return false;
    }

    private static float Cross(PointF a, PointF b, PointF p) => (b.X - a.X) * (p.Y - a.Y) - (p.X - a.X) * (b.Y - a.Y);

    private static float Dist2(PointF a, PointF b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);

    private static float SegDist2(PointF a, PointF b, PointF p)
    {
        float dx = b.X - a.X, dy = b.Y - a.Y;
        float len2 = dx * dx + dy * dy;
        float t = len2 == 0 ? 0 : Math.Clamp(((p.X - a.X) * dx + (p.Y - a.Y) * dy) / len2, 0, 1);
        var q = new PointF(a.X + t * dx, a.Y + t * dy);
        return Dist2(q, p);
    }
}
