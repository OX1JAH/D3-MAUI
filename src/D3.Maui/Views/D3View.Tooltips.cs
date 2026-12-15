using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

// Tooltips for D3View: element mode (hit testing + bound datum + per-element providers) and nearest-point mode
// (TooltipTargets), drawn by the view above the scene.
public partial class D3View
{
    /// <summary>Whether tooltips show (default true).</summary>
    public static readonly BindableProperty IsTooltipEnabledProperty = TooltipProperties.IsTooltipEnabled;
    /// <summary>How the pointer finds what to describe (default <see cref="TooltipMode.Element"/>).</summary>
    public static readonly BindableProperty TooltipModeProperty = TooltipProperties.Mode;
    /// <summary>Where the panel goes (default <see cref="TooltipPlacement.Auto"/>).</summary>
    public static readonly BindableProperty TooltipPlacementProperty = TooltipProperties.Placement;
    /// <summary>Guide lines through the hovered point (default <see cref="TooltipCrosshair.Auto"/>).</summary>
    public static readonly BindableProperty TooltipCrosshairProperty = TooltipProperties.Crosshair;
    /// <summary>Largest pointer distance for <see cref="TooltipMode.Nearest"/> (default 48).</summary>
    public static readonly BindableProperty TooltipMaxDistanceProperty = TooltipProperties.MaxDistance;
    /// <summary>Whether an anchored panel has a caret (default true).</summary>
    public static readonly BindableProperty ShowTooltipCaretProperty = TooltipProperties.ShowCaret;
    /// <summary>A custom panel template (null: <see cref="D3Net.Maui.TooltipTemplate.Default"/>).</summary>
    public static readonly BindableProperty TooltipTemplateProperty = TooltipProperties.Template;
    /// <summary>Tooltip font size (default 12).</summary>
    public static readonly BindableProperty TooltipFontSizeProperty = TooltipProperties.FontSize;
    /// <summary>Tooltip corner radius (default 6).</summary>
    public static readonly BindableProperty TooltipCornerRadiusProperty = TooltipProperties.CornerRadius;
    /// <summary>How long a touch tooltip stays after the finger lifts, in ms (default 1600).</summary>
    public static readonly BindableProperty TouchTooltipDurationProperty = TooltipProperties.TouchDuration;
    /// <summary>Tooltip panel colour (<c>--tooltip-bg</c>; null: from the theme).</summary>
    public static readonly BindableProperty TooltipBackgroundProperty = ChartTokens.ColorProperty<D3View>(nameof(TooltipBackground), ChartTokens.TooltipBackground);
    /// <summary>Tooltip text colour (<c>--tooltip-ink</c>).</summary>
    public static readonly BindableProperty TooltipInkProperty = ChartTokens.ColorProperty<D3View>(nameof(TooltipInk), ChartTokens.TooltipInk);
    /// <summary>Tooltip border colour (<c>--tooltip-border</c>).</summary>
    public static readonly BindableProperty TooltipBorderProperty = ChartTokens.ColorProperty<D3View>(nameof(TooltipBorder), ChartTokens.TooltipBorder);
    /// <summary>A class added to the hovered mark (the element owning the tooltip) and removed when it is left;
    /// style it with <c>Renderer.StyleSheet.Add(".hover", "stroke: var(--ink)")</c>. Null (default): none.</summary>
    public static readonly BindableProperty HoverClassProperty = BindableProperty.Create(nameof(HoverClass), typeof(string), typeof(D3View), null,
        propertyChanged: static (b, o, n) => ((D3View)b).OnHoverClassChanged(o as string, n as string));

    private TooltipPresenter _tooltip = null!;
    private string? _a11yHint;
    private bool _hintSet;

    TooltipPresenter ITooltipHost.TooltipPresenter => _tooltip;

