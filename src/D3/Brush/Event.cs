// Port of d3-brush/src/event.js
namespace D3Net;

/// <summary>
/// The event passed to brush listeners (JS <c>BrushEvent</c>). All fields are read-only, as in JS
/// (<c>Object.defineProperties</c> without <c>writable</c>). It wraps the input event that caused it
/// (<see cref="SourceEvent"/>), so <c>D3.Pointer(brushEvent)</c> works (<see cref="IHasSourceEvent"/>).
/// </summary>
/// <typeparam name="TSelection">
/// The selection type of the brush: <c>double[]</c> <c>[x0, x1]</c> (or <c>[y0, y1]</c>) for
/// <see cref="D3.BrushX"/>/<see cref="D3.BrushY"/>, <c>double[][]</c> <c>[[x0, y0], [x1, y1]]</c> for
/// <see cref="D3.Brush"/>.
/// </typeparam>
public sealed class BrushEvent<TSelection> : IHasSourceEvent where TSelection : class
{
    private readonly Dispatch _;

    internal BrushEvent(string type, object? sourceEvent, BrushBehavior<TSelection> target, TSelection? selection, string? mode, Dispatch dispatch)
    {
        Type = type;
        SourceEvent = sourceEvent;
        Target = target;
        Selection = selection;
        Mode = mode;
        _ = dispatch;
    }

    /// <summary>The event type: <c>"start"</c>, <c>"brush"</c> or <c>"end"</c>.</summary>
    public string Type { get; }

    /// <summary>
    /// The underlying input event (mousedown/mousemove/mouseup, keydown/keyup, touchstart/touchmove/touchend/touchcancel),
    /// the event passed to <c>BrushBehavior.Move(selection, value, event)</c>, or null (JS
    /// undefined) for programmatic moves. For moves on a transition, JS passes the element's datum here (the first
    /// argument of the transition's start/end/interrupt listeners), and so does this port.
    /// </summary>
    public object? SourceEvent { get; }

    /// <summary>The brush behavior that emitted the event.</summary>
    public BrushBehavior<TSelection> Target { get; }

    /// <summary>
    /// The current brush selection: <c>[x0, x1]</c> / <c>[y0, y1]</c> (<c>double[]</c>) for one-dimensional brushes,
    /// <c>[[x0, y0], [x1, y1]]</c> (<c>double[][]</c>) for two-dimensional ones; null when the selection is empty.
    /// For a two-dimensional brush this is the brush state's own array (as in JS).
    /// </summary>
    public TSelection? Selection { get; }

    /// <summary>The input mode: <c>"drag"</c>, <c>"space"</c>, <c>"handle"</c> or <c>"center"</c>; null (JS undefined) for programmatic moves.</summary>
    public string? Mode { get; }

    internal Dispatch Dispatch => _;
}
