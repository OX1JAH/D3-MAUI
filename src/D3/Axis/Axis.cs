// Port of d3-axis/src/axis.js
using System.Collections;
using System.Runtime.CompilerServices;

namespace D3Net;

/// <summary>
/// An axis component (JS the function returned by <c>d3.axisTop/Right/Bottom/Left</c>). Render it with
/// <c>selection.Call(axis)</c> (a <see cref="Selection"/>) or with <c>transition.Call(axis)</c> (a
/// <see cref="Transition"/>), which animates the changes. The axis renders a
/// <c>path.domain</c> and one <c>g.tick</c> (with a <c>line</c> and a <c>text</c>) per tick value, exactly as d3 does.
/// </summary>
public sealed partial class Axis : ISelectionCallable, ITransitionCallable
{
    // var top = 1,
    //     right = 2,
    //     bottom = 3,
    //     left = 4,
    //     epsilon = 1e-6;
    internal const int top = 1, right = 2, bottom = 3, left = 4;
    internal const double epsilon = 1e-6;

    // function translateX(x) {
    //   return "translate(" + x + ",0)";
    // }
    private static string TranslateX(double x) => "translate(" + Js.NumberToString(x) + ",0)";

    // function translateY(y) {
    //   return "translate(0," + y + ")";
    // }
    private static string TranslateY(double y) => "translate(0," + Js.NumberToString(y) + ")";

    // +value, with a C# null standing for JS undefined (→ NaN) as the IAxisScale contract says.
    internal static double ToNumber(object? value) => value is null ? double.NaN : Js.ToNumber(value);

    // function number(scale) {
    //   return d => +scale(d);
    // }
    private static Func<object?, double> Number(IAxisScale scale, double offset) => d => ToNumber(scale.Invoke(d));

    // function center(scale, offset) {
    //   offset = Math.max(0, scale.bandwidth() - offset * 2) / 2;
    //   if (scale.round()) offset = Math.round(offset);
    //   return d => +scale(d) + offset;
    // }
    private static Func<object?, double> Center(IAxisScale scale, double offset)
    {
        offset = Js.Max(0, scale.Bandwidth() - offset * 2) / 2;
        if (scale.Round()) offset = Js.Round(offset);
        return d => ToNumber(scale.Invoke(d)) + offset;
    }

    // function entering() {
    //   return !this.__axis;
    // }
    private static object? Entering(DomEventTarget that, object? d, int i, IReadOnlyList<DomEventTarget?> nodes) =>
        !Js.Truthy(that.GetProperty(AxisProperty));

    /// <summary>The expando property under which the axis stores its position function on the container (JS <c>__axis</c>).</summary>
    public const string AxisProperty = "__axis";

    // function axis(orient, scale) {
    //   var tickArguments = [],
    //       tickValues = null,
    //       tickFormat = null,
    //       tickSizeInner = 6,
    //       tickSizeOuter = 6,
    //       tickPadding = 3,
    //       offset = typeof window !== "undefined" && window.devicePixelRatio > 1 ? 0 : 0.5,
    //       k = orient === top || orient === left ? -1 : 1,
    //       x = orient === left || orient === right ? "x" : "y",
    //       transform = orient === top || orient === bottom ? translateX : translateY;
    private readonly int orient;
    private IAxisScale scale;
    private object scaleSource;
    private object?[] tickArguments = [];
    private object?[]? tickValues;
    private object? tickFormat;
    private SelectionFn<object?>? tickFormatFn;
    private double tickSizeInner = 6;
    private double tickSizeOuter = 6;
    private double tickPadding = 3;
    private double offset;
    private readonly double k;
    private readonly string x;
    private readonly Func<double, string> transform;

    internal Axis(int orient, IAxisScale scale, object scaleSource)
    {
        this.orient = orient;
        this.scale = scale;
        this.scaleSource = scaleSource;
        var window = DomDocument.Global.DefaultView; // JS the global window (null: typeof window === "undefined")
        offset = window != null && window.DevicePixelRatio > 1 ? 0 : 0.5;
        k = orient == top || orient == left ? -1 : 1;
        x = orient == left || orient == right ? "x" : "y";
        transform = orient == top || orient == bottom ? TranslateX : TranslateY;
    }

