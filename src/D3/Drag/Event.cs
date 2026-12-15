// Port of d3-drag/src/event.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// The event passed to drag listeners and to the subject accessor (JS <c>DragEvent</c>). All fields are read-only,
/// as in JS (<c>Object.defineProperties</c> without <c>writable</c>). It wraps the DOM event that caused it
/// (<see cref="SourceEvent"/>), so <c>D3.Pointer(dragEvent)</c> works (<see cref="IHasSourceEvent"/>).
/// </summary>
public sealed class DragEvent : IHasSourceEvent
{
    private readonly Dispatch _;

    internal DragEvent(string type, DomEvent sourceEvent, object? subject, DragBehavior target, object identifier,
        int active, double x, double y, double dx, double dy, Dispatch dispatch)
    {
        Type = type;
        SourceEvent = sourceEvent;
        Subject = subject;
        Target = target;
        Identifier = identifier;
        Active = active;
        X = x;
        Y = y;
        Dx = dx;
        Dy = dy;
        _ = dispatch;
    }

    /// <summary>The event type: <c>"beforestart"</c> (subject accessor only), <c>"start"</c>, <c>"drag"</c> or <c>"end"</c>.</summary>
    public string Type { get; }

    /// <summary>The underlying input event (mousedown/mousemove/mouseup or touchstart/touchmove/touchend/touchcancel).</summary>
    public DomEvent SourceEvent { get; }

    object? IHasSourceEvent.SourceEvent => SourceEvent;

    /// <summary>The drag subject (see <see cref="DragBehavior.Subject()"/>); null (JS undefined) for <c>"beforestart"</c>.</summary>
    public object? Subject { get; }

    /// <summary>The drag behavior that emitted the event.</summary>
    public DragBehavior Target { get; }

    /// <summary>The gesture identifier: the string <c>"mouse"</c>, or the touch's identifier (a <see cref="double"/>).</summary>
    public object Identifier { get; }

    /// <summary>The number of currently active drag gestures (on start and end, not including this one).</summary>
    public int Active { get; }

    /// <summary>The new x-coordinate of the subject (the pointer position in the container, offset by the subject).</summary>
    public double X { get; }

    /// <summary>The new y-coordinate of the subject.</summary>
    public double Y { get; }

    /// <summary>The change in x-coordinate since the previous drag event.</summary>
    public double Dx { get; }

    /// <summary>The change in y-coordinate since the previous drag event.</summary>
    public double Dy { get; }

    /// <summary>
    /// The listener registered for <paramref name="typenames"/> on this gesture's copy of the listeners (as originally
    /// passed), or null (event.on(typenames)).
    /// </summary>
    public Delegate? On(string typenames) => DragListeners.Get(_, typenames);

    /// <summary>
    /// Adds, replaces or (with null) removes a listener for the current gesture only (event.on(typenames, listener)):
    /// the behavior's listeners were copied when the gesture started. Returns this event.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public DragEvent On(string typenames, DragListener? listener) => OnCore(typenames, listener);

    /// <summary>event.on(typenames, (event, d) =&gt; …): a listener for the current gesture only.</summary>
    public DragEvent On(string typenames, Action<DragEvent, object?> listener) => OnCore(typenames, listener);

    /// <summary>event.on(typenames, event =&gt; …): a listener for the current gesture only.</summary>
    public DragEvent On(string typenames, Action<DragEvent> listener) => OnCore(typenames, listener);

    private DragEvent OnCore(string typenames, Delegate? listener)
    {
        _.On(typenames, DragListeners.Wrap(listener));
        return this;
    }
}
