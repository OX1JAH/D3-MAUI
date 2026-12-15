// Part of the C# element tree (src/D3/Dom) — mirrors UI Events §3.4 MouseEvent (+ CSSOM View pageX/offsetX).
namespace D3Net;

/// <summary>
/// A mouse event (DOM <c>MouseEvent</c>). All coordinate and modifier fields are init-settable so input layers and
/// tests can create events directly: <c>new DomMouseEvent("mousedown") { ClientX = 10, ClientY = 20, Bubbles = true }</c>.
/// </summary>
public class DomMouseEvent : DomUIEvent, IDomClientPoint
{
    private double? _pageX, _pageY;

    /// <summary>Creates a mouse event.</summary>
    public DomMouseEvent(string type, DomEventInit? init = null) : base(type, init) { }

    internal DomMouseEvent() { }

    /// <summary>Horizontal coordinate relative to the screen.</summary>
    public double ScreenX { get; init; }
    /// <summary>Vertical coordinate relative to the screen.</summary>
    public double ScreenY { get; init; }
    /// <summary>Horizontal coordinate relative to the viewport.</summary>
    public double ClientX { get; init; }
    /// <summary>Vertical coordinate relative to the viewport.</summary>
    public double ClientY { get; init; }

    /// <summary>Horizontal coordinate relative to the document; defaults to <see cref="ClientX"/> plus the view's scroll offset.</summary>
    public double PageX { get => _pageX ?? ClientX + (View?.ScrollX ?? 0); init => _pageX = value; }
    /// <summary>Vertical coordinate relative to the document; defaults to <see cref="ClientY"/> plus the view's scroll offset.</summary>
    public double PageY { get => _pageY ?? ClientY + (View?.ScrollY ?? 0); init => _pageY = value; }

    /// <summary>Alias of <see cref="ClientX"/>.</summary>
    public double X => ClientX;
    /// <summary>Alias of <see cref="ClientY"/>.</summary>
    public double Y => ClientY;

    /// <summary>Horizontal coordinate relative to the target's padding edge (supplied by the input layer).</summary>
    public double OffsetX { get; init; }
    /// <summary>Vertical coordinate relative to the target's padding edge (supplied by the input layer).</summary>
    public double OffsetY { get; init; }
    /// <summary>Horizontal movement since the previous move event.</summary>
    public double MovementX { get; init; }
    /// <summary>Vertical movement since the previous move event.</summary>
    public double MovementY { get; init; }

    /// <summary>The button that changed state: 0 main, 1 auxiliary (wheel), 2 secondary, 3 back, 4 forward.</summary>
    public int Button { get; init; }
    /// <summary>Bit mask of the buttons currently pressed (1 main, 2 secondary, 4 auxiliary…).</summary>
    public int Buttons { get; init; }

    /// <summary>Whether Control was down.</summary>
    public bool CtrlKey { get; init; }
    /// <summary>Whether Shift was down.</summary>
    public bool ShiftKey { get; init; }
    /// <summary>Whether Alt (Option) was down.</summary>
    public bool AltKey { get; init; }
    /// <summary>Whether Meta (Command) was down.</summary>
    public bool MetaKey { get; init; }

    /// <summary>The secondary target (e.g. the element left for <c>mouseover</c>).</summary>
    public DomEventTarget? RelatedTarget { get; init; }

    /// <summary>Whether the named modifier (<c>"Control"</c>, <c>"Shift"</c>, <c>"Alt"</c>, <c>"Meta"</c>) was down.</summary>
    public bool GetModifierState(string key) => key switch
    {
        "Control" => CtrlKey,
        "Shift" => ShiftKey,
        "Alt" => AltKey,
        "Meta" => MetaKey,
        _ => false,
    };
}

/// <summary>A pointer event (DOM <c>PointerEvent</c>): a mouse event with pointer identity and contact geometry.</summary>
public class DomPointerEvent : DomMouseEvent
{
    /// <summary>Creates a pointer event.</summary>
    public DomPointerEvent(string type, DomEventInit? init = null) : base(type, init) { }

    /// <summary>Unique id of the pointer.</summary>
    public int PointerId { get; init; }
    /// <summary><c>"mouse"</c>, <c>"pen"</c> or <c>"touch"</c>.</summary>
    public string PointerType { get; init; } = "";
    /// <summary>Whether this is the primary pointer of its type.</summary>
    public bool IsPrimary { get; init; }
    /// <summary>Contact width in CSS pixels.</summary>
    public double Width { get; init; } = 1;
    /// <summary>Contact height in CSS pixels.</summary>
    public double Height { get; init; } = 1;
    /// <summary>Normalized pressure in [0, 1].</summary>
    public double Pressure { get; init; }
    /// <summary>Tangential pressure in [-1, 1].</summary>
    public double TangentialPressure { get; init; }
    /// <summary>Tilt in degrees along X.</summary>
    public double TiltX { get; init; }
    /// <summary>Tilt in degrees along Y.</summary>
    public double TiltY { get; init; }
    /// <summary>Clockwise rotation in degrees.</summary>
    public double Twist { get; init; }
}

/// <summary>A wheel event (DOM <c>WheelEvent</c>); d3-zoom reads <see cref="DeltaY"/> and <see cref="DeltaMode"/>.</summary>
public class DomWheelEvent : DomMouseEvent
{
    /// <summary><see cref="DeltaMode"/>: deltas are in pixels.</summary>
    public const int DOM_DELTA_PIXEL = 0;
    /// <summary><see cref="DeltaMode"/>: deltas are in lines.</summary>
    public const int DOM_DELTA_LINE = 1;
    /// <summary><see cref="DeltaMode"/>: deltas are in pages.</summary>
    public const int DOM_DELTA_PAGE = 2;

    /// <summary>Creates a wheel event.</summary>
    public DomWheelEvent(string type, DomEventInit? init = null) : base(type, init) { }

    /// <summary>Horizontal scroll amount.</summary>
    public double DeltaX { get; init; }
    /// <summary>Vertical scroll amount.</summary>
    public double DeltaY { get; init; }
    /// <summary>Z-axis scroll amount.</summary>
    public double DeltaZ { get; init; }
    /// <summary>Unit of the deltas: <see cref="DOM_DELTA_PIXEL"/>, <see cref="DOM_DELTA_LINE"/> or <see cref="DOM_DELTA_PAGE"/>.</summary>
    public int DeltaMode { get; init; }
}
