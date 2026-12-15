using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>How a badge sits relative to its anchor point.</summary>
public enum AxisBadgeAlign
{
    /// <summary>Centred on the anchor.</summary>
    Center,
    /// <summary>Below the anchor, centred horizontally.</summary>
    Below,
    /// <summary>Above the anchor, centred horizontally.</summary>
    Above,
    /// <summary>Left of the anchor (its right edge at the anchor), centred vertically.</summary>
    LeftOf,
    /// <summary>Right of the anchor, centred vertically.</summary>
    RightOf,
}

/// <summary>An axis transition in progress (d3-axis semantics: ticks move from the old scale's positions to the new
/// ones; entering ticks fade in, exiting ticks fade out).</summary>
internal sealed class AxisAnimation(AxisLayout from, ChartScale fromScale)
{
    public AxisLayout From { get; } = from;
    public ChartScale FromScale { get; } = fromScale;
    public double Progress { get; set; }
}

/// <summary>
/// Draws <see cref="AxisLayout"/>s on a canvas: gridlines and plot bands (under the marks), the axis (domain line,
/// major and minor ticks, labels with optional second line or rotation, title), plot lines, and value badges (the
/// filled labels the crosshair puts on an axis). Shared by both chart hosts so every chart's axes look the same.
/// </summary>
public static class AxisPainter
{
    private readonly record struct Drawn(AxisTick Tick, double Position, float Alpha);

    private static List<Drawn> Animated(AxisLayout layout, AxisAnimation? anim)
    {
        var list = new List<Drawn>();
        if (anim is null || anim.Progress >= 1)
        {
            foreach (var t in layout.Ticks) list.Add(new Drawn(t, t.Position, 1));
            return list;
        }
        double e = anim.Progress;
        var scale = layout.Axis.Scale;
        foreach (var t in layout.Ticks)
        {
            double p0 = anim.FromScale.Position(t.Value);
            if (!double.IsFinite(p0)) p0 = t.Position;
            bool existed = anim.From.Ticks.Any(f => Equals(f.Value, t.Value));
            list.Add(new Drawn(t, p0 + (t.Position - p0) * e, existed ? 1 : (float)e));
        }
        foreach (var f in anim.From.Ticks)
        {
            if (layout.Ticks.Any(t => Equals(t.Value, f.Value))) continue;
            double p1 = scale.Position(f.Value);
            if (!double.IsFinite(p1)) p1 = f.Position;
            list.Add(new Drawn(f, f.Position + (p1 - f.Position) * e, (float)(1 - e)));
        }
        return list;
    }

    private static bool Inside(AxisLayout l, double p) =>
        l.Axis.IsHorizontal ? p >= l.Plot.Left - 0.5 && p <= l.Plot.Right + 0.5 : p >= l.Plot.Top - 0.5 && p <= l.Plot.Bottom + 0.5;

