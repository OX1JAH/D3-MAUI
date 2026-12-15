// Part of the C# element tree (src/D3/Dom) — mirrors UI Events §3.1 UIEvent.
namespace D3Net;

/// <summary>A user-interface event (DOM <c>UIEvent</c>): the base of mouse, pointer, wheel, touch and keyboard events.</summary>
public class DomUIEvent : DomEvent
{
    /// <summary>Creates a UI event.</summary>
    public DomUIEvent(string type, DomEventInit? init = null) : base(type, init) { }

    internal DomUIEvent() { }

    /// <summary>The window the event was generated in (d3-drag and d3-zoom listen on <c>event.view</c>).</summary>
    public DomWindow? View { get; init; }

    /// <summary>Event-specific number, e.g. the click count for mouse events.</summary>
    public double Detail { get; init; }
}

/// <summary>
/// The coordinates shared by mouse/pointer events and touch points; <c>d3.pointer</c> reads exactly these.
/// </summary>
public interface IDomClientPoint
{
    /// <summary>Horizontal coordinate relative to the viewport.</summary>
    double ClientX { get; }
    /// <summary>Vertical coordinate relative to the viewport.</summary>
    double ClientY { get; }
    /// <summary>Horizontal coordinate relative to the document (client + scroll).</summary>
    double PageX { get; }
    /// <summary>Vertical coordinate relative to the document (client + scroll).</summary>
    double PageY { get; }
}
