using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>Where the legend goes.</summary>
public enum LegendPosition
{
    /// <summary>A horizontal, wrapping row under the title.</summary>
    Top,
    /// <summary>A horizontal, wrapping row at the bottom.</summary>
    Bottom,
    /// <summary>A vertical column on the right.</summary>
    Right,
}

/// <summary>The shape of a legend swatch.</summary>
public enum LegendSymbol
{
    /// <summary>A rounded square (areas, bars).</summary>
    Square,
    /// <summary>A circle (points).</summary>
    Circle,
    /// <summary>A short line (line series).</summary>
    Line,
}

/// <summary>One legend entry: a swatch in <paramref name="Color"/> (CSS, <c>var()</c> allowed) and a label.</summary>
public sealed record LegendItem(string Label, string Color, LegendSymbol Symbol = LegendSymbol.Square);

/// <summary>
/// Chart-level labels drawn by the chart hosts around the plot: title, subtitle, x/y axis titles (y rotated) and a
/// legend (swatch + text, horizontal with wrapping or vertical). <see cref="Arrange"/> reserves the space they need
/// and returns the plot rectangle that the hosts hand to <c>Render</c> / <c>Draw</c>. Colours come from the tokens
/// (<c>--ink</c>, <c>--muted</c>) when painted, so a theme switch costs a repaint only.
/// </summary>
public sealed class ChartLabels
{
    private readonly List<(RectF Box, LegendItem Item, float TextWidth)> _legend = [];
    private RectF _bounds, _plot;
    private float _titleY, _subtitleY, _xTitleY, _yTitleX;

    /// <summary>Title text (null: none).</summary>
    public string? Title { get; set; }
    /// <summary>Subtitle text.</summary>
    public string? Subtitle { get; set; }
    /// <summary>X axis title (under the plot, centred).</summary>
    public string? XAxisTitle { get; set; }
    /// <summary>Y axis title (left of the plot, rotated, centred).</summary>
    public string? YAxisTitle { get; set; }
    /// <summary>Whether the legend shows (when it has items).</summary>
    public bool ShowLegend { get; set; } = true;
    /// <summary>Legend position.</summary>
    public LegendPosition LegendPosition { get; set; } = LegendPosition.Top;
    /// <summary>Legend entries.</summary>
    public IReadOnlyList<LegendItem> Legend { get; set; } = [];

    /// <summary>Title size (default 14, semibold).</summary>
    public float TitleFontSize { get; set; } = 14;
    /// <summary>Subtitle size.</summary>
    public float SubtitleFontSize { get; set; } = 11;
    /// <summary>Axis title size.</summary>
    public float AxisTitleFontSize { get; set; } = 11;
    /// <summary>Legend text size.</summary>
    public float LegendFontSize { get; set; } = 11;
    /// <summary>Space between the chrome and the plot.</summary>
    public float Gap { get; set; } = 6;

    /// <summary>The plot rectangle from the last <see cref="Arrange"/>.</summary>
    public RectF PlotBounds => _plot;

    /// <summary>Whether anything is drawn.</summary>
    public bool IsEmpty => string.IsNullOrEmpty(Title) && string.IsNullOrEmpty(Subtitle) && string.IsNullOrEmpty(XAxisTitle)
        && string.IsNullOrEmpty(YAxisTitle) && !(ShowLegend && Legend.Count > 0);

    /// <summary>The legend entries' boxes (swatch and text) from the last <see cref="Arrange"/>.</summary>
    public IReadOnlyList<RectF> LegendBoxes => [.. _legend.Select(l => l.Box)];

