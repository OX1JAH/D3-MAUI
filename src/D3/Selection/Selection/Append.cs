// Port of d3-selection/src/selection/append.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Appends a new element named <paramref name="name"/> (optionally namespace-prefixed, e.g. <c>"svg:g"</c>) to each
    /// selected element — or, for an enter selection, inserts it before the next updating node — and returns a
    /// selection of the new elements, which inherit the data (selection.append(name)).
    /// </summary>
    public Selection Append(string name) => AppendCore(D3.Creator(name));

    /// <summary>Appends the node returned by <paramref name="create"/> to each selected element (selection.append(function)).</summary>
    public Selection Append(SelectionFn<DomNode> create) => AppendCore(create);

    /// <summary>Appends the node returned by <paramref name="create"/> to each selected element.</summary>
    public Selection Append(Func<DomNode> create) => AppendCore((_, _, _, _) => create());

    private Selection AppendCore(SelectionFn<DomNode> create) =>
        Select((that, d, i, nodes) => SelectionNodeOps.AppendChild(that, create(that, d, i, nodes)));
}
