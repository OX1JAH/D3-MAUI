// Port of d3-selection/src/sourceEvent.js
namespace D3Net;

/// <summary>
/// An event object that wraps the native event that caused it (JS duck type "has <c>.sourceEvent</c>"): d3-drag's
/// DragEvent, d3-zoom's ZoomEvent and d3-brush's BrushEvent implement it so <see cref="D3.Pointer(object)"/> can
/// unwrap them to the underlying <see cref="DomEvent"/>.
/// </summary>
public interface IHasSourceEvent
{
    /// <summary>The underlying event (a <see cref="DomEvent"/> or another <see cref="IHasSourceEvent"/>), or null.</summary>
    object? SourceEvent { get; }
}

/// <summary>d3-selection's <c>sourceEvent(event)</c> (internal).</summary>
internal static class SelectionSourceEvent
{
    public static object SourceEvent(object @event)
    {
        object? sourceEvent;
        while ((sourceEvent = (@event as IHasSourceEvent)?.SourceEvent) != null) @event = sourceEvent;
        return @event;
    }
}
