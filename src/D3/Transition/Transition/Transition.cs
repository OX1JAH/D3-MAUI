// Port of d3-transition/src/transition/transition.js
namespace D3Net;

/// <summary>
/// Extension methods of <see cref="D3Net.Transition"/>. <c>transition.transition()</c> lives here because C# does not
/// allow a class member with the same name as its class; call it as usual: <c>t.Transition()</c>.
/// </summary>
public static class TransitionExtensions
{
    /// <summary>
    /// Returns a new transition on the same selected elements, scheduled to start when this transition ends
    /// (transition.transition()). It has the same name; its time is this transition's time + delay + duration, its
    /// delay 0, and it inherits the duration and easing. Chained transitions can be interrupted together by name.
    /// </summary>
    public static D3Net.Transition Transition(this D3Net.Transition transition)
    {
        var name = transition._name;
        int id0 = transition._id, id1 = D3Net.Transition.NewId();

        var groups = transition._groups;
        for (int j = 0, m = groups.Length; j < m; ++j)
        {
            var group = groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null)
                {
                    var inherit = TransitionScheduler.Get(node, id0);
                    TransitionScheduler.Schedule(node, name, id1, i, group, new TransitionTiming(
                        inherit.Time + inherit.Delay + inherit.Duration,
                        0,
                        inherit.Duration,
                        inherit.Ease));
                }
            }
        }

        return new D3Net.Transition(groups, transition._parents, name, id1);
    }
}
