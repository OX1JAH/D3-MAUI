using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using D3Gallery.Charts;
using D3Net.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Font = Microsoft.Maui.Graphics.Font;
#if IOS || MACCATALYST
using Microsoft.Maui.Graphics.Platform;
#endif

namespace D3Gallery;

/// <summary>
/// Platform truth check: when the environment variable <c>D3_GALLERY_SNAPSHOT_DIR</c> is set, Program.Main (Mac
/// Catalyst) runs this before UIApplication.Main and exits — no window, no Dock icon. Every gallery chart
/// (SVG host and canvas host) is drawn with the real platform canvas (CoreGraphics on Apple — not the Skia test
/// harness) into PNGs in that folder, then the app exits. Each chart is rendered at 900×520 and 390×300, light and
/// dark, plain and with a hover driven through the same input path as the tests (D3View: DOM mouse move; D3CanvasView:
/// the tooltip controller's pointer input), through the views' real <c>IDrawable</c> (so the canvas host's cached
/// drawing is recorded and replayed as in the app). Files: <c>{id}-{w}x{h}-{light|dark}-{plain|hover}.png</c> (2×
/// pixels), <c>_probe-text.png</c>, <c>snapshot.log</c>, and a 2×2 contact sheet per chart and size in <c>sheets/</c>.
/// <para><c>D3_GALLERY_SNAPSHOT_THEME=custom</c> renders with <see cref="GalleryTheme.ApplyCustom"/> (a non-default
/// look set only through tokens) instead of the built-in look. Each image is painted on the theme's <c>--bg</c>.</para>
/// </summary>
internal static class SnapshotMode
{
    public static string? Directory => Environment.GetEnvironmentVariable("D3_GALLERY_SNAPSHOT_DIR");

    private static readonly (int W, int H)[] Sizes = [(900, 520), (390, 300)];
    private const float Scale = 2;

    /// <summary>The hard limit for one run; the process exits with code 3 when it is reached.</summary>
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(90);

    /// <summary>Renders everything synchronously on the calling (main) thread, without any UIApplication or window;
    /// returns the exit code (0 = all rendered, 1 = some chart failed).</summary>
    public static int Run(string dir)
    {
        var watchdog = new System.Threading.Timer(_ =>
        {
            try { File.AppendAllText(Path.Combine(dir, "snapshot.log"), $"TIMEOUT after {Limit.TotalSeconds} s\n"); }
            catch (IOException) { }
            Environment.Exit(3);
        }, null, Limit, System.Threading.Timeout.InfiniteTimeSpan);
        int failures = 0;
        var started = DateTime.UtcNow;
#if IOS || MACCATALYST
        System.IO.Directory.CreateDirectory(dir);
        var log = new StringWriter();
        try
        {
            Probe(dir, log);
        }
        catch (Exception e) { log.WriteLine($"probe: {e}"); }
        string? only = Environment.GetEnvironmentVariable("D3_GALLERY_SNAPSHOT_ONLY");
        bool custom = string.Equals(Environment.GetEnvironmentVariable("D3_GALLERY_SNAPSHOT_THEME"), "custom", StringComparison.OrdinalIgnoreCase);
        log.WriteLine(custom ? "theme: custom (GalleryTheme.ApplyCustom)" : "theme: built-in (GalleryTheme.Apply)");
        foreach (var entry in GalleryCatalog.All)
        {
            if (!string.IsNullOrEmpty(only) && !only.Split(',').Contains(entry.Id)) continue;
            foreach (var (w, h) in Sizes)
            {
                // A 2×2 contact sheet per chart and size (1× pixels): light plain, light hover / dark plain, dark hover.
                using var sheet = new PlatformBitmapExportContext(2 * w + 4, 2 * h + 4, 1);
                sheet.Canvas.FillColor = Colors.Magenta;
                sheet.Canvas.FillRectangle(0, 0, 2 * w + 4, 2 * h + 4);
                foreach (bool dark in new[] { false, true })
                {
                    string name = $"{entry.Id}-{w}x{h}-{(dark ? "dark" : "light")}";
                    float row = dark ? h + 4 : 0;
                    try
                    {
                        if (custom) GalleryTheme.ApplyCustom(DesignTokens.Global, dark);
                        else GalleryTheme.Apply(DesignTokens.Global, dark);
                        var view = entry.Create();
                        var bounds = new RectF(0, 0, w, h);
                        if (view is D3View svg) svg.SetViewport(bounds);
                        if (view is not GraphicsView { Drawable: { } drawable }) { log.WriteLine($"{name}: not drawable ({view.GetType().Name})"); continue; }
                        // A first paint lays a canvas chart out (axes, plot, hit targets); then let load transitions end.
                        Save(null, name, drawable, bounds, dark);
                        Save(dir, name + "-plain", drawable, bounds, dark);
                        Tile(sheet.Canvas, 0, row, drawable, bounds, dark);
                        if (FindHover(view, bounds, new PointF(w * 0.45f, h * 0.5f)) is { } p)
                        {
                            Save(dir, name + "-hover", drawable, bounds, dark);
                            Tile(sheet.Canvas, w + 4, row, drawable, bounds, dark);
                            log.WriteLine($"{name}: ok (hover at {p.X},{p.Y})");
                        }
                        else log.WriteLine($"{name}: ok, NO HOVER FOUND");
                        Leave(view);
                    }
                    catch (Exception e)
                    {
                        failures++;
                        log.WriteLine($"{name}: {e}");
                    }
                }
                string sheets = Path.Combine(dir, "sheets");
                System.IO.Directory.CreateDirectory(sheets);
                using var sf = File.Create(Path.Combine(sheets, $"{entry.Id}-{w}x{h}.png"));
                sheet.WriteToStream(sf);
            }
        }
        log.WriteLine($"done in {(DateTime.UtcNow - started).TotalSeconds:0.0} s, {failures} failure(s)");
        File.WriteAllText(Path.Combine(dir, "snapshot.log"), log.ToString());
#endif
        watchdog.Dispose();
        return failures == 0 ? 0 : 1;
    }

#if IOS || MACCATALYST
    private static void Tile(ICanvas sheet, float x, float y, IDrawable drawable, RectF bounds, bool dark)
    {
        sheet.SaveState();
        sheet.Translate(x, y);
        sheet.ClipRectangle(bounds);
        Paint(sheet, drawable, bounds, dark, 1);
        sheet.RestoreState();
    }

