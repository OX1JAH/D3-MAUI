// Port of d3-selection/src/selection/insert.js
namespace D3Net;

public partial class Selection
{
    private static DomNode? ConstantNull(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) => null;

    /// <summary>
    /// Inserts a new element named <paramref name="name"/> into each selected element before the first child matching
    /// <paramref name="before"/> (at the end when null or when nothing matches) (selection.insert(name, before)).
    /// </summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public Selection Insert(string name, string? before = null) => InsertCore(D3.Creator(name), BeforeFn(before));

    /// <summary>Inserts a new element before the child returned by <paramref name="before"/> (at the end when it returns null).</summary>
    public Selection Insert(string name, SelectionFn<DomNode?> before) => InsertCore(D3.Creator(name), before);

    /// <summary>Inserts the node returned by <paramref name="create"/> before the first child matching <paramref name="before"/>.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public Selection Insert(SelectionFn<DomNode> create, string? before = null) => InsertCore(create, BeforeFn(before));

    /// <summary>Inserts the node returned by <paramref name="create"/> before the child returned by <paramref name="before"/>.</summary>
    public Selection Insert(SelectionFn<DomNode> create, SelectionFn<DomNode?> before) => InsertCore(create, before);

    /// <summary>Inserts the node returned by <paramref name="create"/> before the first child matching <paramref name="before"/>.</summary>
    [System.Runtime.CompilerServices.OverloadResolutionPriority(1)]
    public Selection Insert(Func<DomNode> create, string? before = null) => InsertCore((_, _, _, _) => create(), BeforeFn(before));

    /// <summary>Inserts the node returned by <paramref name="create"/> before the child returned by <paramref name="before"/>.</summary>
    public Selection Insert(Func<DomNode> create, SelectionFn<DomNode?> before) => InsertCore((_, _, _, _) => create(), before);

    private static SelectionFn<DomNode?> BeforeFn(string? before)
    {
        if (before == null) return ConstantNull;
        var selector = D3.Selector(before);
        return (that, d, i, nodes) => selector(that, d, i, nodes);
    }

    private Selection InsertCore(SelectionFn<DomNode> create, SelectionFn<DomNode?> select) =>
        Select((that, d, i, nodes) => SelectionNodeOps.InsertBefore(that, create(that, d, i, nodes), select(that, d, i, nodes)));
}