    /// <inheritdoc cref="IsTooltipEnabledProperty"/>
    public bool IsTooltipEnabled { get => (bool)GetValue(IsTooltipEnabledProperty); set => SetValue(IsTooltipEnabledProperty, value); }
    /// <inheritdoc cref="TooltipModeProperty"/>
    public TooltipMode TooltipMode { get => (TooltipMode)GetValue(TooltipModeProperty); set => SetValue(TooltipModeProperty, value); }
    /// <inheritdoc cref="TooltipPlacementProperty"/>
    public TooltipPlacement TooltipPlacement { get => (TooltipPlacement)GetValue(TooltipPlacementProperty); set => SetValue(TooltipPlacementProperty, value); }
    /// <inheritdoc cref="TooltipCrosshairProperty"/>
    public TooltipCrosshair TooltipCrosshair { get => (TooltipCrosshair)GetValue(TooltipCrosshairProperty); set => SetValue(TooltipCrosshairProperty, value); }
    /// <inheritdoc cref="TooltipMaxDistanceProperty"/>
    public double TooltipMaxDistance { get => (double)GetValue(TooltipMaxDistanceProperty); set => SetValue(TooltipMaxDistanceProperty, value); }
    /// <inheritdoc cref="ShowTooltipCaretProperty"/>
    public bool ShowTooltipCaret { get => (bool)GetValue(ShowTooltipCaretProperty); set => SetValue(ShowTooltipCaretProperty, value); }
    /// <inheritdoc cref="TooltipTemplateProperty"/>
    public ITooltipTemplate? TooltipTemplate { get => (ITooltipTemplate?)GetValue(TooltipTemplateProperty); set => SetValue(TooltipTemplateProperty, value); }
    /// <inheritdoc cref="TooltipFontSizeProperty"/>
    public double TooltipFontSize { get => (double)GetValue(TooltipFontSizeProperty); set => SetValue(TooltipFontSizeProperty, value); }
    /// <inheritdoc cref="TooltipCornerRadiusProperty"/>
    public double TooltipCornerRadius { get => (double)GetValue(TooltipCornerRadiusProperty); set => SetValue(TooltipCornerRadiusProperty, value); }
    /// <inheritdoc cref="TouchTooltipDurationProperty"/>
    public double TouchTooltipDuration { get => (double)GetValue(TouchTooltipDurationProperty); set => SetValue(TouchTooltipDurationProperty, value); }
    /// <inheritdoc cref="TooltipBackgroundProperty"/>
    public Color? TooltipBackground { get => (Color?)GetValue(TooltipBackgroundProperty); set => SetValue(TooltipBackgroundProperty, value); }
    /// <inheritdoc cref="TooltipInkProperty"/>
    public Color? TooltipInk { get => (Color?)GetValue(TooltipInkProperty); set => SetValue(TooltipInkProperty, value); }
    /// <inheritdoc cref="TooltipBorderProperty"/>
    public Color? TooltipBorder { get => (Color?)GetValue(TooltipBorderProperty); set => SetValue(TooltipBorderProperty, value); }
    /// <inheritdoc cref="HoverClassProperty"/>
    public string? HoverClass { get => (string?)GetValue(HoverClassProperty); set => SetValue(HoverClassProperty, value); }

    /// <summary>The tooltip state (current hit, pointer, gesture flag; <c>ShowAt</c>/<c>Hide</c>).</summary>
    public TooltipController Tooltip => _tooltip.Controller;

    /// <summary>Points for <see cref="TooltipMode.Nearest"/> / <see cref="TooltipMode.NearestX"/> (chart hosts clear
    /// them before each render).</summary>
    public TooltipTargets TooltipTargets => _tooltip.Targets;

    /// <summary>The panel rectangle of the last painted tooltip (null when none was drawn).</summary>
    public RectF? TooltipPanel => _tooltip.LastPanel;

    /// <summary>The plot area: crosshair rules span it and nearest-point lookups are limited to it (the viewport
    /// here; chart hosts exclude titles and the legend).</summary>
    public virtual RectF PlotBounds => _bounds;

    /// <summary>Raised when a tooltip appears (or moves to another datum).</summary>
    public event EventHandler<TooltipEventArgs>? TooltipShown;

    /// <summary>Raised when the tooltip disappears.</summary>
    public event EventHandler<TooltipEventArgs>? TooltipHidden;

    /// <summary>Raised when the hovered mark changes (element mode).</summary>
    public event EventHandler<HoveredChangedEventArgs>? HoveredChanged;

    /// <summary>The tooltip for <paramref name="element"/> with datum <paramref name="datum"/>; the default calls
    /// the provider set with <c>selection.Tooltip(…)</c>. The view walks up from the element under the pointer and
    /// uses the first non-null result.</summary>
    public virtual TooltipContent? GetTooltip(DomElement element, object? datum)
    {
        ArgumentNullException.ThrowIfNull(element);
        return TooltipSelectionExtensions.GetTooltipProvider(element)?.Invoke(element, datum);
    }

    /// <summary>Nearest-point lookup (<see cref="TooltipMode.Nearest"/> / <see cref="TooltipMode.NearestX"/>); the
    /// default searches <see cref="TooltipTargets"/> (d3-quadtree / d3.bisector) inside <see cref="PlotBounds"/>.</summary>
    protected virtual TooltipHit? FindTooltip(PointF position) => _tooltip.FromTargets(position, PlotBounds);

