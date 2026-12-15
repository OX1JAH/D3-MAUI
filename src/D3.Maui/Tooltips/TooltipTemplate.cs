using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Measures and draws a tooltip panel. Implement it (or subclass <see cref="TooltipTemplate"/>) for a fully
/// custom look and set the view's <c>TooltipTemplate</c>.</summary>
public interface ITooltipTemplate
{
    /// <summary>The panel size for <paramref name="content"/>.</summary>
    SizeF Measure(TooltipContent content, TooltipStyle style, ITextMeasurer measurer);

    /// <summary>Draws the panel for <paramref name="content"/> in <paramref name="panel"/>; <paramref name="placement"/>
    /// tells where the anchor is (for a caret), or null when the panel follows the pointer.</summary>
    void Draw(ICanvas canvas, TooltipContent content, RectF panel, TooltipStyle style, ITextMeasurer measurer, TooltipPlacementResult? placement);
}

/// <summary>
/// The default tooltip: a rounded panel with a soft shadow and a hairline border, a semibold title, then rows of
/// [swatch] label … value (labels muted and left-aligned, values in ink and right-aligned), and an optional caret
/// pointing at the anchored datum.
/// </summary>
public class TooltipTemplate : ITooltipTemplate
{
    /// <summary>The shared default template.</summary>
    public static TooltipTemplate Default { get; } = new();

    /// <summary>Gap between a row's label and its value.</summary>
    public float LabelValueGap { get; set; } = 14;

    /// <summary>Gap after a swatch.</summary>
    public float SwatchGap { get; set; } = 6;

    /// <summary>Space between the title and the rows.</summary>
    public float TitleGap { get; set; } = 3;

    /// <inheritdoc/>
    public virtual SizeF Measure(TooltipContent content, TooltipStyle style, ITextMeasurer measurer)
    {
        var m = Metrics(content, style, measurer);
        return new SizeF(m.Width, m.Height);
    }

    private readonly record struct Layout(float Width, float Height, float SwatchColumn, float LabelColumn, float ValueColumn, float TitleLine, float RowLine);

