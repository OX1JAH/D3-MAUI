using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;

namespace D3Gallery.Charts;

/// <summary>Every chart in the gallery, in display order.</summary>
public static class GalleryCatalog
{
    public const string FinanceGroup = "Finance";
    public const string DemoGroup = "D3 demos";

    private static int _forecastSeed = 1, _walkSeed = 1, _shareSeed;

    private static T Showing<T, TData>(T chart, TData data) where T : View
    {
        switch (chart)
        {
            case D3Net.Maui.D3Chart<TData> svg: svg.Show(data); break;
            case D3Net.Maui.D3CanvasChart<TData> canvas: canvas.Show(data); break;
        }
        return chart;
    }

    private static IReadOnlyList<ShareItem> ShiftedShares(int seed)
    {
        var rng = D3Net.D3.RandomLcg(seed * 0.137 % 1);
        return SampleData.Shares().Select(s => s with { Value = Math.Round(s.Value * (0.4 + 1.2 * rng())) }).ToList();
    }

    public static IReadOnlyList<GalleryEntry> All { get; } =
    [
        new("forecast-line", "Balance forecast", FinanceGroup,
            "Accent line with a widening low/high band ahead of today, dashed zero line and a today marker (SVG host, animated update).",
            () => Showing(new ForecastChart(), SampleData.Forecast()),
            v => ((ForecastChart)v).Show(SampleData.Forecast(++_forecastSeed))),
        new("forecast-line-canvas", "Balance forecast (canvas)", FinanceGroup,
            "The same forecast drawn directly with ICanvas by D3CanvasChart — d3 scales and shapes, no element tree.",
            () => Showing(new ForecastCanvasChart(), SampleData.Forecast()),
            v => ((ForecastCanvasChart)v).Show(SampleData.Forecast(++_forecastSeed))),
        new("pair-bars", "Money in / out", FinanceGroup,
            "Paired monthly bars, in (live green) next to out (ink), with amounts and month labels (canvas host).",
            () => Showing(new PairBarsChart(), SampleData.PairBars())),
        new("share-bars", "Spending share", FinanceGroup,
            "Ranked horizontal share bars: track, fill (largest in accent), amount and percentage (SVG host, animated re-rank).",
            () => Showing(new ShareBarChart(), SampleData.Shares()),
            v => ((ShareBarChart)v).Show(ShiftedShares(++_shareSeed))),
        new("burndown", "Debt burndown", FinanceGroup,
            "Dashed ideal line, stepped actual balance, dotted projection, regen markers, TODAY rule and month labels (canvas host).",
            () => Showing(new BurndownChart(), SampleData.Burndown())),
        new("score-radial", "Score gauge", FinanceGroup,
            "A 270° radial score: track, risk bands, tick marks, the fill with an ink end bar and the number in the centre (SVG host).",
            () => Showing(new ScoreRadialChart(), SampleData.Score),
            v => ((ScoreRadialChart)v).Show(Math.Round(20 + D3Net.D3.RandomLcg(++_shareSeed * 0.31 % 1)() * 79))),

        new("line-update", "Line with animated update", DemoGroup,
            "d3.line with axes; “Update data” replaces the series and the path, dots and y axis transition to it.",
            () => Showing(new LineUpdateChart(), SampleData.RandomWalk(1)),
            v => ((LineUpdateChart)v).Show(SampleData.RandomWalk(++_walkSeed))),
        new("stacked-area", "Stacked area", DemoGroup,
            "Monthly spending by category: d3.stack feeding d3.area, with axes and a legend.",
            () => Showing(new StackedAreaChart(), SampleData.Stacked())),
        new("donut", "Donut with labels", DemoGroup,
            "d3.pie + d3.arc with padded, rounded slices, outside labels on leader lines and the total in the middle.",
            () => Showing(new DonutChart(), SampleData.Slices())),
        new("bar-axes", "Bar chart", DemoGroup,
            "Letter frequencies: a band scale, a linear scale and d3-axis on both sides.",
            () => Showing(new BarChart(), SampleData.Letters())),
        new("scatter-zoom", "Zoomable scatter", DemoGroup,
            "d3-zoom on the SVG: scroll, pinch or drag; the axes rescale with transform.rescaleX/Y.",
            () => Showing(new ScatterZoomChart(), SampleData.Scatter())),
        new("brush", "Brushable series", DemoGroup,
            "d3.brushX over a daily series; the caption shows the selected dates and their average.",
            () => Showing(new BrushChart(), SampleData.Daily())),
        new("force-graph", "Force-directed graph", DemoGroup,
            "d3-force (link, many-body, centre) settled synchronously; drag a node to reheat the simulation.",
            () => Showing(new ForceGraphChart(), SampleData.Graph())),
        new("treemap", "Treemap", DemoGroup,
            "A monthly budget as a squarified treemap (d3.hierarchy + d3.treemap).",
            () => Showing(new TreemapChart(), SampleData.Budget())),
        new("chord", "Chord diagram", DemoGroup,
            "Money moving between accounts: d3.chord, d3.ribbon and d3.arc.",
            () => Showing(new ChordDiagramChart(), SampleData.Chord())),
        new("us-map", "US states map", DemoGroup,
            "GeoJSON states with d3.geoAlbersUsa + d3.geoPath, coloured with interpolateBlues; hover a state.",
            () => Showing(new UsMapChart(), SampleData.UsStates())),
        new("color-swatches", "Colour scales", DemoGroup,
            "d3-scale-chromatic: sequential, diverging and cyclical interpolators and categorical schemes.",
            () => Showing(new ColorSwatchesChart(), SampleData.Swatches())),
    ];
}
