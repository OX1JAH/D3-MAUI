using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>A side of the anchor point.</summary>
public enum TooltipSide
{
    /// <summary>Above the anchor.</summary>
    Top,
    /// <summary>Below the anchor.</summary>
    Bottom,
    /// <summary>Left of the anchor.</summary>
    Left,
    /// <summary>Right of the anchor.</summary>
    Right,
}

/// <summary>Where a tooltip panel was placed.</summary>
/// <param name="Panel">The panel rectangle (inside the bounds whenever it fits).</param>
/// <param name="Side">The side of the anchor the panel ended up on (after flipping).</param>
/// <param name="Anchor">The anchor point.</param>
public readonly record struct TooltipPlacementResult(RectF Panel, TooltipSide Side, PointF Anchor)
{
    /// <summary>Whether a caret can point from the panel to the anchor (the anchor lies beside the panel edge).</summary>
    public bool CaretFits(float cornerRadius, float caretSize) => Side switch
    {
        TooltipSide.Top or TooltipSide.Bottom => Anchor.X >= Panel.Left + cornerRadius + caretSize && Anchor.X <= Panel.Right - cornerRadius - caretSize,
        _ => Anchor.Y >= Panel.Top + cornerRadius + caretSize && Anchor.Y <= Panel.Bottom - cornerRadius - caretSize,
    };
}

/// <summary>
/// Tooltip placement maths: put a panel of a given size beside an anchor point on the preferred side, flip to the
/// opposite side (then the cross sides) when it would leave the bounds, and clamp along the edge so the panel never
/// leaves the view. Pure functions, used by the views and tested directly.
/// </summary>
public static class TooltipLayout
{
    /// <summary>Places a panel of <paramref name="size"/> next to <paramref name="anchor"/>, <paramref name="gap"/>
    /// away on <paramref name="preferred"/>, keeping <paramref name="margin"/> from the edges of
    /// <paramref name="bounds"/>.</summary>
    public static TooltipPlacementResult Place(SizeF size, PointF anchor, RectF bounds, TooltipSide preferred = TooltipSide.Top,
        float gap = 10, float margin = 4)
    {
        var inner = new RectF(bounds.X + margin, bounds.Y + margin, Math.Max(0, bounds.Width - 2 * margin), Math.Max(0, bounds.Height - 2 * margin));
        TooltipSide[] order = preferred switch
        {
            TooltipSide.Top => [TooltipSide.Top, TooltipSide.Bottom, TooltipSide.Right, TooltipSide.Left],
            TooltipSide.Bottom => [TooltipSide.Bottom, TooltipSide.Top, TooltipSide.Right, TooltipSide.Left],
            TooltipSide.Right => [TooltipSide.Right, TooltipSide.Left, TooltipSide.Top, TooltipSide.Bottom],
            _ => [TooltipSide.Left, TooltipSide.Right, TooltipSide.Top, TooltipSide.Bottom],
        };
        foreach (var side in order)
        {
            var r = Beside(size, anchor, side, gap);
            if (FitsMainAxis(r, side, inner)) return new TooltipPlacementResult(Clamp(r, inner), side, anchor);
        }
        // Nothing fits: the preferred side, clamped into the bounds (top-left wins when the panel is larger).
        return new TooltipPlacementResult(Clamp(Beside(size, anchor, preferred, gap), inner), preferred, anchor);
    }

    /// <summary>The panel rectangle on <paramref name="side"/> of <paramref name="anchor"/>, centred on it along the
    /// other axis.</summary>
    public static RectF Beside(SizeF size, PointF anchor, TooltipSide side, float gap) => side switch
    {
        TooltipSide.Top => new RectF(anchor.X - size.Width / 2, anchor.Y - gap - size.Height, size.Width, size.Height),
        TooltipSide.Bottom => new RectF(anchor.X - size.Width / 2, anchor.Y + gap, size.Width, size.Height),
        TooltipSide.Left => new RectF(anchor.X - gap - size.Width, anchor.Y - size.Height / 2, size.Width, size.Height),
        _ => new RectF(anchor.X + gap, anchor.Y - size.Height / 2, size.Width, size.Height),
    };

