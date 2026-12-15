// Port of d3-transition/src/transition/on.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Transition
{
    // JS start(name): whether every typename is "start" (or has an empty type, i.e. ".name").
    private static bool StartOnly(string name)
    {
        foreach (var part in DispatchJs.SplitOnSpaces(DispatchJs.Trim(name)))
        {
            var t = part;
            int i = t.IndexOf('.');
            if (i >= 0) t = t[..i];
            if (!(t.Length == 0 || t == "start")) return false;
        }
        return true;
    }

    // listener: null (remove), a DispatchCallback, or an invalid non-function value that Dispatch.On rejects.
    private static SelectionAction OnFunction(int id, string name, object? listener)
    {
        Dispatch? on0 = null, on1 = null;
        bool start = StartOnly(name);
        return (that, _, _, _) =>
        {
            var schedule = start ? TransitionScheduler.Init(that, id) : TransitionScheduler.Set(that, id);
            var on = schedule.On;

            // If this node shared a dispatch with the previous node,
            // just assign the updated shared dispatch and we’re done!
            // Otherwise, copy-on-write.
            if (!ReferenceEquals(on, on0)) (on1 = (on0 = on).Copy()).On(name, listener);

            schedule.On = on1!;
        };
    }

    /// <summary>
    /// Returns the listener registered for <paramref name="typenames"/> on the first (non-null) element, as it was
    /// passed, or null (transition.on(typenames)). Types are <c>start</c>, <c>end</c>, <c>interrupt</c> and
    /// <c>cancel</c>; an unknown type throws "unknown type: …".
    /// </summary>
    public Delegate? On(string typenames) =>
        TransitionFns.Original(TransitionScheduler.Get(TransitionFns.NodeOrThrow(this), _id).On.On(typenames));

    /// <summary>
    /// Adds or removes a listener for the specified event <paramref name="typenames"/> on every selected element
    /// (transition.on(typenames, listener)): <c>start</c>, <c>end</c>, <c>interrupt</c> or <c>cancel</c>, optionally
    /// followed by <c>.name</c>; several separated by spaces. The listener receives the element (JS <c>this</c>), its
    /// datum, its index and its group. Null removes. <c>start</c> listeners must be added before the transition is
    /// scheduled, others before it runs.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Transition On(string typenames, SelectionAction? listener) =>
        Each(OnFunction(_id, typenames, listener == null ? null : TransitionFns.Listener(listener)));

    /// <summary>transition.on(typenames, () =&gt; …).</summary>
    public Transition On(string typenames, Action listener) => Each(OnFunction(_id, typenames, TransitionFns.Listener(listener)));

    /// <summary>transition.on(typenames, d =&gt; …).</summary>
    public Transition On(string typenames, Action<object?> listener) => Each(OnFunction(_id, typenames, TransitionFns.Listener(listener)));

    /// <summary>transition.on(typenames, (d, i) =&gt; …).</summary>
    public Transition On(string typenames, Action<object?, int> listener) => Each(OnFunction(_id, typenames, TransitionFns.Listener(listener)));

    /// <summary>transition.on(typenames, (T d) =&gt; …) with a typed datum.</summary>
    public Transition On<T>(string typenames, Action<T> listener) =>
        Each(OnFunction(_id, typenames, TransitionFns.Listener(listener, _ => (_, args) => listener(SelectionFns.As<T>(args.Length > 0 ? args[0] : null)))));

    /// <summary>
    /// transition.on(typenames, listener) with a dynamically typed listener: null removes; a
    /// <see cref="DispatchCallback"/> receives (this = element, [d, i, group]); any other delegate is called like a JS
    /// function with (d, i, group); anything else throws "invalid callback: …" (as d3-dispatch does).
    /// </summary>
    [OverloadResolutionPriority(-1)]
    public Transition On(string typenames, object? listener) =>
        Each(OnFunction(_id, typenames, listener is Delegate d ? TransitionFns.Listener(d) : listener));
}