    /// <summary>Renders the axis into <paramref name="selection"/> (JS <c>axis(selection)</c>, <c>selection.call(axis)</c>).</summary>
    public void Invoke(Selection selection) => Invoke((ISelectionSource)selection);

    /// <summary>
    /// Renders the axis into the given context (JS <c>axis(context)</c>): a <see cref="Selection"/>, or a transition
    /// (any <see cref="ISelectionSource"/> other than a selection), in which case the update is animated: entering
    /// ticks start at the previous scale's position (stored on the container as <see cref="AxisProperty"/>) with
    /// opacity 1e-6, and exiting ticks move to the new scale's position and fade out before being removed.
    /// </summary>
    public void Invoke(ISelectionSource context)
    {
        //   function axis(context) {
        //     var values = tickValues == null ? (scale.ticks ? scale.ticks.apply(scale, tickArguments) : scale.domain()) : tickValues,
        //         format = tickFormat == null ? (scale.tickFormat ? scale.tickFormat.apply(scale, tickArguments) : identity) : tickFormat,
        //         spacing = Math.max(tickSizeInner, 0) + tickPadding,
        //         range = scale.range(),
        //         range0 = +range[0] + offset,
        //         range1 = +range[range.length - 1] + offset,
        //         position = (scale.bandwidth ? center : number)(scale.copy(), offset),
        //         selection = context.selection ? context.selection() : context,
        //         path = selection.selectAll(".domain").data([null]),
        //         tick = selection.selectAll(".tick").data(values, scale).order(),
        //         tickExit = tick.exit(),
        //         tickEnter = tick.enter().append("g").attr("class", "tick"),
        //         line = tick.select("line"),
        //         text = tick.select("text");
        var scale = this.scale;
        IReadOnlyList<object?> values = tickValues == null ? (scale.HasTicks ? scale.Ticks(tickArguments) : scale.Domain()) : tickValues;
        SelectionFn<object?> format = tickFormatFn ?? (scale.HasTickFormat ? FormatFn(scale.TickFormat(tickArguments)) : IdentityFormat);
        double spacing = Js.Max(tickSizeInner, 0) + tickPadding;
        var range = scale.Range();
        double range0 = ToNumber(range.Count > 0 ? range[0] : null) + offset;
        double range1 = ToNumber(range.Count > 0 ? range[range.Count - 1] : null) + offset;
        var position = (scale.HasBandwidth ? (Func<IAxisScale, double, Func<object?, double>>)Center : Number)(scale.Copy(), offset);
        var selection = context.Selection();
        var path0 = selection.SelectAll(".domain").Data(new object?[] { null });
        var tick0 = selection.SelectAll(".tick").Data(values, (SelectionKeyFn)((n, d, i, g) => scale.Invoke(d))).Order();
        var tickExit0 = tick0.Exit();
        var tickEnter = tick0.Enter().Append("g").Attr("class", "tick");
        var line0 = tick0.Select("line");
        var text0 = tick0.Select("text");

        //     path = path.merge(path.enter().insert("path", ".tick")
        //         .attr("class", "domain")
        //         .attr("stroke", "currentColor"));
        path0 = path0.Merge(path0.Enter().Insert("path", ".tick")
            .Attr("class", "domain")
            .Attr("stroke", "currentColor"));

        //     tick = tick.merge(tickEnter);
        tick0 = tick0.Merge(tickEnter);

        //     line = line.merge(tickEnter.append("line")
        //         .attr("stroke", "currentColor")
        //         .attr(x + "2", k * tickSizeInner));
        line0 = line0.Merge(tickEnter.Append("line")
            .Attr("stroke", "currentColor")
            .Attr(x + "2", k * tickSizeInner));

        //     text = text.merge(tickEnter.append("text")
        //         .attr("fill", "currentColor")
        //         .attr(x, k * spacing)
        //         .attr("dy", orient === top ? "0em" : orient === bottom ? "0.71em" : "0.32em"));
        text0 = text0.Merge(tickEnter.Append("text")
            .Attr("fill", "currentColor")
            .Attr(x, k * spacing)
            .Attr("dy", orient == top ? "0em" : orient == bottom ? "0.71em" : "0.32em"));

        AxisTarget path = new AxisSelectionTarget(path0),
            tick = new AxisSelectionTarget(tick0),
            line = new AxisSelectionTarget(line0),
            text = new AxisSelectionTarget(text0),
            tickExit = new AxisSelectionTarget(tickExit0);

        //     if (context !== selection) {
        if (!ReferenceEquals(context, selection))
        {
            //       path = path.transition(context);
            //       tick = tick.transition(context);
            //       line = line.transition(context);
            //       text = text.transition(context);
            path = TransitionOf(path0, context);
            tick = TransitionOf(tick0, context);
            line = TransitionOf(line0, context);
            text = TransitionOf(text0, context);

            //       tickExit = tickExit.transition(context)
            //           .attr("opacity", epsilon)
            //           .attr("transform", function(d) { return isFinite(d = position(d)) ? transform(d + offset) : this.getAttribute("transform"); });
            tickExit = TransitionOf(tickExit0, context)
                .Attr("opacity", epsilon)
                .Attr("transform", (that, d, i, nodes) =>
                {
                    double p;
                    return double.IsFinite(p = position(d)) ? transform(p + offset) : ((IDomAttributes)that).GetAttribute("transform");
                });

            //       tickEnter
            //           .attr("opacity", epsilon)
            //           .attr("transform", function(d) { var p = this.parentNode.__axis; return transform((p && isFinite(p = p(d)) ? p : position(d)) + offset); });
            tickEnter
                .Attr("opacity", epsilon)
                .Attr("transform", (SelectionFn<object?>)((that, d, i, nodes) =>
                {
                    var p = ((DomNode)that).ParentNode?.GetProperty(AxisProperty) as Func<object?, double>;
                    double pd;
                    return transform((p != null && double.IsFinite(pd = p(d)) ? pd : position(d)) + offset);
                }));
        }

        //     tickExit.remove();
        tickExit.Remove();

        //     path
        //         .attr("d", orient === left || orient === right
        //             ? (tickSizeOuter ? "M" + k * tickSizeOuter + "," + range0 + "H" + offset + "V" + range1 + "H" + k * tickSizeOuter : "M" + offset + "," + range0 + "V" + range1)
        //             : (tickSizeOuter ? "M" + range0 + "," + k * tickSizeOuter + "V" + offset + "H" + range1 + "V" + k * tickSizeOuter : "M" + range0 + "," + offset + "H" + range1));
        path
            .Attr("d", orient == left || orient == right
                ? (Js.Truthy(tickSizeOuter) ? "M" + S(k * tickSizeOuter) + "," + S(range0) + "H" + S(offset) + "V" + S(range1) + "H" + S(k * tickSizeOuter) : "M" + S(offset) + "," + S(range0) + "V" + S(range1))
                : (Js.Truthy(tickSizeOuter) ? "M" + S(range0) + "," + S(k * tickSizeOuter) + "V" + S(offset) + "H" + S(range1) + "V" + S(k * tickSizeOuter) : "M" + S(range0) + "," + S(offset) + "H" + S(range1)));

        //     tick
        //         .attr("opacity", 1)
        //         .attr("transform", function(d) { return transform(position(d) + offset); });
        tick
            .Attr("opacity", 1)
            .Attr("transform", (that, d, i, nodes) => transform(position(d) + offset));

        //     line
        //         .attr(x + "2", k * tickSizeInner);
        line
            .Attr(x + "2", k * tickSizeInner);

        //     text
        //         .attr(x, k * spacing)
        //         .text(format);
        text
            .Attr(x, k * spacing)
            .Text(format);

        //     selection.filter(entering)
        //         .attr("fill", "none")
        //         .attr("font-size", 10)
        //         .attr("font-family", "sans-serif")
        //         .attr("text-anchor", orient === right ? "start" : orient === left ? "end" : "middle");
        selection.Filter(Entering)
            .Attr("fill", "none")
            .Attr("font-size", 10)
            .Attr("font-family", "sans-serif")
            .Attr("text-anchor", orient == right ? "start" : orient == left ? "end" : "middle");

        //     selection
        //         .each(function() { this.__axis = position; });
        //   }
        selection
            .Each((that, _, _, _) => that.SetProperty(AxisProperty, position));
    }