    /// <summary>Draws the plot bands of the axis (under the marks).</summary>
    public static void PaintPlotBands(ICanvas canvas, AxisLayout layout, AxisStyle style)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(style);
        var axis = layout.Axis;
        var plot = layout.Plot;
        foreach (var b in axis.PlotBands)
        {
            double p0 = axis.PositionOf(b.From), p1 = axis.PositionOf(b.To);
            if (!double.IsFinite(p0) || !double.IsFinite(p1)) continue;
            float a = (float)Math.Min(p0, p1), z = (float)Math.Max(p0, p1);
            var rect = axis.IsHorizontal ? new RectF(Math.Max(a, plot.Left), plot.Top, Math.Min(z, plot.Right) - Math.Max(a, plot.Left), plot.Height)
                : new RectF(plot.Left, Math.Max(a, plot.Top), plot.Width, Math.Min(z, plot.Bottom) - Math.Max(a, plot.Top));
            if (rect.Width <= 0 || rect.Height <= 0) continue;
            canvas.FillColor = style.ResolveColor(b.Color) ?? style.Grid;
            canvas.FillRectangle(rect);
            if (!string.IsNullOrEmpty(b.Label))
            {
                // Top right of the band: clear of a plot line label at the band's start.
                LabelBackground(canvas, style, b.Label, style.Font, layout.Axis.LabelFontSize, rect.Right - 4, rect.Top + layout.Axis.LabelFontSize + 2, HorizontalAlignment.Right);
                CanvasText.Draw(canvas, b.Label, rect.Right - 4, rect.Top + layout.Axis.LabelFontSize + 2, HorizontalAlignment.Right, style.Font, layout.Axis.LabelFontSize, style.Label);
            }
        }
    }

    /// <summary>Draws gridlines at the major (and, when enabled, minor) ticks across the plot.</summary>
    public static void PaintGrid(ICanvas canvas, AxisLayout layout, AxisStyle style) => PaintGrid(canvas, layout, style, null);

    internal static void PaintGrid(ICanvas canvas, AxisLayout layout, AxisStyle style, AxisAnimation? anim)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(style);
        var axis = layout.Axis;
        var plot = layout.Plot;
        canvas.SaveState();
        canvas.StrokeSize = 1;
        canvas.StrokeDashPattern = null;
        if (axis.ShowMinorGridLines)
        {
            canvas.StrokeColor = style.MinorGrid;
            foreach (var p in layout.MinorPositions) Line(canvas, axis, plot, (float)p);
        }
        foreach (var d in Animated(layout, anim))
        {
            if (!Inside(layout, d.Position)) continue;
            canvas.StrokeColor = style.Grid.WithAlpha(style.Grid.Alpha * d.Alpha);
            Line(canvas, axis, plot, (float)d.Position);
        }
        canvas.RestoreState();

        static void Line(ICanvas c, ChartAxis axis, RectF plot, float p)
        {
            if (axis.IsHorizontal) c.DrawLine(p, plot.Top, p, plot.Bottom);
            else c.DrawLine(plot.Left, p, plot.Right, p);
        }
    }

    /// <summary>Draws the axis' plot lines (reference lines with labels).</summary>
    public static void PaintPlotLines(ICanvas canvas, AxisLayout layout, AxisStyle style)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(style);
        var axis = layout.Axis;
        var plot = layout.Plot;
        canvas.SaveState();
        foreach (var l in axis.PlotLines)
        {
            double p = axis.PositionOf(l.Value);
            if (!double.IsFinite(p) || !Inside(layout, p)) continue;
            var c = style.ResolveColor(l.Color) ?? style.Ink;
            canvas.StrokeColor = c;
            canvas.StrokeSize = l.Width;
            canvas.StrokeDashPattern = l.Dashed ? [4 / Math.Max(1, l.Width), 3 / Math.Max(1, l.Width)] : null;
            float fp = (float)p;
            PaintTrace.Mark("rule", axis.IsHorizontal ? new RectF(fp, plot.Top, 0, plot.Height) : new RectF(plot.Left, fp, plot.Width, 0));
            if (axis.IsHorizontal) canvas.DrawLine(fp, plot.Top, fp, plot.Bottom);
            else canvas.DrawLine(plot.Left, fp, plot.Right, fp);
            canvas.StrokeDashPattern = null;
            if (string.IsNullOrEmpty(l.Label)) continue;
            // The label sits wholly on one side of the line (never crossed by it), on a background plate.
            float lw = CanvasText.MeasurerFor(canvas).Measure(l.Label, style.StrongFont, axis.LabelFontSize).Width;
            if (axis.IsHorizontal)
            {
                bool right = fp + 5 + lw < plot.Right - 2 || fp - 5 - lw < plot.Left;
                float lx = right ? fp + 5 : fp - 5, ly = plot.Top + axis.LabelFontSize + 1;
                var align = right ? HorizontalAlignment.Left : HorizontalAlignment.Right;
                LabelBackground(canvas, style, l.Label, style.StrongFont, axis.LabelFontSize, lx, ly, align);
                CanvasText.Draw(canvas, l.Label, lx, ly, align, style.StrongFont, axis.LabelFontSize, c);
            }
            else
            {
                bool above = fp - axis.LabelFontSize - 6 > plot.Top;
                float ly = above ? fp - 5 : fp + axis.LabelFontSize + 4;
                LabelBackground(canvas, style, l.Label, style.StrongFont, axis.LabelFontSize, plot.Right - 3, ly, HorizontalAlignment.Right);
                CanvasText.Draw(canvas, l.Label, plot.Right - 3, ly, HorizontalAlignment.Right, style.StrongFont, axis.LabelFontSize, c);
            }
        }
        canvas.RestoreState();
    }

    /// <summary>A plate in the chart background colour behind a label drawn at (<paramref name="x"/>,
    /// <paramref name="baseline"/>), so gridlines and marks under it do not run through the text.</summary>
    private static void LabelBackground(ICanvas canvas, AxisStyle style, string text, IFont font, float size, float x, float baseline, HorizontalAlignment align)
    {
        float w = CanvasText.MeasurerFor(canvas).Measure(text, font, size).Width;
        float left = align switch { HorizontalAlignment.Right => x - w, HorizontalAlignment.Center => x - w / 2, _ => x };
        canvas.FillColor = style.Background.WithAlpha(style.Background.Alpha * 0.85f);
        var plate = new RectF(left - 2, baseline - size * 0.9f, w + 4, size * 1.2f);
        canvas.FillRoundedRectangle(plate, 2);
        LabelSink?.Add(plate);
    }

    /// <summary>Collects the plot line / band label boxes painted on this thread (set by <see cref="ChartAxes"/>, so
    /// a hover panel can keep off them).</summary>
    [ThreadStatic]
    internal static List<RectF>? LabelSink;

    /// <summary>Draws the axis: domain line, ticks, minor ticks, labels and title.</summary>
    public static void PaintAxis(ICanvas canvas, AxisLayout layout, AxisStyle style) => PaintAxis(canvas, layout, style, null);

    internal static void PaintAxis(ICanvas canvas, AxisLayout layout, AxisStyle style, AxisAnimation? anim)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(style);
        var axis = layout.Axis;
        if (!axis.Visible) return;
        var plot = layout.Plot;
        bool h = axis.IsHorizontal;
        int sign = axis.Position is AxisPosition.Bottom or AxisPosition.Right ? 1 : -1;
        float line = layout.Line, fs = axis.LabelFontSize;
        canvas.SaveState();
        canvas.StrokeDashPattern = null;
        canvas.StrokeSize = 1;
        canvas.StrokeLineCap = LineCap.Butt;
        canvas.StrokeColor = style.Line;
        if (axis.ShowDomainLine)
        {
            if (h) canvas.DrawLine(plot.Left, line, plot.Right, line);
            else canvas.DrawLine(line, plot.Top, line, plot.Bottom);
        }
        if (axis.MinorTickSize > 0)
            foreach (var p in layout.MinorPositions)
            {
                float fp = (float)p;
                if (h) canvas.DrawLine(fp, line, fp, line + sign * axis.MinorTickSize);
                else canvas.DrawLine(line, fp, line + sign * axis.MinorTickSize, fp);
            }
        var drawn = Animated(layout, anim);
        if (axis.TickSize > 0)
            foreach (var d in drawn)
            {
                if (!Inside(layout, d.Position)) continue;
                canvas.StrokeColor = style.Line.WithAlpha(style.Line.Alpha * d.Alpha);
                float fp = (float)d.Position;
                if (h) canvas.DrawLine(fp, line, fp, line + sign * axis.TickSize);
                else canvas.DrawLine(line, fp, line + sign * axis.TickSize, fp);
            }
        foreach (var d in drawn)
        {
            var t = d.Tick;
            if (!t.LabelVisible || !Inside(layout, d.Position)) continue;
            float shift = (float)(d.Position - t.Position);
            var ink = style.Label.WithAlpha(style.Label.Alpha * d.Alpha);
            PaintTrace.Mark("tick");
            if (h && layout.Rotation != 0)
            {
                canvas.SaveState();
                canvas.Translate(t.LabelAnchor.X + shift + fs * 0.3f, t.LabelAnchor.Y + (sign > 0 ? fs * 0.1f : -fs * 0.1f));
                canvas.Rotate(layout.Rotation);
                CanvasText.Draw(canvas, t.Label, 0, fs * 0.36f, HorizontalAlignment.Right, style.Font, fs, ink);
                canvas.RestoreState();
            }
            else if (h)
            {
                var box = t.LabelBox;
                float cx = box.Center.X + (box.Center.X == (float)t.Position ? shift : shift);
                float lh = layout.LineHeight;
                CanvasText.Draw(canvas, t.Label, cx, box.Top + lh / 2 + fs * 0.36f, HorizontalAlignment.Center, style.Font, fs, ink);
                if (t.Label2 is not null)
                {
                    PaintTrace.Mark("tick");
                    CanvasText.Draw(canvas, t.Label2, cx, box.Top + lh * 1.5f + fs * 0.36f, HorizontalAlignment.Center, style.StrongFont, fs,
                        style.Label2.WithAlpha(style.Label2.Alpha * d.Alpha));
                }
            }
            else
            {
                var box = t.LabelBox;
                float cy = box.Center.Y + shift;
                CanvasText.Draw(canvas, t.Label, sign > 0 ? box.Left : box.Right, cy + fs * 0.36f, sign > 0 ? HorizontalAlignment.Left : HorizontalAlignment.Right, style.Font, fs, ink);
            }
        }
        string? title = axis.TitleText;
        if (!string.IsNullOrEmpty(title))
        {
            var c = layout.TitleCenter;
            if (h)
            {
                CanvasText.Draw(canvas, title, c.X, c.Y + axis.TitleFontSize * 0.36f, HorizontalAlignment.Center, style.MediumFont, axis.TitleFontSize, style.Title);
            }
            else
            {
                canvas.SaveState();
                canvas.Translate(c.X, c.Y);
                canvas.Rotate(sign < 0 ? -90 : 90);
                CanvasText.Draw(canvas, title, 0, axis.TitleFontSize * 0.36f, HorizontalAlignment.Center, style.MediumFont, axis.TitleFontSize, style.Title);
                canvas.RestoreState();
            }
        }
        canvas.RestoreState();
    }

    /// <summary>The size of a badge for <paramref name="text"/>.</summary>
    public static SizeF BadgeSize(AxisStyle style, ITextMeasurer measurer, string text)
    {
        ArgumentNullException.ThrowIfNull(style);
        ArgumentNullException.ThrowIfNull(measurer);
        var s = measurer.Measure(text ?? "", style.StrongFont, style.BadgeFontSize);
        return new SizeF((float)Math.Ceiling(s.Width + 10), (float)Math.Ceiling(style.BadgeFontSize * 1.6f));
    }

    /// <summary>Draws a filled value badge (rounded rectangle, contrasting semibold text) aligned to
    /// <paramref name="anchor"/>, kept inside <paramref name="clamp"/> when given; returns its rectangle.</summary>
    public static RectF Badge(ICanvas canvas, AxisStyle style, ITextMeasurer measurer, string text, PointF anchor, AxisBadgeAlign align,
        RectF? clamp = null, Color? background = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        var size = BadgeSize(style, measurer, text);
        var rect = align switch
        {
            AxisBadgeAlign.Below => new RectF(anchor.X - size.Width / 2, anchor.Y, size.Width, size.Height),
            AxisBadgeAlign.Above => new RectF(anchor.X - size.Width / 2, anchor.Y - size.Height, size.Width, size.Height),
            AxisBadgeAlign.LeftOf => new RectF(anchor.X - size.Width, anchor.Y - size.Height / 2, size.Width, size.Height),
            AxisBadgeAlign.RightOf => new RectF(anchor.X, anchor.Y - size.Height / 2, size.Width, size.Height),
            _ => new RectF(anchor.X - size.Width / 2, anchor.Y - size.Height / 2, size.Width, size.Height),
        };
        if (clamp is { } c) rect = TooltipLayout.Clamp(rect, c);
        DrawBadge(canvas, style, rect, text, background);
        return rect;
    }

    /// <summary>Draws a badge in <paramref name="rect"/>.</summary>
    public static void DrawBadge(ICanvas canvas, AxisStyle style, RectF rect, string text, Color? background = null)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        var bg = background ?? style.BadgeBackground;
        PaintTrace.Mark("badge", rect);
        canvas.SaveState();
        canvas.FillColor = bg;
        canvas.FillRoundedRectangle(rect, 3);
        CanvasText.Draw(canvas, text, rect.Center.X, rect.Center.Y + style.BadgeFontSize * 0.36f, HorizontalAlignment.Center, style.StrongFont,
            style.BadgeFontSize, background is null ? style.BadgeInk : LabelColors.Contrast(bg, style.OnDark, style.OnLight));
        canvas.RestoreState();
    }

    /// <summary>The rectangle of a crosshair badge for <paramref name="text"/> at <paramref name="pixel"/> on the axis
    /// of <paramref name="layout"/>: over the tick labels, centred on the pixel, clamped to the axis extent (and
    /// <paramref name="view"/>).</summary>
    public static RectF AxisBadgeRect(AxisLayout layout, AxisStyle style, ITextMeasurer measurer, double pixel, string text, RectF view)
    {
        ArgumentNullException.ThrowIfNull(layout);
        var size = BadgeSize(style, measurer, text);
        var axis = layout.Axis;
        var plot = layout.Plot;
        float p = (float)pixel, line = layout.Line, gap = 2;
        RectF r;
        switch (axis.Position)
        {
            case AxisPosition.Bottom:
                r = new RectF(p - size.Width / 2, line + gap, size.Width, size.Height);
                r = TooltipLayout.Clamp(r, new RectF(Math.Max(view.Left, plot.Left - size.Width / 2), r.Top, Math.Min(view.Right, plot.Right + size.Width / 2) - Math.Max(view.Left, plot.Left - size.Width / 2), r.Height));
                break;
            case AxisPosition.Top:
                r = new RectF(p - size.Width / 2, line - gap - size.Height, size.Width, size.Height);
                r = TooltipLayout.Clamp(r, new RectF(Math.Max(view.Left, plot.Left - size.Width / 2), r.Top, Math.Min(view.Right, plot.Right + size.Width / 2) - Math.Max(view.Left, plot.Left - size.Width / 2), r.Height));
                break;
            case AxisPosition.Left:
                r = new RectF(line - gap - size.Width, p - size.Height / 2, size.Width, size.Height);
                r = TooltipLayout.Clamp(r, new RectF(view.Left, Math.Max(view.Top, plot.Top - size.Height / 2), line - gap - view.Left, Math.Min(view.Bottom, plot.Bottom + size.Height / 2) - Math.Max(view.Top, plot.Top - size.Height / 2)));
                break;
            default:
                r = new RectF(line + gap, p - size.Height / 2, size.Width, size.Height);
                r = TooltipLayout.Clamp(r, new RectF(line + gap, Math.Max(view.Top, plot.Top - size.Height / 2), view.Right - line - gap, Math.Min(view.Bottom, plot.Bottom + size.Height / 2) - Math.Max(view.Top, plot.Top - size.Height / 2)));
                break;
        }
        return r;
    }

    /// <summary>Tick labels a badge would partly cover are hidden whole (painted over in the background colour), so
    /// no clipped fragment ("Ma" of "Mar") shows beside the badge. Text widths differ by platform font, so whether a
    /// label is hit cannot be decided once for all at layout time.</summary>
    internal static void HideCoveredLabels(ICanvas canvas, AxisLayout layout, AxisStyle style, RectF badge)
    {
        var hit = badge.Inflate(2, 2);
        foreach (var t in layout.Ticks)
        {
            if (!t.LabelVisible || !t.LabelBox.IntersectsWith(hit)) continue;
            var box = t.LabelBox.Inflate(1, 1);
            PaintTrace.Mark("badge", box);
            canvas.FillColor = style.Background;
            canvas.FillRectangle(box);
        }
    }

    /// <summary>Draws a crosshair badge (see <see cref="AxisBadgeRect"/>) with a small pointer towards the axis line;
    /// returns its rectangle.</summary>
    public static RectF AxisBadge(ICanvas canvas, AxisLayout layout, AxisStyle style, ITextMeasurer measurer, double pixel, string text, RectF view)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(style);
        var r = AxisBadgeRect(layout, style, measurer, pixel, text, view);
        HideCoveredLabels(canvas, layout, style, r);
        float p = (float)pixel, line = layout.Line;
        // The pointer towards the axis line belongs to the badge too.
        PaintTrace.Mark("badge", r.Inflate(layout.Axis.IsHorizontal ? 0 : 5, layout.Axis.IsHorizontal ? 5 : 0));
        canvas.SaveState();
        canvas.FillColor = style.BadgeBackground;
        var tri = new PathF();
        switch (layout.Axis.Position)
        {
            case AxisPosition.Bottom when p > r.Left + 4 && p < r.Right - 4:
                tri.MoveTo(p - 4, r.Top + 0.5f); tri.LineTo(p, line); tri.LineTo(p + 4, r.Top + 0.5f); tri.Close(); canvas.FillPath(tri); break;
            case AxisPosition.Top when p > r.Left + 4 && p < r.Right - 4:
                tri.MoveTo(p - 4, r.Bottom - 0.5f); tri.LineTo(p, line); tri.LineTo(p + 4, r.Bottom - 0.5f); tri.Close(); canvas.FillPath(tri); break;
            case AxisPosition.Left when p > r.Top + 4 && p < r.Bottom - 4:
                tri.MoveTo(r.Right - 0.5f, p - 4); tri.LineTo(line, p); tri.LineTo(r.Right - 0.5f, p + 4); tri.Close(); canvas.FillPath(tri); break;
            case AxisPosition.Right when p > r.Top + 4 && p < r.Bottom - 4:
                tri.MoveTo(r.Left + 0.5f, p - 4); tri.LineTo(line, p); tri.LineTo(r.Left + 0.5f, p + 4); tri.Close(); canvas.FillPath(tri); break;
        }
        canvas.RestoreState();
        DrawBadge(canvas, style, r, text);
        return r;
    }
}
