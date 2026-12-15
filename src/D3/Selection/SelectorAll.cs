// Port of d3-selection/src/selectorAll.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a function that selects all descendants of JS <c>this</c> matching <paramref name="selector"/>
    /// (d3.selectorAll); for a null selector the function returns a new empty list each time.
    /// </summary>
    public static SelectionFn<IEnumerable<DomEventTarget?>> SelectorAll(string? selector) =>
        selector == null
            ? (_, _, _, _) => new List<DomEventTarget?>()
            : (that, _, _, _) => SelectionNodeOps.QuerySelectorAll(that, selector);
}

/// <summary>Dispatch of the node methods d3-selection calls on "this" (elements, documents, fragments or enter nodes).</summary>
internal static class SelectionNodeOps
{
    public static DomElement? QuerySelector(DomEventTarget that, string selector) => that switch
    {
        DomParentNode p => p.QuerySelector(selector),
        EnterNode e => e.QuerySelector(selector),
        _ => throw new InvalidOperationException("this.querySelector is not a function"),
    };

    public static IReadOnlyList<DomElement> QuerySelectorAll(DomEventTarget that, string selector) => that switch
    {
        DomParentNode p => p.QuerySelectorAll(selector),
        EnterNode e => e.QuerySelectorAll(selector),
        _ => throw new InvalidOperationException("this.querySelectorAll is not a function"),
    };

    public static DomNode AppendChild(DomEventTarget that, DomNode child) => that switch
    {
        DomNode n => n.AppendChild(child),
        EnterNode e => e.AppendChild(child),
        _ => throw new InvalidOperationException("this.appendChild is not a function"),
    };

    public static DomNode InsertBefore(DomEventTarget that, DomNode child, DomNode? next) => that switch
    {
        DomNode n => n.InsertBefore(child, next),
        EnterNode e => e.InsertBefore(child, next),
        _ => throw new InvalidOperationException("this.insertBefore is not a function"),
    };
}
