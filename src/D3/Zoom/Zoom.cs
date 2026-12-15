// Port of d3-zoom/src/zoom.js
using System.Reflection;
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// The shape of the zoom filter and wheel-delta accessors, JS <c>function(event, d) { this }</c>:
/// <paramref name="that"/> is JS <c>this</c> (the element receiving the input event), <paramref name="evt"/> the input
/// event and <paramref name="d"/> the element's datum.
/// </summary>
public delegate TResult ZoomEventFn<out TResult>(DomEventTarget that, DomEvent evt, object? d);

/// <summary>
/// The shape of the zoom extent accessor, JS <c>function(...arguments) { this }</c> returning
/// <c>[[x0, y0], [x1, y1]]</c>: <paramref name="that"/> is the zoomable element and <paramref name="d"/> its datum.
/// When the extent is computed for an input event (wheel, mouse, touch, dblclick), JS passes only <c>d</c>, so
/// <paramref name="i"/> and <paramref name="nodes"/> are null; for programmatic transforms (selection or transition)
/// they are the element's index and group.
/// </summary>
public delegate double[][] ZoomExtent(DomEventTarget that, object? d, int? i, IReadOnlyList<DomEventTarget?>? nodes);

/// <summary>
/// The shape of the zoom constraint function, JS <c>function(transform, extent, translateExtent)</c>: returns a
/// transform that respects <paramref name="translateExtent"/> given the viewport <paramref name="extent"/>.
/// </summary>
public delegate ZoomTransform ZoomConstrain(ZoomTransform transform, double[][] extent, double[][] translateExtent);

/// <summary>
/// The full shape of a zoom listener, JS <c>function(event, d) { this }</c>: <paramref name="that"/> is the zoomed
/// element, <paramref name="evt"/> the zoom event and <paramref name="d"/> the element's datum.
/// </summary>
public delegate void ZoomListener(DomEventTarget that, ZoomEvent evt, object? d);

public static partial class D3
{
    /// <summary>
    /// Creates a new zoom behavior (d3.zoom). Apply it to a selection with <c>selection.Call(zoom)</c>; listen to
    /// gestures with <see cref="ZoomBehavior.On(string, ZoomListener)"/> (<c>"start"</c>, <c>"zoom"</c>, <c>"end"</c>).
    /// </summary>
    public static ZoomBehavior Zoom() => new();
}

/// <summary>
/// A zoom behavior (the function returned by d3.zoom): a reusable component that turns wheel, mouse drag, double-click
/// and touch (pan, pinch, double-tap) input on the selected elements into zoom transforms, stored on each element as
/// <c>__zoom</c> (see <see cref="D3.ZoomTransform(DomEventTarget)"/>), and emits <c>start</c>/<c>zoom</c>/<c>end</c>
/// events. Use <c>selection.Call(zoom)</c> to apply it.
/// </summary>
public sealed class ZoomBehavior : ISelectionCallable
{
    private const string ZoomProperty = ZoomTransforms.ZoomProperty;
    private const string ZoomingProperty = "__zooming";

    private static readonly DomEventListenerOptions Nonpassive = new() { Passive = false };

    // Ignore right-click, since that should open the context menu.
    // except for pinch-to-zoom, which is sent as a wheel+ctrlKey event
    private static bool DefaultFilter(DomEventTarget that, DomEvent @event, object? d)
    {
        return (!DragJs.CtrlKey(@event) || @event.Type == "wheel") && DragJs.Button(@event) == 0;
    }

    private static double[][] DefaultExtent(DomEventTarget that, object? d, int? i, IReadOnlyList<DomEventTarget?>? nodes)
    {
        DomEventTarget e = that;
        if (e is DomSvgElement svgElement)
        {
            DomSvgElement s = svgElement.OwnerSVGElement ?? svgElement;
            if (s.HasAttribute("viewBox"))
            {
                var r = SvgOf(s).ViewBox.BaseVal;
                return [[r.X, r.Y], [r.X + r.Width, r.Y + r.Height]];
            }
            var svg = SvgOf(s);
            return [[0, 0], [svg.Width.BaseVal.Value, svg.Height.BaseVal.Value]];
        }
        // JS reads clientWidth/clientHeight; on a non-element (window, document) they are undefined (NaN when used).
        var element = e as DomElement;
        return [[0, 0], [element?.ClientWidth ?? double.NaN, element?.ClientHeight ?? double.NaN]];
    }

