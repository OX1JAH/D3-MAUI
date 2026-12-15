// Port of d3-drag/src/drag.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// The shape of the drag filter and container accessors, JS <c>function(event, d) { this }</c>:
/// <paramref name="that"/> is JS <c>this</c> (the element receiving the input event), <paramref name="evt"/> the
/// mousedown or touchstart event and <paramref name="d"/> the element's datum.
/// </summary>
public delegate TResult DragAccessor<out TResult>(DomEventTarget that, DomEvent evt, object? d);

/// <summary>
/// The shape of the drag subject accessor, JS <c>function(event, d) { this }</c>: <paramref name="that"/> is the
/// element, <paramref name="evt"/> a <c>"beforestart"</c> <see cref="DragEvent"/> and <paramref name="d"/> the
/// element's datum. Return the subject, or null to ignore the gesture.
/// </summary>
public delegate object? DragSubjectAccessor(DomEventTarget that, DragEvent evt, object? d);

/// <summary>
/// The full shape of a drag listener, JS <c>function(event, d) { this }</c>: <paramref name="that"/> is the dragged
/// element, <paramref name="evt"/> the drag event and <paramref name="d"/> the element's datum.
/// </summary>
public delegate void DragListener(DomEventTarget that, DragEvent evt, object? d);

public static partial class D3
{
    /// <summary>
    /// Creates a new drag behavior (d3.drag). Apply it to a selection with <c>selection.Call(drag)</c>; listen to
    /// gestures with <see cref="DragBehavior.On(string, DragListener)"/> (<c>"start"</c>, <c>"drag"</c>, <c>"end"</c>).
    /// </summary>
    public static DragBehavior Drag() => new();
}

/// <summary>
/// A drag behavior (the function returned by d3.drag): a reusable component that turns mouse and touch input on the
/// selected elements into <c>start</c>/<c>drag</c>/<c>end</c> events. Use <c>selection.Call(drag)</c> to apply it.
/// </summary>
public sealed class DragBehavior : ISelectionCallable
{
    private delegate void Gesture(string type, DomEvent @event, DomTouch? touch);

    // Ignore right-click, since that should open the context menu.
    private static bool DefaultFilter(DomEventTarget that, DomEvent @event, object? d)
    {
        return !DragJs.CtrlKey(@event) && DragJs.Button(@event) == 0;
    }

    private static DomEventTarget? DefaultContainer(DomEventTarget that, DomEvent @event, object? d)
    {
        return (that as DomNode)?.ParentNode;
    }

    private static object? DefaultSubject(DomEventTarget that, DragEvent @event, object? d)
    {
        return d == null ? new DragSubject(@event.X, @event.Y) : d;
    }

    private static bool DefaultTouchable(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var navigator = (DomWindow.Of(that) ?? D3.Document.DefaultView)?.Navigator;
        return (navigator?.MaxTouchPoints ?? 0) != 0 || that.HasProperty("ontouchstart");
    }

    private DragAccessor<bool> filter = DefaultFilter;
    private DragAccessor<DomEventTarget?> container = DefaultContainer;
    private DragSubjectAccessor subject = DefaultSubject;
    private SelectionFn<bool> touchable = DefaultTouchable;
    private readonly Dictionary<string, Gesture> gestures = new(StringComparer.Ordinal);
    private readonly Dispatch listeners = D3.Dispatch("start", "drag", "end");
    private int active = 0;
    private double mousedownx;
    private double mousedowny;
    private bool mousemoving;
    private object? touchending;
    private double clickDistance2 = 0;

    internal DragBehavior() { }

    /// <summary>
    /// Applies this behavior to the selected elements (JS <c>drag(selection)</c>): registers the <c>.drag</c>
    /// mousedown listener, and — on the elements accepted by <see cref="Touchable()"/> — the touch listeners and the
    /// <c>touch-action: none</c> and <c>-webkit-tap-highlight-color</c> styles.
    /// </summary>
    public void Invoke(Selection selection)
    {
        selection
            .On("mousedown.drag", (SelectionListener)Mousedowned)
            .Filter((node, d, i, nodes) => touchable(node, d, i, nodes))
            .On("touchstart.drag", (SelectionListener)Touchstarted)
            .On("touchmove.drag", (SelectionListener)Touchmoved, DragNoevent.Nonpassive)
            .On("touchend.drag touchcancel.drag", (SelectionListener)Touchended)
            .Style("touch-action", "none")
            .Style("-webkit-tap-highlight-color", "rgba(0,0,0,0)");
    }

