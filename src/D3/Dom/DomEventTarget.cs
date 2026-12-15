// Part of the C# element tree (src/D3/Dom) — mirrors DOM §2.7 EventTarget and §2.9 dispatching events, plus the
// JS "expando" property bag that D3 relies on (node.__data__, node.__on, node.__zoom, …).
using System.Runtime.ExceptionServices;

namespace D3Net;

/// <summary>
/// The root of the element tree: anything events can be dispatched to (DOM <c>EventTarget</c>). Nodes
/// (<see cref="DomNode"/>) and the window (<see cref="DomWindow"/>) derive from it. Like <c>new EventTarget()</c> in
/// JS, it can also be instantiated on its own; d3-selection's tests use such bare objects as "arbitrary objects".
/// <para>
/// <b>Property bag.</b> JS code freely adds properties to DOM objects (D3 stores the bound datum in
/// <c>node.__data__</c>, listeners in <c>node.__on</c>, zoom state in <c>node.__zoom</c>, …). Every event target has
/// such a bag: <see cref="Datum"/> is the typed fast path for <c>__data__</c>; <see cref="GetProperty"/>,
/// <see cref="SetProperty"/>, <see cref="DeleteProperty"/> and <see cref="HasProperty"/> are JS property access
/// (<c>node[name]</c>, <c>node[name] = v</c>, <c>delete node[name]</c>, <c>name in node</c>). Subclasses map the real
/// DOM properties (<c>textContent</c>, <c>innerHTML</c>, <c>id</c>, <c>value</c>…) onto their typed members, so the
/// same names behave as they would in a browser.
/// </para>
/// </summary>
public class DomEventTarget
{
    // ---------------------------------------------------------------------------------------------------------------
    // Property bag (JS expando properties)
    // ---------------------------------------------------------------------------------------------------------------

    private object? _data;
    private bool _hasData;
    private Dictionary<string, object?>? _props;

    /// <summary>The JS name of the datum property D3 binds data to.</summary>
    public const string DataPropertyName = "__data__";

    /// <summary>
    /// The datum bound to this object (JS <c>node.__data__</c>). Setting it (even to <c>null</c>) makes
    /// <see cref="HasDatum"/> true; <see cref="DeleteDatum"/> removes it (JS <c>delete node.__data__</c>).
    /// (Named <c>Datum</c> rather than <c>Data</c> because DOM text nodes already have a <c>Data</c> string.)
    /// </summary>
    public object? Datum
    {
        get => _data;
        set { _data = value; _hasData = true; }
    }

    /// <summary>Whether a datum is bound (JS <c>"__data__" in node</c>).</summary>
    public bool HasDatum => _hasData;

    /// <summary>Removes the datum (JS <c>delete node.__data__</c>).</summary>
    public void DeleteDatum()
    {
        _data = null;
        _hasData = false;
    }

    /// <summary>
    /// JS property read <c>obj[name]</c>. <c>"__data__"</c> reads <see cref="Datum"/>; subclasses map real DOM
    /// properties; anything else reads the expando bag (<c>null</c> = JS undefined when absent).
    /// </summary>
    public virtual object? GetProperty(string name)
    {
        if (name == DataPropertyName) return _data;
        return _props != null && _props.TryGetValue(name, out var v) ? v : null;
    }

    /// <summary>
    /// JS property write <c>obj[name] = value</c>. <c>"__data__"</c> writes <see cref="Datum"/>; subclasses map real
    /// DOM properties (coercing like the DOM does); anything else is stored in the expando bag.
    /// </summary>
    public virtual void SetProperty(string name, object? value)
    {
        if (name == DataPropertyName) { Datum = value; return; }
        (_props ??= new Dictionary<string, object?>(StringComparer.Ordinal))[name] = value;
    }

    /// <summary>
    /// JS <c>delete obj[name]</c>. Removes an expando property (or the datum). Deleting a built-in DOM property is a
    /// no-op, as in JS (the accessor lives on the prototype). Returns true like the JS operator.
    /// </summary>
    public virtual bool DeleteProperty(string name)
    {
        if (name == DataPropertyName) { DeleteDatum(); return true; }
        _props?.Remove(name);
        return true;
    }

    /// <summary>JS <c>name in obj</c>: true for a present expando property, the datum, or a mapped DOM property.</summary>
    public virtual bool HasProperty(string name)
    {
        if (name == DataPropertyName) return _hasData;
        return _props != null && _props.ContainsKey(name);
    }

    /// <summary>The names of the expando properties currently set (not including <c>__data__</c>).</summary>
    public IEnumerable<string> ExpandoPropertyNames => _props?.Keys ?? Enumerable.Empty<string>();

    /// <summary>Reads an expando property as <typeparamref name="T"/> (default when absent or of another type).</summary>
    public T? GetProperty<T>(string name) => GetProperty(name) is T t ? t : default;

    // ---------------------------------------------------------------------------------------------------------------
    // Events
    // ---------------------------------------------------------------------------------------------------------------

    internal sealed class Registration
    {
        public required string Type;
        public required DomEventListener Callback;
        public bool Capture;
        public bool Passive;
        public bool Once;
        public bool Removed;
    }

    private List<Registration>? _listeners;