    // JS e.viewBox.baseVal / e.width.baseVal on an SVG element that is not an <svg> (detached): a TypeError.
    private static DomSvgSvgElement SvgOf(DomSvgElement e) =>
        e as DomSvgSvgElement ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'baseVal')");

    private static object? DefaultTransform(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var z = that.GetProperty(ZoomProperty);
        return Js.Truthy(z) ? z : ZoomTransforms.Identity;
    }

    private static double DefaultWheelDelta(DomEventTarget that, DomEvent @event, object? d)
    {
        var wheel = @event as DomWheelEvent;
        double deltaY = wheel?.DeltaY ?? double.NaN;
        int deltaMode = wheel?.DeltaMode ?? 0;
        return -deltaY * (deltaMode == 1 ? 0.05 : deltaMode != 0 ? 1 : 0.002) * (DragJs.CtrlKey(@event) ? 10 : 1);
    }

    private static bool DefaultTouchable(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var navigator = (DomWindow.Of(that) ?? D3.Document.DefaultView)?.Navigator;
        return (navigator?.MaxTouchPoints ?? 0) != 0 || that.HasProperty("ontouchstart");
    }

    private static ZoomTransform DefaultConstrain(ZoomTransform transform, double[][] extent, double[][] translateExtent)
    {
        double dx0 = transform.InvertX(extent[0][0]) - translateExtent[0][0],
            dx1 = transform.InvertX(extent[1][0]) - translateExtent[1][0],
            dy0 = transform.InvertY(extent[0][1]) - translateExtent[0][1],
            dy1 = transform.InvertY(extent[1][1]) - translateExtent[1][1];
        return transform.Translate(
            dx1 > dx0 ? (dx0 + dx1) / 2 : Or(Js.Min(0, dx0), Js.Max(0, dx1)),
            dy1 > dy0 ? (dy0 + dy1) / 2 : Or(Js.Min(0, dy0), Js.Max(0, dy1))
        );
    }

    // JS `a || b` for numbers.
    private static double Or(double a, double b) => Js.Truthy(a) ? a : b;

    private ZoomEventFn<bool> filter = DefaultFilter;
    private ZoomExtent extent = DefaultExtent;
    private ZoomConstrain constrain = DefaultConstrain;
    private ZoomEventFn<double> wheelDelta = DefaultWheelDelta;
    private SelectionFn<bool> touchable = DefaultTouchable;
    private readonly double[] scaleExtent = [0, double.PositiveInfinity];
    private readonly double[][] translateExtent = [[double.NegativeInfinity, double.NegativeInfinity], [double.PositiveInfinity, double.PositiveInfinity]];
    private double duration = 250;
    private Delegate interpolateOriginal = D3.InterpolateZoom;
    private Func<double[], double[], Func<double, double[]>> interpolate = ZoomInterpolate(D3.InterpolateZoom);
    private readonly Dispatch listeners = D3.Dispatch("start", "zoom", "end");
    private object? touchstarting;
    private double[]? touchfirst;
    private object? touchending;
    private const double touchDelay = 500;
    private const double wheelDelay = 150;
    private double clickDistance2 = 0;
    private double tapDistance = 10;

    // The listeners registered on the elements (stable identities, like the JS inner functions).
    private readonly SelectionListener wheeled, mousedowned, dblclicked, touchstarted, touchmoved, touchended;
    private readonly SelectionFn<object?> defaultTransform = DefaultTransform;

    internal ZoomBehavior()
    {
        wheeled = Wheeled;
        mousedowned = Mousedowned;
        dblclicked = Dblclicked;
        touchstarted = Touchstarted;
        touchmoved = Touchmoved;
        touchended = Touchended;
    }

    /// <summary>
    /// Applies this behavior to the selected elements (JS <c>zoom(selection)</c>): initializes each element's
    /// <c>__zoom</c> transform (keeping an existing one), registers the <c>.zoom</c> wheel (non-passive), mousedown and
    /// dblclick listeners, and — on the elements accepted by <see cref="Touchable()"/> — the touch listeners and the
    /// <c>-webkit-tap-highlight-color</c> style.
    /// </summary>
    public void Invoke(Selection selection)
    {
        selection
            .Property(ZoomProperty, defaultTransform)
            .On("wheel.zoom", wheeled, Nonpassive)
            .On("mousedown.zoom", mousedowned)
            .On("dblclick.zoom", dblclicked)
          .Filter((node, d, i, nodes) => touchable(node, d, i, nodes))
            .On("touchstart.zoom", touchstarted)
            .On("touchmove.zoom", touchmoved)
            .On("touchend.zoom touchcancel.zoom", touchended)
            .Style("-webkit-tap-highlight-color", "rgba(0,0,0,0)");
    }

    /// <summary>zoom.transform(selection, transform) with a constant transform (also usable as <c>selection.Call(zoom.Transform, t)</c>).</summary>
    public void Transform(ISelectionSource collection, ZoomTransform transform) => TransformCore(collection, transform, null, null);

    /// <summary>zoom.transform(selection, transform, point) with a constant transform.</summary>
    public void Transform(ISelectionSource collection, ZoomTransform transform, double[]? point) => TransformCore(collection, transform, point, null);

    /// <summary>zoom.transform(selection, transform, point, event) with a constant transform.</summary>
    public void Transform(ISelectionSource collection, ZoomTransform transform, double[]? point, object? @event) => TransformCore(collection, transform, point, @event);

    /// <summary>zoom.transform(selection, function) with a transform function <c>(node, d, i, nodes) =&gt; transform</c> (also usable as <c>selection.Call(zoom.Transform, f)</c>).</summary>
    public void Transform(ISelectionSource collection, SelectionFn<ZoomTransform> transform) => TransformCore(collection, transform, null, null);

    /// <summary>zoom.transform(selection, function, point, event) with a transform function <c>(node, d, i, nodes) =&gt; transform</c>.</summary>
    public void Transform(ISelectionSource collection, SelectionFn<ZoomTransform> transform, object? point = null, object? @event = null) =>
        TransformCore(collection, transform, point, @event);

    /// <summary>
    /// Sets the current zoom transform of the selected elements to <paramref name="transform"/>
    /// (zoom.transform(selection, transform[, point[, event]])), emitting start, zoom and end events.
    /// <para>
    /// <paramref name="collection"/> is a <see cref="Selection"/> (the transform is applied immediately, after
    /// interrupting any active transition) or a <see cref="Transition"/> (the transform is interpolated with
    /// <see cref="Interpolate()"/> from the current transform, around <paramref name="point"/> or the centre of the
    /// viewport extent). <paramref name="transform"/> is a <see cref="ZoomTransform"/> or a function evaluated per
    /// element (a <see cref="SelectionFn{TResult}"/> or any delegate taking (d, i, nodes), JS <c>typeof === "function"</c>);
    /// <paramref name="point"/> is null, a <c>double[]</c> [x, y] or such a function; <paramref name="event"/> becomes
    /// the zoom events' <see cref="ZoomEvent.SourceEvent"/>.
    /// </para>
    /// </summary>
    public void Transform(ISelectionSource collection, object? transform, object? point = null, object? @event = null) =>
        TransformCore(collection, transform, point, @event);

    private void TransformCore(ISelectionSource collection, object? transform, object? point, object? @event)
    {
        var selection = collection.Selection();
        selection.Property(ZoomProperty, defaultTransform);
        if (!ReferenceEquals(collection, selection))
        {
            Schedule(collection as Transition
                ?? throw new ArgumentException("collection must be a selection or a transition", nameof(collection)),
                transform, point, @event);
        }
        else
        {
            selection.Interrupt().Each((that, d, i, nodes) =>
            {
                var g = Gesture(that, new ZoomArgs(d, i, nodes))
                    .Event(@event)
                    .Start();
                g.Zoom(null, ZoomValues.Transform(transform, that, d, i, nodes))
                    .End();
            });
        }
    }

    /// <summary>zoom.scaleBy(selection, k, p, event) with a function <c>(node, d, i, nodes) =&gt; k</c>.</summary>
    public void ScaleBy(ISelectionSource selection, SelectionFn<double> k, object? p = null, object? @event = null) =>
        ScaleBy(selection, (object?)k, p, @event);

    /// <summary>
    /// Multiplies the current zoom transform's scale of the selected elements by <paramref name="k"/>
    /// (zoom.scaleBy(selection, k[, p[, event]])), keeping the point <paramref name="p"/> (default: the centre of the
    /// viewport extent) fixed; see <see cref="ScaleTo(ISelectionSource, object?, object?, object?)"/>. <paramref name="k"/> is a number
    /// or a function evaluated per element.
    /// </summary>
    public void ScaleBy(ISelectionSource selection, object? k, object? p = null, object? @event = null)
    {
        ScaleTo(selection, (SelectionFn<double>)((that, d, i, nodes) =>
        {
            double k0 = ZoomOf(that).K,
                k1 = ZoomValues.Number(k, that, d, i, nodes);
            return k0 * k1;
        }), p, @event);
    }

    /// <summary>zoom.scaleTo(selection, k, p, event) with a function <c>(node, d, i, nodes) =&gt; k</c>.</summary>
    public void ScaleTo(ISelectionSource selection, SelectionFn<double> k, object? p = null, object? @event = null) =>
        ScaleTo(selection, (object?)k, p, @event);

    /// <summary>
    /// Sets the current zoom transform's scale of the selected elements to <paramref name="k"/> (clamped to
    /// <see cref="ScaleExtent()"/>), keeping the point <paramref name="p"/> fixed (zoom.scaleTo(selection, k[, p[, event]])).
    /// <paramref name="p"/> is null (the centre of the viewport extent), a <c>double[]</c> [x, y] or a function evaluated
    /// per element; the result is constrained. On a transition, the change is animated.
    /// </summary>
    public void ScaleTo(ISelectionSource selection, object? k, object? p = null, object? @event = null)
    {
        TransformCore(selection, (SelectionFn<ZoomTransform>)((that, d, i, nodes) =>
        {
            var e = extent(that, d, i, nodes);
            var t0 = ZoomOf(that);
            var p0 = p == null ? Centroid(e) : ZoomValues.Point(p, that, d, i, nodes);
            var p1 = t0.Invert(p0);
            double k1 = ZoomValues.Number(k, that, d, i, nodes);
            return constrain(Translate(Scale(t0, k1), p0, p1), e, translateExtent);
        }), p, @event);
    }

    /// <summary>zoom.translateBy(selection, x, y, event) with functions <c>(node, d, i, nodes) =&gt; value</c>.</summary>
    public void TranslateBy(ISelectionSource selection, SelectionFn<double> x, SelectionFn<double> y, object? @event = null) =>
        TranslateBy(selection, (object?)x, (object?)y, @event);

    /// <summary>
    /// Translates the current zoom transform of the selected elements by <paramref name="x"/> and <paramref name="y"/>
    /// (in the transform's coordinates, i.e. scaled by k) (zoom.translateBy(selection, x, y[, event])). Each is a number
    /// or a function evaluated per element; the result is constrained.
    /// </summary>
    public void TranslateBy(ISelectionSource selection, object? x, object? y, object? @event = null)
    {
        TransformCore(selection, (SelectionFn<ZoomTransform>)((that, d, i, nodes) =>
        {
            return constrain(ZoomOf(that).Translate(
                ZoomValues.Number(x, that, d, i, nodes),
                ZoomValues.Number(y, that, d, i, nodes)
            ), extent(that, d, i, nodes), translateExtent);
        }), null, @event);
    }

    /// <summary>zoom.translateTo(selection, x, y, p, event) with functions <c>(node, d, i, nodes) =&gt; value</c>.</summary>
    public void TranslateTo(ISelectionSource selection, SelectionFn<double> x, SelectionFn<double> y, object? p = null, object? @event = null) =>
        TranslateTo(selection, (object?)x, (object?)y, p, @event);

    /// <summary>
    /// Translates the current zoom transform of the selected elements so that the point (<paramref name="x"/>,
    /// <paramref name="y"/>) appears at <paramref name="p"/> (default: the centre of the viewport extent)
    /// (zoom.translateTo(selection, x, y[, p[, event]])); the scale is unchanged and the result constrained.
    /// </summary>
    public void TranslateTo(ISelectionSource selection, object? x, object? y, object? p = null, object? @event = null)
    {
        TransformCore(selection, (SelectionFn<ZoomTransform>)((that, d, i, nodes) =>
        {
            var e = extent(that, d, i, nodes);
            var t = ZoomOf(that);
            var p0 = p == null ? Centroid(e) : ZoomValues.Point(p, that, d, i, nodes);
            return constrain(ZoomTransforms.Identity.Translate(p0[0], p0[1]).Scale(t.K).Translate(
                -ZoomValues.Number(x, that, d, i, nodes),
                -ZoomValues.Number(y, that, d, i, nodes)
            ), e, translateExtent);
        }), p, @event);
    }

    private ZoomTransform Scale(ZoomTransform transform, double k)
    {
        k = Js.Max(scaleExtent[0], Js.Min(scaleExtent[1], k));
        return k == transform.K ? transform : new ZoomTransform(k, transform.X, transform.Y);
    }

    private static ZoomTransform Translate(ZoomTransform transform, double[] p0, double[] p1)
    {
        double x = p0[0] - p1[0] * transform.K, y = p0[1] - p1[1] * transform.K;
        return x == transform.X && y == transform.Y ? transform : new ZoomTransform(transform.K, x, y);
    }

    private static double[] Centroid(double[][] extent)
    {
        return [(extent[0][0] + extent[1][0]) / 2, (extent[0][1] + extent[1][1]) / 2];
    }

    private void Schedule(Transition transition, object? transform, object? point, object? @event)
    {
        transition
            .On("start.zoom", (SelectionAction)((that, d, i, nodes) => { Gesture(that, new ZoomArgs(d, i, nodes)).Event(@event).Start(); }))
            .On("interrupt.zoom end.zoom", (SelectionAction)((that, d, i, nodes) => { Gesture(that, new ZoomArgs(d, i, nodes)).Event(@event).End(); }))
            .Tween("zoom", (SelectionFn<object?>)((that, d, i, nodes) =>
            {
                var g = Gesture(that, new ZoomArgs(d, i, nodes)).Event(@event);
                var e = extent(that, d, i, nodes);
                var p = point == null ? Centroid(e) : ZoomValues.Point(point, that, d, i, nodes);
                double w = Js.Max(e[1][0] - e[0][0], e[1][1] - e[0][1]);
                var a = ZoomOf(that);
                var b = ZoomValues.Transform(transform, that, d, i, nodes);
                var interpolator = interpolate([.. a.Invert(p), w / a.K], [.. b.Invert(p), w / b.K]);
                return (Action<double>)(t =>
                {
                    ZoomTransform tt;
                    if (t == 1) tt = b; // Avoid rounding error on end.
                    else { var l = interpolator(t); double k = w / l[2]; tt = new ZoomTransform(k, p[0] - l[0] * k, p[1] - l[1] * k); }
                    g.Zoom(null, tt);
                });
            }));
    }

    private ZoomGesture Gesture(DomEventTarget that, ZoomArgs args, bool clean = false)
    {
        return (!clean ? that.GetProperty(ZoomingProperty) as ZoomGesture : null) ?? new ZoomGesture(this, that, args);
    }

    private static ZoomTransform ZoomOf(DomEventTarget that) =>
        that.GetProperty(ZoomProperty) as ZoomTransform
        ?? throw new InvalidOperationException("The element has no zoom transform (__zoom); apply the zoom behavior first.");

    /// <summary>JS <c>arguments</c> of the accessor calls: (d) for input events, (d, i, nodes) for programmatic zooms.</summary>
    private readonly record struct ZoomArgs(object? D, int? I = null, IReadOnlyList<DomEventTarget?>? Nodes = null);

    /// <summary>A touch tracked by a gesture: JS <c>[point, location, identifier]</c>.</summary>
    private sealed class ZoomTouch(double[] p, double[] l, double identifier)
    {
        public double[] P = p;
        public double[] L = l;
        public readonly double Identifier = identifier;
    }

    /// <summary>One zoom gesture on one element (JS <c>Gesture</c>), stored as <c>__zooming</c> while active.</summary>
    private sealed class ZoomGesture
    {
        private readonly ZoomBehavior zoom;
        public readonly DomEventTarget that;
        public int active;
        public object? sourceEvent;
        public readonly double[][] extent;
        public int taps;
        public double[][]? mouse;
        public ZoomTouch? touch0;
        public ZoomTouch? touch1;
        public object? wheel;
        public bool moved;

        public ZoomGesture(ZoomBehavior zoom, DomEventTarget that, ZoomArgs args)
        {
            this.zoom = zoom;
            this.that = that;
            this.active = 0;
            this.sourceEvent = null;
            this.extent = zoom.extent(that, args.D, args.I, args.Nodes);
            this.taps = 0;
        }

        public ZoomGesture Event(object? @event)
        {
            if (@event != null) this.sourceEvent = @event;
            return this;
        }

        public ZoomGesture Start()
        {
            if (++this.active == 1)
            {
                this.that.SetProperty(ZoomingProperty, this);
                this.Emit("start");
            }
            return this;
        }

        public ZoomGesture Zoom(string? key, ZoomTransform transform)
        {
            if (this.mouse != null && key != "mouse") this.mouse[1] = transform.Invert(this.mouse[0]);
            if (this.touch0 != null && key != "touch") this.touch0.L = transform.Invert(this.touch0.P);
            if (this.touch1 != null && key != "touch") this.touch1.L = transform.Invert(this.touch1.P);
            this.that.SetProperty(ZoomProperty, transform);
            this.Emit("zoom");
            return this;
        }

        public ZoomGesture End()
        {
            if (--this.active == 0)
            {
                this.that.DeleteProperty(ZoomingProperty);
                this.Emit("end");
            }
            return this;
        }

        public void Emit(string type)
        {
            var d = D3.Select(this.that).Datum();
            zoom.listeners.Call(
                type,
                this.that,
                new ZoomEvent(type,
                    sourceEvent: this.sourceEvent,
                    target: zoom,
                    transform: ZoomOf(this.that),
                    dispatch: zoom.listeners),
                d
            );
        }
    }

    private void Wheeled(DomEventTarget that, DomEvent @event, object? d)
    {
        if (!filter(that, @event, d)) return;
        var g = Gesture(that, new ZoomArgs(d)).Event(@event);
        var t = ZoomOf(that);
        double k = Js.Max(scaleExtent[0], Js.Min(scaleExtent[1], t.K * Js.Pow(2, wheelDelta(that, @event, d))));
        var p = D3.Pointer(@event);
        var timeouts = DragTimeouts.Current;

        // If the mouse is in the same location as before, reuse it.
        // If there were recent wheel events, reset the wheel idle timeout.
        if (g.wheel != null)
        {
            if (g.mouse![0][0] != p[0] || g.mouse[0][1] != p[1])
            {
                g.mouse[1] = t.Invert(g.mouse[0] = p);
            }
            timeouts.ClearTimeout(g.wheel);
        }

        // If this wheel event won’t trigger a transform change, ignore it.
        else if (t.K == k) return;

        // Otherwise, capture the mouse point and location at the start.
        else
        {
            g.mouse = [p, t.Invert(p)];
            D3.Interrupt(that);
            g.Start();
        }

        ZoomNoevent.Noevent(@event);
        g.wheel = timeouts.SetTimeout(Wheelidled, wheelDelay);
        g.Zoom("mouse", constrain(Translate(Scale(t, k), g.mouse[0], g.mouse[1]), g.extent, translateExtent));

        void Wheelidled()
        {
            g.wheel = null;
            g.End();
        }
    }

    private void Mousedowned(DomEventTarget that, DomEvent @event, object? d)
    {
        if (touchending != null || !filter(that, @event, d)) return;
        double x0 = 0, y0 = 0;
        Selection? v = null;
        var currentTarget = @event.CurrentTarget;
        var g = Gesture(that, new ZoomArgs(d), true).Event(@event);
        var view = (@event as DomUIEvent)?.View;
        v = D3.Select(view).On("mousemove.zoom", (SelectionListener)Mousemoved, true).On("mouseup.zoom", (SelectionListener)Mouseupped, true);
        var p = D3.Pointer(@event, currentTarget);
        x0 = DragJs.ClientX(@event);
        y0 = DragJs.ClientY(@event);

        DragNodrag.Nodrag(view!);
        ZoomNoevent.Nopropagation(@event);
        g.mouse = [p, ZoomOf(that).Invert(p)];
        D3.Interrupt(that);
        g.Start();

        void Mousemoved(DomEventTarget _, DomEvent @event, object? __)
        {
            ZoomNoevent.Noevent(@event);
            if (!g.moved)
            {
                double dx = DragJs.ClientX(@event) - x0, dy = DragJs.ClientY(@event) - y0;
                g.moved = dx * dx + dy * dy > clickDistance2;
            }
            var t = ZoomOf(g.that);
            g.Event(@event)
             .Zoom("mouse", constrain(Translate(t, g.mouse![0] = D3.Pointer(@event, currentTarget), g.mouse[1]), g.extent, translateExtent));
        }

        void Mouseupped(DomEventTarget _, DomEvent @event, object? __)
        {
            v!.On("mousemove.zoom mouseup.zoom", (SelectionListener?)null);
            DragNodrag.Yesdrag((@event as DomUIEvent)?.View!, g.moved);
            ZoomNoevent.Noevent(@event);
            g.Event(@event).End();
        }
    }

    private void Dblclicked(DomEventTarget that, DomEvent @event, object? d)
    {
        if (!filter(that, @event, d)) return;
        var t0 = ZoomOf(that);
        var p0 = D3.Pointer(@event is DomTouchEvent te ? te.ChangedTouches[0] : @event, that);
        var p1 = t0.Invert(p0);
        double k1 = t0.K * (ZoomJs.ShiftKey(@event) ? 0.5 : 2);
        var t1 = constrain(Translate(Scale(t0, k1), p0, p1), extent(that, d, null, null), translateExtent);

        ZoomNoevent.Noevent(@event);
        if (duration > 0) Schedule(D3.Select(that).Transition().Duration(duration), t1, p0, @event);
        else TransformCore(D3.Select(that), t1, p0, @event);
    }

    private void Touchstarted(DomEventTarget that, DomEvent @event, object? d)
    {
        if (!filter(that, @event, d)) return;
        var touches = ZoomJs.Touches(@event);
        int n = touches.Length;
        var g = Gesture(that, new ZoomArgs(d), DragJs.ChangedTouches(@event).Length == n).Event(@event);
        bool started = false;
        int i;
        ZoomTouch? p = null;
        var timeouts = DragTimeouts.Current;

        ZoomNoevent.Nopropagation(@event);
        for (i = 0; i < n; ++i)
        {
            var t = touches[i];
            var point = D3.Pointer(t, that);
            p = new ZoomTouch(point, ZoomOf(that).Invert(point), t.Identifier);
            if (g.touch0 == null) { g.touch0 = p; started = true; g.taps = 1 + (touchstarting != null ? 1 : 0); }
            else if (g.touch1 == null && g.touch0.Identifier != p.Identifier) { g.touch1 = p; g.taps = 0; }
        }

        if (touchstarting != null) { timeouts.ClearTimeout(touchstarting); touchstarting = null; }

        if (started)
        {
            if (g.taps < 2) { touchfirst = p!.P; touchstarting = timeouts.SetTimeout(() => { touchstarting = null; }, touchDelay); }
            D3.Interrupt(that);
            g.Start();
        }
    }

    private void Touchmoved(DomEventTarget that, DomEvent @event, object? d)
    {
        if (that.GetProperty(ZoomingProperty) is not ZoomGesture) return;
        var g = Gesture(that, new ZoomArgs(d)).Event(@event);
        var touches = DragJs.ChangedTouches(@event);
        int n = touches.Length, i;
        ZoomTransform t;
        double[] p, l;

        ZoomNoevent.Noevent(@event);
        for (i = 0; i < n; ++i)
        {
            var touch = touches[i];
            p = D3.Pointer(touch, that);
            if (g.touch0 != null && g.touch0.Identifier == touch.Identifier) g.touch0.P = p;
            else if (g.touch1 != null && g.touch1.Identifier == touch.Identifier) g.touch1.P = p;
        }
        t = ZoomOf(g.that);
        if (g.touch1 != null)
        {
            double[] p0 = g.touch0!.P, l0 = g.touch0.L,
                p1 = g.touch1.P, l1 = g.touch1.L;
            double dp, dl, a, b;
            a = p1[0] - p0[0]; b = p1[1] - p0[1]; dp = a * a + b * b;
            a = l1[0] - l0[0]; b = l1[1] - l0[1]; dl = a * a + b * b;
            t = Scale(t, Math.Sqrt(dp / dl));
            p = [(p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2];
            l = [(l0[0] + l1[0]) / 2, (l0[1] + l1[1]) / 2];
        }
        else if (g.touch0 != null) { p = g.touch0.P; l = g.touch0.L; }
        else return;

        g.Zoom("touch", constrain(Translate(t, p, l), g.extent, translateExtent));
    }

    private void Touchended(DomEventTarget that, DomEvent @event, object? d)
    {
        if (that.GetProperty(ZoomingProperty) is not ZoomGesture) return;
        var g = Gesture(that, new ZoomArgs(d)).Event(@event);
        var touches = DragJs.ChangedTouches(@event);
        int n = touches.Length, i;
        DomTouch? t = null;
        var timeouts = DragTimeouts.Current;

        ZoomNoevent.Nopropagation(@event);
        if (touchending != null) timeouts.ClearTimeout(touchending);
        touchending = timeouts.SetTimeout(() => { touchending = null; }, touchDelay);
        for (i = 0; i < n; ++i)
        {
            t = touches[i];
            if (g.touch0 != null && g.touch0.Identifier == t.Identifier) g.touch0 = null;
            else if (g.touch1 != null && g.touch1.Identifier == t.Identifier) g.touch1 = null;
        }
        if (g.touch1 != null && g.touch0 == null) { g.touch0 = g.touch1; g.touch1 = null; }
        if (g.touch0 != null) g.touch0.L = ZoomOf(that).Invert(g.touch0.P);
        else
        {
            g.End();
            // If this was a dbltap, reroute to the (optional) dblclick.zoom handler.
            if (g.taps == 2)
            {
                var tp = D3.Pointer(t ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'clientX')"), that);
                if (Js.Hypot(touchfirst![0] - tp[0], touchfirst[1] - tp[1]) < tapDistance)
                {
                    var p = D3.Select(that).On("dblclick.zoom");
                    if (p != null) ZoomJs.InvokeListener(p, that, @event, d);
                }
            }
        }
    }

    /// <summary>The wheel delta function (zoom.wheelDelta()): by default −deltaY × (0.05 for lines, 1 for pages, 0.002 for pixels) × (10 with Control).</summary>
    public ZoomEventFn<double> WheelDelta() => wheelDelta;

    /// <summary>
    /// Sets the wheel delta function (zoom.wheelDelta(delta)): called with the element as <c>this</c>, the wheel event
    /// and the datum; the scale is multiplied by 2^delta.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ZoomBehavior WheelDelta(ZoomEventFn<double> delta)
    {
        wheelDelta = delta ?? throw new ArgumentNullException(nameof(delta));
        return this;
    }

    /// <summary>zoom.wheelDelta((event, d) =&gt; …).</summary>
    public ZoomBehavior WheelDelta(Func<DomEvent, object?, double> delta) => WheelDelta((that, e, d) => delta(e, d));

    /// <summary>zoom.wheelDelta(event =&gt; …).</summary>
    public ZoomBehavior WheelDelta(Func<DomEvent, double> delta) => WheelDelta((that, e, d) => delta(e));

    /// <summary>zoom.wheelDelta(constant).</summary>
    public ZoomBehavior WheelDelta(double delta) => WheelDelta(ZoomConstant.EventFn(delta));

    /// <summary>
    /// The filter (zoom.filter()): by default it ignores events with the Control key down (except wheel events, which
    /// is how pinch-to-zoom arrives) and events from a non-primary button.
    /// </summary>
    public ZoomEventFn<bool> Filter() => filter;

    /// <summary>
    /// Sets the filter (zoom.filter(filter)): called with the element as <c>this</c>, the input event and the datum;
    /// returning false ignores the event. A null filter is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ZoomBehavior Filter(ZoomEventFn<bool>? filter)
    {
        this.filter = filter ?? ZoomConstant.EventFn(false);
        return this;
    }

    /// <summary>zoom.filter((event, d) =&gt; …).</summary>
    public ZoomBehavior Filter(Func<DomEvent, object?, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e, d));

    /// <summary>zoom.filter(event =&gt; …).</summary>
    public ZoomBehavior Filter(Func<DomEvent, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e));

    /// <summary>zoom.filter(constant): every event passes (true) or none does (false).</summary>
    public ZoomBehavior Filter(bool filter) => Filter(ZoomConstant.EventFn(filter));

    /// <summary>
    /// The touch-support detector (zoom.touchable()): by default true when the window's
    /// <see cref="DomNavigator.MaxTouchPoints"/> is non-zero or the element has an <c>ontouchstart</c> property.
    /// </summary>
    public SelectionFn<bool> Touchable() => touchable;

    /// <summary>
    /// Sets the touch-support detector (zoom.touchable(function)), evaluated per element when the behavior is applied.
    /// A null function is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    public ZoomBehavior Touchable(SelectionFn<bool>? touchable)
    {
        this.touchable = touchable ?? ZoomConstant.Touchable(false);
        return this;
    }

    /// <summary>zoom.touchable(constant).</summary>
    public ZoomBehavior Touchable(bool touchable) => Touchable(ZoomConstant.Touchable(touchable));

    /// <summary>
    /// The viewport extent accessor (zoom.extent()): by default, for an SVG element, the nearest <c>svg</c>'s viewBox
    /// or else its width and height; for other elements [[0, 0], [clientWidth, clientHeight]].
    /// </summary>
    public ZoomExtent Extent() => extent;

    /// <summary>Sets the viewport extent accessor (zoom.extent(function)); see <see cref="ZoomExtent"/>.</summary>
    [OverloadResolutionPriority(1)]
    public ZoomBehavior Extent(ZoomExtent extent)
    {
        this.extent = extent ?? throw new ArgumentNullException(nameof(extent));
        return this;
    }

    /// <summary>zoom.extent(d =&gt; [[x0, y0], [x1, y1]]).</summary>
    public ZoomBehavior Extent(Func<object?, double[][]> extent) => Extent((that, d, i, nodes) => extent(d));

    /// <summary>Sets a constant viewport extent [[x0, y0], [x1, y1]] (zoom.extent(array); the values are copied).</summary>
    public ZoomBehavior Extent(IReadOnlyList<IReadOnlyList<double>> extent) =>
        Extent(ZoomConstant.Extent([[extent[0][0], extent[0][1]], [extent[1][0], extent[1][1]]]));

    /// <summary>The scale extent [k0, k1] (zoom.scaleExtent(); a copy), default [0, ∞].</summary>
    public double[] ScaleExtent() => [scaleExtent[0], scaleExtent[1]];

    /// <summary>Sets the allowed scale range [k0, k1] (zoom.scaleExtent(extent)); it is enforced on wheel, pinch, dblclick and scaleBy/scaleTo.</summary>
    public ZoomBehavior ScaleExtent(IReadOnlyList<double> extent)
    {
        scaleExtent[0] = extent[0];
        scaleExtent[1] = extent[1];
        return this;
    }

    /// <summary>The translate extent [[x0, y0], [x1, y1]] (zoom.translateExtent(); a copy), default infinite.</summary>
    public double[][] TranslateExtent() => [[translateExtent[0][0], translateExtent[0][1]], [translateExtent[1][0], translateExtent[1][1]]];

    /// <summary>Sets the world bounds [[x0, y0], [x1, y1]] the viewport is constrained to (zoom.translateExtent(extent)).</summary>
    public ZoomBehavior TranslateExtent(IReadOnlyList<IReadOnlyList<double>> extent)
    {
        translateExtent[0][0] = extent[0][0];
        translateExtent[1][0] = extent[1][0];
        translateExtent[0][1] = extent[0][1];
        translateExtent[1][1] = extent[1][1];
        return this;
    }

    /// <summary>The constraint function (zoom.constrain()): by default it keeps the viewport inside the translate extent, centring it when it is larger.</summary>
    public ZoomConstrain Constrain() => constrain;

    /// <summary>Sets the constraint function (zoom.constrain(function)).</summary>
    public ZoomBehavior Constrain(ZoomConstrain constrain)
    {
        this.constrain = constrain ?? throw new ArgumentNullException(nameof(constrain));
        return this;
    }

    /// <summary>The duration in milliseconds of double-click and double-tap zoom transitions (zoom.duration()), default 250.</summary>
    public double Duration() => duration;

    /// <summary>Sets the double-click/double-tap transition duration (zoom.duration(duration)); 0 or less zooms immediately.</summary>
    public ZoomBehavior Duration(double duration)
    {
        this.duration = duration;
        return this;
    }

    /// <summary>The interpolation factory for zoom transitions (zoom.interpolate()), as it was passed; default <see cref="D3.InterpolateZoom"/>.</summary>
    public Delegate Interpolate() => interpolateOriginal;

    /// <summary>
    /// Sets the interpolation factory for zoom transitions (zoom.interpolate(interpolate)), e.g.
    /// <c>D3.InterpolateZoom.Rho(0.5)</c>. It receives two views [cx, cy, width] and returns an interpolator.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ZoomBehavior Interpolate(ZoomInterpolatorFactory interpolate)
    {
        ArgumentNullException.ThrowIfNull(interpolate);
        interpolateOriginal = interpolate;
        this.interpolate = ZoomInterpolate(interpolate);
        return this;
    }

    /// <summary>zoom.interpolate(function): any factory <c>(a, b) =&gt; t =&gt; view</c> over the views [cx, cy, width].</summary>
    public ZoomBehavior Interpolate(Func<double[], double[], Func<double, double[]>> interpolate)
    {
        ArgumentNullException.ThrowIfNull(interpolate);
        interpolateOriginal = interpolate;
        this.interpolate = interpolate;
        return this;
    }

    private static Func<double[], double[], Func<double, double[]>> ZoomInterpolate(ZoomInterpolatorFactory f) =>
        (a, b) => f(a, b).Invoke;

    /// <summary>The listener registered for <paramref name="typenames"/> (as originally passed), or null (zoom.on(typenames)).</summary>
    public Delegate? On(string typenames) => ZoomListeners.Get(listeners, typenames);

    /// <summary>
    /// Adds, replaces or (with null) removes a listener (zoom.on(typenames, listener)) for <c>"start"</c>,
    /// <c>"zoom"</c> or <c>"end"</c>, optionally named (<c>"zoom.foo"</c>). The listener receives the zoomed element
    /// (JS <c>this</c>), the <see cref="ZoomEvent"/> and the element's datum.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ZoomBehavior On(string typenames, ZoomListener? listener) => OnCore(typenames, listener);

    /// <summary>zoom.on(typenames, (event, d) =&gt; …).</summary>
    public ZoomBehavior On(string typenames, Action<ZoomEvent, object?> listener) => OnCore(typenames, listener);

    /// <summary>zoom.on(typenames, event =&gt; …).</summary>
    public ZoomBehavior On(string typenames, Action<ZoomEvent> listener) => OnCore(typenames, listener);

    private ZoomBehavior OnCore(string typenames, Delegate? listener)
    {
        listeners.On(typenames, ZoomListeners.Wrap(listener));
        return this;
    }

    /// <summary>The click distance (zoom.clickDistance()), default 0.</summary>
    public double ClickDistance() => Math.Sqrt(clickDistance2);

    /// <summary>
    /// Sets the maximum distance, in client coordinates, the mouse may move between mousedown and mouseup and still
    /// let a subsequent click through (zoom.clickDistance(distance)).
    /// </summary>
    public ZoomBehavior ClickDistance(double distance)
    {
        clickDistance2 = distance * distance;
        return this;
    }

    /// <summary>The tap distance (zoom.tapDistance()), default 10.</summary>
    public double TapDistance() => tapDistance;

    /// <summary>Sets the maximum distance between the two taps of a double-tap (zoom.tapDistance(distance)).</summary>
    public ZoomBehavior TapDistance(double distance)
    {
        tapDistance = distance;
        return this;
    }
}

