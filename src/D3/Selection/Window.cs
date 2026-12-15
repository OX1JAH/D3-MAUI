// Port of d3-selection/src/window.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The window of <paramref name="node"/> (d3.window): a node's owner document's window, the window itself, or a
    /// document's window.
    /// </summary>
    public static DomWindow? Window(DomEventTarget node) =>
        (node is DomNode { OwnerDocument: { } doc } ? doc.DefaultView : null) // node is a Node
        ?? (node as DomWindow) // node is a Window
        ?? (node as DomDocument)?.DefaultView; // node is a Document
}
