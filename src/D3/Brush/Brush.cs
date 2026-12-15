// Port of d3-brush/src/brush.js
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// The full shape of a brush listener, JS <c>function(event, d) { this }</c>: <paramref name="that"/> is the brushed
/// element (JS <c>this</c>), <paramref name="evt"/> the brush event and <paramref name="d"/> the element's datum.
/// </summary>
public delegate void BrushListener<TSelection>(DomEventTarget that, BrushEvent<TSelection> evt, object? d) where TSelection : class;

/// <summary>
/// The shape of the brush filter, JS <c>function(event, d) { this }</c>: <paramref name="that"/> is the brushed
/// element (JS <c>this</c>), <paramref name="evt"/> the mousedown or touchstart event and <paramref name="d"/> the
/// element's datum. Return false to ignore the gesture.
/// </summary>
public delegate bool BrushFilter(DomEventTarget that, DomEvent evt, object? d);

/// <summary>
/// The datum of the elements the brush creates (JS <c>{type: t}</c>): <c>"overlay"</c>, <c>"selection"</c> or a handle
/// type (<c>"n"</c>, <c>"e"</c>, <c>"s"</c>, <c>"w"</c>, <c>"nw"</c>, <c>"ne"</c>, <c>"se"</c>, <c>"sw"</c>).
/// </summary>
public sealed class BrushPart
{
    internal BrushPart(string type) => Type = type;

    /// <summary>The element type (JS <c>d.type</c>).</summary>
    public string Type { get; }

    /// <inheritdoc/>
    public override string ToString() => "{type: " + Type + "}";
}

/// <summary>
/// A brush dimension (the JS descriptors <c>X</c>, <c>Y</c> and <c>XY</c>): its name (<c>"x"</c>, <c>"y"</c> or
/// <c>"xy"</c>), its handles, and how a public selection value maps to and from the internal two-dimensional
/// <c>[[x0, y0], [x1, y1]]</c> state.
/// </summary>
public abstract class BrushDimension
{
    private protected BrushDimension(string name, string[] handles)
    {
        Name = name;
        Handles = Array.ConvertAll(handles, t => new BrushPart(t));
    }

    /// <summary>The dimension name: <c>"x"</c>, <c>"y"</c> or <c>"xy"</c>.</summary>
    public string Name { get; }

    /// <summary>The handle data (JS <c>dim.handles</c>), shared by every brush of this dimension.</summary>
    public IReadOnlyList<BrushPart> Handles { get; }

    internal BrushPart[] HandleArray => (BrushPart[])Handles;

    /// <summary>
    /// JS <c>dim.output(xy)</c>: the public selection value (<c>double[]</c> for x/y, <c>double[][]</c> for xy) of the
    /// internal selection <paramref name="xy"/>, or null.
    /// </summary>
    public abstract object? Output(double[][]? xy);
}

/// <summary>A typed brush dimension (internal).</summary>
internal abstract class BrushDimension<TSelection> : BrushDimension where TSelection : class
{
    private protected BrushDimension(string name, string[] handles) : base(name, handles) { }

    public abstract double[][]? Input(TSelection? x, double[][] e);

    public abstract TSelection? OutputTyped(double[][]? xy);

    public sealed override object? Output(double[][]? xy) => OutputTyped(xy);
}

/// <summary>
/// The brush state stored on each brushed element as its <c>__brush</c> property (JS <c>{selection, extent, dim}</c>,
/// plus the active emitter during a gesture or transition).
/// </summary>
public sealed class BrushState
{
    internal const string PropertyName = "__brush";

    internal BrushState() { }

    /// <summary>The current selection in two-dimensional form <c>[[x0, y0], [x1, y1]]</c>, or null.</summary>
    public double[][]? Selection { get; internal set; }

    /// <summary>The brushable extent <c>[[x0, y0], [x1, y1]]</c>, evaluated when the brush was (last) applied.</summary>
    public double[][] Extent { get; internal set; } = [];

    /// <summary>The dimension of the brush that was (last) applied.</summary>
    public BrushDimension Dim { get; internal set; } = null!;

    internal BrushEmitter? Emitter;

    /// <summary>JS <c>node.__brush</c>, or null.</summary>
    public static BrushState? Of(DomEventTarget node) => node.GetProperty(PropertyName) as BrushState;
}

/// <summary>The JS <c>Emitter</c> as seen through <c>node.__brush.emitter</c> (any brush's) (internal).</summary>
internal abstract class BrushEmitter
{
    public bool Clean;
    public Action<DomEvent>? Moved;
    public Action<DomEvent>? Ended;

    public abstract BrushEmitter Beforestart();
    public abstract BrushEmitter Start(object? @event, string? mode = null);
    public abstract BrushEmitter Brush(object? @event, string? mode = null);
    public abstract BrushEmitter End(object? @event, string? mode = null);
}

/// <summary>The input modes (JS <c>MODE_DRAG</c>, <c>MODE_SPACE</c>, <c>MODE_HANDLE</c>, <c>MODE_CENTER</c>) (internal).</summary>
internal sealed class BrushMode
{
    public static readonly BrushMode Drag = new("drag");
    public static readonly BrushMode Space = new("space");
    public static readonly BrushMode Handle = new("handle");
    public static readonly BrushMode Center = new("center");

    private BrushMode(string name) => Name = name;

    public string Name { get; }
}

/// <summary>The module-level declarations of brush.js (internal).</summary>
internal static class BrushJs
{
    // function number1(e) { return [+e[0], +e[1]]; }
    public static double[] Number1(double[]? e, bool undefined)
    {
        if (e == null) throw new ArgumentException(ReadError(undefined ? "undefined" : "null", "0"));
        return [At(e, 0), At(e, 1)];
    }

    // function number2(e) { return [number1(e[0]), number1(e[1])]; }
    public static double[][] Number2(double[][]? e)
    {
        if (e == null) throw new ArgumentException(ReadError("null", "0"));
        return [Number1(e.Length > 0 ? e[0] : null, e.Length <= 0), Number1(e.Length > 1 ? e[1] : null, e.Length <= 1)];
    }

    /// <summary>JS <c>+a[i]</c> on a number array: undefined (out of range) → NaN.</summary>
    public static double At(double[] a, int i) => i < a.Length ? a[i] : double.NaN;

