using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>Where a data label sits relative to its mark.</summary>
public enum LabelPosition
{
    /// <summary>Above the mark (or the point).</summary>
    Top,
    /// <summary>Below the mark.</summary>
    Bottom,
    /// <summary>Left of the mark (text ends there).</summary>
    Left,
    /// <summary>Right of the mark (text starts there).</summary>
    Right,
    /// <summary>Centred on the mark.</summary>
    Center,
    /// <summary>Inside the bar at its value end, in a colour that contrasts with the bar; switches to
    /// <see cref="Outside"/> (in ink) when the bar is too short for the text.</summary>
    Inside,
    /// <summary>Just beyond the bar's value end (above a vertical bar, right of a horizontal one); for arcs, outside
    /// the ring with a leader line.</summary>
    Outside,
    /// <summary>After the end of a series (direct labelling): right of its last point.</summary>
    End,
}

/// <summary>What to do with labels that overlap.</summary>
public enum LabelCollision
{
    /// <summary>Draw every label.</summary>
    None,
    /// <summary>Hide labels that would overlap a higher-priority (or earlier) one.</summary>
    Hide,
    /// <summary>Move overlapping labels up/down (or sideways) to free space; hide them when there is none.</summary>
    Nudge,
}

/// <summary>One label for <see cref="LabelLayout"/>: input fields set by the caller, output fields by the layout.</summary>
public sealed class LabelItem
{
    /// <summary>Creates a label whose anchor point is (<paramref name="x"/>, <paramref name="y"/>); y is the text's
    /// vertical centre.</summary>
    public LabelItem(string text, float x, float y, string textAnchor = "middle")
    {
        Text = text ?? "";
        X = x;
        Y = y;
        TextAnchor = textAnchor;
    }

    /// <summary>The text.</summary>
    public string Text { get; set; }
    /// <summary>Anchor x (where <see cref="TextAnchor"/> puts the text).</summary>
    public float X { get; set; }
    /// <summary>Vertical centre of the text.</summary>
    public float Y { get; set; }
    /// <summary><c>start</c>, <c>middle</c> or <c>end</c>.</summary>
    public string TextAnchor { get; set; }
    /// <summary>Font size.</summary>
    public float FontSize { get; set; } = 11;
    /// <summary>Font weight.</summary>
    public int FontWeight { get; set; } = 400;
    /// <summary>Higher wins collisions (ties: earlier wins).</summary>
    public double Priority { get; set; }
    /// <summary>When set, the label must fit inside this rectangle (else it is hidden), e.g. a treemap cell.</summary>
    public RectF? Container { get; set; }
    /// <summary>Whether nudging may move it horizontally (default vertical only).</summary>
    public bool NudgeHorizontally { get; set; }
    /// <summary>Which way nudging may move it: 0 either way (default), -1 only up / left (e.g. a label above a
    /// bar, so it never slides onto the bar), +1 only down / right.</summary>
    public int NudgeDirection { get; set; }
    /// <summary>Caller data (the datum, an index…).</summary>
    public object? Tag { get; set; }

    /// <summary>Output: whether the label is shown.</summary>
    public bool Visible { get; set; } = true;
    /// <summary>Output: the text box after layout.</summary>
    public RectF Box { get; set; }
    /// <summary>Output: measured text width.</summary>
    public float Width { get; set; }
}

