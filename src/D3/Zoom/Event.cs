// Port of d3-zoom/src/event.js
namespace D3Net;

/// <summary>
/// The event passed to zoom listeners (JS <c>ZoomEvent</c>). All fields are read-only, as in JS
/// (<c>Object.defineProperties</c> without <c>writable</c>). It wraps the input event that caused it
/// (<see cref="SourceEvent"/>), so <c>D3.Pointer(zoomEvent)</c> works (<see cref="IHasSourceEvent"/>).
/// </summary>
public sealed class ZoomEvent : IHasSourceEvent
{
    // JS `_`: the behavior's listeners (non-enumerable, unused by d3-zoom itself).
    internal readonly Dispatch? _;

    internal ZoomEvent(string type, object? sourceEvent, ZoomBehavior target, ZoomTransform transform, Dispatch? dispatch)
    {
        Type = type;
        SourceEvent = sourceEvent;
        Target = target;
        Transform = transform;
        _ = dispatch;
    }

    /// <summary>The event type: <c>"start"</c>, <c>"zoom"</c> or <c>"end"</c>.</summary>
    public string Type { get; }

    /// <summary>
    /// The input event that caused the zoom (wheel, mouse, touch or dblclick event), the event passed to
    /// <see cref="ZoomBehavior.Transform(ISelectionSource, object?, object?, object?)"/> and friends, or null (programmatic zoom).
    /// </summary>
    public object? SourceEvent { get; }

    /// <summary>The zoom behavior that emitted the event.</summary>
    public ZoomBehavior Target { get; }

    /// <summary>The current zoom transform of the element.</summary>
    public ZoomTransform Transform { get; }
}
