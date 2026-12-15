using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>Renders every gallery chart (light and dark, then after its Update action) to .work/Maui/renders/.</summary>
[Collection("GlobalTokens")]
public class GalleryRenderTest
{
    public static TheoryData<string> Ids => new(GalleryCatalog.All.Select(e => e.Id).ToArray());

    [Theory]
    [MemberData(nameof(Ids))]
    public void RendersChart(string id)
    {
        var entry = GalleryCatalog.All.Single(e => e.Id == id);
        foreach (bool dark in new[] { false, true })
        {
            var previous = DesignTokens.Global.Names.ToDictionary(n => n, n => DesignTokens.Global.Get(n));
            GalleryTheme.Apply(DesignTokens.Global, dark);
            try
            {
                using var scope = new DispatcherScope();
                using var input = new GlobalTimerScope(scope.Dispatcher);
                var view = entry.Create();
                var bounds = new RectF(0, 0, 420, 280);
                Paint(view, bounds, $"gallery-{id}-{(dark ? "dark" : "light")}", dark);
                if (entry.Update is { } update && !dark)
                {
                    update(view);
                    scope.Dispatcher.Advance(2000); // let update transitions finish
                    Paint(view, bounds, $"gallery-{id}-updated", dark);
                }
            }
            finally
            {
                foreach (var name in DesignTokens.Global.Names.ToList()) DesignTokens.Global.Remove(name);
                foreach (var (n, v) in previous) if (v is not null) DesignTokens.Global.Set(n, v);
            }
        }
    }

    private static void Paint(View view, RectF bounds, string name, bool dark)
    {
        var bg = dark ? MColor.FromArgb("#000000") : Colors.White;
        int colors;
        switch (view)
        {
            case D3View svg:
                PngRenderer.UseSkiaFonts(svg.Renderer.Fonts);
                svg.Renderer.MeasureWithCanvas = true;
                svg.SetViewport(bounds);
                svg.Rerender();
                (_, colors) = PngRenderer.Render(name, bounds.Width, bounds.Height, svg.Paint, new MColorAlias(bg));
                break;
            case D3CanvasView canvas:
                PngRenderer.UseSkiaFonts(canvas.Fonts);
                (_, colors) = PngRenderer.Render(name, bounds.Width, bounds.Height, canvas.Paint, new MColorAlias(bg));
                break;
            default:
                throw new InvalidOperationException($"{name}: unexpected view type {view.GetType()}");
        }
        Assert.True(colors > 3, $"{name} looks empty");
    }

    /// <summary>Installs a MAUI timer host on the manual dispatcher (transitions, force) for the scope.</summary>
    private sealed class GlobalTimerScope : IDisposable
    {
        private readonly TimerHost _previous = TimerScheduler.Default.Host;
        private readonly ITimeoutHost _previousTimeouts = DragTimeouts.Default;
        private readonly ManualDispatcher _dispatcher;

        public GlobalTimerScope(ManualDispatcher dispatcher)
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
}
