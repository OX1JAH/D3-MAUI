using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>Implemented by the views that show tooltips (<see cref="D3View"/>, <see cref="D3CanvasView"/>).</summary>
internal interface ITooltipHost
{
    TooltipPresenter TooltipPresenter { get; }

    void OnTooltipSettingsChanged();
}

/// <summary>The tooltip overlay of one view: settings, the controller and the drawing (rules, markers, panel).</summary>
internal sealed class TooltipPresenter
{
    public TooltipPresenter(Func<PointF, TooltipTrigger, TooltipHit?> resolve)
    {
        Controller = new TooltipController(resolve) { FollowsPointer = FollowsPointer };
    }

    public TooltipController Controller { get; }
    public TooltipTargets Targets { get; } = new();
    public TooltipMode Mode { get; set; } = TooltipMode.Element;
    public TooltipPlacement Placement { get; set; } = TooltipPlacement.Auto;
    public TooltipCrosshair Crosshair { get; set; } = TooltipCrosshair.Auto;
    public double MaxDistance { get; set; } = 48;
    public bool ShowCaret { get; set; } = true;
    public ITooltipTemplate? Template { get; set; }
    public float FontSize { get; set; } = 12;
    public float CornerRadius { get; set; } = 6;

    /// <summary>Below this view width the panel is compact (smaller type and padding), and shared tooltips with three
    /// rows or more dock to the top of the plot so the data under them stays visible.</summary>
    public float CompactWidth { get; set; } = 480;

    /// <summary>Paints the axis-aware part of hovers (crosshair, axis badges, scale marks); set by chart hosts.</summary>
    public ITooltipDecorator? Decorator { get; set; }

    /// <summary>Rectangles the last panel had to avoid (badges, hovered marks), for tests.</summary>
    public IReadOnlyList<RectF> LastAvoided { get; private set; } = [];

    /// <summary>The panel drawn by the last paint (null when none), for tests and hit checks.</summary>
    public RectF? LastPanel { get; private set; }

    /// <summary>The placement of the last panel.</summary>
    public TooltipPlacementResult? LastPlacement { get; private set; }

    /// <summary>How many overlays were painted with a visible tooltip.</summary>
    public int PaintCount { get; private set; }

    private bool FollowsPointer(TooltipHit hit) => hit.FollowPointer || Placement == TooltipPlacement.FollowPointer || (Placement == TooltipPlacement.Auto && hit.Anchor is null);

    /// <summary>The hit for a registered target (nearest modes).</summary>
    public TooltipHit? FromTargets(PointF p, RectF plot)
    {
        if (Targets.Count == 0) return null;
        var a = Targets.Area ?? plot;
        var area = new RectF(a.X - 8, a.Y - 8, a.Width + 16, a.Height + 16);
        if (!area.Contains(p)) return null;
        bool snapX = Mode == TooltipMode.NearestX;
        var t = snapX ? Targets.FindNearestX(p) : Targets.FindNearest(p, MaxDistance);
        if (t is null) return null;
        var anchor = new PointF((float)t.X, (float)t.Y);
        return new TooltipHit(t.Content)
        {
            Key = t,
            Anchor = Placement == TooltipPlacement.FollowPointer ? null : anchor,
            Markers = t.Markers ?? [new TooltipMarker(anchor)],
            SnappedX = snapX,
        };
    }

