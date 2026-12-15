using System.Diagnostics;

namespace D3Net.Maui;

/// <summary>Keyboard modifiers held during an input event.</summary>
[Flags]
public enum KeyModifiers
{
    /// <summary>No modifier.</summary>
    None = 0,
    /// <summary>Shift.</summary>
    Shift = 1,
    /// <summary>Control.</summary>
    Ctrl = 2,
    /// <summary>Alt / Option.</summary>
    Alt = 4,
    /// <summary>Meta / Command.</summary>
    Meta = 8,
}

/// <summary>
/// Turns platform input into the DOM events d3-selection, d3-drag, d3-zoom and d3-brush listen to, dispatched into
/// the element tree at the element under the pointer (found with <see cref="HitTest"/>), exactly as the
/// Drag/Zoom/Brush port reports prescribe:
/// <list type="bullet">
/// <item>mouse: <c>pointerdown</c>+<c>mousedown</c> on the hit element, <c>pointermove</c>+<c>mousemove</c>,
/// <c>pointerup</c>+<c>mouseup</c>, then <c>click</c> on the nearest common ancestor of the press and release
/// targets, and <c>dblclick</c> for a second click in time and place; every event bubbles, is cancelable and has
/// <c>View</c> = the document's window, client coordinates = view coordinates, <c>Button</c>/<c>Buttons</c> and
/// modifier flags;</item>
/// <item>hover: <c>mouseover</c>/<c>mouseout</c> (bubbling) and <c>mouseenter</c>/<c>mouseleave</c> (per ancestor,
/// not bubbling), with pointer twins;</item>
/// <item>wheel: <c>wheel</c> with <c>DeltaX/DeltaY/DeltaMode</c>; a trackpad pinch is sent like browsers do, as a
/// <c>wheel</c> with <c>CtrlKey</c> (see <see cref="Pinch"/>);</item>
/// <item>touch: <c>touchstart</c>/<c>touchmove</c>/<c>touchend</c>/<c>touchcancel</c> sent to the element where each
/// touch began, with <c>Touches</c> (all current), <c>TargetTouches</c> and <c>ChangedTouches</c>;</item>
/// <item>keys: <c>keydown</c>/<c>keyup</c> with <c>KeyCode</c> (d3-brush reads Shift 16, Alt 18, Space 32).</item>
/// </list>
/// Every method returns whether a listener called <c>preventDefault()</c>, so the host can skip its own default
/// action (e.g. scrolling). This class has no MAUI dependency; <see cref="D3View"/> feeds it from MAUI events.
/// </summary>
public sealed class DomInputRouter
{
    private readonly Dictionary<long, ActiveTouch> _touches = [];
    private readonly List<long> _touchOrder = [];
    private DomElement? _hover;
    private DomElement? _pressTarget;
    private int _buttons;
    private double _lastClickTime = double.NegativeInfinity, _lastClickX, _lastClickY;
    private int _clickCount;
    private int _pressDetail = 1;
    private DomElement? _lastClickTarget;
    private readonly Stopwatch _clock = Stopwatch.StartNew();

    /// <summary>Creates a router for <paramref name="document"/> that finds targets with <paramref name="hitTest"/>
    /// (typically <see cref="RenderLayout.ElementFromPoint"/>).</summary>
    public DomInputRouter(DomDocument document, Func<double, double, DomElement?> hitTest)
    {
        Document = document ?? throw new ArgumentNullException(nameof(document));
        HitTest = hitTest ?? throw new ArgumentNullException(nameof(hitTest));
        Clock = () => _clock.Elapsed.TotalMilliseconds;
    }

    /// <summary>The document events are dispatched into.</summary>
    public DomDocument Document { get; }

    /// <summary>Finds the element at a view point (null: dispatch to the window).</summary>
    public Func<double, double, DomElement?> HitTest { get; set; }

    /// <summary>The modifier keys currently held (set by the platform layer before each call).</summary>
    public KeyModifiers Modifiers { get; set; }

