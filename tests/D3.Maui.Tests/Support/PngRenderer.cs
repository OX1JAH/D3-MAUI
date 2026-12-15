using Microsoft.Maui.Graphics;
using Microsoft.Maui.Graphics.Skia;

namespace D3Net.Maui.Tests;

/// <summary>Headless PNG rendering with Microsoft.Maui.Graphics.Skia, for visual checks (files go to
/// <c>.work/Maui/renders/</c>).</summary>
public static class PngRenderer
{
    /// <summary>The repository root (the folder with D3.sln).</summary>
    public static string RepoRoot { get; } = FindRoot();

    public static string RenderDir
    {
        get
        {
            var dir = System.IO.Path.Combine(RepoRoot, ".work", "Maui", "renders");
            Directory.CreateDirectory(dir);
            return dir;
        }
    }

    /// <summary>Where the tooltip and label renders go (<c>.work/Tooltips/renders/</c>).</summary>
    public static string TooltipRenderDir => System.IO.Path.Combine(RepoRoot, ".work", "Tooltips", "renders");

    /// <summary>Renders <paramref name="paint"/> at 2× into a PNG; returns the file path and the bitmap's pixel
    /// statistics (distinct colours sampled) so tests can assert something was drawn.</summary>
    public static (string Path, int DistinctColors) Render(string name, float width, float height, Action<ICanvas, RectF> paint, MColorAlias? background = null,
        string? directory = null)
    {
        const float scale = 2;
        using var ctx = new SkiaBitmapExportContext((int)(width * scale), (int)(height * scale), scale);
        var canvas = SkiaTransformFix.Wrap(ctx.Canvas);
        canvas.Scale(scale, scale);
        canvas.FillColor = background?.Color ?? Colors.White;
        canvas.FillRectangle(0, 0, width, height);
        paint(canvas, new RectF(0, 0, width, height));
        string dir = directory ?? RenderDir;
        Directory.CreateDirectory(dir);
        string path = System.IO.Path.Combine(dir, name + ".png");
        using (var fs = File.Create(path)) ctx.WriteToStream(fs);
        var colors = new HashSet<uint>();
        var bmp = ctx.Bitmap;
        for (int y = 0; y < bmp.Height; y += 3)
            for (int x = 0; x < bmp.Width; x += 3)
                colors.Add((uint)bmp.GetPixel(x, y));
        return (path, colors.Count);
    }

    /// <summary>Skia ignores weight and style of unnamed (system) fonts, so headless renders map the generic
    /// sans-serif family to Helvetica explicitly (the Apple platform canvas handles unnamed fonts itself).</summary>
    public static void UseSkiaFonts(SvgFontRegistry fonts)
    {
        ArgumentNullException.ThrowIfNull(fonts);
        foreach (var family in new[] { "sans-serif", "system-ui", "-apple-system" })
            foreach (int weight in new[] { 100, 200, 300, 400, 500, 600, 700, 800, 900 })
            {
                fonts.Register(family, new Microsoft.Maui.Graphics.Font("Helvetica", weight), weight);
                fonts.Register(family, new Microsoft.Maui.Graphics.Font("Helvetica", weight, FontStyleType.Italic), weight, italic: true);
            }
    }

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(System.IO.Path.Combine(dir.FullName, "D3.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("D3.sln not found above " + AppContext.BaseDirectory);
    }
}

/// <summary>Wraps a MAUI colour (avoids the D3Net.Color name clash in signatures).</summary>
public sealed record MColorAlias(Microsoft.Maui.Graphics.Color Color);

/// <summary>
/// Works around Microsoft.Maui.Graphics.Skia 10.0.20 with SkiaSharp 3.x: <c>SkiaCanvas.ConcatenateTransform</c>
/// throws "The matrix array must have a length of 9" (SKMatrix.GetValues). The proxy decomposes the matrix into
/// Translate · Rotate · Scale calls (exact for every transform without skew; skew is dropped — test harness only).
/// Platform canvases (CoreGraphics, Android, Win2D) do not use this code path.
/// </summary>
public class SkiaTransformFix : System.Reflection.DispatchProxy
{
    private ICanvas _inner = null!;

    public static ICanvas Wrap(ICanvas inner)
    {
        var proxy = Create<ICanvas, SkiaTransformFix>();
        ((SkiaTransformFix)(object)proxy)._inner = inner;
        return proxy;
    }

    protected override object? Invoke(System.Reflection.MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod!.Name == nameof(ICanvas.ConcatenateTransform) && args![0] is System.Numerics.Matrix3x2 m)
        {
            double a = m.M11, b = m.M12, c = m.M21, d = m.M22;
            double sx = Math.Sqrt(a * a + b * b);
            double theta = Math.Atan2(b, a);
            double dPrime = -c * Math.Sin(theta) + d * Math.Cos(theta);
            if (m.M31 != 0 || m.M32 != 0) _inner.Translate(m.M31, m.M32);
            if (theta != 0) _inner.Rotate((float)(theta * 180 / Math.PI));
            if (sx != 1 || dPrime != 1) _inner.Scale((float)sx, (float)dPrime);
            return null;
        }
        try
        {
            return targetMethod.Invoke(_inner, args);
        }
        catch (System.Reflection.TargetInvocationException e) when (e.InnerException is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }
}
