// Port of d3-selection/src/selection/sort.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Returns a new selection with each group sorted by comparing the nodes' data with <paramref name="compare"/>
    /// (default: natural ascending order, like JS <c>a &lt; b ? -1 : a &gt; b ? 1 : a &gt;= b ? 0 : NaN</c>), then
    /// reorders the document to match (selection.sort). Missing nodes go last. The sort is stable.
    /// </summary>
    public Selection Sort(Func<object?, object?, double>? compare = null)
    {
        compare ??= SelectionSort.Ascending;

        double CompareNode(DomEventTarget? a, DomEventTarget? b) =>
            a != null && b != null ? compare(a.Datum, b.Datum) : (a == null ? 1 : 0) - (b == null ? 1 : 0);

        int m = _groups.Length;
        var sortgroups = new DomEventTarget?[m][];
        for (int j = 0; j < m; ++j)
        {
            var group = _groups[j];
            int n = group.Length;
            var sortgroup = sortgroups[j] = new DomEventTarget?[n];
            for (int i = 0; i < n; ++i)
            {
                var node = group[i];
                if (node != null) sortgroup[i] = node;
            }
            Js.ArraySort<DomEventTarget?>(sortgroup, CompareNode, isUndefined: x => x is null);
        }
        return new Selection(sortgroups, _parents).Order();
    }

    /// <summary>selection.sort with a typed data comparator, e.g. <c>Sort((double a, double b) =&gt; a - b)</c>.</summary>
    public Selection Sort<T>(Func<T, T, double> compare) => Sort((a, b) => compare(SelectionFns.As<T>(a), SelectionFns.As<T>(b)));
}

/// <summary>d3-selection's private <c>ascending</c> (JS relational semantics on runtime-typed data; internal).</summary>
internal static class SelectionSort
{
    public static double Ascending(object? a, object? b) =>
        Lt(a, b) ? -1 : Lt(b, a) ? 1 : Ge(a, b) ? 0 : double.NaN;

    // JS a < b after ToPrimitive: two strings compare by UTF-16 code units, anything else numerically.
    private static bool Lt(object? a, object? b)
    {
        if (a is string sa && b is string sb) return Js.StringLess(sa, sb);
        double x = Num(a), y = Num(b);
        return x < y;
    }

    private static bool Ge(object? a, object? b)
    {
        if (a is string sa && b is string sb) return !Js.StringLess(sa, sb);
        double x = Num(a), y = Num(b);
        return x >= y;
    }

    // C# null stands for JS undefined here (a missing datum) → NaN.
    private static double Num(object? v) => v is null ? double.NaN : Js.ToNumber(v);
}