    /// <summary>
    /// Registers <paramref name="listener"/> for events of <paramref name="type"/> (DOM <c>addEventListener</c>).
    /// A listener is identified by (type, callback, capture): adding the same triple again is a no-op. Callbacks
    /// are compared with delegate equality, so the same method group can be added and removed. A <c>null</c>
    /// listener is ignored, as in the DOM.
    /// </summary>
    public virtual void AddEventListener(string type, DomEventListener? listener, DomEventListenerOptions? options = null)
    {
        if (listener is null) return;
        bool capture = options?.Capture ?? false;
        var list = _listeners ??= new List<Registration>();
        foreach (var r in list)
            if (r.Type == type && r.Capture == capture && r.Callback.Equals(listener)) return;
        list.Add(new Registration
        {
            Type = type,
            Callback = listener,
            Capture = capture,
            Passive = options?.Passive ?? false,
            Once = options?.Once ?? false,
        });
    }

    /// <summary>
    /// Removes the listener registered with the same type, callback and capture flag (DOM
    /// <c>removeEventListener</c>); other options are ignored for matching.
    /// </summary>
    public virtual void RemoveEventListener(string type, DomEventListener? listener, DomEventListenerOptions? options = null)
    {
        if (listener is null || _listeners is null) return;
        bool capture = options?.Capture ?? false;
        for (int i = 0; i < _listeners.Count; i++)
        {
            var r = _listeners[i];
            if (r.Type == type && r.Capture == capture && r.Callback.Equals(listener))
            {
                r.Removed = true;
                _listeners.RemoveAt(i);
                return;
            }
        }
    }

    /// <summary>Whether any listener is registered for <paramref name="type"/> (not a DOM API; useful for renderers).</summary>
    public bool HasEventListener(string type)
    {
        if (_listeners is null) return false;
        foreach (var r in _listeners) if (r.Type == type) return true;
        return false;
    }

    /// <summary>
    /// Dispatches <paramref name="evt"/> to this target (DOM <c>dispatchEvent</c>): the event travels from the window
    /// down to this target (capturing phase), fires at the target (capturing listeners first, then the others) and,
    /// if it <see cref="DomEvent.Bubbles"/>, travels back up (bubbling phase). Returns false if a listener called
    /// <see cref="DomEvent.PreventDefault"/> on a cancelable event.
    /// <para>Exceptions thrown by listeners do not stop the dispatch (as in browsers). They are passed to
    /// <see cref="DomWindow.ListenerError"/> when that handler is set; otherwise the first one is rethrown after the
    /// dispatch has completed.</para>
    /// </summary>
    public virtual bool DispatchEvent(DomEvent evt)
    {
        ArgumentNullException.ThrowIfNull(evt);
        if (evt.Dispatching) throw DomException.InvalidState("Failed to execute 'dispatchEvent' on 'EventTarget': The event is already being dispatched.");
        evt.IsTrusted = false;
        return Dispatch(evt);
    }

    /// <summary>
    /// The next target on the event path (DOM "get the parent"): a node's parent, the document's window, or null.
    /// </summary>
    protected internal virtual DomEventTarget? GetTheParent(DomEvent evt) => null;

    internal bool Dispatch(DomEvent evt)
    {
        evt.Dispatching = true;
        evt.Target = this;
        var path = new List<DomEventTarget> { this };
        for (var parent = GetTheParent(evt); parent != null; parent = parent.GetTheParent(evt))
            path.Add(parent);
        evt.SetPath(path);

        List<Exception>? errors = null;
        try
        {
            // Capturing phase: window → … → parent, then the target's capturing listeners.
            for (int i = path.Count - 1; i >= 0; i--)
            {
                if (evt.PropagationStopped) break;
                evt.EventPhase = i == 0 ? DomEvent.AT_TARGET : DomEvent.CAPTURING_PHASE;
                path[i].InvokeListeners(evt, capturePass: true, ref errors);
            }
            // Target (non-capturing listeners) and bubbling phase.
            for (int i = 0; i < path.Count; i++)
            {
                if (evt.PropagationStopped) break;
                if (i > 0 && !evt.Bubbles) break;
                evt.EventPhase = i == 0 ? DomEvent.AT_TARGET : DomEvent.BUBBLING_PHASE;
                path[i].InvokeListeners(evt, capturePass: false, ref errors);
            }
        }
        finally
        {
            evt.EventPhase = DomEvent.NONE;
            evt.CurrentTarget = null;
            evt.Dispatching = false;
            evt.ClearPropagationFlags();
            evt.SetPath(null);
        }

        if (errors != null) ExceptionDispatchInfo.Capture(errors[0]).Throw();
        return !evt.DefaultPrevented;
    }

    private void InvokeListeners(DomEvent evt, bool capturePass, ref List<Exception>? errors)
    {
        if (_listeners is null || _listeners.Count == 0) return;
        evt.CurrentTarget = this;
        var snapshot = _listeners.ToArray(); // listeners added during dispatch are not invoked (DOM "clone")
        foreach (var r in snapshot)
        {
            if (r.Removed || r.Type != evt.Type) continue;
            if (r.Capture != capturePass) continue;
            if (r.Once) RemoveEventListener(r.Type, r.Callback, r.Capture);
            evt.InPassiveListener = r.Passive;
            try
            {
                r.Callback(evt);
            }
            catch (Exception ex)
            {
                var window = DomWindow.Of(this);
                if (window?.ListenerError is { } handler) handler(ex, evt);
                else (errors ??= new List<Exception>()).Add(ex);
            }
            finally
            {
                evt.InPassiveListener = false;
            }
            if (evt.ImmediatePropagationStopped) break;
        }
    }
}