    /// <summary>Maximum time between clicks of a double click, in ms (default 500).</summary>
    public double DoubleClickTime { get; set; } = 500;

    /// <summary>Maximum distance between clicks of a double click (default 5).</summary>
    public double DoubleClickDistance { get; set; } = 5;

    /// <summary>The time source for double-click detection, in ms (tests replace it).</summary>
    public Func<double> Clock { get; set; }

    /// <summary>The element currently under the hovering pointer.</summary>
    public DomElement? HoverTarget => _hover;

    /// <summary>The number of active touches.</summary>
    public int ActiveTouchCount => _touches.Count;

    private DomWindow? Window => Document.DefaultView;

    // ---------------------------------------------------------------------------------------------------------
    // Mouse
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>A mouse (or pen) button press at view point (<paramref name="x"/>, <paramref name="y"/>);
    /// <paramref name="button"/>: 0 primary, 1 middle, 2 secondary.</summary>
    public bool MouseDown(double x, double y, int button = 0)
    {
        var target = Target(x, y);
        UpdateHover(target, x, y);
        _buttons |= ButtonMask(button);
        _pressTarget = target as DomElement;
        // UI Events: mousedown/mouseup carry the click count this press would make.
        bool repeat = Clock() - _lastClickTime <= DoubleClickTime
            && Math.Abs(x - _lastClickX) <= DoubleClickDistance && Math.Abs(y - _lastClickY) <= DoubleClickDistance;
        _pressDetail = repeat ? _clickCount + 1 : 1;
        bool prevented = Dispatch(target, Pointer("pointerdown", x, y, button, "mouse"));
        prevented |= Dispatch(target, Mouse("mousedown", x, y, button, detail: _pressDetail));
        return Report(PointerInputKind.MouseDown, x, y, prevented);
    }

    /// <summary>The mouse moved (pressed or not).</summary>
    public bool MouseMove(double x, double y)
    {
        var target = Target(x, y);
        UpdateHover(target, x, y);
        bool prevented = Dispatch(target, Pointer("pointermove", x, y, -1, "mouse"));
        prevented |= Dispatch(target, Mouse("mousemove", x, y, 0));
        return Report(PointerInputKind.MouseMove, x, y, prevented);
    }

    /// <summary>A mouse button release; also sends <c>click</c> and, for a second click, <c>dblclick</c>.</summary>
    public bool MouseUp(double x, double y, int button = 0)
    {
        var target = Target(x, y);
        UpdateHover(target, x, y);
        _buttons &= ~ButtonMask(button);
        bool prevented = Dispatch(target, Pointer("pointerup", x, y, button, "mouse"));
        prevented |= Dispatch(target, Mouse("mouseup", x, y, button, detail: _pressDetail));
        var press = _pressTarget;
        _pressTarget = null;
        if (button != 0 || press is null) return Report(PointerInputKind.MouseUp, x, y, prevented);
        DomEventTarget clickTarget = CommonAncestor(press, target as DomElement) ?? (DomEventTarget?)Window ?? Document;
        double now = Clock();
        bool sameSpot = Math.Abs(x - _lastClickX) <= DoubleClickDistance && Math.Abs(y - _lastClickY) <= DoubleClickDistance;
        _clickCount = now - _lastClickTime <= DoubleClickTime && sameSpot && ReferenceEquals(clickTarget, _lastClickTarget) ? _clickCount + 1 : 1;
        _lastClickTime = now;
        _lastClickX = x;
        _lastClickY = y;
        _lastClickTarget = clickTarget as DomElement;
        prevented |= Dispatch(clickTarget, Mouse("click", x, y, 0, detail: _clickCount));
        if (_clickCount == 2) prevented |= Dispatch(clickTarget, Mouse("dblclick", x, y, 0, detail: 2));
        return Report(PointerInputKind.MouseUp, x, y, prevented);
    }

