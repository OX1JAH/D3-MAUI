using System.Globalization;
using System.Numerics;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui.Tests;

/// <summary>
/// The "no struck text" rule: paints a view on a <see cref="RecordingCanvas"/> and checks every piece of text the
/// chart draws (titles, tick labels, data / point / plot-line labels, badges) against everything drawn over it.
/// A text fails when another text overlaps it, when a line or a shape edge drawn after it crosses it (a plot line,
/// a badge, a brush edge, a hover marker, a series line), or when a plot line crosses it and it has no halo or
/// background. Exceptions: tick labels under a crosshair badge (the badge replaces them while it shows), text under
/// the tooltip panel (hidden by the panel) and the panel's own text, the crosshair lines, and rotated labels against
/// each other (their boxes are not axis-aligned).
/// </summary>
internal static class TextOverlap
{
    private sealed record Text(int Index, string Value, RectF Rect, bool Rotated, bool Masked, bool Tick);

    /// <summary>The defects in the current paint of <paramref name="view"/> (empty: none).</summary>
    public static List<string> Find(object view, RectF bounds)
    {
        var canvas = new RecordingCanvas
        {
            Measure = (t, f, s) => ChartHarness.SkiaMeasurer.Measure(t, f ?? Microsoft.Maui.Graphics.Font.Default, s),
        };
        var marks = new List<(string Kind, RectF Rect, int At)>();
        PaintTrace.Sink = (k, r) => marks.Add((k, r, canvas.Calls.Count));
        try
        {
            ChartHarness.PaintOf(view)(canvas, bounds);
        }
        finally
        {
            PaintTrace.Sink = null;
        }
        return Check(canvas.Calls, marks, bounds);
    }