    public static readonly BrushDimension<double[]> X = new DimX();
    public static readonly BrushDimension<double[]> Y = new DimY();
    public static readonly BrushDimension<double[][]> XY = new DimXY();

    private sealed class DimX() : BrushDimension<double[]>("x", ["w", "e"])
    {
        public override double[][]? Input(double[]? x, double[][] e) => x == null ? null : [[At(x, 0), e[0][1]], [At(x, 1), e[1][1]]];
        public override double[]? OutputTyped(double[][]? xy) => xy == null ? null : [xy[0][0], xy[1][0]];
    }

    private sealed class DimY() : BrushDimension<double[]>("y", ["n", "s"])
    {
        public override double[][]? Input(double[]? y, double[][] e) => y == null ? null : [[e[0][0], At(y, 0)], [e[1][0], At(y, 1)]];
        public override double[]? OutputTyped(double[][]? xy) => xy == null ? null : [xy[0][1], xy[1][1]];
    }

    private sealed class DimXY() : BrushDimension<double[][]>("xy", ["n", "w", "e", "s", "nw", "ne", "sw", "se"])
    {
        public override double[][]? Input(double[][]? xy, double[][] e) => xy == null ? null : Number2(xy);
        public override double[][]? OutputTyped(double[][]? xy) => xy;
    }

    public static string? Cursor(string? type) => type switch
    {
        "overlay" => "crosshair",
        "selection" => "move",
        "n" => "ns-resize",
        "e" => "ew-resize",
        "s" => "ns-resize",
        "w" => "ew-resize",
        "nw" => "nwse-resize",
        "ne" => "nesw-resize",
        "se" => "nwse-resize",
        "sw" => "nesw-resize",
        _ => null,
    };

    // flipX / flipY: null when `type in flipX` is false.
    public static string? FlipX(string? type) => type switch
    {
        "e" => "w",
        "w" => "e",
        "nw" => "ne",
        "ne" => "nw",
        "se" => "sw",
        "sw" => "se",
        _ => null,
    };

    public static string? FlipY(string? type) => type switch
    {
        "n" => "s",
        "s" => "n",
        "nw" => "sw",
        "ne" => "se",
        "se" => "ne",
        "sw" => "nw",
        _ => null,
    };

    // signsX / signsY: JS null (and undefined, for unknown types) is 0 here; every use of a sign is a truthiness
    // test, a comparison with 0, `*= -1` (null * -1 is -0 in JS) or a multiplication guarded by a truthiness test,
    // where null, undefined, 0 and -0 all behave the same.
    public static double SignX(string? type) => type switch
    {
        "overlay" => +1,
        "selection" => +1,
        "e" => +1,
        "w" => -1,
        "nw" => -1,
        "ne" => +1,
        "se" => +1,
        "sw" => -1,
        _ => 0,
    };

    public static double SignY(string? type) => type switch
    {
        "overlay" => +1,
        "selection" => +1,
        "n" => -1,
        "s" => +1,
        "nw" => -1,
        "ne" => -1,
        "se" => +1,
        "sw" => +1,
        _ => 0,
    };

    /// <summary>JS truthiness of a number.</summary>
    public static bool Truthy(double x) => x != 0 && !double.IsNaN(x);

    // Ignore right-click, since that should open the context menu.
    public static bool DefaultFilter(DomEventTarget that, DomEvent @event, object? d)
    {
        return !DragJs.CtrlKey(@event) && DragJs.Button(@event) == 0;
    }

    public static double[][] DefaultExtent(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        DomEventTarget svg = (that as DomSvgElement)?.OwnerSVGElement ?? that;
        if (svg is not DomElement element) throw new InvalidOperationException("svg.hasAttribute is not a function");
        if (element.HasAttribute("viewBox"))
        {
            if (svg is not DomSvgSvgElement viewBoxOwner) throw new InvalidOperationException(ReadError("undefined", "baseVal"));
            var box = viewBoxOwner.ViewBox.BaseVal;
            return [[box.X, box.Y], [box.X + box.Width, box.Y + box.Height]];
        }
        if (svg is not DomSvgSvgElement sized) throw new InvalidOperationException(ReadError("undefined", "baseVal"));
        return [[0, 0], [sized.Width.BaseVal.Value, sized.Height.BaseVal.Value]];
    }

    public static bool DefaultTouchable(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var navigator = (DomWindow.Of(that) ?? D3.Document.DefaultView)?.Navigator;
        return (navigator?.MaxTouchPoints ?? 0) != 0 || that.HasProperty("ontouchstart");
    }

    // Like d3.local, but with the name “__brush” rather than auto-generated.
    public static BrushState? Local(DomEventTarget? node)
    {
        BrushState? state;
        while ((state = node == null ? null : BrushState.Of(node)) == null)
            if ((node = (node as DomNode)?.ParentNode) == null) return null;
        return state;
    }

    // extent[0][0] === extent[1][0] || extent[0][1] === extent[1][1]
    public static bool Empty(double[][] extent)
    {
        return StrictEquals(extent[0][0], extent[1][0])
            || StrictEquals(extent[0][1], extent[1][1]);
    }

    // ---- JS undefined inside selections ----
    // When a two-touch gesture starts on the overlay, brush.js calls move() before w1/n1/e1/s1 are assigned, so the
    // dimensions the brush does not control are stored as `undefined` in the selection (e.g. [[x0, undefined],
    // [x1, undefined]] for brushX). That value is observable (attr("y", undefined) removes the attribute,
    // brushSelection of a brushY returns [undefined, undefined], and undefined === undefined in empty()), so it is
    // represented by a NaN with a reserved payload. Arithmetic on it yields NaN numbers, as in JS.
    public static readonly double Undefined = BitConverter.Int64BitsToDouble(0x7FF8_0000_0BAD_F00DL);

    /// <summary>Whether <paramref name="x"/> is the JS <c>undefined</c> stand-in (<see cref="Undefined"/>).</summary>
    public static bool IsUndefined(double x) => BitConverter.DoubleToInt64Bits(x) == 0x7FF8_0000_0BAD_F00DL;