    /// <summary>Draws the overlay for the current hit.</summary>
    public void Paint(ICanvas canvas, RectF view, RectF plot, DesignTokens tokens, SvgFontRegistry fonts,
        Action<ICanvas, TooltipContent, RectF, TooltipPlacementResult?, TooltipStyle> drawPanel)
    {
        LastPanel = null;
        LastPlacement = null;
        if (Controller.Current is not { } hit) return;
        PaintCount++;
        var style = TooltipStyle.FromTokens(tokens, fonts, FontSize, CornerRadius);
        bool compact = view.Width < CompactWidth;
        if (compact)
        {
            style.FontSize = Math.Max(9.5f, FontSize - 1.5f);
            style.TitleFontSize = style.FontSize;
            style.PaddingX = 7;
            style.PaddingY = 5;
            style.SwatchSize = 7;
            style.MaxWidth = Math.Min(style.MaxWidth, 210);
        }
        var measurer = CanvasText.MeasurerFor(canvas);
        var template = Template ?? TooltipTemplate.Default;
        canvas.SaveState();
        try
        {
            var pointer = Controller.PointerPosition;
            var focus = hit.Anchor ?? pointer;
            plot = Targets.Area ?? plot;
            var deco = Decorator?.Decorate(canvas, hit, Crosshair, view);
            if (deco is not { DrewCrosshair: true })
            {
                var cross = Crosshair == TooltipCrosshair.Auto ? (hit.SnappedX ? TooltipCrosshair.Vertical : TooltipCrosshair.None) : Crosshair;
                canvas.StrokeColor = style.Rule;
                canvas.StrokeSize = 1;
                canvas.StrokeDashPattern = null;
                PaintTrace.Mark("crosshair-begin");
                if (cross is TooltipCrosshair.Vertical or TooltipCrosshair.Both) canvas.DrawLine(focus.X, plot.Top, focus.X, plot.Bottom);
                if (cross is TooltipCrosshair.Horizontal or TooltipCrosshair.Both) canvas.DrawLine(plot.Left, focus.Y, plot.Right, focus.Y);
                PaintTrace.Mark("crosshair-end");
            }

            var avoid = new List<RectF>(hit.Avoid);
            foreach (var m in hit.Markers)
            {
                var c = style.ResolveColor(m.Color) ?? style.Accent;
                canvas.FillColor = style.MarkerFill;
                canvas.FillCircle(m.Point.X, m.Point.Y, m.Radius);
                canvas.StrokeColor = c;
                canvas.StrokeSize = 2;
                canvas.DrawCircle(m.Point.X, m.Point.Y, m.Radius);
                avoid.Add(new RectF(m.Point.X - m.Radius - 2, m.Point.Y - m.Radius - 2, 2 * m.Radius + 4, 2 * m.Radius + 4));
            }

            var size = template.Measure(hit.Content, style, measurer);
            TooltipSide side;
            float gap;
            bool anchored;
            if (Placement != TooltipPlacement.FollowPointer && hit.Anchor is not null && hit.SnappedX)
            {
                (side, gap, anchored) = (TooltipSide.Right, 12, true);
            }
            else if (Placement != TooltipPlacement.FollowPointer && hit.Anchor is not null)
            {
                (side, gap, anchored) = (TooltipSide.Top, hit.Markers.Count > 0 ? 9 : 6, true);
            }
            else
            {
                (side, gap, anchored) = (TooltipSide.Top, Controller.Trigger == TooltipTrigger.Touch ? 32 : 14, false);
            }
            TooltipPlacementResult placed;
            var hitAvoid = new List<RectF>(hit.Avoid);
            if (deco is { } d) avoid.AddRange(d.Avoid);
            var dock = hit.Dock != TooltipDock.None ? hit.Dock
                : compact && hit.Hover is { Split: false } && hit.Content.Rows.Count >= 3 ? TooltipDock.Top : TooltipDock.None;
            if (dock != TooltipDock.None && Docked(dock, size, deco?.Container ?? plot, view, pointer, avoid, deco?.Text ?? []) is { } docked)
            {
                placed = docked;
                anchored = false;
            }
            else if (deco is not null || hitAvoid.Count > 0)
            {
                // Beside the hovered mark(s) (never over them, the badges or the axes), following the pointer.
                var focusRect = Union(hitAvoid.Count > 0 ? hitAvoid : avoid) ?? new RectF(focus.X, focus.Y, 0, 0);
                var follow = hit.FollowPointer || hit.Anchor is null ? pointer : focus;
                var inner = view.Width > 8 && view.Height > 8 ? new RectF(view.X + 4, view.Y + 4, view.Width - 8, view.Height - 8) : view;
                // Axis hovers stay inside the plot (off the axes); other hovers stay off the titles and legend when the
                // plot has room for the panel.
                var plotArea = RectF.Intersect(plot, inner);
                var container = deco?.Container is { } cr ? RectF.Intersect(cr, inner)
                    : plotArea.Width >= size.Width + 8 && plotArea.Height >= size.Height + 8 ? plotArea : inner;
                bool shared = hit.Hover is { Split: false };
                bool horizontalIndex = hit.Hover?.IndexAxis?.IsHorizontal != false;
                TooltipSide[] sides = shared && horizontalIndex
                    ? (pointer.X < container.Center.X ? [TooltipSide.Right, TooltipSide.Left, TooltipSide.Top, TooltipSide.Bottom] : [TooltipSide.Left, TooltipSide.Right, TooltipSide.Top, TooltipSide.Bottom])
                    : shared ? (pointer.Y < container.Center.Y ? [TooltipSide.Bottom, TooltipSide.Top, TooltipSide.Right, TooltipSide.Left] : [TooltipSide.Top, TooltipSide.Bottom, TooltipSide.Right, TooltipSide.Left])
                    : [TooltipSide.Top, TooltipSide.Right, TooltipSide.Left, TooltipSide.Bottom];
                float g = Controller.Trigger == TooltipTrigger.Touch && !shared ? 24 : 10;
                IReadOnlyList<RectF> soft = deco?.Soft ?? [];
                IReadOnlyList<RectF> text = deco?.Text ?? [];
                var result = TooltipLayout.PlaceAvoiding(size, follow, focusRect, container, avoid, soft, text, g, sides)
                    ?? TooltipLayout.PlaceAvoiding(size, follow, focusRect, inner, avoid, soft, text, g, sides)
                    // Last resort: the hovered mark is larger than the free space; keep clear of markers and badges.
                    ?? TooltipLayout.PlaceAvoiding(size, follow, new RectF(follow.X - 6, follow.Y - 6, 12, 12), inner, [.. avoid.Except(hitAvoid)], g, sides)
                    ?? TooltipLayout.Place(size, focus, view, side, gap);
                placed = result;
                anchored = anchored && !hit.FollowPointer && ShowCaret && placed.CaretFits(CornerRadius, style.CaretSize);
            }
            else
            {
                placed = TooltipLayout.Place(size, focus, view, side, gap);
            }
            LastAvoided = avoid;
            LastPanel = placed.Panel;
            LastPlacement = placed;
            if (!(ShowCaret && anchored)) style.CaretSize = 0;
            PaintTrace.Mark("panel", placed.Panel);
            drawPanel(canvas, hit.Content, placed.Panel, anchored && ShowCaret ? placed : null, style);
        }
        finally
        {
            canvas.RestoreState();
        }
    }