/// <summary>
/// A small deterministic label layout pass: measure each label, hide those that do not fit their container, keep
/// the rest inside the bounds, then resolve overlaps by priority (hide, or nudge to the nearest free slot). Used by
/// the SVG label helpers (<see cref="LabelSelectionExtensions"/>) and <see cref="LabelPainter"/>.
/// </summary>
public static class LabelLayout
{
    /// <summary>Lays out <paramref name="items"/> (positions and visibility are written back).</summary>
    /// <param name="items">The labels.</param>
    /// <param name="measurer">Text measurer.</param>
    /// <param name="font">Font resolver by weight.</param>
    /// <param name="bounds">The labels must stay inside (null: unbounded).</param>
    /// <param name="collision">Overlap handling.</param>
    /// <param name="padding">Free space kept around each label.</param>
    public static void Arrange(IReadOnlyList<LabelItem> items, ITextMeasurer measurer, Func<int, IFont> font, RectF? bounds,
        LabelCollision collision = LabelCollision.Hide, float padding = 2)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(measurer);
        ArgumentNullException.ThrowIfNull(font);
        foreach (var it in items)
        {
            if (string.IsNullOrEmpty(it.Text))
            {
                it.Visible = false;
                continue;
            }
            it.Width = measurer.Measure(it.Text, font(it.FontWeight), it.FontSize).Width;
            it.Box = BoxOf(it);
            if (it.Container is { } c && !Contains(c, it.Box))
            {
                it.Visible = false;
                continue;
            }
            if (bounds is { } b)
            {
                if (it.Box.Width > b.Width || it.Box.Height > b.Height)
                {
                    it.Visible = false;
                    continue;
                }
                var moved = TooltipLayout.Clamp(it.Box, b);
                Shift(it, moved.X - it.Box.X, moved.Y - it.Box.Y);
            }
        }
        if (collision == LabelCollision.None) return;

        var order = items.Select((it, i) => (it, i)).Where(p => p.it.Visible)
            .OrderByDescending(p => p.it.Priority).ThenBy(p => p.i).Select(p => p.it).ToList();
        var placed = new List<RectF>();
        foreach (var it in order)
        {
            if (!Overlaps(Inflate(it.Box, padding), placed))
            {
                placed.Add(Inflate(it.Box, padding));
                continue;
            }
            if (collision == LabelCollision.Nudge && Nudge(it, placed, bounds, padding))
            {
                placed.Add(Inflate(it.Box, padding));
                continue;
            }
            it.Visible = false;
        }
    }

    /// <summary>The text box of a label at its current position (height 1.2 × size, centred on <see cref="LabelItem.Y"/>).</summary>
    public static RectF BoxOf(LabelItem item)
    {
        ArgumentNullException.ThrowIfNull(item);
        float h = item.FontSize * 1.2f, w = item.Width;
        float left = item.TextAnchor switch { "middle" => item.X - w / 2, "end" => item.X - w, _ => item.X };
        return new RectF(left, item.Y - h / 2, w, h);
    }

    private static bool Nudge(LabelItem it, List<RectF> placed, RectF? bounds, float padding)
    {
        float stepY = it.Box.Height + padding, stepX = it.Box.Width / 2 + padding;
        var origin = (it.X, it.Y);
        for (int k = 1; k <= 8; k++)
        {
            foreach (int sign in new[] { -1, 1 })
            {
                if (it.NudgeDirection != 0 && sign != Math.Sign(it.NudgeDirection)) continue;
                float dy = sign * k * stepY / 2, dx = 0;
                if (it.NudgeHorizontally && k % 2 == 0) (dx, dy) = (sign * (k / 2) * stepX, 0);
                it.X = origin.X + dx;
                it.Y = origin.Y + dy;
                it.Box = BoxOf(it);
                if (bounds is { } b && !Contains(b, it.Box)) continue;
                if (it.Container is { } c && !Contains(c, it.Box)) continue;
                if (!Overlaps(Inflate(it.Box, padding), placed)) return true;
            }
        }
        it.X = origin.X;
        it.Y = origin.Y;
        it.Box = BoxOf(it);
        return false;
    }

    private static void Shift(LabelItem it, float dx, float dy)
    {
        if (dx == 0 && dy == 0) return;
        it.X += dx;
        it.Y += dy;
        it.Box = BoxOf(it);
    }

    private static bool Overlaps(RectF r, List<RectF> placed)
    {
        foreach (var p in placed) if (r.IntersectsWith(p)) return true;
        return false;
    }

    private static RectF Inflate(RectF r, float d) => new(r.X - d / 2, r.Y - d / 2, r.Width + d, r.Height + d);

    private static bool Contains(RectF outer, RectF inner) =>
        inner.Left >= outer.Left - 0.01f && inner.Top >= outer.Top - 0.01f && inner.Right <= outer.Right + 0.01f && inner.Bottom <= outer.Bottom + 0.01f;
}