    private void Mousedowned(DomEventTarget that, DomEvent @event, object? d)
    {
        if (touchending != null || !filter(that, @event, d)) return;
        var gesture = Beforestart(that, container(that, @event, d), @event, d, "mouse", null);
        if (gesture == null) return;
        var view = (@event as DomUIEvent)?.View;
        D3.Select(view)
            .On("mousemove.drag", (SelectionListener)Mousemoved, DragNoevent.Nonpassivecapture)
            .On("mouseup.drag", (SelectionListener)Mouseupped, DragNoevent.Nonpassivecapture);
        DragNodrag.Nodrag(view!);
        DragNoevent.Nopropagation(@event);
        mousemoving = false;
        mousedownx = DragJs.ClientX(@event);
        mousedowny = DragJs.ClientY(@event);
        gesture("start", @event, null);
    }

    private void Mousemoved(DomEventTarget that, DomEvent @event, object? d)
    {
        DragNoevent.Noevent(@event);
        if (!mousemoving)
        {
            double dx = DragJs.ClientX(@event) - mousedownx, dy = DragJs.ClientY(@event) - mousedowny;
            mousemoving = dx * dx + dy * dy > clickDistance2;
        }
        MouseGesture()("drag", @event, null);
    }

    private void Mouseupped(DomEventTarget that, DomEvent @event, object? d)
    {
        var view = (@event as DomUIEvent)?.View;
        D3.Select(view).On("mousemove.drag mouseup.drag", (SelectionListener?)null);
        DragNodrag.Yesdrag(view!, mousemoving);
        DragNoevent.Noevent(@event);
        MouseGesture()("end", @event, null);
    }

    // JS gestures.mouse(...) throws a TypeError when there is no mouse gesture.
    private Gesture MouseGesture() =>
        gestures.TryGetValue("mouse", out var g) ? g : throw new InvalidOperationException("gestures.mouse is not a function");

    private void Touchstarted(DomEventTarget that, DomEvent @event, object? d)
    {
        if (!filter(that, @event, d)) return;
        DomTouchList touches = DragJs.ChangedTouches(@event);
        DomEventTarget? c = container(that, @event, d);
        int n = touches.Length, i;
        Gesture? gesture;

        for (i = 0; i < n; ++i)
        {
            if ((gesture = Beforestart(that, c, @event, d, touches[i].Identifier, touches[i])) != null)
            {
                DragNoevent.Nopropagation(@event);
                gesture("start", @event, touches[i]);
            }
        }
    }

    private void Touchmoved(DomEventTarget that, DomEvent @event, object? d)
    {
        DomTouchList touches = DragJs.ChangedTouches(@event);
        int n = touches.Length, i;

        for (i = 0; i < n; ++i)
        {
            if (gestures.TryGetValue(DragJs.Key(touches[i].Identifier), out var gesture))
            {
                DragNoevent.Noevent(@event);
                gesture("drag", @event, touches[i]);
            }
        }
    }

    private void Touchended(DomEventTarget that, DomEvent @event, object? d)
    {
        DomTouchList touches = DragJs.ChangedTouches(@event);
        int n = touches.Length, i;

        var timeouts = DragTimeouts.Current;
        if (touchending != null) timeouts.ClearTimeout(touchending);
        touchending = timeouts.SetTimeout(() => { touchending = null; }, 500); // Ghost clicks are delayed!
        for (i = 0; i < n; ++i)
        {
            if (gestures.TryGetValue(DragJs.Key(touches[i].Identifier), out var gesture))
            {
                DragNoevent.Nopropagation(@event);
                gesture("end", @event, touches[i]);
            }
        }
    }

    // identifier is "mouse" (string) or a touch identifier (double), as in JS.
    private Gesture? Beforestart(DomEventTarget that, DomEventTarget? container, DomEvent @event, object? d, object identifier, DomTouch? touch)
    {
        var dispatch = listeners.Copy();
        double[] p = D3.Pointer(touch ?? (object)@event, container);
        double dx, dy;
        object? s;
        string key = identifier as string ?? DragJs.Key((double)identifier);

        if ((s = subject(that, new DragEvent("beforestart",
                sourceEvent: @event,
                subject: null,
                target: this,
                identifier: identifier,
                active: active,
                x: p[0],
                y: p[1],
                dx: 0,
                dy: 0,
                dispatch: dispatch), d)) == null) return null;

        dx = DragJs.Or0(DragSubjects.X(s) - p[0]);
        dy = DragJs.Or0(DragSubjects.Y(s) - p[1]);

        Gesture? gesture = null;
        gesture = (type, @event, touch) =>
        {
            double[] p0 = p;
            int n = 0;
            switch (type)
            {
                case "start": gestures[key] = gesture!; n = active++; break;
                case "end": gestures.Remove(key); --active; goto case "drag"; // falls through
                case "drag": p = D3.Pointer(touch ?? (object)@event, container); n = active; break;
            }
            dispatch.Call(
                type,
                that,
                new DragEvent(type,
                    sourceEvent: @event,
                    subject: s,
                    target: this,
                    identifier: identifier,
                    active: n,
                    x: p[0] + dx,
                    y: p[1] + dy,
                    dx: p[0] - p0[0],
                    dy: p[1] - p0[1],
                    dispatch: dispatch),
                d
            );
        };
        return gesture;
    }

