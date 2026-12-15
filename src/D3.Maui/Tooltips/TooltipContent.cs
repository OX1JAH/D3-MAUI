using System.Globalization;
using System.Text;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// What a tooltip shows: an optional title and rows of label / value, each with an optional colour swatch. Charts
/// build one for "the thing under the pointer" (see <see cref="TooltipSelectionExtensions.Tooltip{T}(Selection, Func{T, TooltipContent?})"/>
/// and <see cref="TooltipTargets"/>); the view draws it.
/// <code>
/// TooltipContent.Create("March 2026")
///     .Row("Groceries", 412.5, "$,.0f", swatch: "var(--accent)")
///     .Row("Share", "38%");
/// </code>
/// </summary>
public sealed class TooltipContent
{
    private readonly List<TooltipRow> _rows = [];

    /// <summary>Creates content with <paramref name="title"/> (may be null) for <paramref name="datum"/>.</summary>
    public TooltipContent(string? title = null, object? datum = null)
    {
        Title = title;
        Datum = datum;
    }

    /// <summary>Creates content with a title (fluent entry point).</summary>
    public static TooltipContent Create(string? title, object? datum = null) => new(title, datum);

    /// <summary>The bold first line (null for none).</summary>
    public string? Title { get; set; }

    /// <summary>The datum the tooltip describes (passed to <see cref="TooltipEventArgs"/>).</summary>
    public object? Datum { get; set; }

    /// <summary>The rows, top to bottom.</summary>
    public IReadOnlyList<TooltipRow> Rows => _rows;

    private readonly List<ScaleMark> _marks = [];

    /// <summary>Values to mark on scales while this tooltip shows (see <see cref="MarkOn"/>).</summary>
    public IReadOnlyList<ScaleMark> Marks => _marks;

    /// <summary>Marks <paramref name="value"/> (or the range <paramref name="value"/>…<paramref name="to"/>) on a scale
    /// while the tooltip shows: a <see cref="ChartAxis"/> (a badge on the axis), a <see cref="RadialAxis"/> (a caret
    /// and badge on the arc, or a highlighted range) or a <see cref="ColorScaleLegend"/> (a caret and badge on the
    /// ramp). <paramref name="text"/> overrides the badge text.</summary>
    public TooltipContent MarkOn(object scale, object? value, object? to = null, string? text = null, string? color = null)
    {
        ArgumentNullException.ThrowIfNull(scale);
        _marks.Add(new ScaleMark(scale, value, to, text, color));
        return this;
    }

    /// <summary>Inserts a row at <paramref name="index"/>.</summary>
    public TooltipContent InsertRow(int index, TooltipRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        _rows.Insert(Math.Clamp(index, 0, _rows.Count), row);
        return this;
    }

    /// <summary>Adds a row. <paramref name="swatch"/> is a CSS colour, <c>var(--token)</c> allowed.</summary>
    public TooltipContent Row(string? label, string value, string? swatch = null)
    {
        _rows.Add(new TooltipRow(label, value ?? "", swatch));
        return this;
    }

    /// <summary>Adds a row whose value is formatted with d3-format (<paramref name="format"/>, e.g. <c>"$,.2f"</c>).</summary>
    public TooltipContent Row(string? label, double value, string format, string? swatch = null) =>
        Row(label, D3.Format(format).Invoke(value), swatch);

    /// <summary>Adds a row whose value is a date formatted with d3-time-format (e.g. <c>"%b %d, %Y"</c>).</summary>
    public TooltipContent Row(string? label, DateTime value, string timeFormat, string? swatch = null) =>
        Row(label, D3.TimeFormat(timeFormat).Invoke(value), swatch);

    /// <summary>Adds a row.</summary>
    public TooltipContent Row(TooltipRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        _rows.Add(row);
        return this;
    }