    /// <summary>JS <c>a === b</c> on numbers that may be <see cref="Undefined"/>.</summary>
    public static bool StrictEquals(double a, double b) => IsUndefined(a) ? IsUndefined(b) : !IsUndefined(b) && a == b;

    /// <summary>The attribute value JS passes for a selection coordinate: undefined removes the attribute.</summary>
    public static object? Raw(double x) => IsUndefined(x) ? null : x;

    /// <summary>The value for the interpolator: JS <c>+undefined</c> is NaN.</summary>
    public static double[][]? Defined(double[][]? xy)
    {
        if (xy == null) return null;
        bool any = false;
        foreach (var p in xy) foreach (var v in p) any |= IsUndefined(v);
        if (!any) return xy;
        return Array.ConvertAll(xy, p => Array.ConvertAll(p, v => IsUndefined(v) ? double.NaN : v));
    }

    // ---- JS field reads on events ----

    /// <summary>JS <c>event.touches</c>: null (undefined) unless <paramref name="e"/> is a touch event.</summary>
    public static DomTouchList? Touches(DomEvent e) => (e as DomTouchEvent)?.Touches;

    /// <summary>JS <c>event.changedTouches</c>: null (undefined) unless <paramref name="e"/> is a touch event.</summary>
    public static DomTouchList? ChangedTouches(DomEvent e) => (e as DomTouchEvent)?.ChangedTouches;

    public static bool MetaKey(DomEvent e) => e switch
    {
        DomMouseEvent m => m.MetaKey,
        DomTouchEvent t => t.MetaKey,
        DomKeyboardEvent k => k.MetaKey,
        _ => false,
    };

    public static bool AltKey(DomEvent e) => e switch
    {
        DomMouseEvent m => m.AltKey,
        DomTouchEvent t => t.AltKey,
        DomKeyboardEvent k => k.AltKey,
        _ => false,
    };

    public static bool ShiftKey(DomEvent e) => e switch
    {
        DomMouseEvent m => m.ShiftKey,
        DomTouchEvent t => t.ShiftKey,
        DomKeyboardEvent k => k.ShiftKey,
        _ => false,
    };

    /// <summary>JS <c>event.keyCode</c> (undefined, matching no case, on non-keyboard events).</summary>
    public static int KeyCode(DomEvent e) => (e as DomKeyboardEvent)?.KeyCode ?? -1;

    /// <summary>JS <c>event.target.__data__.type</c>: a TypeError when the target has no datum; undefined (null) when the datum has no type.</summary>
    public static string? TargetType(DomEvent e)
    {
        var target = e.Target;
        var datum = target?.Datum;
        if (datum == null) throw new InvalidOperationException(ReadError(target == null ? "null" : "undefined", target == null ? "__data__" : "type"));
        return (datum as BrushPart)?.Type;
    }

    /// <summary>The V8 message of a property read on null/undefined.</summary>
    public static string ReadError(string what, string property) => $"Cannot read properties of {what} (reading '{property}')";
}

public static partial class D3
{
    /// <summary>
    /// Returns the current selection of the brush on <paramref name="node"/> (d3.brushSelection): <c>[x0, x1]</c> /
    /// <c>[y0, y1]</c> (<c>double[]</c>) for an x- or y-brush, <c>[[x0, y0], [x1, y1]]</c> (<c>double[][]</c>, the
    /// state's own array) for a two-dimensional brush; null if the node has no brush or no selection.
    /// </summary>
    public static object? BrushSelection(DomEventTarget node)
    {
        var state = BrushState.Of(node);
        return state != null ? state.Dim.Output(state.Selection) : null;
    }

    /// <summary>
    /// <see cref="BrushSelection(DomEventTarget)"/> typed: <c>D3.BrushSelection&lt;double[]&gt;(node)</c> for an x- or
    /// y-brush, <c>D3.BrushSelection&lt;double[][]&gt;(node)</c> for a two-dimensional brush. Throws
    /// <see cref="InvalidCastException"/> when the node's brush has the other shape.
    /// </summary>
    public static T? BrushSelection<T>(DomEventTarget node) where T : class => (T?)BrushSelection(node);

    /// <summary>
    /// Creates a new one-dimensional brush along the x-dimension (d3.brushX). Its selections are <c>[x0, x1]</c>.
    /// </summary>
    public static BrushBehavior<double[]> BrushX() => new(BrushJs.X);

    /// <summary>
    /// Creates a new one-dimensional brush along the y-dimension (d3.brushY). Its selections are <c>[y0, y1]</c>.
    /// </summary>
    public static BrushBehavior<double[]> BrushY() => new(BrushJs.Y);

    /// <summary>
    /// Creates a new two-dimensional brush (d3.brush). Its selections are <c>[[x0, y0], [x1, y1]]</c>. Apply it with
    /// <c>selection.Call(brush)</c> (typically on an SVG <c>g</c>); listen with
    /// <see cref="BrushBehavior{TSelection}.On(string, BrushListener{TSelection})"/>.
    /// </summary>
    public static BrushBehavior<double[][]> Brush() => new(BrushJs.XY);
}

/// <summary>
/// A brush behavior (the function returned by d3.brush, d3.brushX and d3.brushY): a component that lets the user
/// select a one- or two-dimensional region with the mouse, touch or keyboard modifiers. Apply it with
/// <c>selection.Call(brush)</c>; it emits <c>start</c>/<c>brush</c>/<c>end</c> events.
/// </summary>
/// <typeparam name="TSelection">
/// <c>double[]</c> (<c>[x0, x1]</c> or <c>[y0, y1]</c>) for <see cref="D3.BrushX"/>/<see cref="D3.BrushY"/>;
/// <c>double[][]</c> (<c>[[x0, y0], [x1, y1]]</c>) for <see cref="D3.Brush"/>. Null means "no selection".
/// </typeparam>
public sealed class BrushBehavior<TSelection> : ISelectionCallable where TSelection : class
{
    private readonly BrushDimension<TSelection> dim;
    private SelectionFn<double[][]> extent = BrushJs.DefaultExtent;
    private BrushFilter filter = BrushJs.DefaultFilter;
    private SelectionFn<bool> touchable = BrushJs.DefaultTouchable;
    private bool keys = true;
    private readonly Dispatch listeners = D3.Dispatch("start", "brush", "end");
    private double handleSize = 6;
    private object? touchending;