    /// <summary>The filter (drag.filter()): by default it ignores events with the Control key down or a non-primary button.</summary>
    public DragAccessor<bool> Filter() => filter;

    /// <summary>
    /// Sets the filter (drag.filter(filter)): called with the element as <c>this</c>, the mousedown/touchstart event and
    /// the datum; returning false ignores the gesture. A null filter is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    public DragBehavior Filter(DragAccessor<bool>? filter)
    {
        this.filter = filter ?? DragConstant.Accessor(false);
        return this;
    }

    /// <summary>drag.filter((event, d) =&gt; …).</summary>
    public DragBehavior Filter(Func<DomEvent, object?, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e, d));

    /// <summary>drag.filter(event =&gt; …).</summary>
    public DragBehavior Filter(Func<DomEvent, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e));

    /// <summary>drag.filter(constant): every gesture passes (true) or none does (false).</summary>
    public DragBehavior Filter(bool filter) => Filter(DragConstant.Accessor(filter));

    /// <summary>The container accessor (drag.container()): by default the element's parent node.</summary>
    public DragAccessor<DomEventTarget?> Container() => container;

    /// <summary>
    /// Sets a constant container (drag.container(element)): the element whose coordinate system drag event x/y are in.
    /// A null container means page coordinates (as <c>d3.pointer(event, null)</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public DragBehavior Container(DomEventTarget? container)
    {
        this.container = DragConstant.Accessor(container);
        return this;
    }

    /// <summary>Sets the container accessor (drag.container(function)), called like the filter.</summary>
    public DragBehavior Container(DragAccessor<DomEventTarget?> container)
    {
        this.container = container ?? DragConstant.Accessor<DomEventTarget?>(null);
        return this;
    }

    /// <summary>drag.container((event, d) =&gt; …).</summary>
    public DragBehavior Container(Func<DomEvent, object?, DomEventTarget?> container) =>
        container is null ? Container((DomEventTarget?)null) : Container((that, e, d) => container(e, d));

    /// <summary>
    /// The subject accessor (drag.subject()): by default the element's datum, or — when it has none — a new
    /// <see cref="DragSubject"/> at the pointer position.
    /// </summary>
    public DragSubjectAccessor Subject() => subject;

    /// <summary>
    /// Sets the subject (drag.subject(subject)). A <see cref="DragSubjectAccessor"/> or
    /// <c>Func&lt;DragEvent, object?, object?&gt;</c> (also when passed as an object) is used as the accessor; any other
    /// value is a constant subject (null ignores every gesture). The subject's x and y are read at gesture start to
    /// offset the pointer: <see cref="IDragSubject"/>; a <see cref="DomEventTarget"/> property bag or a string-keyed
    /// dictionary with "x"/"y"; or any public property/field named X/Y (or x/y), e.g. d3-force's <c>ForceNode</c>.
    /// A missing coordinate counts as 0 offset, as in JS (<c>s.x - p[0] || 0</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public DragBehavior Subject(object? subject)
    {
        this.subject = subject switch
        {
            DragSubjectAccessor f => f,
            Func<DragEvent, object?, object?> f => (that, e, d) => f(e, d),
            Func<DragEvent, object?> f => (that, e, d) => f(e),
            _ => DragConstant.Subject(subject),
        };
        return this;
    }

    /// <summary>Sets the subject accessor (drag.subject(function)).</summary>
    public DragBehavior Subject(DragSubjectAccessor subject) => Subject((object?)subject);

    /// <summary>drag.subject((event, d) =&gt; …).</summary>
    public DragBehavior Subject(Func<DragEvent, object?, object?> subject) => Subject((object?)subject);

    /// <summary>drag.subject(event =&gt; …).</summary>
    public DragBehavior Subject(Func<DragEvent, object?> subject) => Subject((object?)subject);

    /// <summary>
    /// The touch-support detector (drag.touchable()): by default true when the window's
    /// <see cref="DomNavigator.MaxTouchPoints"/> is non-zero or the element has an <c>ontouchstart</c> property.
    /// </summary>
    public SelectionFn<bool> Touchable() => touchable;

    /// <summary>
    /// Sets the touch-support detector (drag.touchable(function)), evaluated per element when the behavior is applied
    /// (called like a <c>selection.filter</c> predicate). A null function is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    public DragBehavior Touchable(SelectionFn<bool>? touchable)
    {
        this.touchable = touchable ?? DragConstant.Touchable(false);
        return this;
    }

    /// <summary>drag.touchable(constant).</summary>
    public DragBehavior Touchable(bool touchable) => Touchable(DragConstant.Touchable(touchable));

    /// <summary>The listener registered for <paramref name="typenames"/> (as originally passed), or null (drag.on(typenames)).</summary>
    public Delegate? On(string typenames) => DragListeners.Get(listeners, typenames);

    /// <summary>
    /// Adds, replaces or (with null) removes a listener (drag.on(typenames, listener)) for <c>"start"</c>,
    /// <c>"drag"</c> or <c>"end"</c>, optionally named (<c>"drag.foo"</c>). The listener receives the dragged element
    /// (JS <c>this</c>), the <see cref="DragEvent"/> and the element's datum. Changes apply to gestures that start later.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public DragBehavior On(string typenames, DragListener? listener) => OnCore(typenames, listener);

    /// <summary>drag.on(typenames, (event, d) =&gt; …).</summary>
    public DragBehavior On(string typenames, Action<DragEvent, object?> listener) => OnCore(typenames, listener);

    /// <summary>drag.on(typenames, event =&gt; …).</summary>
    public DragBehavior On(string typenames, Action<DragEvent> listener) => OnCore(typenames, listener);

    private DragBehavior OnCore(string typenames, Delegate? listener)
    {
        listeners.On(typenames, DragListeners.Wrap(listener));
        return this;
    }

    /// <summary>The click distance (drag.clickDistance()), default 0.</summary>
    public double ClickDistance() => Math.Sqrt(clickDistance2);

    /// <summary>
    /// Sets the maximum distance, in client coordinates, the mouse may move between mousedown and mouseup and still
    /// let a subsequent click through (drag.clickDistance(distance)).
    /// </summary>
    public DragBehavior ClickDistance(double distance)
    {
        clickDistance2 = distance * distance;
        return this;
    }
}