    /// <summary>The pointer hovers (no button pressed): moves the hover target and sends <c>mousemove</c>.</summary>
    public bool Hover(double x, double y) => MouseMove(x, y);

    /// <summary>The pointer left the view: <c>mouseout</c>/<c>mouseleave</c> for the hovered chain.</summary>
    public void HoverExit(double x = double.NaN, double y = double.NaN)
    {
        UpdateHover(null, x, y);
        Report(PointerInputKind.Exit, x, y, false);
    }

    /// <summary>
    /// A scroll wheel or trackpad scroll: <c>wheel</c> with <paramref name="deltaX"/>/<paramref name="deltaY"/> in
    /// <paramref name="deltaMode"/> units (0 pixels, 1 lines, 2 pages); positive <paramref name="deltaY"/> scrolls down.
    /// </summary>
    public bool Wheel(double x, double y, double deltaX, double deltaY, int deltaMode = 0, bool? ctrlKey = null)
    {
        var target = Target(x, y);
        var evt = new DomWheelEvent("wheel", new DomEventInit { Bubbles = true, Cancelable = true })
        {
            View = Window, ClientX = x, ClientY = y, ScreenX = x, ScreenY = y, DeltaX = deltaX, DeltaY = deltaY, DeltaMode = deltaMode,
            Buttons = _buttons, CtrlKey = ctrlKey ?? Modifiers.HasFlag(KeyModifiers.Ctrl), ShiftKey = Modifiers.HasFlag(KeyModifiers.Shift),
            AltKey = Modifiers.HasFlag(KeyModifiers.Alt), MetaKey = Modifiers.HasFlag(KeyModifiers.Meta),
        };
        return Report(PointerInputKind.Wheel, x, y, Dispatch(target, evt));
    }

    /// <summary>
    /// A trackpad pinch by <paramref name="scale"/> (ratio since the previous call) around (<paramref name="x"/>,
    /// <paramref name="y"/>), sent as browsers do: a <c>wheel</c> with <c>CtrlKey</c> whose pixel <c>DeltaY</c> makes
    /// d3-zoom's default <c>wheelDelta</c> (−deltaY × 0.002 × 10) scale by exactly <paramref name="scale"/>.
    /// </summary>
    public bool Pinch(double x, double y, double scale)
    {
        if (!(scale > 0) || scale == 1) return false;
        double deltaY = -Math.Log2(scale) / 0.02;
        return Wheel(x, y, 0, deltaY, 0, ctrlKey: true);
    }

    // ---------------------------------------------------------------------------------------------------------
    // Touch
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>A finger touched down. <paramref name="id"/> must stay the same for that finger until it lifts.</summary>
    public bool TouchStart(long id, double x, double y)
    {
        var target = Target(x, y);
        var touch = new ActiveTouch(id, target, x, y);
        _touches[id] = touch;
        if (!_touchOrder.Contains(id)) _touchOrder.Add(id);
        bool prevented = Dispatch(target, Pointer("pointerdown", x, y, 0, "touch", id));
        prevented |= DispatchTouch("touchstart", [touch]);
        return Report(PointerInputKind.TouchStart, x, y, prevented);
    }

    /// <summary>One finger moved.</summary>
    public bool TouchMove(long id, double x, double y) => TouchMove([(id, x, y)]);

    /// <summary>Fingers moved (one <c>touchmove</c> per touch target, listing every changed touch).</summary>
    public bool TouchMove(IReadOnlyList<(long Id, double X, double Y)> moves)
    {
        ArgumentNullException.ThrowIfNull(moves);
        var changed = new List<ActiveTouch>();
        bool prevented = false;
        foreach (var (id, x, y) in moves)
        {
            if (!_touches.TryGetValue(id, out var t) || (t.X == x && t.Y == y)) continue;
            t.X = x;
            t.Y = y;
            changed.Add(t);
            prevented |= Dispatch(t.Target, Pointer("pointermove", x, y, -1, "touch", id));
        }
        if (changed.Count == 0) return prevented;
        prevented |= DispatchTouch("touchmove", changed);
        return Report(PointerInputKind.TouchMove, changed[0].X, changed[0].Y, prevented);
    }

