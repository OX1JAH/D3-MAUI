// Port of d3-transition/src/transition/selection.js
namespace D3Net;

public partial class Transition
{
    /// <summary>
    /// Returns the selection corresponding to this transition (transition.selection()): the same groups and parents.
    /// </summary>
    public D3Net.Selection Selection() => new(_groups, _parents);
}