    internal BrushBehavior(BrushDimension<TSelection> dim) => this.dim = dim;

    /// <summary>
    /// Applies the brush to the selected elements (JS <c>brush(group)</c>): initializes each element's
    /// <c>__brush</c> state (evaluating <see cref="Extent()"/>), creates or updates the overlay, selection and handle
    /// rects, redraws, and registers the <c>.brush</c> mousedown listener — plus, on the elements accepted by
    /// <see cref="Touchable()"/>, the touch listeners and the <c>touch-action</c>/<c>-webkit-tap-highlight-color</c>
    /// styles. Call it again after changing the extent.
    /// </summary>
    public void Invoke(Selection group)
    {
        var overlay = group
            .Property(BrushState.PropertyName, (SelectionFn<object?>)Initialize)
          .SelectAll(".overlay")
          .Data(new[] { new BrushPart("overlay") });

        overlay.Enter().Append("rect")
            .Attr("class", "overlay")
            .Attr("pointer-events", "all")
            .Attr("cursor", BrushJs.Cursor("overlay"))
          .Merge(overlay)
            .Each((node, d, i, nodes) =>
            {
                var extent = BrushJs.Local(node)!.Extent;
                D3.Select(node)
                    .Attr("x", extent[0][0])
                    .Attr("y", extent[0][1])
                    .Attr("width", extent[1][0] - extent[0][0])
                    .Attr("height", extent[1][1] - extent[0][1]);
            });

        group.SelectAll(".selection")
          .Data(new[] { new BrushPart("selection") })
          .Enter().Append("rect")
            .Attr("class", "selection")
            .Attr("cursor", BrushJs.Cursor("selection"))
            .Attr("fill", "#777")
            .Attr("fill-opacity", 0.3)
            .Attr("stroke", "#fff")
            .Attr("shape-rendering", "crispEdges");

        var handle = group.SelectAll(".handle")
          .Data(dim.HandleArray, (node, d, i, nodesOrData) => PartType(d));

        handle.Exit().Remove();

        handle.Enter().Append("rect")
            .Attr("class", (SelectionFn<object?>)((node, d, i, nodes) => "handle handle--" + Js.ToJsString(PartType(d))))
            .Attr("cursor", (SelectionFn<object?>)((node, d, i, nodes) => BrushJs.Cursor(PartType(d))));

        group
            .Each((node, d, i, nodes) => Redraw(node))
            .Attr("fill", "none")
            .Attr("pointer-events", "all")
            .On("mousedown.brush", (SelectionListener)Started)
          .Filter((node, d, i, nodes) => touchable(node, d, i, nodes))
            .On("touchstart.brush", (SelectionListener)Started)
            .On("touchmove.brush", (SelectionListener)Touchmoved)
            .On("touchend.brush touchcancel.brush", (SelectionListener)Touchended)
            .Style("touch-action", "none")
            .Style("-webkit-tap-highlight-color", "rgba(0,0,0,0)");
    }

    // d.type of a {type} datum: a TypeError on undefined, undefined (null) for other objects.
    private static string? PartType(object? d) =>
        d == null ? throw new InvalidOperationException(BrushJs.ReadError("undefined", "type")) : (d as BrushPart)?.Type;

    /// <summary>
    /// Sets the brush selection of the selected elements to <paramref name="selection"/> (brush.move(group,
    /// selection[, event])): <c>[x0, x1]</c>/<c>[y0, y1]</c> for x/y-brushes, <c>[[x0, y0], [x1, y1]]</c> for 2-D
    /// brushes, or null to clear. Interrupts any transition and any gesture state on each element, redraws, and emits
    /// <c>start</c>, <c>brush</c> and <c>end</c> with <paramref name="event"/> as the source event.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public void Move(Selection group, TSelection? selection, object? @event = null) =>
        MoveCore(group, (node, d, i, nodes) => selection, @event);

    /// <summary>
    /// brush.move(group, function[, event]): <paramref name="selection"/> is evaluated for each element (JS
    /// <c>this</c> = the element, d, i, nodes) and returns that element's new selection (or null).
    /// </summary>
    public void Move(Selection group, SelectionFn<TSelection?> selection, object? @event = null) =>
        MoveCore(group, selection, @event);

    /// <summary>
    /// brush.move(transition, selection): animates the selection of each element from its current value to
    /// <paramref name="selection"/>, emitting <c>start</c> when the transition starts, <c>brush</c> on every tick and
    /// <c>end</c> when it ends or is interrupted. When either the current or the target selection is null, the
    /// change is applied at the start, without interpolation.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public void Move(Transition group, TSelection? selection) =>
        MoveCore(group, (node, d, i, nodes) => selection);

    /// <summary>brush.move(transition, function): the target selection is evaluated per element when the transition starts.</summary>
    public void Move(Transition group, SelectionFn<TSelection?> selection) =>
        MoveCore(group, selection);

    private void MoveCore(Transition group, SelectionFn<TSelection?> selection)
    {
        group
            .On("start.brush", (SelectionAction)((that, d, i, nodes) => { Emitter(that).Beforestart().Start(d); }))
            .On("interrupt.brush end.brush", (SelectionAction)((that, d, i, nodes) => { Emitter(that).End(d); }))
            .Tween("brush", (SelectionFn<object?>)((that, d, i, nodes) =>
            {
                var emit = Emitter(that);
                var state = BrushState.Of(that)!;
                var selection0 = state.Selection;
                var selection1 = dim.Input(selection(that, d, i, nodes), state.Extent);
                var interpolator = D3.Interpolate((object?)BrushJs.Defined(selection0), (object?)selection1);
                double[][]? c = null; // the interpolated array: the same container on every call, as in JS

                double[][]? I(double t)
                {
                    if (interpolator(t) is not object?[] r) return null;
                    c ??= new double[r.Length][];
                    for (int k = 0; k < r.Length; k++) c[k] = (double[])r[k]!;
                    return c;
                }

                void Tween(double t)
                {
                    state.Selection = t == 1 && selection1 == null ? null : I(t);
                    Redraw(that);
                    emit.Brush(null);
                }

                if (selection0 != null && selection1 != null) return (Action<double>)Tween;
                Tween(1);
                return null;
            }));
    }