    /// <summary>Draws the panel; override for a custom look (or set <see cref="TooltipTemplate"/>).</summary>
    protected virtual void DrawTooltip(ICanvas canvas, TooltipContent content, RectF panel, TooltipPlacementResult? placement, TooltipStyle style)
    {
        (TooltipTemplate ?? D3Net.Maui.TooltipTemplate.Default).Draw(canvas, content, panel, style, CanvasText.MeasurerFor(canvas), placement);
    }

    /// <summary>Paints above the scene; the default draws the tooltip overlay.</summary>
    protected virtual void PaintOverlay(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _tooltip.Paint(canvas, bounds, PlotBounds, Tokens, Renderer.Fonts, DrawTooltip);
    }

    private void InitTooltips()
    {
        _tooltip = new TooltipPresenter(ResolveTooltip);
        TooltipProperties.Apply(this, _tooltip);
        var c = _tooltip.Controller;
        c.Invalidated += (_, _) => RequestRedraw();
        c.Shown += (_, e) =>
        {
            UpdateAccessibility(e);
            TooltipShown?.Invoke(this, e);
        };
        c.Hidden += (_, e) =>
        {
            UpdateAccessibility(null);
            TooltipHidden?.Invoke(this, e);
        };
        c.HoveredChanged += (_, e) =>
        {
            if (HoverClass is { Length: > 0 } cls)
            {
                e.Previous?.ClassList.Remove(cls);
                e.Current?.ClassList.Add(cls);
            }
            HoveredChanged?.Invoke(this, e);
        };
        Input.InputProcessed += (_, e) => c.Process(e);
    }

    void ITooltipHost.OnTooltipSettingsChanged()
    {
        TooltipProperties.Apply(this, _tooltip);
        _tooltip.Controller.Refresh();
        RequestRedraw();
    }

    private void OnHoverClassChanged(string? oldClass, string? newClass)
    {
        if (_tooltip?.Controller.Current?.Element is not { } e) return;
        if (!string.IsNullOrEmpty(oldClass)) e.ClassList.Remove(oldClass);
        if (!string.IsNullOrEmpty(newClass)) e.ClassList.Add(newClass);
    }

    private TooltipHit? ResolveTooltip(PointF p, TooltipTrigger trigger)
    {
        var mode = _tooltip.Mode;
        if (mode != TooltipMode.Element && FindTooltip(p) is { } near) return near;
        if (mode == TooltipMode.NearestX) return null;
        using var _ = DomDocument.UseGlobal(Document);
        var hit = trigger == TooltipTrigger.Hover && Input.HoverTarget is { } h ? h : HitTest(p.X, p.Y);
        for (var e = hit; e is not null && !ReferenceEquals(e, SvgElement.ParentElement); e = e.ParentElement)
        {
            if (GetTooltip(e, e.HasDatum ? e.Datum : null) is not { } content) continue;
            content.Datum ??= e.HasDatum ? e.Datum : null;
            PointF? anchor = null;
            var r = Renderer.Layout.GetBoundingClientRect(e);
            if (_tooltip.Placement == TooltipPlacement.Anchor) anchor = new PointF((float)(r.X + r.Width / 2), (float)r.Y);
            // The hovered mark: the panel is placed beside it, never over it.
            IReadOnlyList<RectF> avoid = r.Width > 0 || r.Height > 0 ? [new RectF((float)r.X, (float)r.Y, (float)r.Width, (float)r.Height)] : [];
            return new TooltipHit(content) { Key = e, Element = e, Anchor = anchor, Avoid = avoid };
        }
        return null;
    }

    private void UpdateAccessibility(TooltipEventArgs? shown)
    {
        if (shown is null)
        {
            if (_hintSet) SemanticProperties.SetHint(this, _a11yHint);
            _hintSet = false;
            return;
        }
        if (!_hintSet) _a11yHint = SemanticProperties.GetHint(this);
        _hintSet = true;
        string text = shown.Content.ToText();
        SemanticProperties.SetHint(this, text);
        if (shown.Trigger is TooltipTrigger.Press or TooltipTrigger.Touch) TooltipAccessibility.Announce(text);
    }
}

/// <summary>Screen-reader announcements for tooltips opened by a tap (hover tooltips only update the hint).</summary>
internal static class TooltipAccessibility
{
    public static void Announce(string text)
    {
#if IOS || MACCATALYST || ANDROID || WINDOWS
        if (!string.IsNullOrEmpty(text)) SemanticScreenReader.Default.Announce(text);
#else
        _ = text;
#endif
    }
}
