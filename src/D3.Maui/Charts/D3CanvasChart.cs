using System.Collections.Specialized;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// The direct-drawing sibling of <see cref="D3Chart{TData}"/>: no element tree, just
/// <see cref="Draw(ICanvas, RectF, TData)"/> with D3 scales and generators on the canvas — the cheapest host for
/// static charts. Same data API (<see cref="Show"/>, bindable <see cref="Data"/>,
/// <see cref="INotifyCollectionChanged"/> support) and the same token properties. Read colours with
/// <see cref="D3CanvasView.Color"/> (<c>Color(ChartTokens.Accent)</c>): it returns the property when set, else the
/// app theme's token from <see cref="DesignTokens.Global"/>.
/// <code>
/// public sealed class Bars : D3CanvasChart&lt;IReadOnlyList&lt;double&gt;&gt;
/// {
///     protected override void Draw(ICanvas canvas, RectF bounds, IReadOnlyList&lt;double&gt; data)
///     {
///         var x = D3.ScaleBand&lt;int&gt;().Domain(Enumerable.Range(0, data.Count)).Range([bounds.Left, bounds.Right]).Padding(0.2);
///         var y = D3.ScaleLinear().Domain([0, data.Max()]).Range([bounds.Bottom, bounds.Top]);
///         canvas.FillColor = Color(ChartTokens.Accent);
///         for (int i = 0; i &lt; data.Count; i++)
///             canvas.FillRectangle((float)x.Invoke(i)!.Value, (float)y.Invoke(data[i]), (float)x.Bandwidth(), bounds.Bottom - (float)y.Invoke(data[i]));
///     }
/// }
/// </code>
/// </summary>
/// <typeparam name="TData">The data the chart shows.</typeparam>
public abstract class D3CanvasChart<TData> : D3CanvasView, ITokenHost, IChartLabelsHost
{
    /// <summary>The data shown.</summary>
    public static readonly BindableProperty DataProperty = BindableProperty.Create(nameof(Data), typeof(TData), typeof(D3CanvasChart<TData>), default(TData),
        propertyChanged: static (b, o, n) => ((D3CanvasChart<TData>)b).OnDataChanged(n));

    /// <summary>Ink colour (<c>--ink</c>).</summary>
    public static readonly BindableProperty InkProperty = ChartTokens.ColorProperty<D3CanvasChart<TData>>(nameof(Ink), ChartTokens.Ink);

    /// <summary>Muted colour (<c>--muted</c>).</summary>
    public static readonly BindableProperty MutedProperty = ChartTokens.ColorProperty<D3CanvasChart<TData>>(nameof(Muted), ChartTokens.Muted);

    /// <summary>Rule colour (<c>--rule</c>).</summary>
    public static readonly BindableProperty RuleProperty = ChartTokens.ColorProperty<D3CanvasChart<TData>>(nameof(Rule), ChartTokens.Rule);

    /// <summary>Accent colour (<c>--accent</c>).</summary>
    public static readonly BindableProperty AccentProperty = ChartTokens.ColorProperty<D3CanvasChart<TData>>(nameof(Accent), ChartTokens.Accent);

    /// <summary>Font family (<c>--font</c>).</summary>
    public static readonly BindableProperty FontFamilyProperty = ChartTokens.StringProperty<D3CanvasChart<TData>>(nameof(FontFamily), ChartTokens.Font);

    /// <summary>Chart title (space is reserved automatically).</summary>
    public static readonly BindableProperty TitleProperty = ChartLabelProperties.Title;
    /// <summary>Subtitle.</summary>
    public static readonly BindableProperty SubtitleProperty = ChartLabelProperties.Subtitle;
    /// <summary>X axis title.</summary>
    public static readonly BindableProperty XAxisTitleProperty = ChartLabelProperties.XAxisTitle;
    /// <summary>Y axis title (rotated).</summary>
    public static readonly BindableProperty YAxisTitleProperty = ChartLabelProperties.YAxisTitle;
    /// <summary>Whether the legend shows (when it has items).</summary>
    public static readonly BindableProperty ShowLegendProperty = ChartLabelProperties.ShowLegend;
    /// <summary>Legend position.</summary>
    public static readonly BindableProperty LegendPositionProperty = ChartLabelProperties.LegendPosition;
    /// <summary>Legend entries (used when <see cref="GetLegend"/> returns null).</summary>
    public static readonly BindableProperty LegendItemsProperty = ChartLabelProperties.LegendItems;
    /// <summary>Whether the chart draws data labels (charts read <see cref="ShowDataLabels"/>).</summary>
    public static readonly BindableProperty ShowDataLabelsProperty = ChartLabelProperties.ShowDataLabels;
    /// <summary>Whether axis gridlines show (default true).</summary>
    public static readonly BindableProperty ShowGridLinesProperty = ChartLabelProperties.ShowGridLines;
    /// <summary>Whether the crosshair snaps to data points (default true).</summary>
    public static readonly BindableProperty CrosshairSnapProperty = ChartLabelProperties.CrosshairSnap;

