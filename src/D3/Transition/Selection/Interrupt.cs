// Port of d3-transition/src/selection/interrupt.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Interrupts the active transition of the specified <paramref name="name"/> on the selected elements, and cancels
    /// any pending transitions with that name (selection.interrupt([name])). A null name is the default (null) name.
    /// Interrupting dispatches <c>interrupt</c> to an active transition and <c>cancel</c> to scheduled ones. Child
    /// elements are not affected. Returns this selection.
    /// </summary>
    public Selection Interrupt(string? name = null) => Each((that, _, _, _) => TransitionInterrupt.Interrupt(that, name));

    /// <summary>selection.interrupt(name) with a name coerced like JS <c>name + ""</c>.</summary>
    public Selection Interrupt(object? name) => Interrupt(name == null ? null : Js.ToJsString(name));
}
