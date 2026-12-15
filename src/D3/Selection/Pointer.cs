// Port of d3-selection/src/pointer.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The coordinates [x, y] of <paramref name="event"/> relative to the event's current target (d3.pointer). The
    /// event may be a mouse/pointer event, a touch, or a D3 event wrapping one (<see cref="IHasSourceEvent"/>).
    /// </summary>
    public static double[] Pointer(object @event) => SelectionPointer.Pointer(@event, hasNode: false, null);

    /// <summary>
    /// The coordinates [x, y] of <paramref name="event"/> relative to <paramref name="node"/> (d3.pointer): for an SVG
    /// element through <c>getScreenCTM()</c>, for another element through <c>getBoundingClientRect()</c> and its
    /// client border; with a null node, the page coordinates.
    /// </summary>
    public static double[] Pointer(object @event, DomEventTarget? node) => SelectionPointer.Pointer(@event, hasNode: true, node);
}

/// <summary>The body of d3.pointer, with JS "node === undefined" made explicit (internal).</summary>
internal static class SelectionPointer
{
    public static double[] Pointer(object @event, bool hasNode, DomEventTarget? node)
    {
        @event = SelectionSourceEvent.SourceEvent(@event);
        if (!hasNode) node = (@event as DomEvent)?.CurrentTarget;
        var p = @event as IDomClientPoint;
        double clientX = p?.ClientX ?? double.NaN, clientY = p?.ClientY ?? double.NaN;
        if (node != null)
        {
            var svg = (node as DomSvgElement)?.OwnerSVGElement ?? node;
            if (svg is DomSvgSvgElement svgElement)
            {
                var point = svgElement.CreateSVGPoint();
                point.X = clientX; point.Y = clientY;
                point = point.MatrixTransform(((DomSvgElement)node).GetScreenCTM()!.Inverse());
                return [point.X, point.Y];
            }
            if (node is DomElement element)
            {
                var rect = element.GetBoundingClientRect();
                return [clientX - rect.Left - element.ClientLeft, clientY - rect.Top - element.ClientTop];
            }
        }
        return [p?.PageX ?? double.NaN, p?.PageY ?? double.NaN];
    }
}