    private void MoveCore(Selection group, SelectionFn<TSelection?> selection, object? @event)
    {
        group
            .Each((that, d, i, nodes) =>
            {
                var state = BrushState.Of(that);
                var value = selection(that, d, i, nodes);
                if (state == null) throw new InvalidOperationException(BrushJs.ReadError("undefined", "extent"));
                var selection1 = dim.Input(value, state.Extent);
                var emit = Emitter(that).Beforestart();

                D3.Interrupt(that);
                state.Selection = selection1 == null ? null : selection1;
                Redraw(that);
                emit.Start(@event).Brush(@event).End(@event);
            });
    }

    /// <summary>Clears the brush selection of the selected elements (brush.clear(group[, event])): <c>Move(group, null, event)</c>.</summary>
    public void Clear(Selection group, object? @event = null) => Move(group, (TSelection?)null, @event);

    /// <summary>Clears the brush selection with a transition (brush.clear(transition)): <c>Move(transition, null)</c>.</summary>
    public void Clear(Transition group) => Move(group, (TSelection?)null);

    private void Redraw(DomEventTarget that)
    {
        var group = D3.Select(that);
        var selection = BrushJs.Local(that)!.Selection;

        if (selection != null)
        {
            group.SelectAll(".selection")
                .Style("display", (object?)null)
                .Attr("x", BrushJs.Raw(selection[0][0]))
                .Attr("y", BrushJs.Raw(selection[0][1]))
                .Attr("width", selection[1][0] - selection[0][0])
                .Attr("height", selection[1][1] - selection[0][1]);

            group.SelectAll(".handle")
                .Style("display", (object?)null)
                .Attr("x", (SelectionFn<object?>)((node, d, i, nodes) => { var t = HandleType(d); return t[^1] == 'e' ? selection[1][0] - handleSize / 2 : selection[0][0] - handleSize / 2; }))
                .Attr("y", (SelectionFn<object?>)((node, d, i, nodes) => { var t = HandleType(d); return t[0] == 's' ? selection[1][1] - handleSize / 2 : selection[0][1] - handleSize / 2; }))
                .Attr("width", (SelectionFn<object?>)((node, d, i, nodes) => { var t = HandleType(d); return t == "n" || t == "s" ? selection[1][0] - selection[0][0] + handleSize : handleSize; }))
                .Attr("height", (SelectionFn<object?>)((node, d, i, nodes) => { var t = HandleType(d); return t == "e" || t == "w" ? selection[1][1] - selection[0][1] + handleSize : handleSize; }));
        }

        else
        {
            group.SelectAll(".selection,.handle")
                .Style("display", "none")
                .Attr("x", (object?)null)
                .Attr("y", (object?)null)
                .Attr("width", (object?)null)
                .Attr("height", (object?)null);
        }
    }

    // d.type of a handle datum, read as a string (d.type[0], d.type[d.type.length - 1]).
    private static string HandleType(object? d) =>
        PartType(d) ?? throw new InvalidOperationException(BrushJs.ReadError("undefined", "0"));

    private BrushEmitter Emitter(DomEventTarget that, bool clean = false)
    {
        var state = BrushState.Of(that) ?? throw new InvalidOperationException(BrushJs.ReadError("undefined", "emitter"));
        var emit = state.Emitter;
        return emit != null && (!clean || !emit.Clean) ? emit : new EmitterImpl(this, that, state, clean);
    }

    private sealed class EmitterImpl : BrushEmitter
    {
        private readonly BrushBehavior<TSelection> brush;
        private readonly DomEventTarget that;
        private readonly BrushState state;
        private int active;
        private bool starting;

        public EmitterImpl(BrushBehavior<TSelection> brush, DomEventTarget that, BrushState state, bool clean)
        {
            this.brush = brush;
            this.that = that;
            this.state = state;
            active = 0;
            Clean = clean;
        }

        public override BrushEmitter Beforestart()
        {
            if (++active == 1) { state.Emitter = this; starting = true; }
            return this;
        }

        public override BrushEmitter Start(object? @event, string? mode = null)
        {
            if (starting) { starting = false; Emit("start", @event, mode); }
            else Emit("brush", @event);
            return this;
        }

        public override BrushEmitter Brush(object? @event, string? mode = null)
        {
            Emit("brush", @event, mode);
            return this;
        }

        public override BrushEmitter End(object? @event, string? mode = null)
        {
            if (--active == 0) { state.Emitter = null; Emit("end", @event, mode); }
            return this;
        }

        private void Emit(string type, object? @event, string? mode = null)
        {
            var d = D3.Select(that).Datum();
            brush.listeners.Call(
                type,
                that,
                new BrushEvent<TSelection>(type,
                    sourceEvent: @event,
                    target: brush,
                    selection: brush.dim.OutputTyped(state.Selection),
                    mode: mode,
                    dispatch: brush.listeners),
                d
            );
        }
    }

    // A pointer of the gesture (JS: the [x, y] array from d3.pointer with point0, identifier and cur expandos).
    private sealed class Point(double[] p, double? identifier)
    {
        public double X = p[0];
        public double Y = p[1];
        public readonly double[] Point0 = [p[0], p[1]];
        public readonly double? Identifier = identifier; // null: JS undefined (mouse events)
        public double[]? Cur;
    }

