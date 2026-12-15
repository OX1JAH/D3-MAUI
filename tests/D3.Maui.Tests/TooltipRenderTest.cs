using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>Renders every gallery chart with labels on and a tooltip showing at a representative pointer position
/// (hover sent through the real input path), light and dark, to .work/Tooltips/renders/.</summary>
[Collection("GlobalTokens")]
public class TooltipRenderTest
{
    /// <summary>Where to hover, as fractions of the 420×280 view (the nearest position with a tooltip is used).</summary>
    public static readonly Dictionary<string, (float X, float Y)> HoverAt = new()
    {
        ["forecast-line"] = (0.62f, 0.5f),
        ["forecast-line-canvas"] = (0.9f, 0.5f),
        ["pair-bars"] = (0.27f, 0.7f),
        ["share-bars"] = (0.5f, 0.2f),
        ["burndown"] = (0.4f, 0.5f),
        ["score-radial"] = (0.5f, 0.12f),
        ["line-update"] = (0.55f, 0.5f),
        ["stacked-area"] = (0.45f, 0.7f),
        ["donut"] = (0.42f, 0.28f),
        ["bar-axes"] = (0.17f, 0.8f),
        ["scatter-zoom"] = (0.32f, 0.55f),
        ["brush"] = (0.2f, 0.5f),
        ["force-graph"] = (0.539f, 0.418f),
        ["treemap"] = (0.75f, 0.3f),
        ["chord"] = (0.62f, 0.5f),
        ["us-map"] = (0.2f, 0.45f),
        ["color-swatches"] = (0.6f, 0.13f),
    };

    public static TheoryData<string> Ids => new(GalleryCatalog.All.Select(e => e.Id).ToArray());

    [Theory]
    [MemberData(nameof(Ids))]
    public void RendersChartWithTooltipAndLabels(string id)
    {
        var entry = GalleryCatalog.All.Single(e => e.Id == id);
        foreach (bool dark in new[] { false, true })
        {
            var previous = DesignTokens.Global.Names.ToDictionary(n => n, n => DesignTokens.Global.Get(n));
            GalleryTheme.Apply(DesignTokens.Global, dark);
            try
            {
                using var scope = new DispatcherScope();
                using var timers = new TimerScope(scope.Dispatcher);
                var view = entry.Create();
                var bounds = new RectF(0, 0, 420, 280);
                var (fx, fy) = HoverAt[id];
                var hover = new PointF(bounds.Width * fx, bounds.Height * fy);
                string name = $"{id}-{(dark ? "dark" : "light")}";
                var bg = dark ? MColor.FromArgb("#000000") : Colors.White;
                switch (view)
                {
                    case D3View svg:
                        PngRenderer.UseSkiaFonts(svg.Renderer.Fonts);
                        svg.SetViewport(bounds);
                        svg.Rerender();
                        PngRenderer.Render(name + "-labels", bounds.Width, bounds.Height, svg.Paint, new MColorAlias(bg), PngRenderer.TooltipRenderDir);
                        hover = ChartHarness.FindHover(svg, bounds, hover) ?? hover;
                        svg.Input.Hover(hover.X, hover.Y);
                        Assert.True(svg.Tooltip.Current is not null, $"{id}: no tooltip at {hover}");
                        PngRenderer.Render(name + "-tooltip", bounds.Width, bounds.Height, svg.Paint, new MColorAlias(bg), PngRenderer.TooltipRenderDir);
                        Assert.True(svg.TooltipPanel is { } p && bounds.Contains(p), $"{id}: panel {svg.TooltipPanel} outside {bounds}");
                        break;
                    case D3CanvasView canvas:
                        PngRenderer.UseSkiaFonts(canvas.Fonts);
                        PngRenderer.Render(name + "-labels", bounds.Width, bounds.Height, canvas.Paint, new MColorAlias(bg), PngRenderer.TooltipRenderDir);
                        hover = ChartHarness.FindHover(canvas, bounds, hover) ?? hover;
                        canvas.Tooltip.Process(new PointerInputEventArgs(PointerInputKind.MouseMove, hover.X, hover.Y, false, 0, 0));
                        Assert.True(canvas.Tooltip.Current is not null, $"{id}: no tooltip at {hover}");
                        PngRenderer.Render(name + "-tooltip", bounds.Width, bounds.Height, canvas.Paint, new MColorAlias(bg), PngRenderer.TooltipRenderDir);
                        Assert.True(canvas.TooltipPanel is { } cp && bounds.Contains(cp), $"{id}: panel {canvas.TooltipPanel} outside {bounds}");
                        break;
                }
            }
            finally
            {
                foreach (var n in DesignTokens.Global.Names.ToList()) DesignTokens.Global.Remove(n);
                foreach (var (n, v) in previous) if (v is not null) DesignTokens.Global.Set(n, v);
            }
        }
    }
}

/// <summary>Installs a MAUI timer host on a manual dispatcher (transitions, force, timeouts) for a scope.</summary>
public sealed class TimerScope : IDisposable
{
    private readonly TimerHost _previous = TimerScheduler.Default.Host;
    private readonly ITimeoutHost _previousTimeouts = DragTimeouts.Default;
    private readonly ManualDispatcher _dispatcher;

    public TimerScope(ManualDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        var host = new MauiTimerHost(dispatcher, new Frames(dispatcher), () => 1 + dispatcher.Now);
        TimerScheduler.Default.Host = host;
        DragTimeouts.Default = host;
    }

    public void Dispose()
    {
        _dispatcher.Advance(10000);
        TimerScheduler.Default.Host = _previous;
        DragTimeouts.Default = _previousTimeouts;
    }

    private sealed class Frames(ManualDispatcher d) : IFrameSource
    {
        public void RequestFrame(Action onFrame) => d.DispatchDelayed(TimeSpan.FromMilliseconds(16), onFrame);
    }
}
