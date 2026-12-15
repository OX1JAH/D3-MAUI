using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// The tooltip state machine shared by <see cref="D3View"/> and <see cref="D3CanvasView"/>. It turns pointer input
/// into "what is described now" (<see cref="Current"/>) through a resolver supplied by the view, and raises
/// <see cref="Invalidated"/> only when the overlay must be repainted. No element tree is touched and the chart is
/// never re-rendered here.
/// <list type="bullet">
/// <item>Mouse / trackpad: shows on hover, updates on move, hides when the pointer leaves the view or a press lands
/// on nothing.</item>
/// <item>Touch: shows on touch down and follows a scrubbing finger; hides <see cref="TouchHideDelay"/> ms after the
/// last finger lifts (through the d3 timeout host), or on a tap on nothing.</item>
/// <item>Gestures: a move that a listener default-prevented (how d3-drag, d3-zoom and d3-brush mark a gesture), a
/// pressed-button drag that is prevented, or a second finger, hides the tooltip until the gesture ends; afterwards
/// (and after every wheel/pinch zoom) the pointer is resolved again against the updated scene.</item>
/// </list>
/// </summary>
public sealed class TooltipController
{
    private readonly Func<PointF, TooltipTrigger, TooltipHit?> _resolve;
    private bool _enabled = true;
    private object? _hideTimer;
    private ITimeoutHost? _timerHost;
    private PointF _shownAt;

    /// <summary>Creates a controller that asks <paramref name="resolve"/> what is under a view point.</summary>
    public TooltipController(Func<PointF, TooltipTrigger, TooltipHit?> resolve) =>
        _resolve = resolve ?? throw new ArgumentNullException(nameof(resolve));

    /// <summary>Whether tooltips show (turning it off hides the current one).</summary>
    public bool IsEnabled
    {
        get => _enabled;
        set
        {
            _enabled = value;
            if (!value) Hide();
        }
    }

    /// <summary>What is described now (null: no tooltip).</summary>
    public TooltipHit? Current { get; private set; }

    /// <summary>The last pointer position in view coordinates.</summary>
    public PointF PointerPosition { get; private set; }

    /// <summary>Whether the pointer is over the view (hovering, pressed, or a finger down).</summary>
    public bool HasPointer { get; private set; }

    /// <summary>What made the current tooltip appear.</summary>
    public TooltipTrigger Trigger { get; private set; }

    /// <summary>Whether a drag, zoom or brush gesture is in progress (tooltips are suppressed).</summary>
    public bool GestureActive { get; private set; }

    /// <summary>How long a touch tooltip stays after the finger lifts, in ms (default 1600; 0 hides at once;
    /// infinity keeps it until a tap elsewhere).</summary>
    public double TouchHideDelay { get; set; } = 1600;

    /// <summary>Whether the panel moves with the pointer for a hit (then every move repaints the overlay); set by
    /// the view from its placement settings. Default: when the hit has no anchor.</summary>
    public Func<TooltipHit, bool> FollowsPointer { get; set; } = static h => h.Anchor is null;

    /// <summary>How many times the resolver ran (diagnostics and tests).</summary>
    public int ResolveCount { get; private set; }

    /// <summary>Raised when the overlay must be repainted.</summary>
    public event EventHandler? Invalidated;

    /// <summary>Raised when a tooltip appears or switches to another datum.</summary>
    public event EventHandler<TooltipEventArgs>? Shown;

    /// <summary>Raised when the tooltip disappears.</summary>
    public event EventHandler<TooltipEventArgs>? Hidden;

    /// <summary>Raised when the hovered element changes (element mode).</summary>
    public event EventHandler<HoveredChangedEventArgs>? HoveredChanged;

