// Port of d3-selection/src/local.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Declares a new local variable (d3.local): a value stored per node and inherited by descendants.</summary>
    public static D3Net.Local Local() => new();
}

/// <summary>
/// A local variable (d3.local): like <c>var</c>, but scoped to the DOM — <see cref="Get"/> looks up the value on the
/// node or its nearest ancestor that has one. Stored as the node expando property named <see cref="ToString"/>
/// (<c>"@1"</c>, <c>"@2"</c>, …).
/// </summary>
public class Local
{
    private static int _nextId;
    internal readonly string _;

    /// <summary>Creates a new local with a unique id.</summary>
    public Local() => _ = "@" + Js.ToStringRadix(Interlocked.Increment(ref _nextId), 36);

    /// <summary>The value on <paramref name="node"/> or its nearest ancestor that defines it; null if none.</summary>
    public object? Get(DomEventTarget node)
    {
        var id = _;
        DomEventTarget? n = node;
        while (!n.HasProperty(id)) if ((n = (n as DomNode)?.ParentNode) is null) return null;
        return n.GetProperty(id);
    }

    /// <summary>Typed <see cref="Get"/>: the value as <typeparamref name="T"/> (default when absent).</summary>
    public T? Get<T>(DomEventTarget node) => Get(node) is T t ? t : default;

    /// <summary>Sets the value on <paramref name="node"/> and returns it.</summary>
    public object? Set(DomEventTarget node, object? value)
    {
        node.SetProperty(_, value);
        return value;
    }

    /// <summary>Removes the value from <paramref name="node"/>; true if it was defined there (not on an ancestor).</summary>
    public bool Remove(DomEventTarget node) => node.HasProperty(_) && node.DeleteProperty(_);

    /// <summary>The property name used on nodes (<c>"@1"</c>…).</summary>
    public override string ToString() => _;
}
