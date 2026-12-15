using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// "Where the location is on the scales": the crosshair position on the index axis (x, or the category axis) and the
/// value axis, as pixels and domain values (snapped to data or free), and the series points that answer the hover
/// (shared tooltip rows, in visual order). The hosts draw the crosshair and the axis badges from it and build the
/// default tooltip with <see cref="CreateDefaultContent"/>.
/// </summary>
public sealed class AxisHover
{
    /// <summary>The location (view coordinates).</summary>
    public PointF Location { get; init; }

    /// <summary>The axis of the index values (x / category).</summary>
    public ChartAxis? IndexAxis { get; init; }

    /// <summary>The value axis.</summary>
    public ChartAxis? ValueAxis { get; init; }

    /// <summary>The crosshair's index value (snapped: the hovered x; free: the axis value under the location).</summary>
    public object? IndexValue { get; init; }

    /// <summary>The crosshair's index pixel.</summary>
    public double IndexPixel { get; init; }

    /// <summary>The crosshair's value (snapped: the focused point's positioning value; free: under the location).</summary>
    public object? Value { get; init; }

    /// <summary>The crosshair's value pixel.</summary>
    public double ValuePixel { get; init; }

    /// <summary>Whether the crosshair snapped to data.</summary>
    public bool Snapped { get; init; }

    /// <summary>Whether this is a split (single point, 2-D nearest) hover rather than a shared one.</summary>
    public bool Split { get; init; }

    /// <summary>The points answering the hover, in visual order (top to bottom).</summary>
    public IReadOnlyList<SeriesPoint> Points { get; init; } = [];

    /// <summary>The point the value line snaps to (nearest to the location, or the stack top).</summary>
    public SeriesPoint? Focus { get; init; }

    /// <summary>A total row label (from the series collection), or null.</summary>
    public string? TotalLabel { get; init; }

    /// <summary>Whether rows show their share of the total.</summary>
    public bool ShowPercent { get; init; }

    /// <summary>The pixel on the horizontal axis (x of the vertical crosshair line).</summary>
    public double HorizontalPixel => IndexAxis?.IsHorizontal == false ? ValuePixel : IndexPixel;

    /// <summary>The pixel on the vertical axis (y of the horizontal crosshair line).</summary>
    public double VerticalPixel => IndexAxis?.IsHorizontal == false ? IndexPixel : ValuePixel;

    /// <summary>The axis the vertical crosshair line is read on (bottom/top).</summary>
    public ChartAxis? HorizontalAxis => IndexAxis?.IsHorizontal == false ? ValueAxis : IndexAxis;

    /// <summary>The axis the horizontal crosshair line is read on (left/right).</summary>
    public ChartAxis? VerticalAxis => IndexAxis?.IsHorizontal == false ? IndexAxis : ValueAxis;

    /// <summary>The value read on <see cref="HorizontalAxis"/>.</summary>
    public object? HorizontalValue => IndexAxis?.IsHorizontal == false ? Value : IndexValue;

    /// <summary>The value read on <see cref="VerticalAxis"/>.</summary>
    public object? VerticalValue => IndexAxis?.IsHorizontal == false ? IndexValue : Value;

    /// <summary>The header: the index axis title and the formatted index value ("Month: May 2026"), or only the value
    /// when the axis has no title.</summary>
    public string Header()
    {
        if (IndexAxis is null) return "";
        string v = IndexAxis.FormatValue(IndexValue);
        return string.IsNullOrEmpty(IndexAxis.Title) ? v : $"{IndexAxis.Title}: {v}";
    }

    /// <summary>
    /// The tooltip generated from the axes and series. Shared: header = index axis title + formatted index value; one
    /// row per series = swatch + name + value formatted with its value axis (format and unit), top to bottom; an
    /// optional total row. Split (2-D nearest): title = series name; rows = each axis title with its formatted value.
    /// </summary>
    public TooltipContent CreateDefaultContent()
    {
        if (Split && Points.Count > 0)
        {
            var p = Points[0];
            var vAxis = p.Series.ValueAxis ?? ValueAxis;
            var c = TooltipContent.Create(p.Series.Name, p.Datum);
            c.Row(string.IsNullOrEmpty(IndexAxis?.Title) ? "x" : IndexAxis!.Title, IndexAxis?.FormatValue(p.X) ?? Convert.ToString(p.X, System.Globalization.CultureInfo.InvariantCulture) ?? "", p.Series.Color);
            c.Row(string.IsNullOrEmpty(vAxis?.Title) ? "y" : vAxis!.Title, p.Series.FormatValue(p.Index, vAxis));
            return c;
        }
        var content = TooltipContent.Create(Header(), Points.Count == 1 ? Points[0].Datum : IndexValue);
        double total = Points.Sum(p => p.Y);
        foreach (var p in Points)
        {
            var axis = p.Series.ValueAxis ?? ValueAxis;
            string value = p.Series.FormatValue(p.Index, axis);
            if (ShowPercent && total != 0) value += " · " + D3.Format(".0%").Invoke(p.Y / total);
            content.Row(p.Series.Name, value, p.Series.Color);
        }
        if (TotalLabel is not null && Points.Count > 0) content.Row(TotalLabel, ValueAxis?.FormatValue(total) ?? TooltipContent.Invariant(total));
        return content;
    }
}