    private void Started(DomEventTarget that, DomEvent @event, object? d)
    {
        if (touchending != null && BrushJs.Touches(@event) == null) return;
        if (!filter(that, @event, d)) return;

        string? type = BrushJs.TargetType(@event);
        BrushMode mode = (keys && BrushJs.MetaKey(@event) ? type = "overlay" : type) == "selection" ? BrushMode.Drag : (keys && BrushJs.AltKey(@event) ? BrushMode.Center : BrushMode.Handle);
        double signX = ReferenceEquals(dim, BrushJs.Y) ? 0 : BrushJs.SignX(type),
            signY = ReferenceEquals(dim, BrushJs.X) ? 0 : BrushJs.SignY(type);
        BrushState state = BrushJs.Local(that) ?? throw new InvalidOperationException(BrushJs.ReadError("undefined", "extent"));
        double[][] extent = state.Extent;
        double[][]? selection = state.Selection;
        double W = extent[0][0], w0 = BrushJs.Undefined, w1 = BrushJs.Undefined,
            N = extent[0][1], n0 = BrushJs.Undefined, n1 = BrushJs.Undefined,
            E = extent[1][0], e0 = BrushJs.Undefined, e1 = BrushJs.Undefined,
            S = extent[1][1], s0 = BrushJs.Undefined, s1 = BrushJs.Undefined,
            dx = 0,
            dy = 0;
        bool moving = false,
            shifting = BrushJs.Truthy(signX) && BrushJs.Truthy(signY) && keys && BrushJs.ShiftKey(@event),
            lockX = false,
            lockY = false;
        var touches = BrushJs.Touches(@event);
        List<Point> points = touches != null
            ? touches.Select(t => new Point(D3.Pointer(t, that), t.Identifier)).ToList()
            : [new Point(D3.Pointer(@event, that), null)];

        Selection group = null!, overlay = null!; // JS var hoisting: unassigned (undefined) during the first move below

        D3.Interrupt(that);
        var emit = Emitter(that, true).Beforestart();

        if (type == "overlay")
        {
            if (selection != null) moving = true;
            if (points.Count == 0) throw new InvalidOperationException(BrushJs.ReadError("undefined", "0"));
            Point[] pts = [points[0], points.Count > 1 ? points[1] : points[0]];
            state.Selection = selection = [[
                w0 = ReferenceEquals(dim, BrushJs.Y) ? W : Js.Min(pts[0].X, pts[1].X),
                n0 = ReferenceEquals(dim, BrushJs.X) ? N : Js.Min(pts[0].Y, pts[1].Y)
            ], [
                e0 = ReferenceEquals(dim, BrushJs.Y) ? E : Js.Max(pts[0].X, pts[1].X),
                s0 = ReferenceEquals(dim, BrushJs.X) ? S : Js.Max(pts[0].Y, pts[1].Y)
            ]];
            if (points.Count > 1) Move(@event);
        }
        else
        {
            if (selection == null) throw new InvalidOperationException(BrushJs.ReadError("null", "0"));
            w0 = selection[0][0];
            n0 = selection[0][1];
            e0 = selection[1][0];
            s0 = selection[1][1];
        }

        w1 = w0;
        n1 = n0;
        e1 = e0;
        s1 = s0;

        group = D3.Select(that)
            .Attr("pointer-events", "none");

        overlay = group.SelectAll(".overlay")
            .Attr("cursor", BrushJs.Cursor(type));

        Selection? view = null;
        if (touches != null)
        {
            emit.Moved = Moved;
            emit.Ended = Ended;
        }
        else
        {
            var window = (@event as DomUIEvent)?.View;
            view = D3.Select(window)
                .On("mousemove.brush", (SelectionListener)((_, e, _) => Moved(e)), true)
                .On("mouseup.brush", (SelectionListener)((_, e, _) => Ended(e)), true);
            if (keys) view
                .On("keydown.brush", (SelectionListener)((_, e, _) => Keydowned(e)), true)
                .On("keyup.brush", (SelectionListener)((_, e, _) => Keyupped(e)), true);

            D3.DragDisable(window!);
        }

        Redraw(that);
        emit.Start(@event, mode.Name);

        void Moved(DomEvent @event)
        {
            var changed = BrushJs.ChangedTouches(@event);
            if (changed != null)
            {
                foreach (var p in changed)
                    foreach (var d in points)
                        if (d.Identifier == p.Identifier) d.Cur = D3.Pointer(p, that);
            }
            else
            {
                foreach (var d in points)
                    if (d.Identifier == null) d.Cur = D3.Pointer(@event, that);
            }
            if (shifting && !lockX && !lockY && points.Count == 1)
            {
                var point = points[0];
                var cur = point.Cur ?? throw new InvalidOperationException(BrushJs.ReadError("undefined", "0"));
                if (Math.Abs(cur[0] - point.X) > Math.Abs(cur[1] - point.Y))
                    lockY = true;
                else
                    lockX = true;
            }
            foreach (var point in points)
                if (point.Cur != null) { point.X = point.Cur[0]; point.Y = point.Cur[1]; }
            moving = true;
            BrushNoevent.Noevent(@event);
            Move(@event);
        }

        void Move(DomEvent @event)
        {
            if (points.Count == 0) throw new InvalidOperationException(BrushJs.ReadError("undefined", "point0"));
            Point point = points[0];
            double[] point0 = point.Point0;
            double t;

            dx = point.X - point0[0];
            dy = point.Y - point0[1];

            if (mode == BrushMode.Space || mode == BrushMode.Drag)
            {
                if (BrushJs.Truthy(signX)) { dx = Js.Max(W - w0, Js.Min(E - e0, dx)); w1 = w0 + dx; e1 = e0 + dx; }
                if (BrushJs.Truthy(signY)) { dy = Js.Max(N - n0, Js.Min(S - s0, dy)); n1 = n0 + dy; s1 = s0 + dy; }
            }
            else if (mode == BrushMode.Handle)
            {
                if (points.Count > 1)
                {
                    if (BrushJs.Truthy(signX)) { w1 = Js.Max(W, Js.Min(E, points[0].X)); e1 = Js.Max(W, Js.Min(E, points[1].X)); signX = 1; }
                    if (BrushJs.Truthy(signY)) { n1 = Js.Max(N, Js.Min(S, points[0].Y)); s1 = Js.Max(N, Js.Min(S, points[1].Y)); signY = 1; }
                }
                else
                {
                    if (signX < 0) { dx = Js.Max(W - w0, Js.Min(E - w0, dx)); w1 = w0 + dx; e1 = e0; }
                    else if (signX > 0) { dx = Js.Max(W - e0, Js.Min(E - e0, dx)); w1 = w0; e1 = e0 + dx; }
                    if (signY < 0) { dy = Js.Max(N - n0, Js.Min(S - n0, dy)); n1 = n0 + dy; s1 = s0; }
                    else if (signY > 0) { dy = Js.Max(N - s0, Js.Min(S - s0, dy)); n1 = n0; s1 = s0 + dy; }
                }
            }
            else if (mode == BrushMode.Center)
            {
                if (BrushJs.Truthy(signX)) { w1 = Js.Max(W, Js.Min(E, w0 - dx * signX)); e1 = Js.Max(W, Js.Min(E, e0 + dx * signX)); }
                if (BrushJs.Truthy(signY)) { n1 = Js.Max(N, Js.Min(S, n0 - dy * signY)); s1 = Js.Max(N, Js.Min(S, s0 + dy * signY)); }
            }

            if (e1 < w1)
            {
                signX *= -1;
                t = w0; w0 = e0; e0 = t;
                t = w1; w1 = e1; e1 = t;
                if (BrushJs.FlipX(type) is { } flipped) overlay.Attr("cursor", BrushJs.Cursor(type = flipped));
            }

            if (s1 < n1)
            {
                signY *= -1;
                t = n0; n0 = s0; s0 = t;
                t = n1; n1 = s1; s1 = t;
                if (BrushJs.FlipY(type) is { } flipped) overlay.Attr("cursor", BrushJs.Cursor(type = flipped));
            }

            if (state.Selection != null) selection = state.Selection; // May be set by brush.move!
            if (lockX) { w1 = selection![0][0]; e1 = selection[1][0]; }
            if (lockY) { n1 = selection![0][1]; s1 = selection[1][1]; }

            if (!BrushJs.StrictEquals(selection![0][0], w1)
                || !BrushJs.StrictEquals(selection[0][1], n1)
                || !BrushJs.StrictEquals(selection[1][0], e1)
                || !BrushJs.StrictEquals(selection[1][1], s1))
            {
                state.Selection = [[w1, n1], [e1, s1]];
                Redraw(that);
                emit.Brush(@event, mode.Name);
            }
        }

        void Ended(DomEvent @event)
        {
            BrushNoevent.Nopropagation(@event);
            var touches = BrushJs.Touches(@event);
            if (touches != null)
            {
                if (touches.Length != 0) return;
                var timeouts = DragTimeouts.Current;
                if (touchending != null) timeouts.ClearTimeout(touchending);
                touchending = timeouts.SetTimeout(() => { touchending = null; }, 500); // Ghost clicks are delayed!
            }
            else
            {
                D3.DragEnable((@event as DomUIEvent)?.View!, moving);
                view!.On("keydown.brush keyup.brush mousemove.brush mouseup.brush", (SelectionListener?)null);
            }
            group.Attr("pointer-events", "all");
            overlay.Attr("cursor", BrushJs.Cursor("overlay"));
            if (state.Selection != null) selection = state.Selection; // May be set by brush.move (on start)!
            if (BrushJs.Empty(selection!)) { state.Selection = null; Redraw(that); }
            emit.End(@event, mode.Name);
        }

        void Keydowned(DomEvent @event)
        {
            switch (BrushJs.KeyCode(@event))
            {
                case 16: // SHIFT
                {
                    shifting = BrushJs.Truthy(signX) && BrushJs.Truthy(signY);
                    break;
                }
                case 18: // ALT
                {
                    if (mode == BrushMode.Handle)
                    {
                        if (BrushJs.Truthy(signX)) { e0 = e1 - dx * signX; w0 = w1 + dx * signX; }
                        if (BrushJs.Truthy(signY)) { s0 = s1 - dy * signY; n0 = n1 + dy * signY; }
                        mode = BrushMode.Center;
                        Move(@event);
                    }
                    break;
                }
                case 32: // SPACE; takes priority over ALT
                {
                    if (mode == BrushMode.Handle || mode == BrushMode.Center)
                    {
                        if (signX < 0) e0 = e1 - dx; else if (signX > 0) w0 = w1 - dx;
                        if (signY < 0) s0 = s1 - dy; else if (signY > 0) n0 = n1 - dy;
                        mode = BrushMode.Space;
                        overlay.Attr("cursor", BrushJs.Cursor("selection"));
                        Move(@event);
                    }
                    break;
                }
                default: return;
            }
            BrushNoevent.Noevent(@event);
        }

        void Keyupped(DomEvent @event)
        {
            switch (BrushJs.KeyCode(@event))
            {
                case 16: // SHIFT
                {
                    if (shifting)
                    {
                        lockX = lockY = shifting = false;
                        Move(@event);
                    }
                    break;
                }
                case 18: // ALT
                {
                    if (mode == BrushMode.Center)
                    {
                        if (signX < 0) e0 = e1; else if (signX > 0) w0 = w1;
                        if (signY < 0) s0 = s1; else if (signY > 0) n0 = n1;
                        mode = BrushMode.Handle;
                        Move(@event);
                    }
                    break;
                }
                case 32: // SPACE
                {
                    if (mode == BrushMode.Space)
                    {
                        if (BrushJs.AltKey(@event))
                        {
                            if (BrushJs.Truthy(signX)) { e0 = e1 - dx * signX; w0 = w1 + dx * signX; }
                            if (BrushJs.Truthy(signY)) { s0 = s1 - dy * signY; n0 = n1 + dy * signY; }
                            mode = BrushMode.Center;
                        }
                        else
                        {
                            if (signX < 0) e0 = e1; else if (signX > 0) w0 = w1;
                            if (signY < 0) s0 = s1; else if (signY > 0) n0 = n1;
                            mode = BrushMode.Handle;
                        }
                        overlay.Attr("cursor", BrushJs.Cursor(type));
                        Move(@event);
                    }
                    break;
                }
                default: return;
            }
            BrushNoevent.Noevent(@event);
        }
    }