    /// <summary>A finger lifted.</summary>
    public bool TouchEnd(long id, double x, double y) => EndTouch(id, x, y, "touchend", "pointerup");

    /// <summary>The system cancelled a touch.</summary>
    public bool TouchCancel(long id) =>
        _touches.TryGetValue(id, out var t) && EndTouch(id, t.X, t.Y, "touchcancel", "pointercancel");

    /// <summary>Cancels every active touch (e.g. the view lost its window).</summary>
    public void CancelAllTouches()
    {
        foreach (var id in _touchOrder.ToArray()) TouchCancel(id);
    }

    private bool EndTouch(long id, double x, double y, string type, string pointerType)
    {
        if (!_touches.TryGetValue(id, out var t)) return false;
        t.X = x;
        t.Y = y;
        bool prevented = Dispatch(t.Target, Pointer(pointerType, x, y, 0, "touch", id));
        _touches.Remove(id);
        _touchOrder.Remove(id);
        prevented |= DispatchTouch(type, [t]);
        return Report(type == "touchend" ? PointerInputKind.TouchEnd : PointerInputKind.TouchCancel, x, y, prevented);
    }

    private bool DispatchTouch(string type, List<ActiveTouch> changed)
    {
        bool prevented = false;
        foreach (var group in changed.GroupBy(t => t.Target))
        {
            var target = group.Key;
            var all = _touchOrder.Select(i => _touches[i]).ToList();
            var evt = new DomTouchEvent(type, new DomEventInit { Bubbles = true, Cancelable = type != "touchcancel" })
            {
                View = Window,
                Touches = new DomTouchList(all.Select(ToDom)),
                TargetTouches = new DomTouchList(all.Where(t => ReferenceEquals(t.Target, target)).Select(ToDom)),
                ChangedTouches = new DomTouchList(group.Select(ToDom)),
                CtrlKey = Modifiers.HasFlag(KeyModifiers.Ctrl), ShiftKey = Modifiers.HasFlag(KeyModifiers.Shift),
                AltKey = Modifiers.HasFlag(KeyModifiers.Alt), MetaKey = Modifiers.HasFlag(KeyModifiers.Meta),
            };
            prevented |= Dispatch(target, evt);
        }
        return prevented;
    }

    private static DomTouch ToDom(ActiveTouch t) => new()
    {
        Identifier = t.Id, Target = t.Target, ClientX = t.X, ClientY = t.Y, ScreenX = t.X, ScreenY = t.Y,
    };

    // ---------------------------------------------------------------------------------------------------------
    // Keys
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>A key went down (<paramref name="keyCode"/>: 16 Shift, 17 Ctrl, 18 Alt, 32 Space, 91 Meta…).</summary>
    public bool KeyDown(string key, int keyCode) => Key("keydown", key, keyCode);

    /// <summary>A key went up.</summary>
    public bool KeyUp(string key, int keyCode) => Key("keyup", key, keyCode);

    /// <summary>
    /// Updates <see cref="Modifiers"/> and sends <c>keydown</c>/<c>keyup</c> for each modifier that changed (what
    /// d3-brush listens to during a gesture). Platform layers that only observe modifier flags call this.
    /// </summary>
    public void SetModifiers(KeyModifiers modifiers)
    {
        var old = Modifiers;
        if (old == modifiers) return;
        foreach (var (flag, key, code) in new[] { (KeyModifiers.Shift, "Shift", 16), (KeyModifiers.Ctrl, "Control", 17), (KeyModifiers.Alt, "Alt", 18), (KeyModifiers.Meta, "Meta", 91) })
        {
            bool was = old.HasFlag(flag), now = modifiers.HasFlag(flag);
            if (was == now) continue;
            // The event's modifier flags describe the state after the change, as in browsers.
            Modifiers = now ? Modifiers | flag : Modifiers & ~flag;
            Key(now ? "keydown" : "keyup", key, code);
        }
        Modifiers = modifiers;
    }