    private INotifyCollectionChanged? _observed;
    private RectF _plot;

    /// <summary>Creates the chart; unset token properties come from the parent tokens (the app theme).</summary>
    protected D3CanvasChart()
    {
        Axes = new ChartAxes(Redraw) { StyleProvider = () => AxisStyle.FromTokens(Tokens, Fonts) };
        ((ITooltipHost)this).TooltipPresenter.Decorator = Axes;
    }

    /// <summary>The chart's axes, radial axes, colour legend and series (declare them in <see cref="ConfigureAxes"/>).</summary>
    public ChartAxes Axes { get; }

    /// <summary>The registered series (<c>Series.Add(...)</c> in <see cref="ConfigureAxes"/>).</summary>
    public ChartSeriesCollection Series => Axes.Series;

    /// <inheritdoc cref="ShowGridLinesProperty"/>
    public bool ShowGridLines { get => (bool)GetValue(ShowGridLinesProperty); set => SetValue(ShowGridLinesProperty, value); }

    /// <inheritdoc cref="CrosshairSnapProperty"/>
    public bool CrosshairSnap { get => (bool)GetValue(CrosshairSnapProperty); set => SetValue(CrosshairSnapProperty, value); }

    /// <summary>Declares axes and series for <paramref name="data"/> (called before each layout).</summary>
    protected virtual void ConfigureAxes(TData data)
    {
    }

    /// <summary>The tooltip for an axis hover; the default is generated from the axes and series.</summary>
    protected virtual TooltipContent? ComposeTooltip(AxisHover hover)
    {
        ArgumentNullException.ThrowIfNull(hover);
        return hover.CreateDefaultContent();
    }

    /// <summary>Redraws after an axis scale change (zoom, pan).</summary>
    public void InvalidateAxes() => Redraw();

    /// <inheritdoc/>
    protected override TooltipHit? FindTooltip(PointF position)
    {
        if (Series.Count > 0)
        {
            Axes.CrosshairSnap = CrosshairSnap;
            var mode = TooltipMode == TooltipMode.Element ? TooltipMode.Nearest : TooltipMode;
            if (Axes.Resolve(position, mode, TooltipMaxDistance) is not { } hover) return null;
            return ComposeTooltip(hover) is { } content ? ChartAxes.HitFor(hover, content, TooltipPlacement) : null;
        }
        return base.FindTooltip(position);
    }

    /// <inheritdoc/>
    protected override void PaintOverlay(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (Tooltip.Current is null && !Axes.IsEmpty && Data is not null)
            Axes.PaintRanges(canvas, AxisStyle.FromTokens(Tokens, Fonts), CanvasText.MeasurerFor(canvas), []);
        base.PaintOverlay(canvas, bounds);
    }

    /// <summary>The data shown (bindable).</summary>
    public TData? Data { get => (TData?)GetValue(DataProperty); set => SetValue(DataProperty, value); }

    /// <inheritdoc cref="InkProperty"/>
    public Color? Ink { get => (Color?)GetValue(InkProperty); set => SetValue(InkProperty, value); }

    /// <inheritdoc cref="MutedProperty"/>
    public Color? Muted { get => (Color?)GetValue(MutedProperty); set => SetValue(MutedProperty, value); }

    /// <inheritdoc cref="RuleProperty"/>
    public Color? Rule { get => (Color?)GetValue(RuleProperty); set => SetValue(RuleProperty, value); }

    /// <inheritdoc cref="AccentProperty"/>
    public Color? Accent { get => (Color?)GetValue(AccentProperty); set => SetValue(AccentProperty, value); }

    /// <inheritdoc cref="FontFamilyProperty"/>
    public string? FontFamily { get => (string?)GetValue(FontFamilyProperty); set => SetValue(FontFamilyProperty, value); }

