// Port of d3-selection/src/selection/dispatch.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    private static void DispatchEvent(DomEventTarget node, string type, DomCustomEventInit? @params)
    {
        // JS: new window.CustomEvent(type, params) (or the createEvent/initEvent fallback for old browsers).
        var @event = new DomCustomEvent(type, @params);
        node.DispatchEvent(@event);
    }

    private static SelectionAction DispatchConstant(string type, DomCustomEventInit? @params) =>
        (that, _, _, _) => DispatchEvent(that, type, @params);

    private static SelectionAction DispatchFunction(string type, SelectionFn<DomCustomEventInit?> @params) =>
        (that, d, i, nodes) => DispatchEvent(that, type, @params(that, d, i, nodes));

    /// <summary>
    /// Dispatches a <see cref="DomCustomEvent"/> of <paramref name="type"/> to every selected node in order
    /// (selection.dispatch); <paramref name="params"/> sets bubbles, cancelable and detail (all off/null by default).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection Dispatch(string type, DomCustomEventInit? @params = null) => Each(DispatchConstant(type, @params));

    /// <summary>selection.dispatch(type, function): the event parameters are computed per node.</summary>
    public Selection Dispatch(string type, SelectionFn<DomCustomEventInit?> @params) => Each(DispatchFunction(type, @params));

    /// <summary>selection.dispatch(type, d =&gt; params).</summary>
    public Selection Dispatch(string type, Func<object?, DomCustomEventInit?> @params) =>
        Dispatch(type, (SelectionFn<DomCustomEventInit?>)((n, d, i, g) => @params(d)));

    /// <summary>selection.dispatch(type, (d, i) =&gt; params).</summary>
    public Selection Dispatch(string type, Func<object?, int, DomCustomEventInit?> @params) =>
        Dispatch(type, (SelectionFn<DomCustomEventInit?>)((n, d, i, g) => @params(d, i)));
}
