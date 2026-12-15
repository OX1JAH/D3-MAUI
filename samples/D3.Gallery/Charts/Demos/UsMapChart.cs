using System;
using System.Globalization;
using System.Linq;
using D3Net;
using D3Net.Maui;
using Microsoft.Maui.Graphics;

namespace D3Gallery.Charts;

/// <summary>A US choropleth: GeoJSON states (embedded), d3.geoAlbersUsa fitted to the view, d3.geoPath, and
/// scale-chromatic Blues. A <see cref="ColorScaleLegend"/> below the map carries the colour scale (0–100 %, major
/// and minor ticks from the scale). Hover a state to outline it, read its name, value and rank, and see its value
/// marked on the legend; postal codes are labelled at each state's centroid where they fit.</summary>
public sealed class UsMapChart : D3Chart<MapData>
{
    public UsMapChart()
    {
        HoverClass = "hover";
        Renderer.StyleSheet.Add("path.state.hover", "stroke: var(--ink); stroke-width: 1.5");
        // The hovered state is drawn last so its outline is not covered by its neighbours.
        HoveredChanged += (_, e) =>
        {
            if (e.Current is { LocalName: "path" } p) D3.Select(p).Raise();
        };
    }

    private static string Key(GeoFeature f) => Convert.ToString(f.Id, CultureInfo.InvariantCulture) ?? "";

    private static string Fill(double v) => D3.InterpolateBlues(0.15 + 0.8 * v);

    protected override void ConfigureAxes(MapData data)
    {
        Axes.ColorLegend = ColorScaleLegend.Continuous(Fill, 0, 1);
        Axes.ColorLegend.Title = "Online share of spending (synthetic)";
        Axes.ColorLegend.Format = "%";
        Axes.ColorLegend.ValueFormat = ".1%";
        Axes.ColorLegend.MinorTicks = 1;
    }

    protected override void Render(Selection svg, MapData data, RectF bounds)
    {
        var projection = D3.GeoAlbersUsa().FitExtent([[bounds.Left, bounds.Top], [bounds.Right, bounds.Bottom]], data.States);
        var path = D3.GeoPath(projection);
        var plot = ChartKit.Root(svg);
        var legend = Axes.ColorLegend!;
        double Value(GeoFeature f) => data.Values.GetValueOrDefault(Key(f));
        string FillOf(GeoFeature f) => Fill(Value(f));
        var pct = D3.Format(".1%");

        ChartKit.Layer(plot, "states").SelectAll("path").Data(data.States.Features, (GeoFeature f) => Key(f)).Join("path")
            .Attr("class", "state")
            .Attr("d", (GeoFeature f) => path.Invoke(f))
            .Attr("fill", (GeoFeature f) => FillOf(f))
            .Attr("stroke", "var(--bg, white)").Attr("stroke-width", 0.6)
            .Tooltip((GeoFeature f) =>
            {
                var (code, name) = MapData.State(Key(f));
                int rank = data.Values.Count(kv => kv.Value > Value(f)) + 1;
                return TooltipContent.Create($"{name} ({code})", f)
                    .Row("Online share", pct.Invoke(Value(f)), FillOf(f))
                    .Row("Rank", $"#{rank} of {data.Values.Count}")
                    .MarkOn(legend, Value(f));
            });

        // State codes at the centroids of states large enough to hold them, in the fill's contrast colour.
        var labelled = data.States.Features.Where(f => path.Area(f) > 260 && path.Centroid(f) is { Length: 2 } c && !double.IsNaN(c[0])).ToList();
        ChartKit.Layer(plot, "state-labels").PointLabels(ChartKit.When(ShowDataLabels, labelled), f => MapData.State(Key(f)).Code,
            f => { var c = path.Centroid(f); return new PointF((float)c[0], (float)c[1]); },
            LabelPosition.Center, 0, "state-label", new LabelOptions { FontSize = 8, FontWeight = 600, Padding = 1 },
            key: Key, priority: f => path.Area(f), fill: f => "contrast-color(" + FillOf(f) + ")");
    }
}
