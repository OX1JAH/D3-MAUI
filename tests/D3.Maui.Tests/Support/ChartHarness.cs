using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Skia;
using SkiaSharp;

namespace D3Net.Maui.Tests;

/// <summary>Drives gallery charts headless for the axis / hover tests and renders: a Skia text measurer (so layout
/// matches the PNG), hover through the real input path, and a search for pointer positions that produce a tooltip.</summary>
public static class ChartHarness
{
    private static readonly SkiaBitmapExportContext MeasureContext = new(4, 4, 1);

    /// <summary>A measurer that agrees with the Skia PNG renders.</summary>
    public static ITextMeasurer SkiaMeasurer { get; } = new StringSizeTextMeasurer(MeasureContext.Canvas);

    /// <summary>Where the axis renders go (<c>.work/Axes/renders/</c>).</summary>
    public static string RenderDir
    {
        get
        {
            var dir = System.IO.Path.Combine(PngRenderer.RepoRoot, ".work", "Axes", "renders");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    /// <summary>Lays <paramref name="view"/> out at <paramref name="bounds"/> with Skia fonts and measuring.</summary>
    public static void Prepare(object view, RectF bounds)
    {
        switch (view)
        {
            case D3View svg:
                PngRenderer.UseSkiaFonts(svg.Renderer.Fonts);
                svg.Renderer.TextMeasurer = SkiaMeasurer;
                svg.SetViewport(bounds);
                svg.Rerender();
                break;
            case D3CanvasView canvas:
                PngRenderer.UseSkiaFonts(canvas.Fonts);
                canvas.TextMeasurer = SkiaMeasurer;
                // A first paint lays the chart out (axes, plot, targets).
                PngRenderer.Render("_layout", bounds.Width, bounds.Height, canvas.Paint, null, System.IO.Path.Combine(PngRenderer.RepoRoot, ".work", "Axes", "tmp"));
                break;
        }
    }

    public static Action<ICanvas, RectF> PaintOf(object view) => view switch
    {
        D3View svg => svg.Paint,
        D3CanvasView canvas => canvas.Paint,
        _ => throw new ArgumentException("not a view", nameof(view)),
    };

    public static TooltipController Tooltip(object view) => view switch
    {
        D3View svg => svg.Tooltip,
        D3CanvasView canvas => canvas.Tooltip,
        _ => throw new ArgumentException("not a view", nameof(view)),
    };

    internal static TooltipPresenter Presenter(object view) => ((ITooltipHost)view).TooltipPresenter;

    public static RectF? Panel(object view) => view switch
    {
        D3View svg => svg.TooltipPanel,
        D3CanvasView canvas => canvas.TooltipPanel,
        _ => null,
    };

    public static ChartAxes? Axes(object view)
    {
        var p = view.GetType().GetProperty("Axes");
        return p?.GetValue(view) as ChartAxes;
    }

    /// <summary>Hovers <paramref name="p"/> (mouse move); true when a tooltip shows.</summary>
    public static bool Hover(object view, PointF p)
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
        return Tooltip(view).Current is not null;
    }

    /// <summary>The pointer position nearest <paramref name="preferred"/> (on a 5 px grid) that shows a tooltip.</summary>
    public static PointF? FindHover(object view, RectF bounds, PointF preferred, Func<PointF, bool>? accept = null)
    {
        var candidates = new List<PointF>();
        for (float y = bounds.Top + 3; y < bounds.Bottom - 2; y += 5)
            for (float x = bounds.Left + 3; x < bounds.Right - 2; x += 5)
                candidates.Add(new PointF(x, y));
        foreach (var p in candidates.OrderBy(c => (c.X - preferred.X) * (c.X - preferred.X) + (c.Y - preferred.Y) * (c.Y - preferred.Y)))
        {
            if (Hover(view, p) && (accept?.Invoke(p) ?? true)) return p;
        }
        return null;
    }

    /// <summary>Tiles PNGs (same size) into one contact sheet, <paramref name="columns"/> per row, with a 2 px gutter.</summary>
    public static string Sheet(string name, IReadOnlyList<string> files, int columns)
    {
        var bitmaps = files.Select(f => SKBitmap.Decode(f)).ToList();
        try
        {
            int w = bitmaps.Max(b => b.Width), h = bitmaps.Max(b => b.Height);
            int rows = (bitmaps.Count + columns - 1) / columns;
            // Half resolution keeps the sheets readable at a glance.
            float s = 0.5f;
            int cw = (int)(w * s), ch = (int)(h * s);
            using var sheet = new SKBitmap(columns * cw + (columns - 1) * 4, rows * ch + (rows - 1) * 4);
            using (var canvas = new SKCanvas(sheet))
            {
                canvas.Clear(new SKColor(255, 0, 255));
                for (int i = 0; i < bitmaps.Count; i++)
                {
                    int cx = i % columns, cy = i / columns;
                    canvas.DrawBitmap(bitmaps[i], new SKRect(cx * (cw + 4), cy * (ch + 4), cx * (cw + 4) + cw, cy * (ch + 4) + ch));
                }
            }
            string path = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(files[0])!, "..", "sheets");
            Directory.CreateDirectory(path);
            path = System.IO.Path.GetFullPath(System.IO.Path.Combine(path, name + ".png"));
            using var image = SKImage.FromBitmap(sheet);
            using var data = image.Encode(SKEncodedImageFormat.Png, 90);
            using var fs = File.Create(path);
            data.SaveTo(fs);
            return path;
        }
        finally
        {
            foreach (var b in bitmaps) b.Dispose();
        }
    }
}