    /// <summary>The content as one line of plain text (used for accessibility announcements).</summary>
    public string ToText()
    {
        var sb = new StringBuilder();
        if (!string.IsNullOrEmpty(Title)) sb.Append(Title);
        foreach (var r in _rows)
        {
            if (sb.Length > 0) sb.Append(". ");
            if (!string.IsNullOrEmpty(r.Label)) sb.Append(r.Label).Append(": ");
            sb.Append(r.Value);
        }
        return sb.ToString();
    }

    /// <inheritdoc/>
    public override string ToString() => ToText();

    /// <summary>A plain text tooltip (one row without a label).</summary>
    public static TooltipContent Text(string text, object? datum = null) => new TooltipContent(null, datum).Row(null, text);

    internal static string Invariant(double v) => v.ToString("0.##", CultureInfo.InvariantCulture);
}

/// <summary>A value marked on a scale while a tooltip shows (see <see cref="TooltipContent.MarkOn"/>).</summary>
/// <param name="Scale">A <see cref="ChartAxis"/>, <see cref="RadialAxis"/> or <see cref="ColorScaleLegend"/>.</param>
/// <param name="Value">The value (or range start).</param>
/// <param name="To">The range end, or null.</param>
/// <param name="Text">Badge text (null: the scale's value format).</param>
/// <param name="Color">Highlight colour (ranges).</param>
public sealed record ScaleMark(object Scale, object? Value, object? To = null, string? Text = null, string? Color = null);

/// <summary>One tooltip row.</summary>
/// <param name="Label">The label (left, muted); null for a value-only row.</param>
/// <param name="Value">The value (right, ink).</param>
/// <param name="Swatch">A CSS colour for the swatch before the label (<c>var(--token)</c> allowed), or null.</param>
public sealed record TooltipRow(string? Label, string Value, string? Swatch = null);

/// <summary>A highlight marker drawn on the hovered point (a ring in <paramref name="Color"/> on the background).</summary>
/// <param name="Point">The point in view coordinates.</param>
/// <param name="Color">A CSS colour (<c>var(--token)</c> allowed); null uses the accent.</param>
/// <param name="Radius">The marker radius.</param>
public sealed record TooltipMarker(PointF Point, string? Color = null, float Radius = 4.5f);

/// <summary>How the pointer finds what to describe.</summary>
public enum TooltipMode
{
    /// <summary>The element under the pointer (hit testing) and its bound datum. Canvas charts treat this as
    /// <see cref="Nearest"/> (they have no elements).</summary>
    Element,
    /// <summary>The registered target nearest to the pointer in 2-D (quadtree), within
    /// <c>TooltipMaxDistance</c>; falls back to the element under the pointer.</summary>
    Nearest,
    /// <summary>The registered target(s) nearest to the pointer's x (bisector): the usual mode for line and area
    /// charts, with a vertical rule.</summary>
    NearestX,
}

/// <summary>Where the tooltip panel goes.</summary>
public enum TooltipPlacement
{
    /// <summary><see cref="FollowPointer"/> in element mode, <see cref="Anchor"/> for nearest targets, beside the rule for
    /// <see cref="TooltipMode.NearestX"/>.</summary>
    Auto,
    /// <summary>Follows the pointer (above it, flipping below near the top).</summary>
    FollowPointer,
    /// <summary>Anchored to the datum (the target point, or the top centre of the hovered element), with a caret.</summary>
    Anchor,
}

/// <summary>Guide lines drawn through the hovered point.</summary>
public enum TooltipCrosshair
{
    /// <summary>Charts with axes and series: both lines with axis badges; <see cref="TooltipMode.NearestX"/>
    /// targets: a vertical rule; nothing otherwise.</summary>
    Auto,
    /// <summary>No guide lines.</summary>
    None,
    /// <summary>A vertical line (the "X" crosshair), with a badge on the horizontal axis.</summary>
    Vertical,
    /// <summary>A horizontal line (the "Y" crosshair), with a badge on the vertical axis.</summary>
    Horizontal,
    /// <summary>Both rules.</summary>
    Both,
}

