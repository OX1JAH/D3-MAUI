using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Splits a path into its dashes (SVG <c>stroke-dasharray</c>/<c>stroke-dashoffset</c> semantics: lengths in user
/// units, the pattern restarts on every subpath, a negative offset shifts the other way). Drawing the result with a
/// solid stroke gives identical dashes on every platform (MAUI's own dash pattern is in stroke-width units, and
/// its offset is not honoured everywhere).
/// </summary>
public static class PathDasher
{
    /// <summary>Returns a path of open subpaths, one per dash.</summary>
    public static PathF Dash(PathF path, IReadOnlyList<double> dashArray, double dashOffset = 0, float tolerance = 0.2f)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(dashArray);
        var result = new PathF();
        double total = 0;
        foreach (var d in dashArray) total += d;
        if (dashArray.Count == 0 || total <= 0 || double.IsNaN(total) || double.IsInfinity(total))
        {
            result.AppendPath(path);
            return result;
        }
        var pattern = dashArray.Count % 2 == 1 ? dashArray.Concat(dashArray).ToArray() : dashArray.ToArray();
        double cycle = pattern.Sum();
        foreach (var poly in PathFlattener.Flatten(path, tolerance))
        {
            var pts = poly.Points;
            if (poly.Closed && pts.Count > 0) pts = [.. pts, pts[0]];
            if (pts.Count < 2) continue;
            // Position in the pattern at the start of the subpath.
            double offset = dashOffset % cycle;
            if (offset < 0) offset += cycle;
            int index = 0;
            double remaining = pattern[0];
            while (offset > 0)
            {
                if (offset >= remaining)
                {
                    offset -= remaining;
                    index = (index + 1) % pattern.Length;
                    remaining = pattern[index];
                }
                else
                {
                    remaining -= offset;
                    offset = 0;
                }
            }
            bool on = index % 2 == 0;
            bool drawing = false;
            for (int i = 1; i < pts.Count; i++)
            {
                var a = pts[i - 1];
                var b = pts[i];
                double segLen = Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y));
                double pos = 0;
                while (pos < segLen)
                {
                    double step = Math.Min(remaining, segLen - pos);
                    if (on)
                    {
                        if (!drawing)
                        {
                            var s = Lerp(a, b, pos / segLen);
                            result.MoveTo(s);
                            drawing = true;
                        }
                        result.LineTo(Lerp(a, b, (pos + step) / segLen));
                    }
                    pos += step;
                    remaining -= step;
                    if (remaining <= 1e-9)
                    {
                        index = (index + 1) % pattern.Length;
                        remaining = pattern[index];
                        on = index % 2 == 0;
                        drawing = false;
                    }
                }
            }
        }
        return result;
    }

    private static PointF Lerp(PointF a, PointF b, double t) =>
        new((float)(a.X + (b.X - a.X) * t), (float)(a.Y + (b.Y - a.Y) * t));

    private static void AppendPath(this PathF target, PathF source)
    {
        var pts = source.Points.ToArray();
        int pi = 0;
        foreach (var op in source.SegmentTypes)
        {
            switch (op)
            {
                case PathOperation.Move: target.MoveTo(pts[pi++]); break;
                case PathOperation.Line: target.LineTo(pts[pi++]); break;
                case PathOperation.Quad: target.QuadTo(pts[pi], pts[pi + 1]); pi += 2; break;
                case PathOperation.Cubic: target.CurveTo(pts[pi], pts[pi + 1], pts[pi + 2]); pi += 3; break;
                case PathOperation.Close: target.Close(); break;
                default: pi += 2; break;
            }
        }
    }
}