    private bool Key(string type, string key, int keyCode)
    {
        DomEventTarget target = (DomEventTarget?)_pressTarget ?? _hover ?? (DomEventTarget?)Window ?? Document;
        var evt = new DomKeyboardEvent(type, new DomEventInit { Bubbles = true, Cancelable = true })
        {
            View = Window, Key = key, KeyCode = keyCode,
            CtrlKey = Modifiers.HasFlag(KeyModifiers.Ctrl), ShiftKey = Modifiers.HasFlag(KeyModifiers.Shift),
            AltKey = Modifiers.HasFlag(KeyModifiers.Alt), MetaKey = Modifiers.HasFlag(KeyModifiers.Meta),
        };
        return Dispatch(target, evt);
    }

    // ---------------------------------------------------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------------------------------------------------

    /// <summary>Raised after each pointer, touch or wheel input has been dispatched (with whether a listener called
    /// <c>preventDefault()</c>, which is how d3-drag, d3-zoom and d3-brush mark a gesture in progress). Overlays such
    /// as tooltips use it to follow the pointer without listening inside the element tree.</summary>
    public event EventHandler<PointerInputEventArgs>? InputProcessed;

    private bool Report(PointerInputKind kind, double x, double y, bool prevented)
    {
        InputProcessed?.Invoke(this, new PointerInputEventArgs(kind, x, y, prevented, _buttons, _touches.Count));
        return prevented;
    }

    private DomEventTarget Target(double x, double y) =>
        (DomEventTarget?)HitTest(x, y) ?? (DomEventTarget?)Window ?? Document;

    private bool Dispatch(DomEventTarget target, DomEvent evt)
    {
        // Listeners may use D3's global document (d3.select("body"), d3.create): make it this router's document.
        using var scope = DomDocument.UseGlobal(Document);
        target.DispatchEvent(evt);
        return evt.DefaultPrevented;
    }

    private static int ButtonMask(int button) => button switch { 0 => 1, 1 => 4, 2 => 2, 3 => 8, 4 => 16, _ => 0 };

    private DomMouseEvent Mouse(string type, double x, double y, int button, bool bubbles = true, bool cancelable = true,
        DomEventTarget? related = null, int detail = 0) =>
        new(type, new DomEventInit { Bubbles = bubbles, Cancelable = cancelable })
        {
            View = Window, ClientX = x, ClientY = y, ScreenX = x, ScreenY = y, Button = button, Buttons = _buttons,
            CtrlKey = Modifiers.HasFlag(KeyModifiers.Ctrl), ShiftKey = Modifiers.HasFlag(KeyModifiers.Shift),
            AltKey = Modifiers.HasFlag(KeyModifiers.Alt), MetaKey = Modifiers.HasFlag(KeyModifiers.Meta),
            RelatedTarget = related, Detail = detail,
        };

    private DomPointerEvent Pointer(string type, double x, double y, int button, string pointerType, long id = 1,
        bool bubbles = true, bool cancelable = true, DomEventTarget? related = null) =>
        new(type, new DomEventInit { Bubbles = bubbles, Cancelable = cancelable })
        {
            View = Window, ClientX = x, ClientY = y, ScreenX = x, ScreenY = y, Button = button, Buttons = _buttons,
            PointerId = (int)id, PointerType = pointerType, IsPrimary = pointerType == "mouse" || _touchOrder.Count == 0 || _touchOrder[0] == id,
            CtrlKey = Modifiers.HasFlag(KeyModifiers.Ctrl), ShiftKey = Modifiers.HasFlag(KeyModifiers.Shift),
            AltKey = Modifiers.HasFlag(KeyModifiers.Alt), MetaKey = Modifiers.HasFlag(KeyModifiers.Meta),
            RelatedTarget = related, Pressure = _buttons != 0 ? 0.5 : 0,
        };