/// <summary>Zoom listeners as d3-dispatch callbacks, keeping the identity of what the caller passed (internal).</summary>
internal static class ZoomListeners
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
                ZoomListener f => (that, args) => f((DomEventTarget)that!, (ZoomEvent)args[0]!, args.Length > 1 ? args[1] : null),
                Action<ZoomEvent, object?> f => (that, args) => f((ZoomEvent)args[0]!, args.Length > 1 ? args[1] : null),
                Action<ZoomEvent> f => (that, args) => f((ZoomEvent)args[0]!),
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

/// <summary>JS <c>typeof v === "function" ? v.apply(this, arguments) : v</c> for the zoom.transform/scale/translate arguments (internal).</summary>
internal static class ZoomValues
{
    public static ZoomTransform Transform(object? value, DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        object? v = value switch
        {
            SelectionFn<ZoomTransform> f => f(that, d, i, nodes),
            Delegate f => Call(f, that, d, i, nodes),
            _ => value,
        };
        return v as ZoomTransform
            ?? throw new InvalidOperationException("Cannot read properties of " + (v == null ? "undefined" : "a non-transform") + " (reading 'k')");
    }

    public static double Number(object? value, DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        object? v = value switch
        {
            SelectionFn<double> f => f(that, d, i, nodes),
            Delegate f => Call(f, that, d, i, nodes),
            _ => value,
        };
        // C# null stands for JS undefined (NaN in arithmetic).
        return v switch
        {
            null => double.NaN,
            double x => x,
            _ => Js.ToNumber(v),
        };
    }

