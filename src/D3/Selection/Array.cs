// Port of d3-selection/src/array.js
using System.Collections;

namespace D3Net;

/// <summary>d3-selection's <c>array(x)</c> (internal).</summary>
internal static class SelectionArray
{
    // Given something array like (or null), returns something that is strictly an
    // array. This is used to ensure that array-like objects passed to d3.selectAll
    // or selection.selectAll are converted into proper arrays when creating a
    // selection; we don’t ever want to create a selection backed by a live
    // HTMLCollection or NodeList. However, note that selection.selectAll will use a
    // static NodeList as a group, since it safely derived from querySelectorAll.
    public static DomEventTarget?[] Array(IEnumerable? x)
    {
        if (x is null) return new DomEventTarget?[0];
        if (x is DomEventTarget?[] a && a.GetType() == typeof(DomEventTarget[])) return a;
        var list = new List<DomEventTarget?>();
        foreach (var o in x) list.Add((DomEventTarget?)o);
        return list.ToArray();
    }
}
