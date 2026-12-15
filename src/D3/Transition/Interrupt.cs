// Port of d3-transition/src/interrupt.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>The function of interrupt.js (internal; public as <see cref="D3.Interrupt(DomEventTarget, string?)"/>).</summary>
internal static class TransitionInterrupt
{
    public static void Interrupt(DomEventTarget node, string? name)
    {
        var schedules = TransitionSchedules.Of(node);
        bool active, empty = true;

        if (schedules == null) return;

        foreach (int i in schedules.KeySnapshot())
        {
            if (!schedules.TryGetValue(i, out var schedule)) continue;
            if (schedule.Name != name) { empty = false; continue; }
            active = schedule.State > TransitionState.Starting && schedule.State < TransitionState.Ending;
            schedule.State = TransitionState.Ended;
            schedule.Timer.Stop();
            schedule.On.Call(active ? "interrupt" : "cancel", node, node.Datum, schedule.Index, schedule.Group);
            schedules.Remove(i);
        }

        if (empty) node.DeleteProperty(TransitionSchedules.PropertyName);
    }
}

public static partial class D3
{
    /// <summary>
    /// Interrupts the active transition of the specified <paramref name="name"/> on the specified
    /// <paramref name="node"/>, and cancels any pending transitions with that name (d3.interrupt(node[, name])); null
    /// is the default name. An active transition receives an <c>interrupt</c> event, a pending one a <c>cancel</c>
    /// event. Equivalent to <c>D3.Select(node).Interrupt(name)</c> for a single node.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public static void Interrupt(DomEventTarget node, string? name = null) => TransitionInterrupt.Interrupt(node, name);

    /// <summary>d3.interrupt(node, name) with a name coerced like JS <c>name + ""</c>.</summary>
    public static void Interrupt(DomEventTarget node, object? name) => Interrupt(node, name == null ? null : Js.ToJsString(name));
}
