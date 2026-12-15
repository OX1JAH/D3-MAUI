// Port of d3-transition/src/selection/transition.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static TransitionTiming DefaultTiming(double time) => new(
        time, // Set on use.
        0,
        250,
        D3.EaseCubicInOut);

    private static TransitionSchedule Inherit(DomEventTarget node, int id)
    {
        TransitionSchedules? schedules;
        TransitionSchedule? timing = null;
        DomEventTarget? n = node;
        while ((schedules = TransitionSchedules.Of(n)) == null || !schedules.TryGetValue(id, out timing))
        {
            if ((n = (n as DomNode)?.ParentNode) == null)
                throw new InvalidOperationException($"transition {id} not found");
        }
        return timing!;
    }

    /// <summary>
    /// Returns a new transition on this selection with the specified <paramref name="name"/> (selection.transition([name])).
    /// The transition starts after the current frame with the default timing: delay 0, duration 250 ms and
    /// <see cref="D3.EaseCubicInOut"/>. A null name is the default (null) name. Transitions of the same name are
    /// exclusive per element: starting one interrupts the active one and cancels older pending ones.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public D3Net.Transition Transition(string? name = null) => TransitionCore(null, name);

    /// <summary>
    /// selection.transition(transition): returns a transition on this selection with the same id and name as the
    /// specified <paramref name="transition"/>. If a transition with that id already exists on an element, it is
    /// reused; otherwise the timing is inherited from the transition with that id on the nearest ancestor (throws
    /// "transition <i>id</i> not found" if there is none). Use it to synchronize a transition across selections.
    /// </summary>
    public D3Net.Transition Transition(D3Net.Transition transition) => TransitionCore(transition, null);

    /// <summary>
    /// selection.transition(name) with a dynamically typed argument: a <see cref="D3Net.Transition"/> to inherit from,
    /// or a name coerced like JS <c>name + ""</c> (null for the default name).
    /// </summary>
    public D3Net.Transition Transition(object? name) =>
        name is D3Net.Transition t ? TransitionCore(t, null) : TransitionCore(null, name == null ? null : Js.ToJsString(name));

    private D3Net.Transition TransitionCore(D3Net.Transition? inherit, string? name)
    {
        int id;
        TransitionTiming? timing = null;

        if (inherit != null)
        {
            id = inherit._id; name = inherit._name;
        }
        else
        {
            id = D3Net.Transition.NewId(); timing = DefaultTiming(TimerScheduler.Default.Now());
        }

        for (int j = 0, m = _groups.Length; j < m; ++j)
        {
            var group = _groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null)
                {
                    TransitionScheduler.Schedule(node, name, id, i, group, timing ?? TransitionTiming.Of(Inherit(node, id)));
                }
            }
        }

        return new D3Net.Transition(_groups, _parents, name, id);
    }
}