    private void Touchmoved(DomEventTarget that, DomEvent @event, object? d)
    {
        var moved = Emitter(that).Moved ?? throw new InvalidOperationException("emitter(...).moved is not a function");
        moved(@event);
    }

    private void Touchended(DomEventTarget that, DomEvent @event, object? d)
    {
        var ended = Emitter(that).Ended ?? throw new InvalidOperationException("emitter(...).ended is not a function");
        ended(@event);
    }

    private object? Initialize(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes)
    {
        var state = BrushState.Of(that) ?? new BrushState { Selection = null };
        state.Extent = BrushJs.Number2(extent(that, d, i, nodes));
        state.Dim = dim;
        return state;
    }

    /// <summary>
    /// The extent accessor (brush.extent()): by default the owner SVG element's <c>viewBox</c>
    /// (<c>[[x, y], [x + width, y + height]]</c>) if it has one, else <c>[[0, 0], [width, height]]</c> from its
    /// <c>width</c>/<c>height</c> lengths.
    /// </summary>
    public SelectionFn<double[][]> Extent() => extent;

    /// <summary>
    /// Sets the brushable extent to the constant <c>[[x0, y0], [x1, y1]]</c> (brush.extent(array)); the values are
    /// copied. Throws (as JS does) when the array does not have two points.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public BrushBehavior<TSelection> Extent(double[][]? extent)
    {
        this.extent = BrushConstant.Extent(BrushJs.Number2(extent));
        return this;
    }