    /// <summary>Feeds one processed input (from <see cref="DomInputRouter.InputProcessed"/>, or synthesized by a view
    /// without an element tree).</summary>
    public void Process(PointerInputEventArgs input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var p = new PointF((float)input.X, (float)input.Y);
        bool finite = !double.IsNaN(input.X) && !double.IsNaN(input.Y);
        switch (input.Kind)
        {
            case PointerInputKind.MouseMove:
                PointerPosition = p;
                HasPointer = true;
                if (input.Buttons != 0)
                {
                    if (input.Prevented) BeginGesture();
                    else if (!GestureActive) Update(p, TooltipTrigger.Press);
                }
                else
                {
                    GestureActive = false;
                    Update(p, TooltipTrigger.Hover);
                }
                break;
            case PointerInputKind.MouseDown:
                PointerPosition = p;
                HasPointer = true;
                CancelHideTimer();
                Update(p, TooltipTrigger.Press);
                break;
            case PointerInputKind.MouseUp:
                PointerPosition = p;
                if (GestureActive)
                {
                    GestureActive = false;
                    Update(p, TooltipTrigger.Refresh);
                }
                break;
            case PointerInputKind.Exit:
                HasPointer = false;
                Hide();
                break;
            case PointerInputKind.Wheel:
                if (finite) PointerPosition = p;
                HasPointer = true;
                if (!GestureActive) Update(PointerPosition, TooltipTrigger.Refresh);
                break;
            case PointerInputKind.TouchStart:
                PointerPosition = p;
                HasPointer = true;
                CancelHideTimer();
                if (input.ActiveTouches > 1 || input.Prevented) BeginGesture();
                else Update(p, TooltipTrigger.Touch);
                break;
            case PointerInputKind.TouchMove:
                PointerPosition = p;
                if (input.Prevented || input.ActiveTouches > 1) BeginGesture();
                else if (!GestureActive) Update(p, TooltipTrigger.Touch);
                break;
            case PointerInputKind.TouchEnd:
            case PointerInputKind.TouchCancel:
                if (input.ActiveTouches > 0) break;
                HasPointer = false;
                GestureActive = false;
                if (Current is null) break;
                if (input.Kind == PointerInputKind.TouchCancel || TouchHideDelay <= 0) Hide();
                else ScheduleHide(TouchHideDelay);
                break;
        }
    }

    /// <summary>Resolves the pointer again (after zoom, a scene change or a setting change); hides when the pointer
    /// is not over the view.</summary>
    public void Refresh()
    {
        if (!HasPointer && Current is null) return;
        if (GestureActive) return;
        if (!HasPointer && Trigger != TooltipTrigger.Touch)
        {
            Hide();
            return;
        }
        Update(PointerPosition, TooltipTrigger.Refresh);
    }

    /// <summary>Shows the tooltip for <paramref name="position"/> now, as if the pointer were there (programmatic
    /// display, tests, keyboard navigation).</summary>
    public TooltipHit? ShowAt(PointF position, TooltipTrigger trigger = TooltipTrigger.Hover)
    {
        PointerPosition = position;
        HasPointer = true;
        GestureActive = false;
        Update(position, trigger);
        return Current;
    }

    /// <summary>Hides the tooltip.</summary>
    public void Hide()
    {
        CancelHideTimer();
        Set(null, PointerPosition, Trigger);
    }

    private void BeginGesture()
    {
        GestureActive = true;
        Hide();
    }

    private void Update(PointF p, TooltipTrigger trigger)
    {
        if (!_enabled)
        {
            Hide();
            return;
        }
        ResolveCount++;
        var hit = _resolve(p, trigger);
        Set(hit, p, trigger);
    }

    private void Set(TooltipHit? hit, PointF p, TooltipTrigger trigger)
    {
        var old = Current;
        if (old is null && hit is null) return;
        Current = hit;
        if (hit is not null) Trigger = trigger == TooltipTrigger.Refresh && old is not null ? Trigger : trigger;
        if (!ReferenceEquals(old?.Element, hit?.Element))
            HoveredChanged?.Invoke(this, new HoveredChangedEventArgs(old?.Element, hit?.Element, hit?.Content.Datum));
        if (hit is null)
        {
            Hidden?.Invoke(this, new TooltipEventArgs(old!.Content, old.Element, Trigger));
            Invalidated?.Invoke(this, EventArgs.Empty);
            return;
        }
        bool same = old is not null && Equals(old.Key ?? old.Content, hit.Key ?? hit.Content);
        if (!same)
        {
            _shownAt = p;
            Shown?.Invoke(this, new TooltipEventArgs(hit.Content, hit.Element, Trigger));
            Invalidated?.Invoke(this, EventArgs.Empty);
            return;
        }
        if (trigger == TooltipTrigger.Refresh || old!.Anchor != hit.Anchor || (FollowsPointer(hit) && p != _shownAt))
        {
            _shownAt = p;
            Invalidated?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ScheduleHide(double delay)
    {
        CancelHideTimer();
        if (double.IsPositiveInfinity(delay)) return;
        _timerHost = DragTimeouts.Default;
        _hideTimer = _timerHost.SetTimeout(() =>
        {
            _hideTimer = null;
            if (!HasPointer) Hide();
        }, delay);
    }

    private void CancelHideTimer()
    {
        if (_hideTimer is not null) _timerHost?.ClearTimeout(_hideTimer);
        _hideTimer = null;
    }
}
