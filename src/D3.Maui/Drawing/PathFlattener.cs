using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>A subpath flattened to a polyline.</summary>
/// <param name="Points">The vertices.</param>
/// <param name="Closed">Whether the subpath ends with a close (an implicit segment back to the first point).</param>
internal readonly record struct Polyline(List<PointF> Points, bool Closed);

/// <summary>Flattens <see cref="PathF"/> curves into polylines (for dashing and hit testing).</summary>
internal static class PathFlattener
{
    /// <summary>Flattens every subpath; curves are subdivided until each chord is within <paramref name="tolerance"/>.</summary>
    public static List<Polyline> Flatten(PathF path, float tolerance = 0.25f)
    {
        var result = new List<Polyline>();
        if (path.OperationCount == 0) return result;
        bool hasArc = false;
        foreach (var op in path.SegmentTypes) if (op == PathOperation.Arc) { hasArc = true; break; }
        if (hasArc) path = path.GetFlattenedPath(tolerance, true);
        var pts = path.Points.ToArray();
        int pi = 0;
        List<PointF>? current = null;
        PointF last = default, start = default;
        foreach (var op in path.SegmentTypes)
        {
            switch (op)
            {
                case PathOperation.Move:
                    if (current is { Count: > 0 }) result.Add(new Polyline(current, false));
                    last = start = pts[pi++];
                    current = [last];
                    break;
                case PathOperation.Line:
                    current ??= [last];
                    last = pts[pi++];
                    current.Add(last);
                    break;
                case PathOperation.Quad:
                {
                    current ??= [last];
                    var c = pts[pi++];
                    var e = pts[pi++];
                    var c1 = new PointF(last.X + 2f / 3 * (c.X - last.X), last.Y + 2f / 3 * (c.Y - last.Y));
                    var c2 = new PointF(e.X + 2f / 3 * (c.X - e.X), e.Y + 2f / 3 * (c.Y - e.Y));
                    Cubic(current, last, c1, c2, e, tolerance, 0);
                    last = e;
                    break;
                }
                case PathOperation.Cubic:
                {
                    current ??= [last];
                    var c1 = pts[pi++];
                    var c2 = pts[pi++];
                    var e = pts[pi++];
                    Cubic(current, last, c1, c2, e, tolerance, 0);
                    last = e;
                    break;
                }
                case PathOperation.Close:
                    if (current is { Count: > 0 }) result.Add(new Polyline(current, true));
                    current = null;
                    last = start;
                    break;
                default:
                    break;
            }
        }
        if (current is { Count: > 0 }) result.Add(new Polyline(current, false));
        return result;
    }

    private static void Cubic(List<PointF> output, PointF p0, PointF p1, PointF p2, PointF p3, float tol, int depth)
    {
        // Flat enough when the control points are close to the chord.
        float dx = p3.X - p0.X, dy = p3.Y - p0.Y;
        float d1 = Math.Abs((p1.X - p3.X) * dy - (p1.Y - p3.Y) * dx);
        float d2 = Math.Abs((p2.X - p3.X) * dy - (p2.Y - p3.Y) * dx);
        float len2 = dx * dx + dy * dy;
        if (depth >= 12 || (d1 + d2) * (d1 + d2) <= tol * tol * Math.Max(len2, 1e-12f) * 4 && depth > 0
            || (len2 < 1e-12f && Dist2(p0, p1) < tol * tol && Dist2(p0, p2) < tol * tol))
        {
            output.Add(p3);
            return;
        }
        var p01 = Mid(p0, p1);
        var p12 = Mid(p1, p2);
        var p23 = Mid(p2, p3);
        var p012 = Mid(p01, p12);
        var p123 = Mid(p12, p23);
        var m = Mid(p012, p123);
        Cubic(output, p0, p01, p012, m, tol, depth + 1);
        Cubic(output, m, p123, p23, p3, tol, depth + 1);
    }

    private static PointF Mid(PointF a, PointF b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

    private static float Dist2(PointF a, PointF b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y);
}
