// Port of d3-transition/src/active.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>Module state of active.js (internal).</summary>
internal static class TransitionActive
{
    /// <summary>JS <c>var root = [null]</c>.</summary>
    public static readonly DomEventTarget?[] Root = [null];
}

public static partial class D3
{
    /// <summary>
    /// Returns the active transition on the specified <paramref name="node"/> with the specified
    /// <paramref name="name"/>, if any (d3.active(node[, name])); null (the default name) when no name is given.
    /// If there is no such active transition, returns null. Useful to create chained transitions, e.g. from a
    /// transition's <c>start</c> listener: <c>D3.Active(node)!.Attr("fill", "red").Transition()</c>. The returned
    /// transition has the same id and name as the active one; a transition is active from its <c>start</c> event
    /// (inclusive) until it ends.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static D3Net.Transition? Active(DomEventTarget node, string? name = null)
    {
        var schedules = TransitionSchedules.Of(node);

        if (schedules != null)
        {
            foreach (int i in schedules.KeySnapshot())
            {
                if (schedules.TryGetValue(i, out var schedule) && schedule.State > TransitionState.Scheduled && schedule.Name == name)
                {
                    return new D3Net.Transition([[node]], TransitionActive.Root, name, i);
                }
            }
        }

        return null;
    }

    /// <summary>d3.active(node, name) with a name coerced like JS <c>name + ""</c>.</summary>
    public static D3Net.Transition? Active(DomEventTarget node, object? name) => Active(node, name == null ? null : Js.ToJsString(name));
}
