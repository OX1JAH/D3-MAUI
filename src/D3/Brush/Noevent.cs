// Port of d3-brush/src/noevent.js
namespace D3Net;

/// <summary>d3-brush's noevent.js: the event-cancelling helpers (internal).</summary>
internal static class BrushNoevent
{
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