    private Layout Metrics(TooltipContent content, TooltipStyle s, ITextMeasurer measurer)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(measurer);
        float titleW = string.IsNullOrEmpty(content.Title) ? 0 : measurer.Measure(content.Title, s.StrongFont, s.TitleFontSize).Width;
        bool swatches = content.Rows.Any(r => r.Swatch is not null);
        float swatchCol = swatches ? s.SwatchSize + SwatchGap : 0;
        float labelCol = 0, valueCol = 0, plainCol = 0;
        foreach (var r in content.Rows)
        {
            float vw = measurer.Measure(r.Value, s.StrongFont, s.FontSize).Width;
            if (string.IsNullOrEmpty(r.Label))
            {
                plainCol = Math.Max(plainCol, vw);
                continue;
            }
            labelCol = Math.Max(labelCol, measurer.Measure(r.Label, s.Font, s.FontSize).Width);
            valueCol = Math.Max(valueCol, vw);
        }
        float rowsW = Math.Max(labelCol > 0 ? swatchCol + labelCol + LabelValueGap + valueCol : 0, swatchCol + plainCol);
        float inner = Math.Max(titleW, rowsW);
        float width = Math.Min(s.MaxWidth, inner + 2 * s.PaddingX);
        float titleLine = string.IsNullOrEmpty(content.Title) ? 0 : s.TitleFontSize * 1.35f;
        float rowLine = s.FontSize * 1.4f;
        float height = 2 * s.PaddingY + titleLine + (titleLine > 0 && content.Rows.Count > 0 ? TitleGap : 0) + content.Rows.Count * rowLine;
        // When clamped to MaxWidth, labels give up the space (values stay whole).
        if (inner + 2 * s.PaddingX > s.MaxWidth) labelCol = Math.Max(0, labelCol - (inner + 2 * s.PaddingX - s.MaxWidth));
        return new Layout((float)Math.Ceiling(width), (float)Math.Ceiling(height), swatchCol, labelCol, valueCol, titleLine, rowLine);
    }

    /// <inheritdoc/>
    public virtual void Draw(ICanvas canvas, TooltipContent content, RectF panel, TooltipStyle style, ITextMeasurer measurer, TooltipPlacementResult? placement)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        var s = style ?? throw new ArgumentNullException(nameof(style));
        var m = Metrics(content, s, measurer);
        DrawPanel(canvas, panel, s, placement);

        float x = panel.X + s.PaddingX, y = panel.Y + s.PaddingY, right = panel.Right - s.PaddingX;
        if (!string.IsNullOrEmpty(content.Title))
        {
            CanvasText.Draw(canvas, Fit(content.Title, right - x, s.StrongFont, s.TitleFontSize, measurer), x, Baseline(y, m.TitleLine, s.TitleFontSize),
                HorizontalAlignment.Left, s.StrongFont, s.TitleFontSize, s.Ink);
            y += m.TitleLine + (content.Rows.Count > 0 ? TitleGap : 0);
        }
        foreach (var r in content.Rows)
        {
            float baseline = Baseline(y, m.RowLine, s.FontSize);
            float cx = x;
            if (m.SwatchColumn > 0)
            {
                if (r.Swatch is not null && s.ResolveColor(r.Swatch) is { } sw)
                {
                    canvas.FillColor = sw;
                    canvas.FillRoundedRectangle(cx, y + (m.RowLine - s.SwatchSize) / 2, s.SwatchSize, s.SwatchSize, 2);
                }
                cx += m.SwatchColumn;
            }
            if (string.IsNullOrEmpty(r.Label))
            {
                CanvasText.Draw(canvas, Fit(r.Value, right - cx, s.StrongFont, s.FontSize, measurer), cx, baseline, HorizontalAlignment.Left, s.StrongFont, s.FontSize, s.Ink);
            }
            else
            {
                CanvasText.Draw(canvas, Fit(r.Label, m.LabelColumn, s.Font, s.FontSize, measurer), cx, baseline, HorizontalAlignment.Left, s.Font, s.FontSize, s.Muted);
                // Values right-aligned at the panel's inner edge.
                CanvasText.Draw(canvas, r.Value, right, baseline, HorizontalAlignment.Right, s.StrongFont, s.FontSize, s.Ink);
            }
            y += m.RowLine;
        }
    }

    /// <summary>Draws the panel background, shadow, border and caret.</summary>
    protected virtual void DrawPanel(ICanvas canvas, RectF panel, TooltipStyle style, TooltipPlacementResult? placement)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(style);
        bool caret = placement is { } p && style.CaretSize > 0 && p.CaretFits(style.CornerRadius, style.CaretSize);
        var path = PanelPath(panel, style.CornerRadius, caret ? placement : null, style.CaretSize);
        canvas.SaveState();
        if (style.Shadow is { } shadow) canvas.SetShadow(new SizeF(0, 2), 8, shadow);
        canvas.FillColor = style.Background;
        canvas.FillPath(path);
        canvas.RestoreState();
        if (style.Border is { } border)
        {
            canvas.StrokeColor = border;
            canvas.StrokeSize = 1;
            canvas.StrokeDashPattern = null;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.DrawPath(path);
        }
    }

    /// <summary>A rounded rectangle, with a caret towards <paramref name="placement"/>'s anchor when given.</summary>
    public static PathF PanelPath(RectF r, float radius, TooltipPlacementResult? placement, float caretSize)
    {
        float rad = Math.Max(0, Math.Min(radius, Math.Min(r.Width, r.Height) / 2));
        var p = new PathF();
        float l = r.Left, t = r.Top, rr = r.Right, b = r.Bottom;
        var side = placement?.Side;
        // The caret sits on the panel edge facing the anchor: panel above the anchor → caret on the bottom edge.
        float ax = placement?.Anchor.X ?? 0, ay = placement?.Anchor.Y ?? 0, c = caretSize;
        p.MoveTo(l + rad, t);
        if (side == TooltipSide.Bottom) { p.LineTo(ax - c, t); p.LineTo(ax, t - c); p.LineTo(ax + c, t); }
        p.LineTo(rr - rad, t);
        p.QuadTo(rr, t, rr, t + rad);
        if (side == TooltipSide.Left) { p.LineTo(rr, ay - c); p.LineTo(rr + c, ay); p.LineTo(rr, ay + c); }
        p.LineTo(rr, b - rad);
        p.QuadTo(rr, b, rr - rad, b);
        if (side == TooltipSide.Top) { p.LineTo(ax + c, b); p.LineTo(ax, b + c); p.LineTo(ax - c, b); }
        p.LineTo(l + rad, b);
        p.QuadTo(l, b, l, b - rad);
        if (side == TooltipSide.Right) { p.LineTo(l, ay + c); p.LineTo(l - c, ay); p.LineTo(l, ay - c); }
        p.LineTo(l, t + rad);
        p.QuadTo(l, t, l + rad, t);
        p.Close();
        return p;
    }

    /// <summary>The baseline that centres a line of <paramref name="size"/> text in a box of <paramref name="line"/>
    /// height starting at <paramref name="top"/>.</summary>
    protected static float Baseline(float top, float line, float size) => top + line / 2 + size * 0.36f;

    /// <summary><paramref name="text"/> shortened with an ellipsis to fit <paramref name="width"/>.</summary>
    protected static string Fit(string text, float width, IFont font, float size, ITextMeasurer measurer)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(measurer);
        if (measurer.Measure(text, font, size).Width <= width + 0.5f) return text;
        for (int n = text.Length - 1; n > 0; n--)
        {
            string t = text[..n].TrimEnd() + "…";
            if (measurer.Measure(t, font, size).Width <= width + 0.5f) return t;
        }
        return "…";
    }
}