    private static string S(double value) => Js.NumberToString(value);

    private static readonly SelectionFn<object?> IdentityFormat = (n, d, i, g) => AxisIdentity.Identity(d);

    private static SelectionFn<object?> FormatFn(Func<object?, object?> format) => (n, d, i, g) => format(d);

    // path.transition(context) etc.: JS selection.transition(context) — with a Transition this inherits its id, name
    // and timing; any other value is used as a transition name (JS name + ""). See AxisTransition.cs.
    private static AxisTarget TransitionOf(Selection selection, ISelectionSource context) =>
        new AxisTransitionTarget(selection.Transition((object?)context));

    //   axis.scale = function(_) {
    //     return arguments.length ? (scale = _, axis) : scale;
    //   };
    /// <summary>The scale exactly as it was passed (JS <c>axis.scale()</c>); an <see cref="IAxisScale"/> passed directly is returned as is.</summary>
    public object Scale() => scaleSource;

    /// <summary>The scale, cast to <typeparamref name="TScale"/> (typed form of <c>axis.scale()</c>).</summary>
    public TScale Scale<TScale>() => (TScale)scaleSource;

    /// <summary>The adapter the axis uses to talk to its scale.</summary>
    public IAxisScale ScaleAdapter() => scale;

    /// <summary>Sets the scale (JS <c>axis.scale(scale)</c>) to any scale adapted by <see cref="IAxisScale"/>.</summary>
    public Axis Scale(IAxisScale scale) => SetScale(scale, scale);

