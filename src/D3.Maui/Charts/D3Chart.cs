using System.Collections.Specialized;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// The typed chart host: a <see cref="D3View"/> fed with data. Subclass it, implement <see cref="Render"/> with
/// ordinary D3 code, and feed it with <see cref="Show"/> or by binding <see cref="Data"/>:
/// <code>
/// public sealed class SparkLine : D3Chart&lt;IReadOnlyList&lt;double&gt;&gt;
/// {
///     protected override void Render(Selection svg, IReadOnlyList&lt;double&gt; data, RectF bounds)
///     {
///         var x = D3.ScaleLinear().Domain([0, data.Count - 1]).Range([bounds.Left, bounds.Right]);
///         var y = D3.ScaleLinear().Domain([data.Min(), data.Max()]).Range([bounds.Bottom, bounds.Top]);
///         svg.SelectAll("path").Data([data]).Join("path")
///            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2)
///            .Attr("d", D3.Line&lt;double&gt;((d, i) => x.Invoke(i), d => y.Invoke(d)).Invoke(data));
///     }
/// }
/// sparkLine.Show(values);                                        // or {Binding Values} on DataProperty
/// sparkLine.SetDynamicResource(SparkLine.AccentProperty, "Color.accent");   // theme tokens
/// </code>
/// <list type="bullet">
/// <item>Setting <see cref="Data"/> (or <see cref="Show"/>, which also refreshes when the same object is passed again)
/// re-renders once on the next dispatcher turn; an <see cref="INotifyCollectionChanged"/> value (e.g.
/// <c>ObservableCollection</c>) re-renders on every collection change, coalesced the same way.</item>
/// <item>Resizing re-renders with the new bounds. Null data renders <see cref="RenderEmpty"/>.</item>
/// <item>Token properties (<see cref="Ink"/>, <see cref="Muted"/>, <see cref="Rule"/>, <see cref="Accent"/>,
/// <see cref="FontFamily"/>) are null by default, meaning "use the app theme's token" (<see cref="DesignTokens.Global"/>);
/// setting one overrides that token for this chart. Changes only repaint: write <c>var(--ink)</c> etc. in the scene and a theme switch costs one
/// redraw, no re-render. <c>currentColor</c> is <c>--ink</c>, so d3-axis follows the theme.</item>
/// <item><see cref="UpdateDuration"/> &gt; 0 makes <see cref="Animated"/> true for updates after the first render
/// (unless <see cref="D3Maui.ReduceMotion"/>): use it to choose between <c>selection.Transition()</c> and
/// immediate attributes.</item>
/// <item><see cref="Describe"/> supplies the accessibility description (SemanticProperties.Description).</item>
/// </list>
/// </summary>
/// <typeparam name="TData">The data the chart shows.</typeparam>
public abstract class D3Chart<TData> : D3View, ITokenHost, IChartLabelsHost
{
    /// <summary>The data shown.</summary>
    public static readonly BindableProperty DataProperty = BindableProperty.Create(nameof(Data), typeof(TData), typeof(D3Chart<TData>), default(TData),
        propertyChanged: static (b, o, n) => ((D3Chart<TData>)b).OnDataChanged(o, n));

    /// <summary>Ink colour (<c>--ink</c>, also <c>currentColor</c>).</summary>
    public static readonly BindableProperty InkProperty = ChartTokens.ColorProperty<D3Chart<TData>>(nameof(Ink), ChartTokens.Ink);

    /// <summary>Muted colour (<c>--muted</c>).</summary>
    public static readonly BindableProperty MutedProperty = ChartTokens.ColorProperty<D3Chart<TData>>(nameof(Muted), ChartTokens.Muted);

    /// <summary>Rule colour (<c>--rule</c>).</summary>
    public static readonly BindableProperty RuleProperty = ChartTokens.ColorProperty<D3Chart<TData>>(nameof(Rule), ChartTokens.Rule);

    /// <summary>Accent colour (<c>--accent</c>).</summary>
    public static readonly BindableProperty AccentProperty = ChartTokens.ColorProperty<D3Chart<TData>>(nameof(Accent), ChartTokens.Accent);

    /// <summary>Font family (<c>--font</c>, the scene's default family; see <see cref="SvgFontRegistry"/>).</summary>
    public static readonly BindableProperty FontFamilyProperty = ChartTokens.StringProperty<D3Chart<TData>>(nameof(FontFamily), ChartTokens.Font);

