// Port of d3-selection/test/asserts.js
using System.Collections;

namespace D3Net.Tests;

/// <summary>The d3-selection test assertions (<c>assertSelection</c>, <c>enterNode</c>).</summary>
public static class SelectionAsserts
{
    /// <summary>
    /// Asserts that <paramref name="actual"/> has exactly the given groups, parents (default: one null per group) and
    /// enter/exit groups (default: none, i.e. JS undefined). Nodes are compared by identity, except enter placeholders,
    /// which are compared structurally (parent, next, datum) like <c>assert.deepStrictEqual</c>.
    /// </summary>
    public static void AssertSelection(Selection actual, DomEventTarget?[][] groups, DomEventTarget?[]? parents = null,
        DomEventTarget?[][]? enter = null, DomEventTarget?[][]? exit = null)
    {
        Assert.NotNull(actual);
        parents ??= new DomEventTarget?[groups.Length];
        AssertGroups(groups, actual._groups, "groups");
        AssertGroup(parents, actual._parents, "parents");
        AssertOptionalGroups(enter, actual._enter, "enter");
        AssertOptionalGroups(exit, actual._exit, "exit");
    }

    /// <summary>Asserts that <paramref name="actual"/> has the same groups, parents, enter and exit as <paramref name="expected"/>.</summary>
    public static void AssertSelection(Selection actual, Selection expected)
    {
        Assert.NotNull(actual);
        AssertGroups(expected._groups, actual._groups, "groups");
        AssertGroup(expected._parents, actual._parents, "parents");
        AssertOptionalGroups(expected._enter, actual._enter, "enter");
        AssertOptionalGroups(expected._exit, actual._exit, "exit");
    }

    /// <summary>
    /// A new enter placeholder (JS <c>enterNode(parent, data, next)</c>); string arguments are selectors on the global
    /// document.
    /// </summary>
    public static EnterNode EnterNode(object parent, object? data, object? next = null)
    {
        var p = parent as DomEventTarget ?? D3.Document.QuerySelector((string)parent);
        var n = next as DomEventTarget ?? (next is string s ? D3.Document.QuerySelector(s) : null);
        return new EnterNode(p, data) { _next = n };
    }

    private static void AssertOptionalGroups(DomEventTarget?[][]? expected, DomEventTarget?[][]? actual, string what)
    {
        if (expected is null) { Assert.True(actual is null, $"{what}: expected undefined but the selection has {what} groups"); return; }
        Assert.True(actual is not null, $"{what}: expected groups but the selection has none");
        AssertGroups(expected, actual!, what);
    }

    private static void AssertGroups(DomEventTarget?[][] expected, DomEventTarget?[][] actual, string what)
    {
        Assert.True(expected.Length == actual.Length, $"{what}: expected {expected.Length} groups, got {actual.Length}");
        for (int j = 0; j < expected.Length; j++) AssertGroup(expected[j], actual[j], $"{what}[{j}]");
    }

    private static void AssertGroup(DomEventTarget?[] expected, DomEventTarget?[] actual, string what)
    {
        Assert.True(expected.Length == actual.Length, $"{what}: expected length {expected.Length}, got {actual.Length}");
        for (int i = 0; i < expected.Length; i++)
            Assert.True(NodeEqual(expected[i], actual[i]), $"{what}[{i}]: expected {Describe(expected[i])}, got {Describe(actual[i])}");
    }

    private static bool NodeEqual(DomEventTarget? a, DomEventTarget? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is EnterNode x && b is EnterNode y)
            return ReferenceEquals(x.OwnerDocument, y.OwnerDocument) && x.NamespaceURI == y.NamespaceURI
                && NodeEqual(x._next, y._next) && NodeEqual(x._parent, y._parent)
                && x.HasDatum == y.HasDatum && DeepEqual(x.Datum, y.Datum);
        return false;
    }

    /// <summary>Deep equality of data values (sequences element-wise, other values with Equals).</summary>
    public static bool DeepEqual(object? a, object? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        if (a is DomEventTarget || b is DomEventTarget) return a is DomEventTarget ta && b is DomEventTarget tb && NodeEqual(ta, tb);
        if (a is not string && b is not string && a is IEnumerable ea && b is IEnumerable eb)
        {
            var la = ea.Cast<object?>().ToList();
            var lb = eb.Cast<object?>().ToList();
            return la.Count == lb.Count && la.Zip(lb).All(p => DeepEqual(p.First, p.Second));
        }
        return a.Equals(b);
    }

    private static string Describe(DomEventTarget? n) => n switch
    {
        null => "null",
        EnterNode e => $"EnterNode(datum={e.Datum ?? "null"}, next={Describe(e._next)})",
        DomElement e => e.OuterHTML.Length > 80 ? e.OuterHTML[..80] + "…" : e.OuterHTML,
        _ => n.ToString() ?? n.GetType().Name,
    };
}