/// <summary>Drag listeners as d3-dispatch callbacks, keeping the identity of what the caller passed (internal).</summary>
internal static class DragListeners
{
    private static readonly ConditionalWeakTable<Delegate, DispatchCallback> Wrappers = new();
    private static readonly ConditionalWeakTable<DispatchCallback, Delegate> Originals = new();

    public static DispatchCallback? Wrap(Delegate? listener)
    {
        if (listener is null) return null;
        return Wrappers.GetValue(listener, l =>
        {
            DispatchCallback callback = l switch
            {
                DragListener f => (that, args) => f((DomEventTarget)that!, (DragEvent)args[0]!, args.Length > 1 ? args[1] : null),
                Action<DragEvent, object?> f => (that, args) => f((DragEvent)args[0]!, args.Length > 1 ? args[1] : null),
                Action<DragEvent> f => (that, args) => f((DragEvent)args[0]!),
                _ => throw new ArgumentException("invalid callback: " + l),
            };
            Originals.AddOrUpdate(callback, l);
            return callback;
        });
    }

    public static Delegate? Get(Dispatch dispatch, string typenames)
    {
        var callback = dispatch.On(typenames);
        if (callback is null) return null;
        return Originals.TryGetValue(callback, out var original) ? original : callback;
    }
}

/// <summary>JS field reads on DOM events that d3-drag (and d3-zoom/d3-brush) perform, with JS undefined semantics (internal).</summary>
internal static class DragJs
{
    /// <summary>JS <c>event.ctrlKey</c> (undefined, i.e. false, on events without modifiers).</summary>
    public static bool CtrlKey(DomEvent e) => e switch
    {
        DomMouseEvent m => m.CtrlKey,
        DomTouchEvent t => t.CtrlKey,
        DomKeyboardEvent k => k.CtrlKey,
        _ => false,
    };

    /// <summary>JS <c>event.button</c> (undefined, falsy like 0, on non-mouse events).</summary>
    public static int Button(DomEvent e) => (e as DomMouseEvent)?.Button ?? 0;

    /// <summary>JS <c>event.clientX</c> (undefined → NaN).</summary>
    public static double ClientX(DomEvent e) => (e as IDomClientPoint)?.ClientX ?? double.NaN;

    /// <summary>JS <c>event.clientY</c> (undefined → NaN).</summary>
    public static double ClientY(DomEvent e) => (e as IDomClientPoint)?.ClientY ?? double.NaN;

    /// <summary>JS <c>event.changedTouches</c>; a TypeError in JS when the event has none.</summary>
    public static DomTouchList ChangedTouches(DomEvent e) =>
        (e as DomTouchEvent)?.ChangedTouches ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'length')");

    /// <summary>The property key a touch identifier becomes in the JS <c>gestures</c> object.</summary>
    public static string Key(double identifier) => Js.NumberToString(identifier);

    /// <summary>JS <c>x || 0</c> for a number (NaN, 0 and -0 become 0).</summary>
    public static double Or0(double x) => double.IsNaN(x) || x == 0 ? 0 : x;
}
