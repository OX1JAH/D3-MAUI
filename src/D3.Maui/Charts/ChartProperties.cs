namespace D3Net.Maui;

/// <summary>
/// The bindable properties every chart host shares. <see cref="D3View"/>, <see cref="D3CanvasView"/> and the chart
/// hosts expose these same instances as their own static fields (<c>D3View.IsTooltipEnabledProperty</c>,
/// <c>D3Chart&lt;T&gt;.ShowDataLabelsProperty</c>…), so code that handles charts of any type can use these:
/// <code>chart.SetValue(ChartProperties.ShowDataLabels, false);</code>
/// </summary>
public static class ChartProperties
{
    /// <summary>Tooltips on/off (any view).</summary>
    public static BindableProperty IsTooltipEnabled => TooltipProperties.IsTooltipEnabled;

    /// <summary>The tooltip mode (any view).</summary>
    public static BindableProperty TooltipMode => TooltipProperties.Mode;

    /// <summary>Data labels on/off (chart hosts).</summary>
    public static BindableProperty ShowDataLabels => ChartLabelProperties.ShowDataLabels;

    /// <summary>Legend on/off (chart hosts).</summary>
    public static BindableProperty ShowLegend => ChartLabelProperties.ShowLegend;

    /// <summary>Gridlines on/off (chart hosts with axes).</summary>
    public static BindableProperty ShowGridLines => ChartLabelProperties.ShowGridLines;

    /// <summary>Whether the crosshair snaps to data (chart hosts with series).</summary>
    public static BindableProperty CrosshairSnap => ChartLabelProperties.CrosshairSnap;

    /// <summary>The crosshair lines (any view): None, Vertical (X), Horizontal (Y), Both, or Auto.</summary>
    public static BindableProperty Crosshair => TooltipProperties.Crosshair;

    /// <summary>Chart title (chart hosts).</summary>
    public static BindableProperty Title => ChartLabelProperties.Title;
}
