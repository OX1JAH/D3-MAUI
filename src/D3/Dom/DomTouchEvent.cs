// Part of the C# element tree (src/D3/Dom) — mirrors Touch Events §4 Touch, §5 TouchList, §6 TouchEvent.
using System.Collections;

namespace D3Net;

/// <summary>One touch point (DOM <c>Touch</c>).</summary>
public sealed class DomTouch : IDomClientPoint
{
    private double? _pageX, _pageY;

    /// <summary>Unique id of the touch point for the duration of the contact.</summary>
    public double Identifier { get; init; }
    /// <summary>The element the touch started on.</summary>
    public DomEventTarget? Target { get; init; }
    /// <summary>Horizontal coordinate relative to the screen.</summary>
    public double ScreenX { get; init; }
    /// <summary>Vertical coordinate relative to the screen.</summary>
    public double ScreenY { get; init; }
    /// <summary>Horizontal coordinate relative to the viewport.</summary>
    public double ClientX { get; init; }
    /// <summary>Vertical coordinate relative to the viewport.</summary>
    public double ClientY { get; init; }
    /// <summary>Horizontal coordinate relative to the document (defaults to <see cref="ClientX"/>).</summary>
    public double PageX { get => _pageX ?? ClientX; init => _pageX = value; }
    /// <summary>Vertical coordinate relative to the document (defaults to <see cref="ClientY"/>).</summary>
    public double PageY { get => _pageY ?? ClientY; init => _pageY = value; }
    /// <summary>Contact ellipse radius along X.</summary>
    public double RadiusX { get; init; }
    /// <summary>Contact ellipse radius along Y.</summary>
    public double RadiusY { get; init; }
    /// <summary>Contact ellipse rotation in degrees.</summary>
    public double RotationAngle { get; init; }
    /// <summary>Pressure in [0, 1].</summary>
    public double Force { get; init; }
}

/// <summary>An ordered, read-only list of touch points (DOM <c>TouchList</c>).</summary>
public sealed class DomTouchList : IReadOnlyList<DomTouch>
{
    private readonly DomTouch[] _items;

    /// <summary>Creates a list of the given touches.</summary>
    public DomTouchList(params IEnumerable<DomTouch> touches) => _items = touches.ToArray();

    /// <summary>The number of touches (JS <c>length</c>).</summary>
    public int Length => _items.Length;

    /// <inheritdoc/>
    public int Count => _items.Length;

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.IndexerName("ItemAt")]

    public DomTouch this[int index] => _items[index];

    /// <summary>The touch at <paramref name="index"/>, or null when out of range (DOM <c>item()</c>).</summary>
    public DomTouch? Item(int index) => index >= 0 && index < _items.Length ? _items[index] : null;

    /// <summary>The touch with the given identifier, or null.</summary>
    public DomTouch? IdentifiedTouch(double identifier) => _items.FirstOrDefault(t => t.Identifier == identifier);

    /// <inheritdoc/>
    public IEnumerator<DomTouch> GetEnumerator() => ((IEnumerable<DomTouch>)_items).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => _items.GetEnumerator();
}

/// <summary>A touch event (DOM <c>TouchEvent</c>); d3-drag/d3-zoom read <see cref="Touches"/> and <see cref="ChangedTouches"/>.</summary>
public class DomTouchEvent : DomUIEvent
{
    /// <summary>Creates a touch event.</summary>
    public DomTouchEvent(string type, DomEventInit? init = null) : base(type, init) { }

    internal DomTouchEvent() { }

    /// <summary>All current touch points.</summary>
    public DomTouchList Touches { get; init; } = new();
    /// <summary>The touch points on the target element.</summary>
    public DomTouchList TargetTouches { get; init; } = new();
    /// <summary>The touch points that changed in this event.</summary>
    public DomTouchList ChangedTouches { get; init; } = new();
    /// <summary>Whether Control was down.</summary>
    public bool CtrlKey { get; init; }
    /// <summary>Whether Shift was down.</summary>
    public bool ShiftKey { get; init; }
    /// <summary>Whether Alt was down.</summary>
    public bool AltKey { get; init; }
    /// <summary>Whether Meta was down.</summary>
    public bool MetaKey { get; init; }
}

/// <summary>A keyboard event (DOM <c>KeyboardEvent</c>); d3-brush reads <see cref="KeyCode"/> and the modifiers.</summary>
public class DomKeyboardEvent : DomUIEvent
{
    /// <summary>Creates a keyboard event.</summary>
    public DomKeyboardEvent(string type, DomEventInit? init = null) : base(type, init) { }

    internal DomKeyboardEvent() { }

    /// <summary>The key value, e.g. <c>"Shift"</c>, <c>"a"</c>, <c>" "</c>.</summary>
    public string Key { get; init; } = "";
    /// <summary>The physical key, e.g. <c>"ShiftLeft"</c>, <c>"KeyA"</c>, <c>"Space"</c>.</summary>
    public string Code { get; init; } = "";
    /// <summary>Legacy numeric key code (16 Shift, 17 Control, 18 Alt, 32 Space…).</summary>
    public int KeyCode { get; init; }
    /// <summary>Legacy alias of <see cref="KeyCode"/>.</summary>
    public int Which => KeyCode;
    /// <summary>Location of the key on the keyboard (0 standard, 1 left, 2 right, 3 numpad).</summary>
    public int Location { get; init; }
    /// <summary>Whether the key is auto-repeating.</summary>
    public bool Repeat { get; init; }
    /// <summary>Whether Control was down.</summary>
    public bool CtrlKey { get; init; }
    /// <summary>Whether Shift was down.</summary>
    public bool ShiftKey { get; init; }
    /// <summary>Whether Alt was down.</summary>
    public bool AltKey { get; init; }
    /// <summary>Whether Meta was down.</summary>
    public bool MetaKey { get; init; }
}
