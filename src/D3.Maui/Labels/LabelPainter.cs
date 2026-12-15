using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// Data labels for direct-drawing charts (<see cref="D3CanvasChart{TData}"/>): collect labels for bars, points,
/// series ends and arcs, then <see cref="Draw"/> lays them out together (<see cref="LabelLayout"/>: inside the
/// bounds, overlaps hidden or nudged by priority) and paints them, with optional halos.
/// <code>
/// var labels = new LabelPainter(canvas, ChartFont, Color(ChartTokens.Ink)) { Collision = LabelCollision.Hide };
/// foreach (var d in data) labels.AddBar(barRect(d), money(d.Value), barColor, LabelPosition.Inside);
/// labels.Draw(bounds);
/// </code>
/// </summary>
public sealed class LabelPainter
{
    private readonly ICanvas _canvas;
    private readonly Func<int, IFont> _font;
    private readonly List<(LabelItem Item, Color Fill, Color? Halo, PointF[]? Leader)> _items = [];

    /// <summary>Creates a painter for <paramref name="canvas"/>; <paramref name="font"/> gives the font per weight,
    /// <paramref name="ink"/> is the default text colour.</summary>
    public LabelPainter(ICanvas canvas, Func<int, IFont> font, Color ink, ITextMeasurer? measurer = null)
    {
        _canvas = canvas ?? throw new ArgumentNullException(nameof(canvas));
        _font = font ?? throw new ArgumentNullException(nameof(font));
        Ink = ink ?? throw new ArgumentNullException(nameof(ink));
        Measurer = measurer ?? CanvasText.MeasurerFor(canvas);
    }

    /// <summary>Default text colour (outside marks).</summary>
    public Color Ink { get; set; }

    /// <summary>Text on dark fills (inside labels; <c>--on-dark</c> in chart hosts).</summary>
    public Color OnDark { get; set; } = Colors.White;

    /// <summary>Text on light fills (inside labels; <c>--on-light</c> in chart hosts).</summary>
    public Color OnLight { get; set; } = LabelColors.Dark;

    /// <summary>Leader line colour (<c>--leader-line</c> at 70% in chart hosts); null: the ink at 45%.</summary>
    public Color? LeaderColor { get; set; }

    /// <summary>Halo colour for labels added with <c>halo: true</c> (usually the chart background).</summary>
    public Color? HaloColor { get; set; }

    /// <summary>Halo width.</summary>
    public float HaloWidth { get; set; } = 3;

    /// <summary>Font size for new labels.</summary>
    public float FontSize { get; set; } = 11;

    /// <summary>Font weight for new labels.</summary>
    public int FontWeight { get; set; } = 500;

    /// <summary>Overlap handling.</summary>
    public LabelCollision Collision { get; set; } = LabelCollision.Hide;

    /// <summary>The text measurer.</summary>
    public ITextMeasurer Measurer { get; }

    /// <summary>The labels added so far (after <see cref="Draw"/>: with their final positions and visibility).</summary>
    public IReadOnlyList<LabelItem> Items => [.. _items.Select(i => i.Item)];

    /// <summary>A value label for a bar. <see cref="LabelPosition.Inside"/> uses the colour that contrasts with
    /// <paramref name="barColor"/> and falls back to outside (ink) when the bar is too small for the text.</summary>
    public LabelItem AddBar(RectF bar, string text, Color barColor, LabelPosition position = LabelPosition.Inside, bool horizontal = false,
        float offset = 4, double priority = 0)
    {
        var item = New(text, priority);
        item.Width = Measurer.Measure(text, _font(item.FontWeight), item.FontSize).Width;
        var fill = Ink;
        if (position == LabelPosition.Inside)
        {
            bool fits = horizontal
                ? bar.Width >= item.Width + 2 * offset && bar.Height >= item.FontSize * 1.1f
                : bar.Height >= item.FontSize * 1.2f + 2 * offset && bar.Width >= item.Width + 2;
            if (fits) fill = LabelColors.Contrast(barColor ?? Ink, OnDark, OnLight);
            else position = LabelPosition.Outside;
        }
        LabelSelectionExtensions.Place(item, bar, position, offset, horizontal);
        // A label above a (vertical) bar is nudged only upwards, never onto the bar.
        if (position == LabelPosition.Outside && !horizontal) item.NudgeDirection = -1;
        _items.Add((item, fill, null, null));
        return item;
    }

