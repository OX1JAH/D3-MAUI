# D3-MAUI

A full C# port of [D3 7.9.2](https://d3js.org) for .NET 10, plus a .NET MAUI layer that draws D3 output natively.

Version <!--version-->1.00<!--/version--> · pre-release: Mac Catalyst and iOS; Android and Windows are not built yet; no NuGet package yet.
Website, guides and API reference: **https://ox1jah.github.io/D3-MAUI/**

<p align="center"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/forecast-line.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/forecast-line-900x520-dark-hover.png"><img src="site/assets/charts/forecast-line-900x520-light-hover.png" alt="Balance forecast drawn by D3-MAUI: a line with a forecast band, a crosshair with value badges on both axes and a tooltip" width="860"></picture></a></p>

- **`src/D3`** (`D3.csproj`, namespace `D3Net`): every D3 module (array, scale, shape, axis, selection,
  transition, zoom, brush, drag, force, hierarchy, geo, chord, contour, delaunay, color, interpolate, format,
  time, …) behind one static entry point, `D3`. Pure `net10.0`, no MAUI dependency. Browser-dependent modules run
  on a small C# element tree (`src/D3/Dom`).
- **`src/D3.Maui`** (`D3.Maui.csproj`, namespace `D3Net.Maui`): the MAUI layer. It paints the element tree on a
  MAUI `ICanvas` (SVG rendering), handles layout and hit testing, turns MAUI touch, mouse, wheel and pinch input into
  DOM events, and drives d3-timer from the display. Chart hosts (`D3Chart<TData>`, `D3CanvasChart<TData>`) wrap this
  into a Show/Data pattern.