    /// <summary>Moves <paramref name="r"/> inside <paramref name="bounds"/> (left/top edge wins if it is larger).</summary>
    public static RectF Clamp(RectF r, RectF bounds)
    {
        float x = Math.Max(bounds.Left, Math.Min(r.X, bounds.Right - r.Width));
        float y = Math.Max(bounds.Top, Math.Min(r.Y, bounds.Bottom - r.Height));
        return new RectF(x, y, r.Width, r.Height);
    }

    /// <summary>
    /// Places a panel beside <paramref name="focus"/> (the hovered mark, or the column of markers of a shared
    /// tooltip) so that it stays inside <paramref name="container"/> and intersects none of <paramref name="avoid"/>
    /// (the hovered marks, crosshair badges…). Sides are tried in order of available room (ties keep
    /// <paramref name="sides"/>' order); along the side the panel follows <paramref name="anchor"/> (usually the
    /// pointer) and slides away from obstacles. Returns null when no position avoids everything.
    /// </summary>
    public static TooltipPlacementResult? PlaceAvoiding(SizeF size, PointF anchor, RectF focus, RectF container, IReadOnlyList<RectF> avoid,
        float gap = 10, params TooltipSide[] sides) => PlaceAvoiding(size, anchor, focus, container, avoid, [], gap, sides);

    /// <summary>As <see cref="PlaceAvoiding(SizeF, PointF, RectF, RectF, IReadOnlyList{RectF}, float, TooltipSide[])"/>,
    /// and among the placements clear of <paramref name="avoid"/> prefers the one covering the least of
    /// <paramref name="soft"/> (other marks: neighbouring bars, points), then the one nearest the preferred side.</summary>
    public static TooltipPlacementResult? PlaceAvoiding(SizeF size, PointF anchor, RectF focus, RectF container, IReadOnlyList<RectF> avoid,
        IReadOnlyList<RectF> soft, float gap = 10, params TooltipSide[] sides) => PlaceAvoiding(size, anchor, focus, container, avoid, soft, [], gap, sides);