    /// <summary>A label around a point (Top, Bottom, Left, Right, Center, End).</summary>
    public LabelItem AddPoint(PointF point, string text, LabelPosition position = LabelPosition.Top, Color? color = null, bool halo = false,
        float offset = 6, double priority = 0)
    {
        var item = New(text, priority);
        LabelSelectionExtensions.Place(item, new RectF(point.X, point.Y, 0, 0), position, offset, false);
        _items.Add((item, color ?? Ink, halo ? HaloColor : null, null));
        return item;
    }

    /// <summary>An end-of-series label (right of the last point, in the series colour, with a halo; nudged apart
    /// from other end labels).</summary>
    public LabelItem AddEnd(PointF lastPoint, string text, Color color, float offset = 6) =>
        AddPoint(lastPoint, text, LabelPosition.End, color, halo: true, offset: offset, priority: 1);

    /// <summary>A label for an arc around <paramref name="center"/> (d3 angles: 0 at 12 o'clock, clockwise):
    /// inside at <paramref name="radius"/> in the contrast colour of <paramref name="arcColor"/>, or outside with a
    /// leader line.</summary>
    public LabelItem AddArc(PointF center, double startAngle, double endAngle, double radius, string text, Color arcColor,
        LabelPosition position = LabelPosition.Outside)
    {
        double mid = (startAngle + endAngle) / 2 - Math.PI / 2;
        float cos = (float)Math.Cos(mid), sin = (float)Math.Sin(mid);
        var item = New(text, Math.Abs(endAngle - startAngle));
        if (position == LabelPosition.Outside)
        {
            float side = cos >= 0 ? 1 : -1;
            item.X = center.X + side * (float)(radius + 18);
            item.Y = center.Y + sin * (float)(radius + 10);
            item.TextAnchor = side > 0 ? "start" : "end";
            var leader = new[]
            {
                new PointF(center.X + cos * (float)(radius + 2), center.Y + sin * (float)(radius + 2)),
                new PointF(center.X + cos * (float)(radius + 10), item.Y),
                new PointF(item.X - side * 3, item.Y),
            };
            _items.Add((item, Ink, null, leader));
        }
        else
        {
            item.X = center.X + cos * (float)radius;
            item.Y = center.Y + sin * (float)radius;
            _items.Add((item, LabelColors.Contrast(arcColor ?? Ink, OnDark, OnLight), null, null));
        }
        return item;
    }

    /// <summary>Lays out every label inside <paramref name="bounds"/> and draws the visible ones.</summary>
    public void Draw(RectF bounds)
    {
        var items = _items.Select(i => i.Item).ToList();
        LabelLayout.Arrange(items, Measurer, _font, bounds, Collision);
        _canvas.SaveState();
        foreach (var (item, fill, halo, leader) in _items)
        {
            if (!item.Visible) continue;
            if (leader is not null)
            {
                _canvas.StrokeColor = LeaderColor ?? Ink.WithAlpha(0.45f);
                _canvas.StrokeSize = 1;
                _canvas.StrokeDashPattern = null;
                var p = new PathF(leader[0]);
                p.LineTo(leader[1].X, item.Y);
                p.LineTo(item.TextAnchor == "start" ? item.X - 3 : item.X + 3, item.Y);
                _canvas.DrawPath(p);
            }
            var font = _font(item.FontWeight);
            // Draw from the anchor with the matching alignment, so a measuring difference only affects collisions.
            var align = item.TextAnchor switch { "middle" => HorizontalAlignment.Center, "end" => HorizontalAlignment.Right, _ => HorizontalAlignment.Left };
            float baseline = item.Y + item.FontSize * 0.35f;
            if (halo is { } h) CanvasText.Halo(_canvas, item.Text, item.X, baseline, align, font, item.FontSize, h, HaloWidth / 2);
            CanvasText.Draw(_canvas, item.Text, item.X, baseline, align, font, item.FontSize, fill);
        }
        _canvas.RestoreState();
    }

    private LabelItem New(string text, double priority) =>
        new(text ?? "", 0, 0) { FontSize = FontSize, FontWeight = FontWeight, Priority = priority };
}
