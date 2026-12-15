using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>Renders every gallery chart, light and dark, plain / hover at a typical point / hover near the top-right
/// corner, at 390×300 and 900×520, to <c>.work/Axes/renders/</c> (plus one contact sheet per chart and size in
/// <c>.work/Axes/sheets/</c>), and checks every hover: a tooltip shows, the panel stays in the view, never covers the
/// badges or the hovered marks, and stays inside the plot (off the axes) for axis hovers.</summary>
[Collection("GlobalTokens")]
public class AxesRenderTest
{
    public static readonly (float W, float H)[] Sizes = [(390, 300), (900, 520)];

    public static TheoryData<string> Ids => new(GalleryCatalog.All.Select(e => e.Id).ToArray());

    [Theory]
    [MemberData(nameof(Ids))]
    public void RendersAxesAndHover(string id)
    {
        var entry = GalleryCatalog.All.Single(e => e.Id == id);
        var defects = new List<string>();
        foreach (var (w, h) in Sizes)
        {
            var files = new List<string>();
            foreach (bool dark in new[] { false, true })
            {
                var previous = DesignTokens.Global.Names.ToDictionary(n => n, n => DesignTokens.Global.Get(n));
                GalleryTheme.Apply(DesignTokens.Global, dark);
                try
                {
                    using var scope = new DispatcherScope();
                    using var timers = new TimerScope(scope.Dispatcher);
                    var view = entry.Create();
                    var bounds = new RectF(0, 0, w, h);
                    ChartHarness.Prepare(view, bounds);
                    string name = $"{id}-{w}x{h}-{(dark ? "dark" : "light")}";
                    var bg = new MColorAlias(dark ? MColor.FromArgb("#000000") : Colors.White);
                    var paint = ChartHarness.PaintOf(view);
                    files.Add(PngRenderer.Render(name + "-plain", w, h, paint, bg, ChartHarness.RenderDir).Path);
                    defects.AddRange(TextOverlap.Find(view, bounds).Select(d => $"{name} plain: {d}"));

                    var typical = ChartHarness.FindHover(view, bounds, new PointF(w * 0.45f, h * 0.5f));
                    Assert.True(typical is not null, $"{name}: no hover anywhere");
                    ChartHarness.Hover(view, typical!.Value);
                    files.Add(PngRenderer.Render(name + "-hover", w, h, paint, bg, ChartHarness.RenderDir).Path);
                    CheckPlacement(view, bounds, name + " typical");
                    defects.AddRange(TextOverlap.Find(view, bounds).Select(d => $"{name} hover: {d}"));

                    var edge = ChartHarness.FindHover(view, bounds, new PointF(w - 4, 4));
                    ChartHarness.Hover(view, edge!.Value);
                    files.Add(PngRenderer.Render(name + "-edge", w, h, paint, bg, ChartHarness.RenderDir).Path);
                    CheckPlacement(view, bounds, name + " edge");
                    defects.AddRange(TextOverlap.Find(view, bounds).Select(d => $"{name} edge: {d}"));
                }
                finally
                {
                    foreach (var n in DesignTokens.Global.Names.ToList()) DesignTokens.Global.Remove(n);
                    foreach (var (n, v) in previous) if (v is not null) DesignTokens.Global.Set(n, v);
                }
            }
            ChartHarness.Sheet($"{id}-{w}x{h}", files, 3);
        }
        // No chart text may be struck by a plot line, badge, brush edge, marker or another label.
        Assert.True(defects.Count == 0, $"{id}: {defects.Count} struck / overlapping texts:\n" + string.Join("\n", defects));
    }

    /// <summary>Panel inside the view, clear of the badges and hovered marks; inside the plot for axis hovers.</summary>
    internal static void CheckPlacement(object view, RectF bounds, string what)
    {
        var panel = ChartHarness.Panel(view);
        Assert.True(panel is { } p && bounds.Contains(p), $"{what}: panel {panel} outside {bounds}");
        var presenter = ChartHarness.Presenter(view);
        var hit = presenter.Controller.Current!;
        foreach (var r in presenter.LastAvoided)
        {
            if (r.Width <= 0 && r.Height <= 0) continue;
            // A hovered mark larger than the free space is the only allowed overlap (the last-resort placement).
            bool hugeMark = hit.Avoid.Contains(r) && (r.Width > bounds.Width * 0.45f || r.Height > bounds.Height * 0.45f);
            if (hugeMark) continue;
            var inter = RectF.Intersect(panel!.Value, r);
            Assert.True(inter.Width <= 0.5f || inter.Height <= 0.5f, $"{what}: panel {panel} covers {r}");
        }
        if (hit.Hover is not null && ChartHarness.Axes(view) is { } axes)
        {
            var plot = axes.Plot;
            var inner = new RectF(plot.X - 0.5f, plot.Y - 0.5f, plot.Width + 1, plot.Height + 1);
            if (panel!.Value.Width < plot.Width && panel.Value.Height < plot.Height)
                Assert.True(inner.Contains(panel.Value), $"{what}: panel {panel} leaves the plot {plot} (covers an axis)");
        }
    }
}
