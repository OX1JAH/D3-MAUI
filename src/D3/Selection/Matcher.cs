// Port of d3-selection/src/matcher.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a function that tests whether JS <c>this</c> matches the CSS <paramref name="selector"/> (d3.matcher).
    /// </summary>
    public static SelectionFn<bool> Matcher(string selector) => (that, _, _, _) => ((DomElement)that).Matches(selector);
}

/// <summary>d3-selection's <c>childMatcher</c> (internal).</summary>
internal static class SelectionMatcher
{
    public static Func<DomElement, int, IReadOnlyList<DomElement>, object?> ChildMatcher(string selector) =>
        (node, _, _) => node.Matches(selector);
}
