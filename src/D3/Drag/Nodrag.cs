// Port of d3-drag/src/nodrag.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Prevents native drag-and-drop and text selection on the specified <paramref name="view"/> (d3.dragDisable):
    /// a capturing, non-passive <c>dragstart.drag</c> listener on the window cancels native drags, and either a
    /// <c>selectstart.drag</c> listener (when the root element supports <c>onselectstart</c>) or the root's
    /// <c>-moz-user-select: none</c> style suppresses text selection. Used by drag, zoom and brush at gesture start.
    /// </summary>
    public static void DragDisable(DomWindow view) => DragNodrag.Nodrag(view);

    /// <summary>
    /// Re-enables native drag-and-drop and text selection on <paramref name="view"/> (d3.dragEnable), undoing
    /// <see cref="DragDisable"/>. When <paramref name="noclick"/> is true, the next click event on the window is
    /// also suppressed for one zero-delay timeout (through <see cref="DragTimeouts.Current"/>), which cancels the
    /// click that a browser emits after a drag gesture.
    /// </summary>
    public static void DragEnable(DomWindow view, bool noclick = false) => DragNodrag.Yesdrag(view, noclick);
}

/// <summary>The body of nodrag.js: <c>nodrag</c> (default export) and <c>yesdrag</c> (internal).</summary>
internal static class DragNodrag
{
    private const string NoselectProperty = "__noselect";

    public static void Nodrag(DomWindow view)
    {
        ArgumentNullException.ThrowIfNull(view);
        DomElement? root = view.Document.DocumentElement;
        Selection selection = D3.Select(view).On("dragstart.drag", DragNoevent.Noevent, DragNoevent.Nonpassivecapture);
        if (Root(root).HasProperty("onselectstart"))
        {
            selection.On("selectstart.drag", DragNoevent.Noevent, DragNoevent.Nonpassivecapture);
        }
        else
        {
            root!.SetProperty(NoselectProperty, root.Style["MozUserSelect"]);
            root.Style["MozUserSelect"] = "none";
        }
    }

    public static void Yesdrag(DomWindow view, bool noclick)
    {
        ArgumentNullException.ThrowIfNull(view);
        DomElement? root = view.Document.DocumentElement;
        Selection selection = D3.Select(view).On("dragstart.drag", (SelectionListener?)null);
        if (noclick)
        {
            selection.On("click.drag", DragNoevent.Noevent, DragNoevent.Nonpassivecapture);
            DragTimeouts.Current.SetTimeout(() => { selection.On("click.drag", (SelectionListener?)null); }, 0);
        }
        if (Root(root).HasProperty("onselectstart"))
        {
            selection.On("selectstart.drag", (SelectionListener?)null);
        }
        else
        {
            root!.Style["MozUserSelect"] = root.GetProperty(NoselectProperty) as string ?? "";
            root.DeleteProperty(NoselectProperty);
        }
    }

    // JS `"onselectstart" in root` throws a TypeError when the document has no root element.
    private static DomElement Root(DomElement? root) =>
        root ?? throw new InvalidOperationException("Cannot use 'in' operator to search for 'onselectstart' in null");
}