    private static void Paint(ICanvas canvas, IDrawable drawable, RectF bounds, bool dark, float scale = Scale)
    {
        if (scale != 1) canvas.Scale(scale, scale);
        canvas.FillColor = DesignTokens.Global.GetColor(ChartTokens.Background) ?? (dark ? Colors.Black : Colors.White);
        canvas.FillRectangle(bounds);
        drawable.Draw(canvas, bounds);
    }

    private static void Save(string? dir, string name, IDrawable drawable, RectF bounds, bool dark)
    {
        using var ctx = new PlatformBitmapExportContext((int)(bounds.Width * Scale), (int)(bounds.Height * Scale), Scale);
        Paint(ctx.Canvas, drawable, bounds, dark);
        if (dir is null) return;
        using var file = File.Create(Path.Combine(dir, name + ".png"));
        ctx.WriteToStream(file);
    }

    private static TooltipController? Tooltip(object view) => view switch
    {
        D3View svg => svg.Tooltip,
        D3CanvasView canvas => canvas.Tooltip,
        _ => null,
    };

    private static bool Hover(object view, PointF p)
    {
        switch (view)
        {
            case D3View svg:
                svg.Input.Hover(p.X, p.Y);
                break;
            case D3CanvasView canvas:
                canvas.Tooltip.Process(new PointerInputEventArgs(PointerInputKind.MouseMove, p.X, p.Y, false, 0, 0));
                break;
        }
        return Tooltip(view)?.Current is not null;
    }

    private static void Leave(object view)
    {
        if (view is D3View svg) svg.Input.HoverExit();
    }

    /// <summary>The pointer position nearest <paramref name="preferred"/> (5 px grid) that shows a tooltip — the
    /// same search as the tests' ChartHarness.FindHover.</summary>
    private static PointF? FindHover(object view, RectF bounds, PointF preferred)
    {
        var candidates = new List<PointF>();
        for (float y = bounds.Top + 3; y < bounds.Bottom - 2; y += 5)
            for (float x = bounds.Left + 3; x < bounds.Right - 2; x += 5)
                candidates.Add(new PointF(x, y));
        foreach (var p in candidates.OrderBy(c => (c.X - preferred.X) * (c.X - preferred.X) + (c.Y - preferred.Y) * (c.Y - preferred.Y)))
            if (Hover(view, p)) return p;
        return null;
    }

    /// <summary>The raw MAUI text APIs on the platform canvas (the bug this mode was written for): the point overload of
    /// DrawString draws nothing on CoreGraphics; the rectangle overload draws but ignores weights.</summary>
    private static void Probe(string dir, StringWriter log)
    {
        using var probe = new PlatformBitmapExportContext(700, 420, 1);
        var c = probe.Canvas;
        c.FillColor = Colors.White;
        c.FillRectangle(0, 0, 700, 420);
        c.StrokeColor = Colors.Red;
        c.StrokeSize = 1;
        (string Name, Action Set)[] cases =
        [
            ("A no font set", () => { }),
            ("B Font.Default", () => c.Font = Font.Default),
            ("C Font.DefaultBold", () => c.Font = Font.DefaultBold),
            ("D Font(Helvetica)", () => c.Font = new Font("Helvetica")),
            ("E Font(Helvetica,600)", () => c.Font = new Font("Helvetica", 600)),
            ("F Font(Default.Name,500)", () => c.Font = new Font(Font.Default.Name, 500)),
            ("G Font(Arial)", () => c.Font = new Font("Arial")),
        ];
        float y = 40;
        foreach (var (name, set) in cases)
        {
            try
            {
                c.SaveState();
                set();
                c.FontColor = Colors.Black;
                c.FontSize = 20;
                c.DrawLine(10, y, 690, y);
                c.DrawString(name + " point", 20, y, HorizontalAlignment.Left);
                c.DrawString(name + " rect", 360, y - 24, 320, 30, HorizontalAlignment.Left, VerticalAlignment.Center);
                c.RestoreState();
                log.WriteLine($"probe {name}: ok (Default.Name='{Font.Default.Name}')");
            }
            catch (Exception e) { log.WriteLine($"probe {name}: {e}"); }
            y += 52;
        }
        using var pf = File.Create(Path.Combine(dir, "_probe-text.png"));
        probe.WriteToStream(pf);
    }
#endif
}
