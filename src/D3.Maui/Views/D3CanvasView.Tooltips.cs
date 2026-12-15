using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

// Tooltips for direct-drawing views: nearest-point mode over TooltipTargets (registered while drawing), input from
// GraphicsView's hover and interaction events.
public partial class D3CanvasView
{
    /// <summary>Whether tooltips show (default true).</summary>
    public static readonly BindableProperty IsTooltipEnabledProperty = TooltipProperties.IsTooltipEnabled;
    /// <summary>How the pointer finds a target; <see cref="TooltipMode.Element"/> means <see cref="TooltipMode.Nearest"/>
    /// here (there are no elements).</summary>
    public static readonly BindableProperty TooltipModeProperty = TooltipProperties.Mode;
    /// <summary>Where the panel goes.</summary>
    public static readonly BindableProperty TooltipPlacementProperty = TooltipProperties.Placement;
    /// <summary>Guide lines through the hovered point.</summary>
    public static readonly BindableProperty TooltipCrosshairProperty = TooltipProperties.Crosshair;
    /// <summary>Largest pointer distance for nearest-point lookups (default 48).</summary>
    public static readonly BindableProperty TooltipMaxDistanceProperty = TooltipProperties.MaxDistance;
    /// <summary>Whether an anchored panel has a caret.</summary>
    public static readonly BindableProperty ShowTooltipCaretProperty = TooltipProperties.ShowCaret;
    /// <summary>A custom panel template.</summary>
    public static readonly BindableProperty TooltipTemplateProperty = TooltipProperties.Template;
    /// <summary>Tooltip font size.</summary>
    public static readonly BindableProperty TooltipFontSizeProperty = TooltipProperties.FontSize;
    /// <summary>Tooltip corner radius.</summary>
    public static readonly BindableProperty TooltipCornerRadiusProperty = TooltipProperties.CornerRadius;
    /// <summary>How long a touch tooltip stays after the finger lifts, in ms.</summary>
    public static readonly BindableProperty TouchTooltipDurationProperty = TooltipProperties.TouchDuration;
    /// <summary>Tooltip panel colour (<c>--tooltip-bg</c>).</summary>
    public static readonly BindableProperty TooltipBackgroundProperty = ChartTokens.ColorProperty<D3CanvasView>(nameof(TooltipBackground), ChartTokens.TooltipBackground);
    /// <summary>Tooltip text colour (<c>--tooltip-ink</c>).</summary>
    public static readonly BindableProperty TooltipInkProperty = ChartTokens.ColorProperty<D3CanvasView>(nameof(TooltipInk), ChartTokens.TooltipInk);
    /// <summary>Tooltip border colour (<c>--tooltip-border</c>).</summary>
    public static readonly BindableProperty TooltipBorderProperty = ChartTokens.ColorProperty<D3CanvasView>(nameof(TooltipBorder), ChartTokens.TooltipBorder);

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

    /// <summary>The tooltip state (current hit, pointer; <c>ShowAt</c>/<c>Hide</c>/<c>Process</c>).</summary>
    public TooltipController Tooltip => _tooltip.Controller;

    /// <summary>Points the tooltip snaps to; register them in <see cref="Draw"/> (chart hosts clear them first).</summary>
    public TooltipTargets TooltipTargets => _tooltip.Targets;

    /// <summary>The panel rectangle of the last painted tooltip.</summary>
    public RectF? TooltipPanel => _tooltip.LastPanel;

    /// <summary>The plot area (crosshairs span it; lookups are limited to it).</summary>
    public virtual RectF PlotBounds => new(0, 0, (float)Math.Max(0, Width), (float)Math.Max(0, Height));

    /// <summary>Raised when a tooltip appears (or moves to another datum).</summary>
    public event EventHandler<TooltipEventArgs>? TooltipShown;

    /// <summary>Raised when the tooltip disappears.</summary>
    public event EventHandler<TooltipEventArgs>? TooltipHidden;

    /// <summary>Nearest-point lookup; the default searches <see cref="TooltipTargets"/> inside <see cref="PlotBounds"/>.</summary>
    protected virtual TooltipHit? FindTooltip(PointF position) => _tooltip.FromTargets(position, PlotBounds);

    /// <summary>Draws the panel; override for a custom look (or set <see cref="TooltipTemplate"/>).</summary>
    protected virtual void DrawTooltip(ICanvas canvas, TooltipContent content, RectF panel, TooltipPlacementResult? placement, TooltipStyle style)
    {
        (TooltipTemplate ?? D3Net.Maui.TooltipTemplate.Default).Draw(canvas, content, panel, style, CanvasText.MeasurerFor(canvas), placement);
    }

    /// <summary>Paints above the content; the default draws the tooltip overlay.</summary>
    protected virtual void PaintOverlay(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        _tooltip.Paint(canvas, bounds, PlotBounds, Tokens, Fonts, DrawTooltip);
    }

    private void InitTooltips()
    {
        _tooltip = new TooltipPresenter((p, _) => FindTooltip(p));
        TooltipProperties.Apply(this, _tooltip);
        _tooltip.Mode = TooltipMode.Nearest;
        var c = _tooltip.Controller;
        c.Invalidated += (_, _) => RequestOverlayRedraw();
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
        StartHoverInteraction += (_, e) => Feed(PointerInputKind.MouseMove, e, 0);
        MoveHoverInteraction += (_, e) => Feed(PointerInputKind.MouseMove, e, 0);
        EndHoverInteraction += (_, _) => c.Process(new PointerInputEventArgs(PointerInputKind.Exit, double.NaN, double.NaN, false, 0, 0));
#if MACCATALYST
        StartInteraction += (_, e) => Feed(PointerInputKind.MouseDown, e, 1);
        DragInteraction += (_, e) => Feed(PointerInputKind.MouseMove, e, 1);
        EndInteraction += (_, e) => Feed(PointerInputKind.MouseUp, e, 0);
        CancelInteraction += (_, _) => c.Process(new PointerInputEventArgs(PointerInputKind.Exit, double.NaN, double.NaN, false, 0, 0));
#else
        StartInteraction += (_, e) => Feed(PointerInputKind.TouchStart, e, 0, Math.Max(1, e.Touches.Length));
        DragInteraction += (_, e) => Feed(PointerInputKind.TouchMove, e, 0, Math.Max(1, e.Touches.Length));
        EndInteraction += (_, e) => Feed(PointerInputKind.TouchEnd, e, 0, 0);
        CancelInteraction += (_, _) => c.Process(new PointerInputEventArgs(PointerInputKind.TouchCancel, double.NaN, double.NaN, false, 0, 0));
#endif
    }

    private void Feed(PointerInputKind kind, TouchEventArgs e, int buttons, int touches = 0)
    {
        var p = e.Touches.Length > 0 ? e.Touches[0] : _tooltip.Controller.PointerPosition;
        _tooltip.Controller.Process(new PointerInputEventArgs(kind, p.X, p.Y, false, buttons, touches));
    }

    void ITooltipHost.OnTooltipSettingsChanged()
    {
        TooltipProperties.Apply(this, _tooltip);
        if (_tooltip.Mode == TooltipMode.Element) _tooltip.Mode = TooltipMode.Nearest;
        _tooltip.Controller.Refresh();
        RequestOverlayRedraw();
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