    /// <summary>Reserves space in <paramref name="bounds"/> and returns the plot rectangle.</summary>
    public RectF Arrange(RectF bounds, ITextMeasurer measurer, Func<int, IFont> font)
    {
        ArgumentNullException.ThrowIfNull(measurer);
        ArgumentNullException.ThrowIfNull(font);
        _bounds = bounds;
        _legend.Clear();
        float top = bounds.Top, bottom = bounds.Bottom, left = bounds.Left, right = bounds.Right;
        bool head = false;
        if (!string.IsNullOrEmpty(Title))
        {
            _titleY = top + TitleFontSize * 0.95f;
            top += TitleFontSize * 1.3f;
            head = true;
        }
        if (!string.IsNullOrEmpty(Subtitle))
        {
            _subtitleY = top + SubtitleFontSize * 1.0f;
            top += SubtitleFontSize * 1.45f;
            head = true;
        }
        if (head) top += Gap;

        bool legend = ShowLegend && Legend.Count > 0;
        float sw = LegendFontSize * 0.85f, rowH = LegendFontSize * 1.6f, itemGap = 14;
        var widths = legend ? Legend.Select(i => measurer.Measure(i.Label, font(400), LegendFontSize).Width).ToList() : [];
        if (legend && LegendPosition == LegendPosition.Right)
        {
            float colW = sw + 5 + widths.Max();
            float x = right - colW, y = top;
            for (int i = 0; i < Legend.Count; i++, y += rowH) _legend.Add((new RectF(x, y, colW, rowH), Legend[i], widths[i]));
            right = x - Gap * 2;
        }
        else if (legend)
        {
            // Wrap rows inside the bounds width.
            var rows = new List<List<int>> { new() };
            float lineW = 0, avail = right - left;
            for (int i = 0; i < Legend.Count; i++)
            {
                float w = sw + 5 + widths[i];
                if (rows[^1].Count > 0 && lineW + itemGap + w > avail)
                {
                    rows.Add([]);
                    lineW = 0;
                }
                lineW += (rows[^1].Count > 0 ? itemGap : 0) + w;
                rows[^1].Add(i);
            }
            float blockH = rows.Count * rowH;
            float y = LegendPosition == LegendPosition.Top ? top : bottom - blockH;
            foreach (var row in rows)
            {
                float x = left;
                foreach (int i in row)
                {
                    float w = sw + 5 + widths[i];
                    _legend.Add((new RectF(x, y, w, rowH), Legend[i], widths[i]));
                    x += w + itemGap;
                }
                y += rowH;
            }
            if (LegendPosition == LegendPosition.Top) top += blockH + Gap * 0.5f;
            else bottom -= blockH + Gap * 0.5f;
        }
        if (!string.IsNullOrEmpty(XAxisTitle))
        {
            _xTitleY = bottom - AxisTitleFontSize * 0.3f;
            bottom -= AxisTitleFontSize * 1.5f;
        }
        if (!string.IsNullOrEmpty(YAxisTitle))
        {
            _yTitleX = left + AxisTitleFontSize * 0.95f;
            left += AxisTitleFontSize * 1.6f;
        }
        _plot = new RectF(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
        return _plot;
    }

    /// <summary>Draws the labels arranged by the last <see cref="Arrange"/>.</summary>
    public void Draw(ICanvas canvas, Func<string, Color?> color, Func<int, IFont> font)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(color);
        ArgumentNullException.ThrowIfNull(font);
        if (IsEmpty) return;
        var ink = color("var(--ink)") ?? Colors.Black;
        var muted = color("var(--muted)") ?? ink.WithAlpha(0.6f);
        var titleInk = color("var(--" + ChartTokens.Title + ")") ?? ink;
        var subtitleInk = color("var(--" + ChartTokens.Subtitle + ")") ?? muted;
        var axisTitleInk = color("var(--" + ChartTokens.AxisTitle + ")") ?? muted;
        var legendInk = color("var(--" + ChartTokens.Legend + ")") ?? ink;
        canvas.SaveState();
        if (!string.IsNullOrEmpty(Title))
        {
            CanvasText.Draw(canvas, Title, _bounds.Left, _titleY, HorizontalAlignment.Left, font(600), TitleFontSize, titleInk);
        }
        if (!string.IsNullOrEmpty(Subtitle))
        {
            CanvasText.Draw(canvas, Subtitle, _bounds.Left, _subtitleY, HorizontalAlignment.Left, font(400), SubtitleFontSize, subtitleInk);
        }
        if (!string.IsNullOrEmpty(XAxisTitle))
        {
            CanvasText.Draw(canvas, XAxisTitle, _plot.Center.X, _xTitleY, HorizontalAlignment.Center, font(500), AxisTitleFontSize, axisTitleInk);
        }
        if (!string.IsNullOrEmpty(YAxisTitle))
        {
            canvas.SaveState();
            canvas.Translate(_yTitleX, _plot.Center.Y);
            canvas.Rotate(-90);
            CanvasText.Draw(canvas, YAxisTitle, 0, 0, HorizontalAlignment.Center, font(500), AxisTitleFontSize, axisTitleInk);
            canvas.RestoreState();
        }
        var legendFont = font(400);
        float sw = LegendFontSize * 0.85f;
        foreach (var (box, item, _) in _legend)
        {
            var c = color(item.Color) ?? ink;
            float cy = box.Center.Y;
            canvas.FillColor = c;
            canvas.StrokeColor = c;
            switch (item.Symbol)
            {
                case LegendSymbol.Circle:
                    canvas.FillCircle(box.Left + sw / 2, cy, sw / 2);
                    break;
                case LegendSymbol.Line:
                    canvas.StrokeSize = 2;
                    canvas.DrawLine(box.Left, cy, box.Left + sw, cy);
                    break;
                default:
                    canvas.FillRoundedRectangle(box.Left, cy - sw / 2, sw, sw, 2);
                    break;
            }
            CanvasText.Draw(canvas, item.Label, box.Left + sw + 5, cy + LegendFontSize * 0.35f, HorizontalAlignment.Left, legendFont, LegendFontSize, legendInk);
        }
        canvas.RestoreState();
    }
}