    /// <summary>Duration of animated updates in ms (0 = none, the default).</summary>
    public static readonly BindableProperty UpdateDurationProperty = BindableProperty.Create(nameof(UpdateDuration), typeof(double), typeof(D3Chart<TData>), 0.0);

    /// <summary>Chart title (drawn above the plot; space is reserved automatically).</summary>
    public static readonly BindableProperty TitleProperty = ChartLabelProperties.Title;
    /// <summary>Subtitle (under the title, muted).</summary>
    public static readonly BindableProperty SubtitleProperty = ChartLabelProperties.Subtitle;
    /// <summary>X axis title (under the plot).</summary>
    public static readonly BindableProperty XAxisTitleProperty = ChartLabelProperties.XAxisTitle;
    /// <summary>Y axis title (left of the plot, rotated).</summary>
    public static readonly BindableProperty YAxisTitleProperty = ChartLabelProperties.YAxisTitle;
    /// <summary>Whether the legend shows (default true; it shows only when there are items).</summary>
    public static readonly BindableProperty ShowLegendProperty = ChartLabelProperties.ShowLegend;
    /// <summary>Legend position (default top).</summary>
    public static readonly BindableProperty LegendPositionProperty = ChartLabelProperties.LegendPosition;
    /// <summary>Legend entries (used when <see cref="GetLegend"/> returns null).</summary>
    public static readonly BindableProperty LegendItemsProperty = ChartLabelProperties.LegendItems;
    /// <summary>Whether the chart draws data labels (charts read <see cref="ShowDataLabels"/>; default true).</summary>
    public static readonly BindableProperty ShowDataLabelsProperty = ChartLabelProperties.ShowDataLabels;
    /// <summary>Whether axis gridlines show (default true).</summary>
    public static readonly BindableProperty ShowGridLinesProperty = ChartLabelProperties.ShowGridLines;
    /// <summary>Whether the crosshair snaps to data points (default true) or follows the pointer freely.</summary>
    public static readonly BindableProperty CrosshairSnapProperty = ChartLabelProperties.CrosshairSnap;

    private INotifyCollectionChanged? _observed;
    private RectF _plot;
    private bool _renderPending;
    private bool _rendered;

    /// <summary>Creates the chart; unset token properties come from the parent tokens (the app theme).</summary>
    protected D3Chart()
    {
        Renderer.Styles.DefaultColor = "var(--" + ChartTokens.Ink + ", black)";
        Renderer.Styles.DefaultFontFamily = "var(--" + ChartTokens.Font + ", sans-serif)";
        Axes = new ChartAxes(RequestRedraw) { StyleProvider = () => AxisStyle.FromTokens(Tokens, Renderer.Fonts), Obstacles = Obstacles };
        ((ITooltipHost)this).TooltipPresenter.Decorator = Axes;
    }

    /// <summary>What a tooltip panel prefers not to cover: the chart's text (data labels, centre totals) and, for an
    /// element hover, the hovered mark's neighbours (the other slices, cells, ribbons).</summary>
    private (List<RectF> Text, List<RectF> Marks) Obstacles(TooltipHit hit)
    {
        var text = new List<RectF>();
        var marks = new List<RectF>();
        using var _ = DomDocument.UseGlobal(Document);
        void Add(List<RectF> list, DomElement e)
        {
            var r = Renderer.Layout.GetBoundingClientRect(e);
            if (r.Width > 0 && r.Height > 0) list.Add(new RectF((float)r.X, (float)r.Y, (float)r.Width, (float)r.Height));
        }
        foreach (var t in SvgElement.GetElementsByTagName("text"))
            if (t.GetAttribute("display") != "none") Add(text, t);
        var custom = TooltipObstacles(hit);
        if (custom is not null) marks.AddRange(custom);
        else if (hit.Element?.ParentElement is { } parent)
            foreach (var c in parent.Children)
                if (!ReferenceEquals(c, hit.Element)) Add(marks, c);
        return (text, marks);
    }

    /// <summary>Areas a tooltip panel should prefer not to cover for <paramref name="hit"/>, in view coordinates;
    /// null (the default) uses the bounding boxes of the hovered element's siblings. Override when those boxes are a
    /// poor fit (a ring of arcs: tile it into small boxes).</summary>
    protected virtual IEnumerable<RectF>? TooltipObstacles(TooltipHit hit) => null;

    /// <summary>The chart's axes, radial axes, colour legend and series. Declare them in <see cref="ConfigureAxes"/>;
    /// the host reserves their margins, hands <see cref="Render"/> the remaining plot with every scale ranged to it,
    /// draws gridlines and axes, and drives the crosshair and default tooltip from them.</summary>
    public ChartAxes Axes { get; }