    internal Axis SetScale(IAxisScale adapter, object source)
    {
        scale = adapter ?? throw new ArgumentNullException(nameof(adapter));
        scaleSource = source;
        return this;
    }

    //   axis.ticks = function() {
    //     return tickArguments = Array.from(arguments), axis;
    //   };
    /// <summary>
    /// Sets the arguments passed to <c>scale.ticks</c> and <c>scale.tickFormat</c> when the axis is rendered
    /// (JS <c>axis.ticks(arguments…)</c>), typically a count (or a time interval) and a format specifier string.
    /// </summary>
    public Axis Ticks(params object?[]? arguments)
    {
        tickArguments = arguments == null ? [null] : [.. arguments]; // C# Ticks(null) passes a null array: JS ticks(null)
        return this;
    }

    //   axis.tickArguments = function(_) {
    //     return arguments.length ? (tickArguments = _ == null ? [] : Array.from(_), axis) : tickArguments.slice();
    //   };
    /// <summary>A copy of the tick arguments (JS <c>axis.tickArguments()</c>).</summary>
    public object?[] TickArguments() => [.. tickArguments];

    /// <summary>Sets the tick arguments (JS <c>axis.tickArguments(values)</c>); null sets the empty list.</summary>
    public Axis TickArguments(IEnumerable? arguments)
    {
        tickArguments = arguments == null ? [] : [.. arguments.Cast<object?>()];
        return this;
    }

    //   axis.tickValues = function(_) {
    //     return arguments.length ? (tickValues = _ == null ? null : Array.from(_), axis) : tickValues && tickValues.slice();
    //   };
    /// <summary>A copy of the explicit tick values, or null when ticks come from the scale (JS <c>axis.tickValues()</c>).</summary>
    public object?[]? TickValues() => tickValues == null ? null : [.. tickValues];

    /// <summary>
    /// Sets explicit tick values (JS <c>axis.tickValues(values)</c>; a defensive copy is made); null clears them so
    /// the scale's ticks (or domain) are used again.
    /// </summary>
    public Axis TickValues(IEnumerable? values)
    {
        tickValues = values == null ? null : [.. values.Cast<object?>()];
        return this;
    }

    /// <summary>Typed form of <see cref="TickValues(IEnumerable?)"/>.</summary>
    public Axis TickValues<T>(IEnumerable<T>? values) => TickValues((IEnumerable?)values);

