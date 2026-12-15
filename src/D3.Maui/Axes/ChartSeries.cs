using System.Collections;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>How a series is drawn (decides hover markers, the hovered-mark box the tooltip avoids, and the legend
/// symbol).</summary>
public enum SeriesKind
{
    /// <summary>A line: a ring marker on hover.</summary>
    Line,
    /// <summary>An area: a ring marker on the top edge.</summary>
    Area,
    /// <summary>Bars from <see cref="ChartSeries.Baseline"/> to the value: the bar is the hovered mark (no marker).</summary>
    Bar,
    /// <summary>Points (scatter): a larger ring marker.</summary>
    Point,
}

/// <summary>
/// One data series registered with a chart host (<c>Series.Add(...)</c>, in data space). The host maps it through
/// the series' axes (also after zoom), and it drives nearest-point lookup, the crosshair snap, the default tooltip
/// rows (name + value formatted by the value axis) and the legend.
/// </summary>
public sealed class ChartSeries
{
    internal ChartSeries(string name, string color, object?[] xs, double[] ys, double[] plotYs, object?[] data)
    {
        Name = name;
        Color = color;
        Xs = xs;
        Ys = ys;
        PlotYs = plotYs;
        Data = data;
    }

    /// <summary>The name (legend, tooltip row label).</summary>
    public string Name { get; }

    /// <summary>The colour (CSS, <c>var()</c> allowed).</summary>
    public string Color { get; }

    /// <summary>Index values (the x of each point: number, DateTime or category).</summary>
    public IReadOnlyList<object?> Xs { get; }

    /// <summary>The values shown in the tooltip.</summary>
    public IReadOnlyList<double> Ys { get; }

    /// <summary>The values that position the points on the value axis (= <see cref="Ys"/> unless stacked).</summary>
    public IReadOnlyList<double> PlotYs { get; }

    /// <summary>The data items (tooltip datum).</summary>
    public IReadOnlyList<object?> Data { get; }

    /// <summary>The kind.</summary>
    public SeriesKind Kind { get; set; } = SeriesKind.Line;

    /// <summary>The axis of the index values (null: the host's X, or Y for inverted charts).</summary>
    public ChartAxis? IndexAxis { get; set; }

    /// <summary>The value axis (null: the host's Y).</summary>
    public ChartAxis? ValueAxis { get; set; }

    /// <summary>The bar baseline (bars).</summary>
    public double Baseline { get; set; }

    /// <summary>Grouped bars on a band axis: this series' slot and the number of slots, with d3 band padding.</summary>
    public (int Index, int Count, double Padding)? Dodge { get; set; }

    /// <summary>A d3-format specifier for this series' tooltip values (null: the value axis' value format).</summary>
    public string? ValueFormat { get; set; }

    /// <summary>Whether the series has a legend entry.</summary>
    public bool ShowInLegend { get; set; } = true;

    /// <summary>Whether the series has a tooltip row.</summary>
    public bool ShowInTooltip { get; set; } = true;

    /// <summary>Whether hovering shows a marker ring on the point (lines, areas, points).</summary>
    public bool ShowMarker { get; set; } = true;

    /// <summary>The legend symbol (default from <see cref="Kind"/>).</summary>
    public LegendSymbol? Symbol { get; set; }

    /// <summary>The point count.</summary>
    public int Count => Xs.Count;

    /// <summary>The formatted tooltip value of point <paramref name="i"/>.</summary>
    public string FormatValue(int i, ChartAxis? valueAxis)
    {
        double v = Ys[i];
        if (ValueFormat is not null) return valueAxis?.AppendUnit(D3.Format(ValueFormat).Invoke(v)) ?? D3.Format(ValueFormat).Invoke(v);
        return valueAxis?.FormatValue(v) ?? TooltipContent.Invariant(v);
    }
}

/// <summary>A series point resolved against the axes (view coordinates).</summary>
/// <param name="Series">The series.</param>
/// <param name="Index">The point index.</param>
/// <param name="Pixel">The point's pixel (bar: the value end, centred on the band slot).</param>
/// <param name="Bar">The bar rectangle for bars, else null.</param>
public sealed record SeriesPoint(ChartSeries Series, int Index, PointF Pixel, RectF? Bar)
{
    /// <summary>The index value.</summary>
    public object? X => Series.Xs[Index];

    /// <summary>The tooltip value.</summary>
    public double Y => Series.Ys[Index];

    /// <summary>The positioning value.</summary>
    public double PlotY => Series.PlotYs[Index];

    /// <summary>The data item.</summary>
    public object? Datum => Series.Data[Index];
}

/// <summary>
/// The series of a chart host. Register them in <c>ConfigureAxes</c> (they are cleared before each render), in data
/// space: <c>Series.Add("Balance", "var(--accent)", points, p =&gt; p.Date, p =&gt; p.Value)</c>.
/// </summary>
public sealed class ChartSeriesCollection : IReadOnlyList<ChartSeries>
{
    private readonly List<ChartSeries> _items = [];

    /// <summary>Adds a series. <paramref name="x"/> gives the index value (number, DateTime or category) and
    /// <paramref name="y"/> the value; <paramref name="plotY"/> (stacked charts) positions the point when it differs
    /// from the value.</summary>
    public ChartSeries Add<T>(string name, string color, IEnumerable<T> data, Func<T, object?> x, Func<T, double> y,
        SeriesKind kind = SeriesKind.Line, Func<T, double>? plotY = null, ChartAxis? valueAxis = null, ChartAxis? indexAxis = null)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        var items = data as IReadOnlyList<T> ?? [.. data];
        var xs = new object?[items.Count];
        var ys = new double[items.Count];
        var ps = new double[items.Count];
        var ds = new object?[items.Count];
        for (int i = 0; i < items.Count; i++)
        {
            xs[i] = x(items[i]);
            ys[i] = y(items[i]);
            ps[i] = plotY is null ? ys[i] : plotY(items[i]);
            ds[i] = items[i];
        }
        var s = new ChartSeries(name ?? "", color ?? ChartTokens.Series(_items.Count), xs, ys, ps, ds) { Kind = kind, ValueAxis = valueAxis, IndexAxis = indexAxis };
        _items.Add(s);
        return s;
    }

    /// <summary>A label for a total row in shared tooltips (null: none).</summary>
    public string? TotalLabel { get; set; }

    /// <summary>Appends each row's share of the rows' total to shared tooltip values ("$680 · 26%").</summary>
    public bool ShowPercent { get; set; }

    /// <summary>Stacked series: the crosshair's value line and badge snap to the top of the stack (the total).</summary>
    public bool Stacked { get; set; }

    /// <summary>Whether the host builds the legend from the series when the chart gives none (default true, for two
    /// or more series).</summary>
    public bool AutoLegend { get; set; } = true;

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public ChartSeries this[int index] => _items[index];

    /// <summary>Removes every series (the hosts do this before each render).</summary>
    public void Clear() => _items.Clear();

    /// <summary>Legend entries for the series shown in the legend.</summary>
    public IReadOnlyList<LegendItem> LegendItems() => [.. _items.Where(s => s.ShowInLegend).Select(s =>
        new LegendItem(s.Name, s.Color, s.Symbol ?? (s.Kind switch { SeriesKind.Line => LegendSymbol.Line, SeriesKind.Point => LegendSymbol.Circle, _ => LegendSymbol.Square })))];

    /// <inheritdoc/>
    public IEnumerator<ChartSeries> GetEnumerator() => _items.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