/// <summary>What made a tooltip appear.</summary>
public enum TooltipTrigger
{
    /// <summary>A hovering mouse or trackpad pointer.</summary>
    Hover,
    /// <summary>A click or tap.</summary>
    Press,
    /// <summary>A finger touching or scrubbing.</summary>
    Touch,
    /// <summary>A refresh after zoom, data or layout changes.</summary>
    Refresh,
}

/// <summary>The result of resolving the pointer: what to show and where.</summary>
/// <param name="Content">The content.</param>
public sealed record TooltipHit(TooltipContent Content)
{
    /// <summary>Identity of what is described (element, target, datum); a move that keeps the key and has an
    /// <see cref="Anchor"/> does not repaint.</summary>
    public object? Key { get; init; }

    /// <summary>The datum's point (null: place at the pointer).</summary>
    public PointF? Anchor { get; init; }

    /// <summary>Highlight markers.</summary>
    public IReadOnlyList<TooltipMarker> Markers { get; init; } = [];

    /// <summary>The element hovered (element mode).</summary>
    public DomElement? Element { get; init; }

    /// <summary>Whether this hit came from <see cref="TooltipMode.NearestX"/> (panel beside a vertical rule).</summary>
    public bool SnappedX { get; init; }

    /// <summary>Where the pointer is on the chart's axes (crosshair values, snapped points): set by the chart hosts for
    /// series and axis hovers; drives the crosshair, its axis badges and the default tooltip.</summary>
    public AxisHover? Hover { get; init; }

    /// <summary>Rectangles the panel must not cover (the hovered mark's box…), in view coordinates.</summary>
    public IReadOnlyList<RectF> Avoid { get; init; } = [];

    /// <summary>Whether the panel follows the pointer even though the hit is anchored (free crosshairs, shared
    /// tooltips that track the pointer's height).</summary>
    public bool FollowPointer { get; init; }

    /// <summary>A fixed panel position (Highcharts' "fixed tooltip"): the panel docks to the plot instead of sitting
    /// beside the pointer, so it never covers what is read. Falls back to the usual placement when the docked panel
    /// would cover a badge or a hovered mark.</summary>
    public TooltipDock Dock { get; init; }
}

/// <summary>Where a docked tooltip panel sits (<see cref="TooltipHit.Dock"/>).</summary>
public enum TooltipDock
{
    /// <summary>Not docked: beside the pointer or the hovered mark.</summary>
    None,
    /// <summary>At the top of the plot, in the corner away from the pointer.</summary>
    Top,
    /// <summary>At the bottom of the plot, centred.</summary>
    Bottom,
}

/// <summary>Data for <c>TooltipShown</c> / <c>TooltipHidden</c>.</summary>
public sealed class TooltipEventArgs(TooltipContent content, DomElement? element, TooltipTrigger trigger) : EventArgs
{
    /// <summary>The content.</summary>
    public TooltipContent Content { get; } = content;

    /// <summary>The datum (<see cref="TooltipContent.Datum"/>).</summary>
    public object? Datum => Content.Datum;

    /// <summary>The element (element mode), else null.</summary>
    public DomElement? Element { get; } = element;

    /// <summary>What made it appear.</summary>
    public TooltipTrigger Trigger { get; } = trigger;
}

/// <summary>Data for <c>HoveredChanged</c>: the hovered element and its datum (null when nothing is hovered).</summary>
public sealed class HoveredChangedEventArgs(DomElement? previous, DomElement? current, object? datum) : EventArgs
{
    /// <summary>The element hovered before (null for none).</summary>
    public DomElement? Previous { get; } = previous;

    /// <summary>The element hovered now (null for none).</summary>
    public DomElement? Current { get; } = current;

    /// <summary>The current element's datum.</summary>
    public object? Datum { get; } = datum;
}
