// Port of d3-selection/src/selector.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a function that selects the first descendant of JS <c>this</c> matching <paramref name="selector"/>
    /// (d3.selector); for a null selector the function always returns null (JS undefined).
    /// </summary>
    public static SelectionFn<DomElement?> Selector(string? selector) =>
        selector == null ? (_, _, _, _) => null : (that, _, _, _) => SelectionNodeOps.QuerySelector(that, selector);
}