    private void UpdateHover(DomEventTarget? target, double x, double y)
    {
        var next = target as DomElement;
        var prev = _hover;
        if (ReferenceEquals(prev, next)) return;
        _hover = next;
        var common = CommonAncestor(prev, next);
        if (prev != null && prev.IsConnected)
        {
            Dispatch(prev, Pointer("pointerout", x, y, -1, "mouse", related: next));
            Dispatch(prev, Mouse("mouseout", x, y, 0, related: next));
            for (DomElement? e = prev; e != null && !ReferenceEquals(e, common); e = e.ParentElement)
            {
                Dispatch(e, Pointer("pointerleave", x, y, -1, "mouse", bubbles: false, cancelable: false, related: next));
                Dispatch(e, Mouse("mouseleave", x, y, 0, bubbles: false, cancelable: false, related: next));
            }
        }
        if (next != null)
        {
            Dispatch(next, Pointer("pointerover", x, y, -1, "mouse", related: prev));
            Dispatch(next, Mouse("mouseover", x, y, 0, related: prev));
            var chain = new List<DomElement>();
            for (DomElement? e = next; e != null && !ReferenceEquals(e, common); e = e.ParentElement) chain.Add(e);
            for (int i = chain.Count - 1; i >= 0; i--)
            {
                Dispatch(chain[i], Pointer("pointerenter", x, y, -1, "mouse", bubbles: false, cancelable: false, related: prev));
                Dispatch(chain[i], Mouse("mouseenter", x, y, 0, bubbles: false, cancelable: false, related: prev));
            }
        }
    }

    private static DomElement? CommonAncestor(DomElement? a, DomElement? b)
    {
        if (a is null || b is null) return null;
        for (DomElement? e = a; e != null; e = e.ParentElement)
            if (e.Contains(b)) return e;
        return null;
    }

    private sealed class ActiveTouch(long id, DomEventTarget target, double x, double y)
    {
        public long Id { get; } = id;
        public DomEventTarget Target { get; } = target;
        public double X { get; set; } = x;
        public double Y { get; set; } = y;
    }
}

/// <summary>What kind of input <see cref="DomInputRouter.InputProcessed"/> reports.</summary>
public enum PointerInputKind
{
    /// <summary>A mouse button went down.</summary>
    MouseDown,
    /// <summary>The mouse moved or hovered.</summary>
    MouseMove,
    /// <summary>A mouse button went up.</summary>
    MouseUp,
    /// <summary>The hovering pointer left the view.</summary>
    Exit,
    /// <summary>A wheel, trackpad scroll or pinch.</summary>
    Wheel,
    /// <summary>A finger touched down.</summary>
    TouchStart,
    /// <summary>Fingers moved.</summary>
    TouchMove,
    /// <summary>A finger lifted.</summary>
    TouchEnd,
    /// <summary>The system cancelled a touch.</summary>
    TouchCancel,
}

/// <summary>One input processed by <see cref="DomInputRouter"/>.</summary>
public sealed class PointerInputEventArgs(PointerInputKind kind, double x, double y, bool prevented, int buttons, int activeTouches) : EventArgs
{
    /// <summary>The input kind.</summary>
    public PointerInputKind Kind { get; } = kind;
    /// <summary>View x.</summary>
    public double X { get; } = x;
    /// <summary>View y.</summary>
    public double Y { get; } = y;
    /// <summary>Whether a listener called <c>preventDefault()</c> (a d3 gesture is handling it).</summary>
    public bool Prevented { get; } = prevented;
    /// <summary>The mouse buttons held after the input (bit mask, 1 = primary).</summary>
    public int Buttons { get; } = buttons;
    /// <summary>The number of fingers down after the input.</summary>
    public int ActiveTouches { get; } = activeTouches;
}