- **`samples/D3.Gallery`**: a runnable MAUI app (Mac Catalyst, iOS) with finance-style charts and core D3 demos.
- **`tests/`**: `D3.Tests` (the port's tests: upstream test suites plus node-exact comparisons) and
  `D3.Maui.Tests` (renderer, input, timer and chart-host tests, plus headless PNG renders).
- **Website** (https://ox1jah.github.io/D3-MAUI/): getting started, the chart hosts, a cookbook page per gallery chart with its full source,
  topic guides and the API reference. Its generator is `tools/site/`.

## Charts

Every image is drawn by the library on the Apple canvas (light or dark, following your GitHub theme). Each links to its cookbook page with the full source. All of them: https://ox1jah.github.io/D3-MAUI/charts.html

<table>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/forecast-line.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/forecast-line-900x520-dark-hover.png"><img src="site/assets/charts/forecast-line-900x520-light-hover.png" alt="Balance forecast chart drawn by D3-MAUI" width="270"></picture><br><sub>Balance forecast</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/forecast-line-canvas.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/forecast-line-canvas-900x520-dark-hover.png"><img src="site/assets/charts/forecast-line-canvas-900x520-light-hover.png" alt="Balance forecast (canvas) chart drawn by D3-MAUI" width="270"></picture><br><sub>Balance forecast (canvas)</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/pair-bars.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/pair-bars-900x520-dark-hover.png"><img src="site/assets/charts/pair-bars-900x520-light-hover.png" alt="Money in / out chart drawn by D3-MAUI" width="270"></picture><br><sub>Money in / out</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/share-bars.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/share-bars-900x520-dark-hover.png"><img src="site/assets/charts/share-bars-900x520-light-hover.png" alt="Spending share chart drawn by D3-MAUI" width="270"></picture><br><sub>Spending share</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/burndown.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/burndown-900x520-dark-hover.png"><img src="site/assets/charts/burndown-900x520-light-hover.png" alt="Debt burndown chart drawn by D3-MAUI" width="270"></picture><br><sub>Debt burndown</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/score-radial.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/score-radial-900x520-dark-hover.png"><img src="site/assets/charts/score-radial-900x520-light-hover.png" alt="Score gauge chart drawn by D3-MAUI" width="270"></picture><br><sub>Score gauge</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/line-update.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/line-update-900x520-dark-hover.png"><img src="site/assets/charts/line-update-900x520-light-hover.png" alt="Line with animated update chart drawn by D3-MAUI" width="270"></picture><br><sub>Line with animated update</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/stacked-area.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/stacked-area-900x520-dark-hover.png"><img src="site/assets/charts/stacked-area-900x520-light-hover.png" alt="Stacked area chart drawn by D3-MAUI" width="270"></picture><br><sub>Stacked area</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/donut.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/donut-900x520-dark-hover.png"><img src="site/assets/charts/donut-900x520-light-hover.png" alt="Donut with labels chart drawn by D3-MAUI" width="270"></picture><br><sub>Donut with labels</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/bar-axes.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/bar-axes-900x520-dark-hover.png"><img src="site/assets/charts/bar-axes-900x520-light-hover.png" alt="Bar chart chart drawn by D3-MAUI" width="270"></picture><br><sub>Bar chart</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/scatter-zoom.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/scatter-zoom-900x520-dark-hover.png"><img src="site/assets/charts/scatter-zoom-900x520-light-hover.png" alt="Zoomable scatter chart drawn by D3-MAUI" width="270"></picture><br><sub>Zoomable scatter</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/brush.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/brush-900x520-dark-hover.png"><img src="site/assets/charts/brush-900x520-light-hover.png" alt="Brushable series chart drawn by D3-MAUI" width="270"></picture><br><sub>Brushable series</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/force-graph.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/force-graph-900x520-dark-hover.png"><img src="site/assets/charts/force-graph-900x520-light-hover.png" alt="Force-directed graph chart drawn by D3-MAUI" width="270"></picture><br><sub>Force-directed graph</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/treemap.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/treemap-900x520-dark-hover.png"><img src="site/assets/charts/treemap-900x520-light-hover.png" alt="Treemap chart drawn by D3-MAUI" width="270"></picture><br><sub>Treemap</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/chord.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/chord-900x520-dark-hover.png"><img src="site/assets/charts/chord-900x520-light-hover.png" alt="Chord diagram chart drawn by D3-MAUI" width="270"></picture><br><sub>Chord diagram</sub></a></td></tr>
<tr><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/us-map.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/us-map-900x520-dark-hover.png"><img src="site/assets/charts/us-map-900x520-light-hover.png" alt="US states map chart drawn by D3-MAUI" width="270"></picture><br><sub>US states map</sub></a></td><td align="center" valign="top"><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/color-swatches.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/color-swatches-900x520-dark-hover.png"><img src="site/assets/charts/color-swatches-900x520-light-hover.png" alt="Colour scales chart drawn by D3-MAUI" width="270"></picture><br><sub>Colour scales</sub></a></td></tr>
</table>

Phone size (390×300) and with a tooltip:

<p><a href="https://ox1jah.github.io/D3-MAUI/guides/charts/stacked-area.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/stacked-area-390x300-dark-hover.png"><img src="site/assets/charts/stacked-area-390x300-light-hover.png" alt="Stacked area chart at phone size with a docked tooltip" width="300"></picture></a> <a href="https://ox1jah.github.io/D3-MAUI/guides/charts/pair-bars.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/charts/pair-bars-900x520-dark-hover.png"><img src="site/assets/charts/pair-bars-900x520-light-hover.png" alt="Paired bars with the hovered month highlighted, axis badges and a tooltip" width="520"></picture></a></p>

## Layout

```
D3.sln               all projects (src / tests / samples folders)
D3.Core.slnf         library + tests only (no app): fast build/test
global.json          pins the .NET 10 SDK (10.0.401, latestPatch)
src/D3/              the D3 port (net10.0)
src/D3.Maui/         the MAUI layer (net10.0; net10.0-ios; net10.0-maccatalyst; Android/Windows when available)
tests/D3.Tests/      port tests (xUnit)
tests/D3.Maui.Tests/ MAUI-layer tests (xUnit, headless, net10.0)
samples/D3.Gallery/  gallery app
site/                the website (GitHub Pages); built by tools/site/build.py
upstream/, d3-main/  read-only JavaScript references
```

## Build and test

You need the .NET 10 SDK and the `maui-maccatalyst` + `ios` workloads (Xcode for the Apple targets).

```sh
dotnet build D3.sln                                   # everything, including the gallery
dotnet test  D3.sln                                   # all tests
dotnet test  D3.Core.slnf -p:D3MauiHeadless=true      # fast: library + tests, D3.Maui built for net10.0 only
dotnet build samples/D3.Gallery/D3.Gallery.csproj -f net10.0-maccatalyst
dotnet build samples/D3.Gallery/D3.Gallery.csproj -t:Run -f net10.0-maccatalyst   # run the gallery on the Mac
```

`D3.Maui.Tests` also renders every gallery chart and a few reference SVGs (made by real d3 in node) to PNG files in
`.work/Maui/renders/`, using Microsoft.Maui.Graphics.Skia. Those are Skia renders and do not prove what the
platform draws. The chart images in this README and on the website are drawn by the real Apple canvas: the gallery's
snapshot mode (`samples/D3.Gallery/SnapshotMode.cs`) renders every chart off-screen, with no window.

**Rider**: open `D3.sln` (or `D3.Core.slnf` for a lighter session). Select the `D3.Gallery` run configuration with
the Mac Catalyst target to launch the app. Tests run from the Unit Tests window.

## Using it from a MAUI app

Reference the two projects. Paths are relative to the consuming `.csproj`. Using a property keeps the location
in one place:

```xml
<PropertyGroup>
  <D3MauiRoot>$(MSBuildThisFileDirectory)../../D3-MAUI/</D3MauiRoot>  <!-- adjust to where you cloned it -->
</PropertyGroup>
<ItemGroup>
  <ProjectReference Include="$(D3MauiRoot)src/D3.Maui/D3.Maui.csproj" />
  <!-- D3.Maui references src/D3/D3.csproj, so D3 comes along; reference it directly if you prefer. -->
</ItemGroup>
```

D3.Maui targets the usual MAUI TFMs (`net10.0-ios`, `net10.0-maccatalyst`, plus Android/Windows when those
workloads exist), uses Microsoft.Maui.Controls 10.0.20, and compiles cleanly under
`TreatWarningsAsErrors` / `latest-recommended` analysis settings. Then initialize it once in `MauiProgram`:

```csharp
builder.UseMauiApp<App>().UseD3();   // installs the MAUI timer host (transitions, force, zoom animations, input timeouts)
```

(`D3Maui.Initialize(dispatcher)` does the same thing without the builder. A `D3View` also initializes on first use.)

`D3Net.Color` and `Microsoft.Maui.Graphics.Color` share a name. In files that import both namespaces, add
`using Color = Microsoft.Maui.Graphics.Color;`.

## Quick start: a data-fed chart

```csharp
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

// A chart is a view: subclass D3Chart<TData> and draw with ordinary D3 code.
public sealed class SpendChart : D3Chart<IReadOnlyList<double>>
{
    public SpendChart() => UpdateDuration = 300;                 // animate data updates

    protected override void Render(Selection svg, IReadOnlyList<double> data, RectF bounds)
    {
        var x = D3.ScaleLinear().Domain([0, data.Count - 1]).Range([bounds.Left + 4, bounds.Right - 4]);
        var y = D3.ScaleLinear().Domain([0, data.Max()]).Nice().Range([bounds.Bottom - 4, bounds.Top + 4]);
        var line = D3.Line<double>((d, i, _) => x.Invoke(i), (d, _, _) => y.Invoke(d));

        var path = svg.SelectAll("path").Data([data]).Join("path")
            .Attr("fill", "none").Attr("stroke", "var(--accent)").Attr("stroke-width", 2);
        if (Animated) path.Transition().Duration(UpdateDuration).Attr("d", line.Invoke(data));
        else path.Attr("d", line.Invoke(data));
    }

    protected override string? Describe(IReadOnlyList<double> data) => $"Spending, {data.Count} days";
}

// Feed it: Show(...) from code, or bind Data like any other property.
var chart = new SpendChart { HeightRequest = 160 };
chart.Show([12, 30, 18, 44, 27]);
chart.SetBinding(SpendChart.DataProperty, nameof(ViewModel.Spending));     // ObservableCollection works too
chart.SetDynamicResource(SpendChart.AccentProperty, "AccentColor");         // theme tokens: repaint only
```

For static charts that do not need an element tree, `D3CanvasChart<TData>` has the same data API and an
overridable `Draw(ICanvas canvas, RectF bounds, TData data)` where D3 generators draw straight to the canvas
(`line.ToPathF(data)`, `canvas.DrawPath(...)`).

## Axes

Charts declare their axes; the host lays them out. `ConfigureAxes(data)` runs before each layout. In it, set
`Axes.X` / `Axes.Y` (and `Axes.X2` / `Axes.Y2` for secondary axes) to a `ChartAxis` over any ported d3 scale:
linear, log, pow/sqrt, symlog, time/utc, band or point. Register the series there too. The host then:
- measures the tick labels and titles and reserves the margins;
- nices the domains and ranges every scale to the plot, in view coordinates;
- calls `Render` / `Draw` with that plot;
- draws gridlines under the marks and the axes over them.

Ticks, minor ticks and gridlines always come from the scale (`scale.ticks`, `scale.tickFormat`); nothing is
hand-typed. Labels that would collide are thinned (or rotated -45° when that keeps more of them). Time axes get a
second label level (month above year, day above month). Axis changes animate with d3-axis enter/update/exit
semantics. `axis.Zoom(transform)` + `InvalidateAxes()` follows d3-zoom.

```csharp
public sealed class BalanceChart : D3Chart<IReadOnlyList<Day>>
{
    public BalanceChart() => TooltipMode = TooltipMode.NearestX;

    protected override void ConfigureAxes(IReadOnlyList<Day> data)
    {
        Axes.X = ChartAxis.Bottom(D3.ScaleTime().Domain([data[0].Date, data[^1].Date]))
            .WithFormat(null, "%a, %b %-d, %Y");                       // tick format from the scale; value format for badges
        Axes.Y = ChartAxis.Left(D3.ScaleLinear().Domain([0, data.Max(d => d.Value)]))
            .WithTitle("Balance").WithUnit("USD").WithFormat("$~s", "$,.0f").WithMinorTicks(1);
        Axes.X.PlotLines.Add(new AxisPlotLine(DateTime.Today, "Today"));
        Series.Add("Balance", "var(--accent)", data, d => d.Date, d => d.Value);   // feeds hover, tooltip and legend
    }

    protected override void Render(Selection svg, IReadOnlyList<Day> data, RectF plot)
    {
        var x = Axes.X!.ScaleAs<ScaleTime<double, double>>();       // already ranged to the plot
        var y = Axes.Y!.ScaleAs<ScaleLinear<double, double>>();
        svg.SelectAll("path").Data([data]).Join("path").Attr("fill", "none").Attr("stroke", "var(--accent)")
            .Attr("d", D3.Line<Day>(d => x.Invoke(d.Date), d => y.Invoke(d.Value)).Invoke(data));
    }
}
```

Each `ChartAxis` has:
- `Title`, `Unit`, `Format` / `Formatter`, `ValueFormat`;
- `TickCount`, `TickValues`, `TickInterval`, `MinorTicks`;
- `TickSize`, `TickPadding`, `ShowDomainLine`, `ShowGridLines`, `ShowMinorGridLines`;
- `Nice`, `Reversed`, `AllowRotation`, `MultiLevelLabels`;
- `PlotLines`, `PlotBands`, and `Range` (a highlighted range with badges, e.g. a brush).

There are two more scale displays. `RadialAxis` is for gauges, donut percent rings and chord groups.
`ColorScaleLegend` is a continuous or stepped colour ramp with ticks from its scale; the host reserves its space.
Both work on `D3Chart` and `D3CanvasChart`.

## Crosshair & tooltips

With series registered, hover is axis-aware:
- the crosshair (`TooltipCrosshair`: None, Vertical, Horizontal, Both; Auto means Both) snaps to data (or
  follows the pointer with `CrosshairSnap = false`);
- a badge on each axis reads the exact value there, with the axis format and unit;
- category axes highlight the hovered band;
- badges stay on their axis and never overlap.

The default tooltip is generated from the axes. The header is the x title and value ("Month: May"). Each row is
the series swatch, name and value with the y format and unit, in visual order. Set `Series.TotalLabel` to add a
total row and `Series.ShowPercent` to add shares. Override `ComposeTooltip(hover)` to add rows. The panel is
placed:
- beside the hovered marks, never over them, the badges or the axes;
- on the side with more room, following the pointer;
- inside the view, preferring spots that cover the fewest other marks.

`TooltipContent.MarkOn(scale, value[, to])` marks a value or range on a `ChartAxis`, `RadialAxis` or
`ColorScaleLegend` (the gauge score, a donut slice's span, a state's value on the map legend).

```csharp
protected override TooltipContent? ComposeTooltip(AxisHover hover)
{
    var c = hover.CreateDefaultContent();          // "Day: Mon, May 4, 2026" + one row per series
    if (hover.Points.FirstOrDefault()?.Datum is Day d) c.Row("Change", D3.Format("+$,.0f").Invoke(d.Change));
    return c;
}
```

Hovering repaints only the overlay. Tooltips are suppressed while d3-drag, d3-zoom or d3-brush is handling a
gesture, and badges follow zoomed axes.

## Tooltips

Every view has a tooltip: hover on Mac Catalyst, tap or drag a finger on iOS. It is drawn on the canvas as an
overlay, so moving the pointer repaints only the overlay. Attach content to marks with `selection.Tooltip(...)`
(element mode), or register points for nearest-point lookup (`TooltipMode.Nearest` / `NearestX`, using d3-quadtree
and d3.bisector). Values are formatted with d3-format and d3-time-format.

```csharp
// Element mode: one tooltip per bar (the view walks up from the element under the pointer).
svg.SelectAll("rect").Data(rows).Join("rect")
    .Attr("x", (Row r) => x.Invoke(r.Name) ?? 0).Attr("y", (Row r) => y.Invoke(r.Value))
    .Tooltip((Row r) => TooltipContent.Create(r.Name, r)
        .Row("Amount", r.Value, "$,.0f", "var(--accent)")   // label, value, d3-format, swatch
        .Row("Share", r.Value / total, ".1%"));

// Nearest-x mode (line charts): a vertical rule, a marker and the nearest point's values.
TooltipMode = TooltipMode.NearestX;
TooltipTargets.AddRange(points, p => bounds.X + x.Invoke(p.Date), p => bounds.Y + y.Invoke(p.Value),
    p => TooltipContent.Create(D3.TimeFormat("%b %-d").Invoke(p.Date), p).Row("Balance", p.Value, "$,.0f"));

// Optional: IsTooltipEnabled, TooltipPlacement, TooltipCrosshair, TooltipBackground/Ink/Border, HoverClass,
// TooltipShown/TooltipHidden/HoveredChanged, or override FindTooltip / GetTooltip / DrawTooltip.
```

Tooltips hide when the pointer leaves, on a tap elsewhere, when the data changes, and a moment after a touch ends.
They are suppressed while d3-drag, d3-zoom or d3-brush is handling a gesture, and they are looked up again after
a zoom.

## Labels

Data labels are data-joined `text` elements. They are placed from each mark's geometry, kept inside the view,
and collisions are resolved (`LabelCollision.Hide` or `Nudge`). Labels inside a mark use `contrast-color(fill)`.
Chart hosts add chrome that reserves its own margins: `Title`, `Subtitle`, `XAxisTitle`, `YAxisTitle`, a legend,
and `ShowDataLabels`.

```csharp
public BarsChart() { Title = "Spending"; XAxisTitle = "Month"; YAxisTitle = "USD"; }

protected override void Render(Selection svg, IReadOnlyList<Row> data, RectF bounds)   // bounds = plot rect
{
    var bars = svg.SelectAll("rect").Data(data).Join("rect") /* … x, y, width, height inside bounds … */;
    if (ShowDataLabels)
        bars.Labels((Row r) => D3.Format("$~s").Invoke(r.Value), LabelPosition.Inside,   // falls back to Outside
            options: new LabelOptions { Collision = LabelCollision.Hide }, priority: r => r.Value);
}

// Also: PointLabels, EndLabels (series ends), ArcLabels (centroid or outside with leader lines),
// CellLabels (treemap cells, ellipsized), CenterLabel (gauges, donuts); LabelPainter for D3CanvasChart.
protected override IEnumerable<LegendItem>? GetLegend(IReadOnlyList<Row> data) => [new("Spend", "var(--accent)")];
```

## Theming

`DesignTokens` is the one theming mechanism. A chart takes every colour and its font from named tokens, and
`ChartTokens.Catalog` lists all of them (the table below is that list). Set a token once for the whole app on
`DesignTokens.Global`, for one chart on its `Tokens`, or through the chart's own properties (`Accent`, `Ink`,
`Muted`, `Rule`, `FontFamily`, `TooltipBackground`, `TooltipInk`, `TooltipBorder`). The most specific one wins:
chart property, then the chart's `Tokens`, then `DesignTokens.Global`, then the built-in value. With nothing set,
charts draw the built-in light look.

```csharp
// Built-in look, dark. Every token you do not set takes its built-in dark value.
DesignTokens.Global.Set(ChartTokens.ColorScheme, "dark");

// Your own look, app-wide.
using (DesignTokens.Global.BeginUpdate())          // one repaint for the whole change
{
    DesignTokens.Global
        .Set(ChartTokens.Background, "#FFF8E7").Set(ChartTokens.Ink, "#3B2F2F")
        .Set(ChartTokens.Muted, "#8A7560").Set(ChartTokens.Rule, "#CDB892").Set(ChartTokens.RuleFaint, "#EADCBE")
        .Set(ChartTokens.Accent, "#B5651D").Set(ChartTokens.Font, "Georgia")
        .Set(ChartTokens.BadgeBackground, "#5C3D2E").Set(ChartTokens.BadgeInk, "#FFF8E7")
        .Set(ChartTokens.TooltipBackground, "#FFFDF6").Set(ChartTokens.TooltipInk, "#3B2F2F");
    ChartTokens.SetPalette(DesignTokens.Global, "#B5651D", "#2E6F40", "#7A4069");
}
```

- Values are CSS: `#RRGGBB`, `rgba(...)`, colour names, or references to other tokens (`var(--accent)`). Changing a
  token repaints every chart that uses it; nothing is rendered again.
- Light or dark: `color-scheme` decides which built-in values unset tokens take. Left unset, it is inferred from the
  nearest token set (the chart's, then `Global`) that has an `ink` (a light ink means dark) or a `bg` (a dark
  background means dark). So an app that sets only `bg` and `ink` gets matching built-ins for the rest, and a chart
  whose `Ink` property is light gets dark badges and tooltips even in a light app. `DesignTokens.IsDark` gives the
  answer.
- Built-in values are fixed per scheme: when you replace the look, set the tokens whose default in the table is a
  colour (above all `bg`, `ink`, `ink-dim`, `muted`, `rule`, `rule-faint`, `accent`, the series colours, `on-dark` /
  `on-light`, badges and tooltip). Tokens whose default names another token follow it.
- A token with a built-in value always has a value, so the fallback in `var(--accent, red)` is not used for it;
  fallbacks still apply to derived tokens (`var(--grid, ...)`) and to names of your own.
- Names of your own work too: write `var(--my-name)` in a chart and set `my-name`.
- The chart does not paint `bg`; set it to the colour behind the chart (label halos and marker centres use it).
- `positive`, `warning`, `negative`, `on-accent` and `accent-dim` are offered to chart code (`var(--positive)`); the
  library itself does not draw with them.

<p><a href="https://ox1jah.github.io/D3-MAUI/guides/theming.html"><picture><source media="(prefers-color-scheme: dark)" srcset="site/assets/theme/forecast-line-custom-dark.png"><img src="site/assets/theme/forecast-line-custom-light.png" alt="The forecast chart in the gallery's sample custom theme: warm colours and a serif font, set only through tokens" width="600"></picture></a></p>

The gallery's sample custom theme (`GalleryTheme.ApplyCustom`), set only through tokens.

| Token | Used for | When not set (light / dark) |
|---|---|---|
| `color-scheme` | Which built-in values unset tokens take: light or dark. | dark when the nearest ink set is light or the nearest bg set is dark, else light |
| `bg` | The surface the chart sits on (the chart does not paint it): label halos, marker centres, plates behind axis labels. | #FFFFFF / #000000 |
| `ink` | Text, primary marks, currentColor, plot lines. | #000000 / #FFFFFF |
| `ink-dim` | Strong secondary text: axis titles, second time-axis labels. | rgba(0,0,0,0.72) / rgba(255,255,255,0.70) |
| `muted` | Secondary text: tick labels, subtitle, crosshair, leader lines. | #666666 / rgba(255,255,255,0.56) |
| `rule` | Lines and borders: axis lines and ticks. | #C0C0C0 / rgba(255,255,255,0.22) |
| `rule-faint` | Faintest lines: grid lines. | #E0E0E0 / rgba(255,255,255,0.10) |
| `accent` | The highlighted series, series-1, the default tooltip marker. | #0077CC / #00AAFF |
| `on-accent` | For chart code: text and marks on the accent colour. | #FFFFFF / #000000 |
| `accent-dim` | For chart code: translucent accent for bands and areas. | accent at 10% / 14% |
| `positive` | For chart code: good, income, up. | #00843F / #3CCF7A |
| `warning` | For chart code: caution. | #F0A020 / #FFB020 |
| `negative` | For chart code: bad, loss, down. | #D23A3A / #FF5A5A |
| `series-1` | Series colour 1: series added without a colour take series-1, series-2, ... in order. | accent |
| `series-2` | Series colour 2. | #00996B |
| `series-3` | Series colour 3. | #B57500 |
| `series-4` | Series colour 4. | #7A40C2 |
| `series-5` | Series colour 5. | #C8391E |
| `series-6` | Series colour 6 (a seventh series takes series-1 again). | #6A9A00 |
| `on-dark` | Label text on dark fills: contrast-color(), labels inside bars and arcs, badges on a coloured background. | #FFFFFF |
| `on-light` | Label text on light fills (see on-dark). | #141414 |
| `font` | Font family of all chart text (generic names map to the system font). | sans-serif |
| `title` | Chart title. | ink |
| `subtitle` | Chart subtitle. | muted |
| `legend` | Legend text. | ink |
| `leader-line` | Lines from outside labels to their marks (drawn at 70% opacity in SVG charts). | muted (SVG charts); ink at 45% (canvas charts) |
| `grid` | Major grid lines. | rule-faint |
| `grid-minor` | Minor grid lines. | grid at half strength |
| `axis-line` | Axis lines, tick marks, radial axis rings. | rule |
| `axis-label` | Tick labels. | muted |
| `axis-label2` | Second label level of a time axis. | ink-dim |
| `axis-title` | Axis titles (ChartAxis titles; the chart's XAxisTitle / YAxisTitle use muted when unset). | ink-dim |
| `crosshair` | Crosshair lines. | muted (at most 55% strength on charts without axes) |
| `badge-bg` | Axis value badges, colour-legend marks, axis range strips. | #262628 / #ECECEE |
| `badge-ink` | Text in axis value badges. | #FFFFFF / #0A0A0A |
| `band-highlight` | Highlight behind the hovered category. | ink at 5.5% / 8% |
| `tooltip-bg` | Tooltip panel. | #FFFFFF / #1E1E20 |
| `tooltip-ink` | Tooltip title and values. | #111111 / #FFFFFF |
| `tooltip-muted` | Tooltip row labels. | tooltip-ink at 62% / 66% |
| `tooltip-border` | Tooltip border. | ink at 14% / 16% |
| `tooltip-shadow` | Tooltip drop shadow (transparent for none). | rgba(0,0,0,0.16) / rgba(0,0,0,0.50) |

Text sizes are properties, not tokens: `LabelFontSize` and `TitleFontSize` on an axis, `TooltipFontSize` on a
chart, `FontSize` in `LabelOptions`. Colours chart code passes itself (a `d3.schemeTableau10` fill, a series
added with an explicit colour) are the chart's, not the theme's: pass `var(--series-n)` or another token to make
them follow the theme.

## More

- Website: https://ox1jah.github.io/D3-MAUI/ (guides, chart cookbook, API reference).
- Getting started: https://ox1jah.github.io/D3-MAUI/guides/getting-started.html
- Platforms and known limits: https://ox1jah.github.io/D3-MAUI/guides/platforms.html