    //   axis.tickFormat = function(_) {
    //     return arguments.length ? (tickFormat = _, axis) : tickFormat;
    //   };
    /// <summary>The tick format exactly as it was set, or null for the scale's default (JS <c>axis.tickFormat()</c>).</summary>
    public object? TickFormat() => tickFormat;

    /// <summary>
    /// Sets the tick format (JS <c>axis.tickFormat(format)</c>): null for the scale's default, a
    /// <see cref="NumberFormat"/> (<c>D3.Format(…)</c>), a <see cref="TimeFormatter"/> (<c>D3.TimeFormat(…)</c>), or
    /// any delegate, called like a JS function with (d, i, nodes). The result is converted like JS <c>String(v)</c>.
    /// </summary>
    public Axis TickFormat(object? format) => SetTickFormat(format, format switch
    {
        null => null,
        NumberFormat f => (n, d, i, g) => f.Invoke(d),
        TimeFormatter f => (n, d, i, g) => f.Invoke(d),
        Func<double, string> f => (n, d, i, g) => f(ToNumber(d)),
        Func<object?, string> f => (n, d, i, g) => f(d),
        _ when SelectionFns.TryFunction(format, out var fn) => fn,
        _ => throw new ArgumentException("tickFormat must be a function, a NumberFormat or a TimeFormatter.", nameof(format)),
    });

    /// <summary>axis.tickFormat(d =&gt; …).</summary>
    public Axis TickFormat(Func<object?, object?> format) => SetTickFormat(format, SelectionFns.Of(format));

    /// <summary>axis.tickFormat((d, i) =&gt; …).</summary>
    public Axis TickFormat(Func<object?, int, object?> format) => SetTickFormat(format, SelectionFns.Of(format));

    /// <summary>axis.tickFormat((T d) =&gt; …) with a typed tick value (e.g. <c>(double d) =&gt; …</c>, <c>(DateTime d) =&gt; …</c>).</summary>
    public Axis TickFormat<T>(Func<T, object?> format) => SetTickFormat(format, SelectionFns.Of(format));

    /// <summary>axis.tickFormat((T d, int i) =&gt; …) with a typed tick value.</summary>
    public Axis TickFormat<T>(Func<T, int, object?> format) => SetTickFormat(format, SelectionFns.Of(format));

    /// <summary>
    /// axis.tickFormat(function(d, i, nodes) { this }) in the full selection-callback shape; a literal <c>null</c>
    /// binds here and restores the scale's default format (JS <c>axis.tickFormat(null)</c>).
    /// </summary>
    [OverloadResolutionPriority(1)]
    public Axis TickFormat(SelectionFn<object?>? format) => SetTickFormat(format, format);

    /// <summary>axis.tickFormat(d3.format(specifier)).</summary>
    public Axis TickFormat(NumberFormat format) => TickFormat((object?)format);

    /// <summary>axis.tickFormat(d3.timeFormat(specifier)).</summary>
    public Axis TickFormat(TimeFormatter format) => TickFormat((object?)format);

    private Axis SetTickFormat(object? format, SelectionFn<object?>? fn)
    {
        tickFormat = format;
        tickFormatFn = fn;
        return this;
    }

    //   axis.tickSize = function(_) {
    //     return arguments.length ? (tickSizeInner = tickSizeOuter = +_, axis) : tickSizeInner;
    //   };
    /// <summary>The inner tick size (JS <c>axis.tickSize()</c>).</summary>
    public double TickSize() => tickSizeInner;

    /// <summary>Sets the inner and outer tick size (JS <c>axis.tickSize(size)</c>).</summary>
    public Axis TickSize(double size)
    {
        tickSizeInner = tickSizeOuter = size;
        return this;
    }

    //   axis.tickSizeInner = function(_) {
    //     return arguments.length ? (tickSizeInner = +_, axis) : tickSizeInner;
    //   };
    /// <summary>The inner tick size: the length of the tick lines (JS <c>axis.tickSizeInner()</c>).</summary>
    public double TickSizeInner() => tickSizeInner;

    /// <summary>Sets the inner tick size (JS <c>axis.tickSizeInner(size)</c>).</summary>
    public Axis TickSizeInner(double size)
    {
        tickSizeInner = size;
        return this;
    }