    private static List<string> Check(List<DrawCall> calls, List<(string Kind, RectF Rect, int At)> marks, RectF bounds)
    {
        int end = calls.Count;
        RectF? panel = null;
        foreach (var m in marks)
            if (m.Kind == "panel") { end = m.At; panel = m.Rect; }
        var ticks = new HashSet<int>();
        foreach (var m in marks)
            if (m.Kind == "tick")
                for (int i = m.At; i < end; i++)
                    if (calls[i].Op == "DrawString") { ticks.Add(i); break; }
        var crosshair = new HashSet<int>();
        int begin = -1;
        foreach (var m in marks)
        {
            if (m.Kind == "crosshair-begin") begin = m.At;
            if (m.Kind == "crosshair-end" && begin >= 0) { for (int i = begin; i < m.At; i++) crosshair.Add(i); begin = -1; }
        }
        var badges = marks.Where(m => m.Kind == "badge").Select(m => (m.Rect, m.At)).ToList();
        var rules = marks.Where(m => m.Kind == "rule").Select(m => (m.Rect, m.At)).ToList();

        // Texts (halo copies folded into the text they mask).
        var texts = new List<Text>();
        for (int i = 0; i < end; i++)
        {
            var c = calls[i];
            if (c.Op != "DrawString" || string.IsNullOrWhiteSpace(c.Text) || c.Alpha <= 0.05f || c.Fill is { Alpha: <= 0.05f }) continue;
            int run = 1;
            while (i + run < end && calls[i + run].Op == "DrawString" && calls[i + run].Text == c.Text) run++;
            var main = calls[i + run - 1];
            int index = i + run - 1;
            i += run - 1;
            var rect = TextRect(main);
            bool rotated = Math.Abs(main.Transform.M12) > 1e-3 || Math.Abs(main.Transform.M21) > 1e-3;
            bool background = false;
            for (int j = index - 1; j >= Math.Max(0, index - 3); j--)
            {
                var b = calls[j];
                if (b.Op is "FillPath" && b.Path is { } bp && Bounds(bp, b.Transform).Contains(Shrink(rect, 1)) && (b.Fill?.Alpha ?? 0) > 0.8f) { background = true; break; }
            }
            if (main.Alpha <= 0.05f || main.Fill is { Alpha: <= 0.05f }) continue;
            if (panel is { } p && p.IntersectsWith(Shrink(rect, 1)) && !ticks.Contains(index)) continue;
            texts.Add(new Text(index, main.Text!, rect, rotated, run >= 8 || background, ticks.Contains(index)));
        }

        var defects = new List<string>();
        string Name(Text t) => $"\"{t.Value}\" {Fmt(t.Rect)}";

        // A tick label under a crosshair / range badge drawn later is replaced by the badge.
        bool UnderBadge(Text t) => t.Tick && badges.Any(b => b.At > t.Index && b.Rect.IntersectsWith(Shrink(t.Rect, 1)));
        bool InBadge(Text t) => badges.Any(b => b.At <= t.Index && b.Rect.Contains(Shrink(t.Rect, 2)));

        foreach (var t in texts)
        {
            if (UnderBadge(t)) continue;
            var core = Shrink(t.Rect, 1.5f);
            if (core.Width <= 0 || core.Height <= 0) continue;
            if (panel is { } p && t.Tick && p.IntersectsWith(core))
            {
                defects.Add($"tooltip panel {Fmt(p)} covers tick label {Name(t)}");
                continue;
            }
            // Other texts.
            foreach (var u in texts)
            {
                if (u.Index <= t.Index || (t.Rotated && u.Rotated) || UnderBadge(u)) continue;
                // Labels must not touch: their ink boxes keep apart.
                var inter = RectF.Intersect(t.Rect, u.Rect);
                if (inter.Width > 0.25f && inter.Height > 0.25f && !(InBadge(u) && t.Tick))
                    defects.Add($"label {Name(t)} overlaps label {Name(u)}");
            }
            // Badges drawn over a non-tick text.
            foreach (var b in badges)
            {
                if (b.At <= t.Index || InBadge(t)) continue;
                var inter = RectF.Intersect(core, b.Rect);
                if (inter.Width > 0.5f && inter.Height > 0.5f) defects.Add($"badge {Fmt(b.Rect)} covers {Name(t)}");
            }
            // Plot lines through a text without a halo or background (or drawn over it).
            foreach (var r in rules)
            {
                if (t.Masked && r.At < t.Index) continue;
                if (Crosses(new PointF(r.Rect.Left, r.Rect.Top), new PointF(r.Rect.Right, r.Rect.Bottom), core))
                    defects.Add($"plot line {Fmt(r.Rect)} crosses {Name(t)}");
            }
            // Lines and shape edges drawn over the text.
            for (int i = t.Index + 1; i < end; i++)
            {
                var c = calls[i];
                if (c.Path is null || crosshair.Contains(i) || rules.Any(r => r.At == i)) continue;
                if (c.Op.StartsWith("Draw", StringComparison.Ordinal) && (c.Stroke is null || c.Stroke.Alpha * c.Alpha <= 0.05f || c.StrokeSize <= 0)) continue;
                if (c.Op.StartsWith("Fill", StringComparison.Ordinal) && (c.Fill is null || c.Fill.Alpha * c.Alpha <= 0.05f)) continue;
                // The badge's own pieces over the text it carries.
                if (InBadge(t)) continue;
                if (t.Tick && badges.Any(b => b.At <= i && b.Rect.Contains(Bounds(c.Path, c.Transform)))) continue;
                if (EdgeCrosses(c.Path, c.Transform, core, out var seg))
                {
                    defects.Add($"{c.Op} edge {seg} drawn over {Name(t)}");
                    break;
                }
            }
        }
        return defects.Distinct().ToList();
    }