    /// <summary>The registered series (<c>Series.Add(name, color, data, x, y)</c> in <see cref="ConfigureAxes"/>): they
    /// feed nearest-point hover, the crosshair snap, the default tooltip rows and the legend.</summary>
    public ChartSeriesCollection Series => Axes.Series;

    /// <inheritdoc cref="ShowGridLinesProperty"/>
    public bool ShowGridLines { get => (bool)GetValue(ShowGridLinesProperty); set => SetValue(ShowGridLinesProperty, value); }

    /// <inheritdoc cref="CrosshairSnapProperty"/>
    public bool CrosshairSnap { get => (bool)GetValue(CrosshairSnapProperty); set => SetValue(CrosshairSnapProperty, value); }

    /// <summary>Declares the axes (<c>Axes.X = ChartAxis.Bottom(scale)</c>…), set their domains, and registers the
    /// series for <paramref name="data"/>. Called before each layout; series and radial axes were cleared.</summary>
    protected virtual void ConfigureAxes(TData data)
    {
    }

    /// <summary>The tooltip for an axis hover (series charts); the default is generated from the axes and series
    /// (<see cref="AxisHover.CreateDefaultContent"/>). Add rows or return null for none.</summary>
    protected virtual TooltipContent? ComposeTooltip(AxisHover hover)
    {
        ArgumentNullException.ThrowIfNull(hover);
        return hover.CreateDefaultContent();
    }

    /// <summary>Repaints the axes after a scale change (zoom, pan, <see cref="ChartAxis.Zoom"/>); re-renders when the
    /// new tick labels no longer fit the reserved margins.</summary>
    public void InvalidateAxes()
    {
        if (!Axes.Relayout()) Refresh();
        RequestRedraw();
    }

    /// <inheritdoc/>
    protected override TooltipHit? FindTooltip(PointF position)
    {
        if (Series.Count > 0 && TooltipMode != TooltipMode.Element)
        {
            Axes.CrosshairSnap = CrosshairSnap;
            if (Axes.Resolve(position, TooltipMode, TooltipMaxDistance) is not { } hover) return null;
            return ComposeTooltip(hover) is { } content ? ChartAxes.HitFor(hover, content, TooltipPlacement) : null;
        }
        return base.FindTooltip(position);
    }

    /// <summary>Measures <paramref name="text"/> in the chart font (for margins a chart reserves for its own labels,
    /// e.g. <see cref="ChartAxes.PlotPadding"/>).</summary>
    protected SizeF MeasureText(string text, float fontSize, int weight = 400) => Measure()(text, fontSize, weight);

    private AxisTextMeasure Measure()
    {
        string family = ChartLabelProperties.Family(Tokens);
        var fonts = Renderer.Fonts;
        var measurer = Renderer.TextMeasurer;
        return (text, size, weight) => measurer.Measure(text, fonts.Resolve(family, weight, false), size);
    }

    /// <summary>The data shown (bindable). Null shows <see cref="RenderEmpty"/>.</summary>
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

    /// <inheritdoc cref="UpdateDurationProperty"/>
    public double UpdateDuration { get => (double)GetValue(UpdateDurationProperty); set => SetValue(UpdateDurationProperty, value); }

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

    /// <summary>Title, subtitle, axis titles and legend (font sizes, gap; arranged before each render).</summary>
    public ChartLabels ChartLabels { get; } = new();

    /// <summary>The plot area handed to <see cref="Render"/>: the view minus the space taken by
    /// <see cref="ChartLabels"/>.</summary>
    public override RectF PlotBounds => _plot.Width > 0 || _plot.Height > 0 ? _plot : Viewport;

    /// <summary>The legend for <paramref name="data"/> (null: use <see cref="LegendItems"/>).</summary>
    protected virtual IEnumerable<LegendItem>? GetLegend(TData data) => null;

    /// <summary>True while rendering an update that should animate (not the first render, duration &gt; 0, motion allowed).</summary>
    protected bool Animated { get; private set; }

    /// <summary>True during the first render with data.</summary>
    protected bool IsFirstRender => !_rendered;

    /// <summary>Raised after each render.</summary>
    public event EventHandler? Rendered;

    /// <summary>Shows <paramref name="data"/> (re-renders even when the same object is passed again, e.g. after
    /// mutating a list in place).</summary>
    public void Show(TData data)
    {
        if (ReferenceEquals(Data, data) || EqualityComparer<TData>.Default.Equals(Data!, data)) Refresh();
        else Data = data;
    }

