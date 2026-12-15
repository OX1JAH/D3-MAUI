// d3-axis port support (no JS file): the transition half of axis.js's duck typing. When axis(context) is called with
// a transition (JS transition.call(axis)), path/tick/line/text/tickExit become `selection.transition(context)` and
// their attr/text/remove calls go to the transition, so the update is animated. See docs/port/reports/Axis.md.
namespace D3Net;

public sealed partial class Axis
{
    /// <summary>
    /// Renders the axis with a transition (JS <c>axis(transition)</c>, <c>transition.call(axis)</c>): the axis is
    /// rendered into <c>transition.selection()</c> and the changes are animated with the transition's timing.
    /// Entering ticks start at the previous scale's position (<see cref="AxisProperty"/>) with opacity 1e-6; exiting
    /// ticks move to the new scale's position, fade out and are removed at the end.
    /// </summary>
    public void Invoke(Transition transition) => Invoke((ISelectionSource)transition);
}

/// <summary>A transition as an <see cref="AxisTarget"/> (JS transition.attr / transition.text / transition.remove).</summary>
internal sealed class AxisTransitionTarget(Transition transition) : AxisTarget
{
    public override AxisTarget Attr(string name, object? value) { transition.Attr(name, value); return this; }

    public override AxisTarget Attr(string name, SelectionFn<object?> value) { transition.Attr(name, value); return this; }

    public override AxisTarget Text(SelectionFn<object?> value) { transition.Text(value); return this; }

    public override AxisTarget Remove() { transition.Remove(); return this; }
}