    /// <summary>The ink box of a text call: advance width by alignment, cap height above the baseline and a
    /// descender below, mapped to view coordinates.</summary>
    private static RectF TextRect(DrawCall c)
    {
        var size = ChartHarness.SkiaMeasurer.Measure(c.Text!, c.Font ?? Microsoft.Maui.Graphics.Font.Default, c.FontSize);
        float w = size.Width;
        float left = c.Align switch
        {
            HorizontalAlignment.Center => c.X - w / 2,
            HorizontalAlignment.Right => c.X - w,
            _ => c.X,
        };
        float top = c.Y - c.FontSize * 0.74f, bottom = c.Y + c.FontSize * 0.2f;
        var pts = new[] { c.ToView(left, top), c.ToView(left + w, top), c.ToView(left, bottom), c.ToView(left + w, bottom) };
        float l = pts.Min(p => p.X), t = pts.Min(p => p.Y), r = pts.Max(p => p.X), b = pts.Max(p => p.Y);
        return new RectF(l, t, r - l, b - t);
    }

    private static RectF Shrink(RectF r, float by) => new(r.X + by, r.Y + by, Math.Max(0, r.Width - 2 * by), Math.Max(0, r.Height - 2 * by));

    private static string Fmt(RectF r) => string.Create(CultureInfo.InvariantCulture, $"[{r.X:0},{r.Y:0} {r.Width:0}x{r.Height:0}]");

    private static List<List<Vector2>> Polylines(PathF path, Matrix3x2 m)
    {
        var flat = path.GetFlattenedPath(0.5f, true);
        var list = new List<List<Vector2>>();
        var current = new List<Vector2>();
        for (int s = 0; s < flat.OperationCount; s++)
        {
            var op = flat.GetSegmentType(s);
            var pts = flat.GetPointsForSegment(s);
            if (op == PathOperation.Move)
            {
                if (current.Count > 1) list.Add(current);
                current = [Vector2.Transform(new Vector2(pts[0].X, pts[0].Y), m)];
            }
            else if (op == PathOperation.Close)
            {
                if (current.Count > 1) { current.Add(current[0]); list.Add(current); }
                current = [];
            }
            else
            {
                foreach (var p in pts) current.Add(Vector2.Transform(new Vector2(p.X, p.Y), m));
            }
        }
        if (current.Count > 1) list.Add(current);
        return list;
    }

    private static RectF Bounds(PathF path, Matrix3x2 m)
    {
        var all = Polylines(path, m).SelectMany(p => p).ToList();
        if (all.Count == 0) return RectF.Zero;
        float l = all.Min(p => p.X), t = all.Min(p => p.Y), r = all.Max(p => p.X), b = all.Max(p => p.Y);
        return new RectF(l, t, r - l, b - t);
    }

    private static bool EdgeCrosses(PathF path, Matrix3x2 m, RectF rect, out string segment)
    {
        foreach (var line in Polylines(path, m))
            for (int i = 1; i < line.Count; i++)
            {
                var a = new PointF(line[i - 1].X, line[i - 1].Y);
                var b = new PointF(line[i].X, line[i].Y);
                if (Crosses(a, b, rect))
                {
                    segment = string.Create(CultureInfo.InvariantCulture, $"({a.X:0},{a.Y:0})-({b.X:0},{b.Y:0})");
                    return true;
                }
            }
        segment = "";
        return false;
    }

    /// <summary>Whether segment a–b passes through <paramref name="r"/> (Liang–Barsky).</summary>
    private static bool Crosses(PointF a, PointF b, RectF r)
    {
        float t0 = 0, t1 = 1, dx = b.X - a.X, dy = b.Y - a.Y;
        bool Clip(float p, float q)
        {
            if (Math.Abs(p) < 1e-6f) return q >= 0;
            float t = q / p;
            if (p < 0) { if (t > t1) return false; if (t > t0) t0 = t; }
            else { if (t < t0) return false; if (t < t1) t1 = t; }
            return true;
        }
        return Clip(-dx, a.X - r.Left) && Clip(dx, r.Right - a.X) && Clip(-dy, a.Y - r.Top) && Clip(dy, r.Bottom - a.Y) && t0 <= t1;
    }
}