    public static Color? Css(string? value) => MauiColors.ParseCss(value);

    /// <summary>The docked panel: top of <paramref name="plot"/> in the corner away from the pointer (the other
    /// corner when that one covers a badge or a mark), or bottom centre; null when it does not fit clear.</summary>
    private static TooltipPlacementResult? Docked(TooltipDock dock, SizeF size, RectF plot, RectF view, PointF pointer, List<RectF> avoid, List<RectF> text)
    {
        var inner = view.Width > 8 && view.Height > 8 ? new RectF(view.X + 4, view.Y + 4, view.Width - 8, view.Height - 8) : view;
        var area = RectF.Intersect(plot, inner);
        if (area.Width < size.Width + 4 || area.Height < size.Height + 4) area = inner;
        if (area.Width < size.Width || area.Height < size.Height) return null;
        var candidates = new List<RectF>();
        if (dock == TooltipDock.Top)
        {
            var left = new RectF(area.Left + 4, area.Top + 4, size.Width, size.Height);
            var right = new RectF(area.Right - 4 - size.Width, area.Top + 4, size.Width, size.Height);
            candidates.AddRange(pointer.X < area.Center.X ? [right, left] : [left, right]);
        }
        else
        {
            candidates.Add(new RectF(area.Center.X - size.Width / 2, area.Bottom - 2 - size.Height, size.Width, size.Height));
        }
        // Corners clear of badges, marks and axis labels; of those, the one covering the least chart text.
        RectF? best = null;
        double least = double.MaxValue;
        foreach (var c in candidates)
        {
            var r = TooltipLayout.Clamp(c, inner);
            if (!TooltipLayout.Clear(r, avoid)) continue;
            double covered = text.Sum(t => { var i = RectF.Intersect(r, t); return i.Width > 0 && i.Height > 0 ? i.Width * i.Height : 0; });
            if (covered < least - 0.5) (best, least) = (r, covered);
        }
        return best is { } b ? new TooltipPlacementResult(b, dock == TooltipDock.Top ? TooltipSide.Bottom : TooltipSide.Top, pointer) : null;
    }

