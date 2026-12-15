// Port of d3-selection/src/selection/on.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>One entry of a node's <c>__on</c> list: a listener registered through <see cref="Selection.On(string)"/>.</summary>
public sealed class SelectionOnEntry
{
    /// <summary>The event type, e.g. <c>"click"</c>.</summary>
    public required string Type { get; init; }
    /// <summary>The name after the dot (<c>"foo"</c> in <c>"click.foo"</c>), or "".</summary>
    public required string Name { get; init; }
    /// <summary>The listener as passed by the caller (what <c>selection.on(typename)</c> returns).</summary>
    public required Delegate Value { get; set; }
    /// <summary>The DOM listener actually registered (calls <see cref="Value"/> with this and the datum).</summary>
    public required DomEventListener Listener { get; set; }
    /// <summary>The listener options.</summary>
    public DomEventListenerOptions? Options { get; set; }
}

public partial class Selection
{
    /// <summary>The expando property under which selection.on keeps its listener list.</summary>
    internal const string OnProperty = "__on";

    private static DomEventListener ContextListener(SelectionListener listener) => evt =>
    {
        var that = evt.CurrentTarget!;
        listener(that, evt, that.Datum);
    };

    private readonly record struct Typename(string Type, string Name);

    private static Typename[] ParseTypenames(string typenames) =>
        ClassArray(typenames).Select(t =>
        {
            string name = "";
            int i = t.IndexOf('.');
            if (i >= 0) { name = t.Substring(i + 1); t = t.Substring(0, i); }
            return new Typename(t, name);
        }).ToArray();

    private static SelectionAction OnRemove(Typename typename) => (that, _, _, _) =>
    {
        if (that.GetProperty(OnProperty) is not List<SelectionOnEntry> on) return;
        int i = -1;
        for (int j = 0, m = on.Count; j < m; ++j)
        {
            var o = on[j];
            if ((typename.Type.Length == 0 || o.Type == typename.Type) && o.Name == typename.Name)
                that.RemoveEventListener(o.Type, o.Listener, o.Options);
            else
                on[++i] = o;
        }
        if (++i != 0) on.RemoveRange(i, on.Count - i);
        else that.DeleteProperty(OnProperty);
    };

    private static SelectionAction OnAdd(Typename typename, Delegate original, SelectionListener value, DomEventListenerOptions? options) => (that, _, _, _) =>
    {
        var on = that.GetProperty(OnProperty) as List<SelectionOnEntry>;
        var listener = ContextListener(value);
        if (on != null)
        {
            for (int j = 0, m = on.Count; j < m; ++j)
            {
                var o = on[j];
                if (o.Type == typename.Type && o.Name == typename.Name)
                {
                    that.RemoveEventListener(o.Type, o.Listener, o.Options);
                    that.AddEventListener(o.Type, o.Listener = listener, o.Options = options);
                    o.Value = original;
                    return;
                }
            }
        }
        that.AddEventListener(typename.Type, listener, options);
        var entry = new SelectionOnEntry { Type = typename.Type, Name = typename.Name, Value = original, Listener = listener, Options = options };
        if (on == null) that.SetProperty(OnProperty, new List<SelectionOnEntry> { entry });
        else on.Add(entry);
    };

    /// <summary>
    /// The listener registered for <paramref name="typename"/> (<c>"click"</c>, <c>"click.foo"</c>) on the first
    /// selected node — the delegate originally passed — or null (selection.on(typename)).
    /// </summary>
    public Delegate? On(string typename)
    {
        var typenames = ParseTypenames(typename);
        if (Node()!.GetProperty(OnProperty) is List<SelectionOnEntry> on)
        {
            for (int j = 0, m = on.Count; j < m; ++j)
            {
                var o = on[j];
                foreach (var t in typenames)
                    if (t.Type == o.Type && t.Name == o.Name) return o.Value;
            }
        }
        return null;
    }

    /// <summary>
    /// Adds (or replaces) a listener for the space-separated <paramref name="typename"/>s on every selected node
    /// (selection.on(typenames, listener, options)). The listener receives the node (JS <c>this</c>), the event and the
    /// node's current datum. A name after a dot (<c>"click.foo"</c>) lets several listeners share a type; a null
    /// listener removes the matching listeners (<c>".foo"</c> removes all listeners named foo).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Selection On(string typename, SelectionListener? listener, DomEventListenerOptions? options = null) =>
        OnCore(typename, listener, listener, options);

    /// <summary>selection.on(typenames, (event, d) =&gt; …).</summary>
    public Selection On(string typename, Action<DomEvent, object?> listener, DomEventListenerOptions? options = null) =>
        OnCore(typename, listener, (n, e, d) => listener(e, d), options);

    /// <summary>selection.on(typenames, event =&gt; …).</summary>
    public Selection On(string typename, Action<DomEvent> listener, DomEventListenerOptions? options = null) =>
        OnCore(typename, listener, (n, e, d) => listener(e), options);

    /// <summary>selection.on(typenames, () =&gt; …).</summary>
    public Selection On(string typename, Action listener, DomEventListenerOptions? options = null) =>
        OnCore(typename, listener, (n, e, d) => listener(), options);

    /// <summary>selection.on with a typed event, e.g. <c>On("click", (DomMouseEvent e) =&gt; …)</c>.</summary>
    public Selection On<TEvent>(string typename, Action<TEvent> listener, DomEventListenerOptions? options = null) where TEvent : DomEvent =>
        OnCore(typename, listener, (n, e, d) => listener((TEvent)e), options);

    /// <summary>selection.on with a typed event and datum, e.g. <c>On("click", (DomMouseEvent e, Item d) =&gt; …)</c>.</summary>
    public Selection On<TEvent, T>(string typename, Action<TEvent, T> listener, DomEventListenerOptions? options = null) where TEvent : DomEvent =>
        OnCore(typename, listener, (n, e, d) => listener((TEvent)e, SelectionFns.As<T>(d)), options);

    private Selection OnCore(string typename, Delegate? original, SelectionListener? value, DomEventListenerOptions? options)
    {
        var typenames = ParseTypenames(typename);
        for (int i = 0, n = typenames.Length; i < n; ++i)
            Each(original != null && value != null ? OnAdd(typenames[i], original, value, options) : OnRemove(typenames[i]));
        return this;
    }
}
