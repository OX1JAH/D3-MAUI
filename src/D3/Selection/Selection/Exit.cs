// Port of d3-selection/src/selection/exit.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// The exit selection (selection.exit): existing elements that had no datum in the last join (to be removed);
    /// empty (all missing) before a join.
    /// </summary>
    public Selection Exit() => new(_exit ?? Array.ConvertAll(_groups, SelectionSparse.Sparse), _parents);
}
