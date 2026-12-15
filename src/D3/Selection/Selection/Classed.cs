// Port of d3-selection/src/selection/classed.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static string[] ClassArray(string @string)
    {
        // JS string.trim().split(/^|\s+/): "" → [].
        var s = Js.Trim(@string);
        if (s.Length == 0) return [];
        var parts = new List<string>();
        int start = 0;
        for (int k = 0; k <= s.Length; k++)
        {
            if (k == s.Length || Js.IsWhiteSpace(s[k]))
            {
                if (k > start) parts.Add(s.Substring(start, k - start));
                start = k + 1;
            }
        }
        return parts.ToArray();
    }

    private interface IClassList
    {
        void Add(string name);
        void Remove(string name);
        bool Contains(string name);
    }

    private static IClassList ClassList(DomEventTarget node) =>
        node is DomElement e ? new TokenListAdapter(e.ClassList) : new FallbackClassList(A(node));

    private sealed class TokenListAdapter(DomTokenList list) : IClassList
    {
        public void Add(string name) => list.Add(name);
        public void Remove(string name) => list.Remove(name);
        public bool Contains(string name) => list.Contains(name);
    }

    /// <summary>d3-selection's own ClassList, used when the node has no <c>classList</c> (only get/setAttribute).</summary>
    private sealed class FallbackClassList : IClassList
    {
        private readonly IDomAttributes _node;
        private readonly List<string> _names;

        public FallbackClassList(IDomAttributes node)
        {
            _node = node;
            _names = ClassArray(node.GetAttribute("class") ?? "").ToList();
        }

        public void Add(string name)
        {
            int i = _names.IndexOf(name);
            if (i < 0)
            {
                _names.Add(name);
                _node.SetAttribute("class", string.Join(" ", _names));
            }
        }

        public void Remove(string name)
        {
            int i = _names.IndexOf(name);
            if (i >= 0)
            {
                _names.RemoveAt(i);
                _node.SetAttribute("class", string.Join(" ", _names));
            }
        }

        public bool Contains(string name) => _names.IndexOf(name) >= 0;
    }

    private static void ClassedAdd(DomEventTarget node, string[] names)
    {
        var list = ClassList(node);
        for (int i = 0; i < names.Length; i++) list.Add(names[i]);
    }

    private static void ClassedRemove(DomEventTarget node, string[] names)
    {
        var list = ClassList(node);
        for (int i = 0; i < names.Length; i++) list.Remove(names[i]);
    }

    private static SelectionAction ClassedTrue(string[] names) => (that, _, _, _) => ClassedAdd(that, names);

    private static SelectionAction ClassedFalse(string[] names) => (that, _, _, _) => ClassedRemove(that, names);

    private static SelectionAction ClassedFunction(string[] names, SelectionFn<object?> value) => (that, d, i, nodes) =>
    {
        if (Js.Truthy(value(that, d, i, nodes))) ClassedAdd(that, names); else ClassedRemove(that, names);
    };

    /// <summary>
    /// Whether the first selected element has all the space-separated classes in <paramref name="names"/>
    /// (selection.classed(names)).
    /// </summary>
    public bool Classed(string names)
    {
        var list = ClassList(Node()!);
        foreach (var name in ClassArray(names)) if (!list.Contains(name)) return false;
        return true;
    }

    /// <summary>selection.classed(names) with names coerced like JS <c>String(names)</c>.</summary>
    public bool Classed(object names) => Classed(Js.ToJsString(names));

    /// <summary>
    /// Adds (truthy <paramref name="value"/>) or removes (falsy) the space-separated classes on every selected element
    /// (selection.classed(names, value)); a delegate is a value function.
    /// </summary>
    public Selection Classed(string names, object? value)
    {
        if (SelectionFns.TryFunction(value, out var fn)) return ClassedCore(names, fn);
        var array = ClassArray(names);
        return Each(Js.Truthy(value) ? ClassedTrue(array) : ClassedFalse(array));
    }

    /// <summary>selection.classed(names, value) with names coerced like JS <c>String(names)</c>.</summary>
    public Selection Classed(object names, object? value) => Classed(Js.ToJsString(names), value);

    /// <summary>
    /// Adds or removes the classes on each element depending on the truthiness of <paramref name="value"/>'s result;
    /// a null function (JS null, falsy) removes them everywhere.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection Classed(string names, SelectionFn<object?>? value) =>
        value is null ? Each(ClassedFalse(ClassArray(names))) : ClassedCore(names, value);

    /// <summary>selection.classed(names, d =&gt; …).</summary>
    public Selection Classed(string names, Func<object?, object?>? value) =>
        value is null ? Each(ClassedFalse(ClassArray(names))) : ClassedCore(names, SelectionFns.Of(value));

    /// <summary>selection.classed(names, (d, i) =&gt; …).</summary>
    public Selection Classed(string names, Func<object?, int, object?>? value) =>
        value is null ? Each(ClassedFalse(ClassArray(names))) : ClassedCore(names, SelectionFns.Of(value));

    /// <summary>selection.classed(names, (T d) =&gt; …) with a typed datum.</summary>
    public Selection Classed<T>(string names, Func<T, object?>? value) =>
        value is null ? Each(ClassedFalse(ClassArray(names))) : ClassedCore(names, SelectionFns.Of(value));

    /// <summary>selection.classed(names, (T d, int i) =&gt; …) with a typed datum.</summary>
    public Selection Classed<T>(string names, Func<T, int, object?>? value) =>
        value is null ? Each(ClassedFalse(ClassArray(names))) : ClassedCore(names, SelectionFns.Of(value));

    private Selection ClassedCore(string names, SelectionFn<object?> value) => Each(ClassedFunction(ClassArray(names), value));
}