    /// <summary>
    /// Sets the extent accessor (brush.extent(function)), evaluated for each element when the brush is applied, with
    /// the element (JS <c>this</c>), its datum, index and group.
    /// </summary>
    public BrushBehavior<TSelection> Extent(SelectionFn<double[][]> extent)
    {
        if (extent is null) return Extent((double[][]?)null);
        this.extent = extent;
        return this;
    }

    /// <summary>brush.extent(d =&gt; …).</summary>
    public BrushBehavior<TSelection> Extent(Func<object?, double[][]> extent) =>
        extent is null ? Extent((double[][]?)null) : Extent((node, d, i, nodes) => extent(d));

    /// <summary>The filter (brush.filter()): by default it ignores events with the Control key down or a non-primary button.</summary>
    public BrushFilter Filter() => filter;

    /// <summary>
    /// Sets the filter (brush.filter(filter)): called with the element as <c>this</c>, the mousedown/touchstart event
    /// and the datum; returning false ignores the gesture. A null filter is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public BrushBehavior<TSelection> Filter(BrushFilter? filter)
    {
        this.filter = filter ?? BrushConstant.Filter(false);
        return this;
    }

    /// <summary>brush.filter((event, d) =&gt; …).</summary>
    public BrushBehavior<TSelection> Filter(Func<DomEvent, object?, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e, d));

    /// <summary>brush.filter(event =&gt; …).</summary>
    public BrushBehavior<TSelection> Filter(Func<DomEvent, bool> filter) =>
        Filter(filter is null ? null : (that, e, d) => filter(e));

    /// <summary>brush.filter(constant): every gesture passes (true) or none does (false).</summary>
    public BrushBehavior<TSelection> Filter(bool filter) => Filter(BrushConstant.Filter(filter));

    /// <summary>
    /// The touch-support detector (brush.touchable()): by default true when the window's
    /// <see cref="DomNavigator.MaxTouchPoints"/> is non-zero or the element has an <c>ontouchstart</c> property.
    /// </summary>
    public SelectionFn<bool> Touchable() => touchable;

    /// <summary>
    /// Sets the touch-support detector (brush.touchable(function)), evaluated per element when the brush is applied.
    /// A null function is JS <c>constant(!!null)</c>, i.e. false.
    /// </summary>
    public BrushBehavior<TSelection> Touchable(SelectionFn<bool>? touchable)
    {
        this.touchable = touchable ?? BrushConstant.Touchable(false);
        return this;
    }

    /// <summary>brush.touchable(constant).</summary>
    public BrushBehavior<TSelection> Touchable(bool touchable) => Touchable(BrushConstant.Touchable(touchable));

    /// <summary>The size of the brush handles (brush.handleSize()), default 6.</summary>
    public double HandleSize() => handleSize;

    /// <summary>Sets the size of the brush handles (brush.handleSize(size)); call the brush again to apply it.</summary>
    public BrushBehavior<TSelection> HandleSize(double size)
    {
        handleSize = +size;
        return this;
    }

    /// <summary>Whether keyboard modifiers (Shift, Alt/Meta, Space) are enabled (brush.keyModifiers()), default true.</summary>
    public bool KeyModifiers() => keys;

    /// <summary>
    /// Enables or disables the keyboard modifiers (brush.keyModifiers(modifiers)): Shift locks an axis, Alt resizes
    /// around the centre, Meta starts a new selection on the selection, and Space translates during a resize.
    /// </summary>
    public BrushBehavior<TSelection> KeyModifiers(bool modifiers)
    {
        keys = modifiers;
        return this;
    }

    /// <summary>The listener registered for <paramref name="typenames"/> (as originally passed), or null (brush.on(typenames)).</summary>
    public Delegate? On(string typenames) => BrushListeners<TSelection>.Get(listeners, typenames);

    /// <summary>
    /// Adds, replaces or (with null) removes a listener (brush.on(typenames, listener)) for <c>"start"</c>,
    /// <c>"brush"</c> or <c>"end"</c>, optionally named (<c>"brush.foo"</c>). The listener receives the brushed element
    /// (JS <c>this</c>), the <see cref="BrushEvent{TSelection}"/> and the element's datum.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public BrushBehavior<TSelection> On(string typenames, BrushListener<TSelection>? listener) => OnCore(typenames, listener);

    /// <summary>brush.on(typenames, (event, d) =&gt; …).</summary>
    public BrushBehavior<TSelection> On(string typenames, Action<BrushEvent<TSelection>, object?> listener) => OnCore(typenames, listener);

    /// <summary>brush.on(typenames, event =&gt; …).</summary>
    public BrushBehavior<TSelection> On(string typenames, Action<BrushEvent<TSelection>> listener) => OnCore(typenames, listener);

    private BrushBehavior<TSelection> OnCore(string typenames, Delegate? listener)
    {
        listeners.On(typenames, BrushListeners<TSelection>.Wrap(listener));
        return this;
    }
}

/// <summary>Brush listeners as d3-dispatch callbacks, keeping the identity of what the caller passed (internal).</summary>
internal static class BrushListeners<TSelection> where TSelection : class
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
                BrushListener<TSelection> f => (that, args) => f((DomEventTarget)that!, (BrushEvent<TSelection>)args[0]!, args.Length > 1 ? args[1] : null),
                Action<BrushEvent<TSelection>, object?> f => (that, args) => f((BrushEvent<TSelection>)args[0]!, args.Length > 1 ? args[1] : null),
                Action<BrushEvent<TSelection>> f => (that, args) => f((BrushEvent<TSelection>)args[0]!),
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
