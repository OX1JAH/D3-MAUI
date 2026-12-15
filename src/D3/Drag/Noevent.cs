// Port of d3-drag/src/noevent.js
namespace D3Net;

/// <summary>d3-drag's noevent.js: listener options and the event-cancelling helpers (internal).</summary>
internal static class DragNoevent
{
    // These are typically used in conjunction with noevent to ensure that we can
    // preventDefault on the event.

    /// <summary>JS <c>nonpassive = {passive: false}</c>.</summary>
    public static readonly DomEventListenerOptions Nonpassive = new() { Passive = false };

    /// <summary>JS <c>nonpassivecapture = {capture: true, passive: false}</c>.</summary>
    public static readonly DomEventListenerOptions Nonpassivecapture = new() { Capture = true, Passive = false };

    /// <summary>JS <c>nopropagation(event)</c>: <c>event.stopImmediatePropagation()</c>.</summary>
    public static void Nopropagation(DomEvent @event)
    {
        @event.StopImmediatePropagation();
    }

    /// <summary>JS <c>noevent(event)</c> (the default export): prevent the default action and stop propagation.</summary>
    public static void Noevent(DomEvent @event)
    {
        @event.PreventDefault();
        @event.StopImmediatePropagation();
    }
}
