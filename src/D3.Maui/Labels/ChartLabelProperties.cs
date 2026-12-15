namespace D3Net.Maui;

/// <summary>Implemented by the chart hosts that draw <see cref="ChartLabels"/>.</summary>
internal interface IChartLabelsHost
{
    void OnChartLabelsChanged();
}

/// <summary>The chart-label <see cref="BindableProperty"/> definitions shared by <see cref="D3Chart{TData}"/> and
/// <see cref="D3CanvasChart{TData}"/>.</summary>
internal static class ChartLabelProperties
{
    private static BindableProperty Create<T>(string name, T defaultValue) =>
        BindableProperty.Create(name, typeof(T), typeof(VisualElement), defaultValue, propertyChanged: (b, _, _) => ((IChartLabelsHost)b).OnChartLabelsChanged());

    public static readonly BindableProperty Title = Create<string?>("Title", null);
    public static readonly BindableProperty Subtitle = Create<string?>("Subtitle", null);
    public static readonly BindableProperty XAxisTitle = Create<string?>("XAxisTitle", null);
    public static readonly BindableProperty YAxisTitle = Create<string?>("YAxisTitle", null);
    public static readonly BindableProperty ShowLegend = Create("ShowLegend", true);
    public static readonly BindableProperty LegendPosition = Create("LegendPosition", D3Net.Maui.LegendPosition.Top);
    public static readonly BindableProperty LegendItems = Create<IReadOnlyList<LegendItem>?>("LegendItems", null);
    public static readonly BindableProperty ShowDataLabels = Create("ShowDataLabels", true);
    public static readonly BindableProperty ShowGridLines = Create("ShowGridLines", true);
    public static readonly BindableProperty CrosshairSnap = Create("CrosshairSnap", true);

    /// <summary>Copies the property values into <paramref name="labels"/> (legend: <paramref name="legend"/> from the
    /// chart, else the LegendItems property).</summary>
    public static void Apply(BindableObject b, ChartLabels labels, IEnumerable<LegendItem>? legend)
    {
        labels.Title = (string?)b.GetValue(Title);
        labels.Subtitle = (string?)b.GetValue(Subtitle);
        labels.XAxisTitle = (string?)b.GetValue(XAxisTitle);
        labels.YAxisTitle = (string?)b.GetValue(YAxisTitle);
        labels.ShowLegend = (bool)b.GetValue(ShowLegend);
        labels.LegendPosition = (LegendPosition)b.GetValue(LegendPosition);
        labels.Legend = [.. (legend ?? (IReadOnlyList<LegendItem>?)b.GetValue(LegendItems) ?? [])];
    }

    /// <summary>The font family token of a view, resolved (<c>--font</c>, default sans-serif).</summary>
    public static string Family(DesignTokens tokens)
    {
        string? f = tokens.Get(ChartTokens.Font);
        f = f is null ? null : CssValues.SubstituteVars(f, tokens.Get);
        if (string.IsNullOrWhiteSpace(f)) return "sans-serif";
        int comma = f.IndexOf(',', StringComparison.Ordinal);
        return (comma < 0 ? f : f[..comma]).Trim().Trim('"', '\'').Trim();
    }

    /// <summary>Resolves a CSS colour with <c>var()</c> against <paramref name="tokens"/>.</summary>
    public static Microsoft.Maui.Graphics.Color? Resolve(DesignTokens tokens, string css) =>
        MauiColors.ParseCss(CssValues.SubstituteVars(css, tokens.Get));
}
