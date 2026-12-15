// Port of d3-selection/src/pointers.js
using System.Collections;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The coordinates of every pointer of <paramref name="events"/> relative to the event's current target
    /// (d3.pointers): for a touch event, one [x, y] per touch in <c>touches</c>; for another event, a single entry;
    /// for a collection of touches/events, one entry each.
    /// </summary>
    public static List<double[]> Pointers(object events) => SelectionPointers.Pointers(events, hasNode: false, null);

    /// <summary>As <see cref="Pointers(object)"/>, relative to <paramref name="node"/>.</summary>
    public static List<double[]> Pointers(object events, DomEventTarget? node) => SelectionPointers.Pointers(events, hasNode: true, node);
}

/// <summary>The body of d3.pointers (internal).</summary>
internal static class SelectionPointers
{
    public static List<double[]> Pointers(object events, bool hasNode, DomEventTarget? node)
    {
        if (events is DomEvent { Target: not null } or DomTouch { Target: not null } or IHasSourceEvent) // i.e., instanceof Event, not TouchList or iterable
        {
            events = SelectionSourceEvent.SourceEvent(events);
            if (!hasNode) { node = (events as DomEvent)?.CurrentTarget; hasNode = true; }
            events = (events as DomTouchEvent)?.Touches ?? (object)new[] { events };
        }
        var result = new List<double[]>();
        if (events is IEnumerable list) // JS Array.from(events, …); a non-iterable without length gives []
            foreach (var e in list) result.Add(SelectionPointer.Pointer(e!, hasNode, node));
        return result;
    }
}