    private static RectF? Union(List<RectF> rects)
    {
        if (rects.Count == 0) return null;
        float l = rects.Min(r => r.Left), t = rects.Min(r => r.Top), r2 = rects.Max(r => r.Right), b = rects.Max(r => r.Bottom);
        return new RectF(l, t, r2 - l, b - t);
    }
}

/// <summary>The tooltip <see cref="BindableProperty"/> definitions shared by <see cref="D3View"/> and
/// <see cref="D3CanvasView"/> (each exposes them as its own static fields).</summary>
internal static class TooltipProperties
{
    private static void Changed(BindableObject b) => ((ITooltipHost)b).OnTooltipSettingsChanged();

    public static readonly BindableProperty IsTooltipEnabled = BindableProperty.Create("IsTooltipEnabled", typeof(bool), typeof(VisualElement), true,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty Mode = BindableProperty.Create("TooltipMode", typeof(TooltipMode), typeof(VisualElement), TooltipMode.Element,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty Placement = BindableProperty.Create("TooltipPlacement", typeof(TooltipPlacement), typeof(VisualElement), TooltipPlacement.Auto,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty Crosshair = BindableProperty.Create("TooltipCrosshair", typeof(TooltipCrosshair), typeof(VisualElement), TooltipCrosshair.Auto,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty MaxDistance = BindableProperty.Create("TooltipMaxDistance", typeof(double), typeof(VisualElement), 48.0,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty ShowCaret = BindableProperty.Create("ShowTooltipCaret", typeof(bool), typeof(VisualElement), true,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty Template = BindableProperty.Create("TooltipTemplate", typeof(ITooltipTemplate), typeof(VisualElement), null,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty FontSize = BindableProperty.Create("TooltipFontSize", typeof(double), typeof(VisualElement), 12.0,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty CornerRadius = BindableProperty.Create("TooltipCornerRadius", typeof(double), typeof(VisualElement), 6.0,
        propertyChanged: (b, _, _) => Changed(b));

    public static readonly BindableProperty TouchDuration = BindableProperty.Create("TouchTooltipDuration", typeof(double), typeof(VisualElement), 1600.0,
        propertyChanged: (b, _, _) => Changed(b));

    /// <summary>Copies the property values into the presenter.</summary>
    public static void Apply(BindableObject b, TooltipPresenter p)
    {
        p.Controller.IsEnabled = (bool)b.GetValue(IsTooltipEnabled);
        p.Mode = (TooltipMode)b.GetValue(Mode);
        p.Placement = (TooltipPlacement)b.GetValue(Placement);
        p.Crosshair = (TooltipCrosshair)b.GetValue(Crosshair);
        p.MaxDistance = (double)b.GetValue(MaxDistance);
        p.ShowCaret = (bool)b.GetValue(ShowCaret);
        p.Template = (ITooltipTemplate?)b.GetValue(Template);
        p.FontSize = (float)(double)b.GetValue(FontSize);
        p.CornerRadius = (float)(double)b.GetValue(CornerRadius);
        p.Controller.TouchHideDelay = (double)b.GetValue(TouchDuration);
    }
}