    /// <summary>Schedules a re-render with the current data (coalesced to one per dispatcher turn).</summary>
    public void Refresh()
    {
        if (_renderPending) return;
        if (Dispatcher is not { } d || !DeferRedraws)
        {
            RenderNow();
            return;
        }
        _renderPending = true;
        if (!d.Dispatch(RenderNow)) RenderNow();
    }

    /// <summary>Renders immediately (normally renders are coalesced; use this when you need the tree updated now).</summary>
    public void RenderNow()
    {
        _renderPending = false;
        Rerender();
    }

    /// <summary>Draws <paramref name="data"/> into <paramref name="svg"/> (the root, sized to <paramref name="bounds"/>).
    /// Use data joins so updates reuse elements.</summary>
    protected abstract void Render(Selection svg, TData data, RectF bounds);

    /// <summary>What to show without data; the default removes everything.</summary>
    protected virtual void RenderEmpty(Selection svg, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(svg);
        svg.SelectAll("*").Remove();
    }

    /// <summary>The accessibility description for <paramref name="data"/> (null leaves it unchanged).</summary>
    protected virtual string? Describe(TData data) => null;

    /// <inheritdoc/>
    protected sealed override void OnRender(Selection svg, RectF bounds)
    {
        var data = Data;
        Tooltip.Hide();
        TooltipTargets.Clear();
        Series.Clear();
        Axes.Radial.Clear();
        bool animated = data is not null && _rendered && UpdateDuration > 0 && !D3Maui.ReduceMotion;
        if (data is not null) ConfigureAxes(data);
        var legend = data is null ? null : GetLegend(data);
        if (legend is null && LegendItems is null && Series.AutoLegend && Series.Count(s => s.ShowInLegend) >= 2) legend = Series.LegendItems();
        ChartLabelProperties.Apply(this, ChartLabels, legend);
        ChartAxisTitles.Move(ChartLabels, Axes);
        var view = bounds;
        if (ChartLabels.IsEmpty)
        {
            _plot = bounds;
        }
        else
        {
            string family = ChartLabelProperties.Family(Tokens);
            var fonts = Renderer.Fonts;
            _plot = ChartLabels.Arrange(bounds, Renderer.TextMeasurer, w => fonts.Resolve(family, w, false));
        }
        Axes.ShowGridLines = ShowGridLines;
        Axes.CrosshairSnap = CrosshairSnap;
        if (!Axes.IsEmpty && data is not null) _plot = Axes.Arrange(_plot, view, Measure(), animated ? UpdateDuration : 0);
        bounds = _plot;
        if (data is null)
        {
            Animated = false;
            RenderEmpty(svg, bounds);
        }
        else
        {
            Animated = animated;
            Render(svg, data, bounds);
            _rendered = true;
            if (Describe(data) is { } description) SemanticProperties.SetDescription(this, description);
        }
        Animated = false;
        Rendered?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc/>
    protected override void PaintBackground(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (!ChartLabels.IsEmpty)
        {
            string family = ChartLabelProperties.Family(Tokens);
            var fonts = Renderer.Fonts;
            ChartLabels.Draw(canvas, css => ChartLabelProperties.Resolve(Tokens, css), w => fonts.Resolve(family, w, false));
        }
        if (!Axes.IsEmpty && Data is not null) Axes.PaintBackground(canvas, AxisStyle.FromTokens(Tokens, Renderer.Fonts));
    }

    /// <inheritdoc/>
    protected override void PaintForeground(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (!Axes.IsEmpty && Data is not null) Axes.PaintForeground(canvas, AxisStyle.FromTokens(Tokens, Renderer.Fonts));
    }

    /// <inheritdoc/>
    protected override void PaintOverlay(ICanvas canvas, RectF bounds)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        if (Tooltip.Current is null && !Axes.IsEmpty && Data is not null)
            Axes.PaintRanges(canvas, AxisStyle.FromTokens(Tokens, Renderer.Fonts), CanvasText.MeasurerFor(canvas), []);
        base.PaintOverlay(canvas, bounds);
    }

    void IChartLabelsHost.OnChartLabelsChanged() => Refresh();

    private void OnDataChanged(object? oldValue, object? newValue)
    {
        _ = oldValue;
        if (_observed is not null) _observed.CollectionChanged -= OnCollectionChanged;
        _observed = newValue as INotifyCollectionChanged;
        if (_observed is not null) _observed.CollectionChanged += OnCollectionChanged;
        Refresh();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Refresh();
}