    /// <inheritdoc cref="TitleProperty"/>
    public string? Title { get => (string?)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    /// <inheritdoc cref="SubtitleProperty"/>
    public string? Subtitle { get => (string?)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    /// <inheritdoc cref="XAxisTitleProperty"/>
    public string? XAxisTitle { get => (string?)GetValue(XAxisTitleProperty); set => SetValue(XAxisTitleProperty, value); }
    /// <inheritdoc cref="YAxisTitleProperty"/>
    public string? YAxisTitle { get => (string?)GetValue(YAxisTitleProperty); set => SetValue(YAxisTitleProperty, value); }
    /// <inheritdoc cref="ShowLegendProperty"/>
    public bool ShowLegend { get => (bool)GetValue(ShowLegendProperty); set => SetValue(ShowLegendProperty, value); }
    /// <inheritdoc cref="LegendPositionProperty"/>
    public LegendPosition LegendPosition { get => (LegendPosition)GetValue(LegendPositionProperty); set => SetValue(LegendPositionProperty, value); }
    /// <inheritdoc cref="LegendItemsProperty"/>
    public IReadOnlyList<LegendItem>? LegendItems { get => (IReadOnlyList<LegendItem>?)GetValue(LegendItemsProperty); set => SetValue(LegendItemsProperty, value); }
    /// <inheritdoc cref="ShowDataLabelsProperty"/>
    public bool ShowDataLabels { get => (bool)GetValue(ShowDataLabelsProperty); set => SetValue(ShowDataLabelsProperty, value); }

    /// <summary>Title, subtitle, axis titles and legend.</summary>
    public ChartLabels ChartLabels { get; } = new();

    /// <summary>The plot area handed to <see cref="Draw(ICanvas, RectF, TData)"/>.</summary>
    public override RectF PlotBounds => _plot.Width > 0 || _plot.Height > 0 ? _plot : base.PlotBounds;

    /// <summary>The legend for <paramref name="data"/> (null: use <see cref="LegendItems"/>).</summary>
    protected virtual IEnumerable<LegendItem>? GetLegend(TData data) => null;

    /// <summary>A label painter for <paramref name="canvas"/> with the chart's font, ink and background halo.</summary>
    protected LabelPainter Labels(ICanvas canvas) =>
        new(canvas, w => ChartFont(w), Color(ChartTokens.Ink), TextMeasurer)
        {
            HaloColor = Tokens.GetColor(ChartTokens.Background) ?? Colors.White,
            OnDark = Tokens.GetColor(ChartTokens.OnDark) ?? Colors.White,
            OnLight = Tokens.GetColor(ChartTokens.OnLight) ?? LabelColors.Dark,
            LeaderColor = Tokens.GetColor(ChartTokens.LeaderLine) is { } leader ? leader.WithAlpha(leader.Alpha * 0.7f) : null,
        };

    /// <summary>The chart font: the <c>--font</c> token (<see cref="FontFamily"/> when set, else the app's
    /// <see cref="DesignTokens.Global"/> value; the system font when nobody sets it).</summary>
    public IFont ChartFont(int weight = 400) => Font(ChartLabelProperties.Family(Tokens), weight);

    /// <summary>Shows <paramref name="data"/> (redraws even when the same object is passed again).</summary>
    public void Show(TData data)
    {
        if (ReferenceEquals(Data, data) || EqualityComparer<TData>.Default.Equals(Data!, data)) Redraw();
        else Data = data;
    }

    /// <summary>Draws <paramref name="data"/> in <paramref name="bounds"/>.</summary>
    protected abstract void Draw(ICanvas canvas, RectF bounds, TData data);

    /// <summary>What to draw without data (default nothing).</summary>
    protected virtual void DrawEmpty(ICanvas canvas, RectF bounds)
    {
    }

    /// <summary>The accessibility description for <paramref name="data"/> (null leaves it unchanged).</summary>
    protected virtual string? Describe(TData data) => null;

    /// <inheritdoc/>
    protected sealed override void Draw(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        TooltipTargets.Clear();
        Series.Clear();
        Axes.Radial.Clear();
        var data = Data;
        if (data is not null) ConfigureAxes(data);
        var legend = data is null ? null : GetLegend(data);
        if (legend is null && LegendItems is null && Series.AutoLegend && Series.Count(s => s.ShowInLegend) >= 2) legend = Series.LegendItems();
        ChartLabelProperties.Apply(this, ChartLabels, legend);
        ChartAxisTitles.Move(ChartLabels, Axes);
        _plot = ChartLabels.IsEmpty ? bounds : ChartLabels.Arrange(bounds, TextMeasurer, w => ChartFont(w));
        Axes.ShowGridLines = ShowGridLines;
        Axes.CrosshairSnap = CrosshairSnap;
        bool axes = !Axes.IsEmpty && data is not null;
        if (axes)
        {
            var measurer = TextMeasurer;
            _plot = Axes.Arrange(_plot, bounds, (t, size, w) => measurer.Measure(t, ChartFont(w), size));
        }
        if (!ChartLabels.IsEmpty) ChartLabels.Draw(canvas, css => ChartLabelProperties.Resolve(Tokens, css), w => ChartFont(w));
        var style = axes ? AxisStyle.FromTokens(Tokens, Fonts) : null;
        if (style is not null) Axes.PaintBackground(canvas, style);
        if (data is not null) Draw(canvas, _plot, data);
        else DrawEmpty(canvas, _plot);
        if (style is not null) Axes.PaintForeground(canvas, style);
    }

    void IChartLabelsHost.OnChartLabelsChanged() => Redraw();

    private void OnDataChanged(object? newValue)
    {
        if (_observed is not null) _observed.CollectionChanged -= OnCollectionChanged;
        _observed = newValue as INotifyCollectionChanged;
        if (_observed is not null) _observed.CollectionChanged += OnCollectionChanged;
        if (newValue is TData d && Describe(d) is { } description) SemanticProperties.SetDescription(this, description);
        Tooltip.Hide();
        Redraw();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        Tooltip.Hide();
        Redraw();
    }
}