    /// <summary>As the overload with soft obstacles, plus <paramref name="text"/>: the chart's labels, which the
    /// panel covers only when nothing else fits (every label covered costs more than any soft overlap).</summary>
    internal static TooltipPlacementResult? PlaceAvoiding(SizeF size, PointF anchor, RectF focus, RectF container, IReadOnlyList<RectF> avoid,
        IReadOnlyList<RectF> soft, IReadOnlyList<RectF> text, float gap, TooltipSide[] sides)
    {
        ArgumentNullException.ThrowIfNull(avoid);
        ArgumentNullException.ThrowIfNull(soft);
        ArgumentNullException.ThrowIfNull(text);
        if (sides is null || sides.Length == 0) sides = [TooltipSide.Right, TooltipSide.Left, TooltipSide.Top, TooltipSide.Bottom];
        float Room(TooltipSide s) => s switch
        {
            TooltipSide.Right => (container.Right - focus.Right - gap) / size.Width,
            TooltipSide.Left => (focus.Left - gap - container.Left) / size.Width,
            TooltipSide.Top => (focus.Top - gap - container.Top) / size.Height,
            _ => (container.Bottom - focus.Bottom - gap) / size.Height,
        };
        var ordered = sides.Select((s, i) => (Side: s, Index: i, Room: Room(s)))
            .OrderByDescending(x => x.Room >= 1 ? 1 : 0).ThenBy(x => x.Index).ThenByDescending(x => x.Room).ToList();
        TooltipPlacementResult? best = null;
        double bestScore = double.PositiveInfinity;
        int rank = 0;
        foreach (var (side, _, room) in ordered)
        {
            if (room < 1) continue;
            var r = side switch
            {
                TooltipSide.Right => new RectF(focus.Right + gap, anchor.Y - size.Height / 2, size.Width, size.Height),
                TooltipSide.Left => new RectF(focus.Left - gap - size.Width, anchor.Y - size.Height / 2, size.Width, size.Height),
                TooltipSide.Top => new RectF(anchor.X - size.Width / 2, focus.Top - gap - size.Height, size.Width, size.Height),
                _ => new RectF(anchor.X - size.Width / 2, focus.Bottom + gap, size.Width, size.Height),
            };
            r = Clamp(r, container);
            bool vertical = side is TooltipSide.Left or TooltipSide.Right;
            var candidates = new List<RectF> { r };
            // Slide along the side past each obstacle (both directions), and to the ends of the side.
            foreach (var a in avoid.Concat(soft).Concat(text))
            {
                if (!r.IntersectsWith(Inflate(a, 2))) continue;
                if (vertical)
                {
                    candidates.Add(Clamp(new RectF(r.X, a.Top - 3 - r.Height, r.Width, r.Height), container));
                    candidates.Add(Clamp(new RectF(r.X, a.Bottom + 3, r.Width, r.Height), container));
                }
                else
                {
                    candidates.Add(Clamp(new RectF(a.Left - 3 - r.Width, r.Y, r.Width, r.Height), container));
                    candidates.Add(Clamp(new RectF(a.Right + 3, r.Y, r.Width, r.Height), container));
                }
            }
            // Labels: step clear of each covered one on both axes.
            foreach (var a in text)
            {
                if (!r.IntersectsWith(Inflate(a, 2))) continue;
                candidates.Add(Clamp(new RectF(r.X, a.Top - 3 - r.Height, r.Width, r.Height), container));
                candidates.Add(Clamp(new RectF(r.X, a.Bottom + 3, r.Width, r.Height), container));
                candidates.Add(Clamp(new RectF(a.Left - 3 - r.Width, r.Y, r.Width, r.Height), container));
                candidates.Add(Clamp(new RectF(a.Right + 3, r.Y, r.Width, r.Height), container));
            }
            if (vertical)
            {
                candidates.Add(Clamp(new RectF(r.X, container.Top, r.Width, r.Height), container));
                candidates.Add(Clamp(new RectF(r.X, container.Bottom - r.Height, r.Width, r.Height), container));
            }
            else
            {
                candidates.Add(Clamp(new RectF(container.Left, r.Y, r.Width, r.Height), container));
                candidates.Add(Clamp(new RectF(container.Right - r.Width, r.Y, r.Width, r.Height), container));
            }
            foreach (var c in candidates)
            {
                if (!Clear(c, avoid)) continue;
                double overlap = 0;
                foreach (var a in soft)
                {
                    var i = RectF.Intersect(c, a);
                    if (i.Width > 0 && i.Height > 0) overlap += i.Width * i.Height;
                }
                foreach (var a in text)
                {
                    var i = RectF.Intersect(c, Inflate(a, 2));
                    if (i.Width > 0 && i.Height > 0) overlap += 5000 + 4 * i.Width * i.Height;
                }
                double score = overlap + 1.5 * (Math.Abs(c.Center.X - r.Center.X) + Math.Abs(c.Center.Y - r.Center.Y)) + rank * 400;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = new TooltipPlacementResult(c, side, anchor);
                }
            }
            rank++;
            if (soft.Count == 0 && text.Count == 0 && best is not null) return best;
        }
        return best;
    }

    /// <summary>Whether <paramref name="r"/> stays clear of every rectangle in <paramref name="avoid"/>.</summary>
    public static bool Clear(RectF r, IReadOnlyList<RectF> avoid)
    {
        ArgumentNullException.ThrowIfNull(avoid);
        foreach (var a in avoid)
            if (a.Width > 0 && a.Height > 0 && r.IntersectsWith(Inflate(a, 1))) return false;
        return true;
    }

    private static RectF Inflate(RectF r, float d) => new(r.X - d, r.Y - d, r.Width + 2 * d, r.Height + 2 * d);

    private static bool FitsMainAxis(RectF r, TooltipSide side, RectF b) => side switch
    {
        TooltipSide.Top or TooltipSide.Bottom => r.Top >= b.Top - 0.01f && r.Bottom <= b.Bottom + 0.01f,
        _ => r.Left >= b.Left - 0.01f && r.Right <= b.Right + 0.01f,
    };
}