    //   axis.tickSizeOuter = function(_) {
    //     return arguments.length ? (tickSizeOuter = +_, axis) : tickSizeOuter;
    //   };
    /// <summary>The outer tick size: the length of the square ends of the domain path (JS <c>axis.tickSizeOuter()</c>).</summary>
    public double TickSizeOuter() => tickSizeOuter;

    /// <summary>Sets the outer tick size (JS <c>axis.tickSizeOuter(size)</c>).</summary>
    public Axis TickSizeOuter(double size)
    {
        tickSizeOuter = size;
        return this;
    }

    //   axis.tickPadding = function(_) {
    //     return arguments.length ? (tickPadding = +_, axis) : tickPadding;
    //   };
    /// <summary>The padding between ticks and labels (JS <c>axis.tickPadding()</c>).</summary>
    public double TickPadding() => tickPadding;

    /// <summary>Sets the padding between ticks and labels (JS <c>axis.tickPadding(padding)</c>).</summary>
    public Axis TickPadding(double padding)
    {
        tickPadding = padding;
        return this;
    }

    //   axis.offset = function(_) {
    //     return arguments.length ? (offset = +_, axis) : offset;
    //   };
    /// <summary>
    /// The pixel offset for crisp edges (JS <c>axis.offset()</c>); defaults to 0 when the global window's
    /// devicePixelRatio is greater than 1, else 0.5.
    /// </summary>
    public double Offset() => offset;

    /// <summary>Sets the pixel offset (JS <c>axis.offset(offset)</c>).</summary>
    public Axis Offset(double offset)
    {
        this.offset = offset;
        return this;
    }

    //   return axis;
    // }
}

/// <summary>
/// What <see cref="Axis"/> does to its parts (path, ticks, lines, texts, exiting ticks) after deciding whether they
/// are selections or transitions (JS duck typing between <c>selection.attr</c> and <c>transition.attr</c>).
/// </summary>
internal abstract class AxisTarget
{
    public abstract AxisTarget Attr(string name, object? value);

    public abstract AxisTarget Attr(string name, SelectionFn<object?> value);

    public abstract AxisTarget Text(SelectionFn<object?> value);

    public abstract AxisTarget Remove();
}

/// <summary>A selection as an <see cref="AxisTarget"/>.</summary>
internal sealed class AxisSelectionTarget(Selection selection) : AxisTarget
{
    public override AxisTarget Attr(string name, object? value) { selection.Attr(name, value); return this; }

    public override AxisTarget Attr(string name, SelectionFn<object?> value) { selection.Attr(name, value); return this; }

    public override AxisTarget Text(SelectionFn<object?> value) { selection.Text(value); return this; }

    public override AxisTarget Remove() { selection.Remove(); return this; }
}

public static partial class D3
{
    // export function axisTop(scale) {
    //   return axis(top, scale);
    // }
    /// <summary>
    /// A top-oriented axis generator for <paramref name="scale"/> (JS <c>d3.axisTop(scale)</c>): ticks are drawn above
    /// the horizontal domain path. Overloads for every scale type are in AxisScaleOverloads.cs.
    /// </summary>
    public static Axis AxisTop(IAxisScale scale) => new(Axis.top, scale, scale);

    // export function axisRight(scale) {
    //   return axis(right, scale);
    // }
    /// <summary>A right-oriented axis generator (JS <c>d3.axisRight(scale)</c>): ticks to the right of a vertical domain path.</summary>
    public static Axis AxisRight(IAxisScale scale) => new(Axis.right, scale, scale);

    // export function axisBottom(scale) {
    //   return axis(bottom, scale);
    // }
    /// <summary>A bottom-oriented axis generator (JS <c>d3.axisBottom(scale)</c>): ticks below a horizontal domain path.</summary>
    public static Axis AxisBottom(IAxisScale scale) => new(Axis.bottom, scale, scale);

    // export function axisLeft(scale) {
    //   return axis(left, scale);
    // }
    /// <summary>A left-oriented axis generator (JS <c>d3.axisLeft(scale)</c>): ticks to the left of a vertical domain path.</summary>
    public static Axis AxisLeft(IAxisScale scale) => new(Axis.left, scale, scale);
}