    public static double[] Point(object? value, DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        object? v = value switch
        {
            SelectionFn<double[]> f => f(that, d, i, nodes),
            Delegate f => Call(f, that, d, i, nodes),
            _ => value,
        };
        return v switch
        {
            double[] a => a,
            IReadOnlyList<double> l => [.. l],
            System.Collections.IEnumerable e when v is not string => [.. e.Cast<object?>().Select(x => x is null ? double.NaN : Js.ToNumber(x))],
            _ => throw new InvalidOperationException("Cannot read properties of " + (v == null ? "undefined" : "a non-point") + " (reading '0')"),
        };
    }

    // Any other delegate is called like a JS function with this = node and (d, i, nodes).
    private static object? Call(Delegate f, DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        SelectionFns.TryFunction(f, out var fn);
        return fn(that, d, i, nodes);
    }
}

/// <summary>JS field reads on DOM events used by d3-zoom beyond those of <see cref="DragJs"/> (internal).</summary>
internal static class ZoomJs
{
    /// <summary>JS <c>event.shiftKey</c> (undefined, i.e. false, on events without modifiers).</summary>
    public static bool ShiftKey(DomEvent e) => e switch
    {
        DomMouseEvent m => m.ShiftKey,
        DomTouchEvent t => t.ShiftKey,
        DomKeyboardEvent k => k.ShiftKey,
        _ => false,
    };

