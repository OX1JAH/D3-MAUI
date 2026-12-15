// Port of d3-selection/src/selection/nodes.js
namespace D3Net;

public partial class Selection
{
    /// <summary>All non-null nodes in order (selection.nodes).</summary>
    public List<DomEventTarget> Nodes() => [.. this];
}
