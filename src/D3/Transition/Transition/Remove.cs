// Port of d3-transition/src/transition/remove.js
namespace D3Net;

public partial class Transition
{
    private static SelectionAction RemoveFunction(int id) => (that, _, _, _) =>
    {
        var parent = (that as DomNode)?.ParentNode;
        var schedules = TransitionSchedules.Of(that);
        if (schedules != null) foreach (var i in schedules.Keys) if (i != id) return;
        parent?.RemoveChild((DomNode)that);
    };

    /// <summary>
    /// Removes the selected elements when the transition ends, unless they have other scheduled or active transitions
    /// (transition.remove()). Registered as the <c>end.remove</c> listener.
    /// </summary>
    public Transition Remove() => On("end.remove", RemoveFunction(_id));
}
