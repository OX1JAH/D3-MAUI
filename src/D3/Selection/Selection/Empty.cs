// Port of d3-selection/src/selection/empty.js
namespace D3Net;

public partial class Selection
{
    /// <summary>Whether the selection contains no (non-null) nodes (selection.empty).</summary>
    public bool Empty() => Node() is null;
}