    /// <summary>JS <c>event.touches</c>; a TypeError in JS when the event has none.</summary>
    public static DomTouchList Touches(DomEvent e) =>
        (e as DomTouchEvent)?.Touches ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'length')");

    /// <summary>JS <c>listener.apply(this, [event, d])</c> for a listener read back with <c>selection.on(typename)</c>.</summary>
    public static void InvokeListener(Delegate listener, DomEventTarget that, DomEvent @event, object? d)
    {
        switch (listener)
        {
            case SelectionListener f: f(that, @event, d); return;
            case Action<DomEvent, object?> f: f(@event, d); return;
            case Action<DomEvent> f: f(@event); return;
            case Action f: f(); return;
        }
        // Typed listeners (selection.On<TEvent>(…) / On<TEvent, T>(…)): (event[, d]).
        var ps = listener.GetType().GetMethod("Invoke")!.GetParameters();
        object?[] args = ps.Length switch
        {
            0 => [],
            1 => [@event],
            2 => [@event, d is null || ps[1].ParameterType.IsInstanceOfType(d) ? d : typeof(SelectionFns).GetMethod(nameof(SelectionFns.As))!.MakeGenericMethod(ps[1].ParameterType).Invoke(null, [d])],
            _ => [that, @event, d],
        };
        try
        {
            listener.DynamicInvoke(args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
            throw;
        }
    }
}
