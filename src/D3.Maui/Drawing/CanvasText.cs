using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>A canvas that takes text as a logical run (baseline position, anchor, font, colour) instead of pixels:
/// recorders that replay later (<see cref="DeferredCanvas"/>) or inspect what was drawn (tests).</summary>
internal interface ITextCanvas
{
    /// <summary>Text with its baseline at <paramref name="baseline"/>, anchored at <paramref name="x"/>.</summary>
    void DrawText(string text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, Color color);
}

/// <summary>
/// The one way the library draws text. <c>ICanvas.DrawString(text, x, y, align)</c> (the point overload) draws
/// nothing on the Apple platform canvas (CoreGraphics), and the platform canvas resolves fonts by name (the system
/// font's private ".SFNS" names fall back to Times, weights are ignored). So:
/// <list type="bullet">
/// <item>on iOS / Mac Catalyst text is drawn natively (UIKit string drawing into the canvas' CGContext, under the
/// canvas' current transform and alpha) with a real UIFont for the family, weight and style
/// (<c>AppleText</c>), baseline exactly at <c>y</c>;</item>
/// <item>elsewhere (Skia, Android, Windows) the rectangle overload is used, top-aligned at <c>y − ascent</c>;</item>
/// <item>on a <see cref="DeferredCanvas"/> (cached drawings) the call is recorded and runs on the target canvas at
/// replay, so cached text takes the native path too.</item>
/// </list>
/// </summary>
internal static class CanvasText
{
    /// <summary>Ascent used to place the baseline with the rectangle overload: the hhea ascent of Helvetica/Arial-class
    /// faces as Skia lays them out (measured: top-aligned box → baseline at top + 0.77 em).</summary>
    public const float FallbackAscent = 0.77f;

    /// <summary>Draws <paramref name="text"/> with its baseline at <paramref name="baseline"/>, anchored at
    /// <paramref name="x"/> by <paramref name="align"/> (start / middle / end).</summary>
    public static void Draw(ICanvas canvas, string? text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, Color color)
    {
        if (string.IsNullOrEmpty(text) || size <= 0 || color.Alpha <= 0) return;
        ArgumentNullException.ThrowIfNull(canvas);
        if (canvas is ITextCanvas logical)
        {
            logical.DrawText(text, x, baseline, align, font, size, color);
            return;
        }
#if IOS || MACCATALYST
        if (AppleText.TryDraw(canvas, text, x, baseline, align, font, size, color)) return;
#endif
        const float wide = 8192;
        float left = align switch
        {
            HorizontalAlignment.Center => x - wide / 2,
            HorizontalAlignment.Right => x - wide,
            _ => x,
        };
        canvas.Font = font ?? Microsoft.Maui.Graphics.Font.Default;
        canvas.FontSize = size;
        canvas.FontColor = color;
        canvas.DrawString(text, left, baseline - size * FallbackAscent, wide, size * 2, align, VerticalAlignment.Top, TextFlow.OverflowBounds);
    }

    /// <summary>
    /// The measurer that matches what <see cref="Draw"/> paints on <paramref name="canvas"/>: on iOS / Mac Catalyst
    /// the UIKit measurer (the platform canvas' own GetStringSize resolves fonts differently from how text is drawn);
    /// on a recording canvas its host's measurer (<c>PictureCanvas</c> cannot measure: <paramref name="fallback"/> or
    /// the approximation); otherwise the canvas itself.
    /// </summary>
    public static ITextMeasurer MeasurerFor(ICanvas canvas, ITextMeasurer? fallback = null)
    {
#if IOS || MACCATALYST
        _ = canvas;
        _ = fallback;
        return AppleTextMeasurer.Instance;
#else
        return canvas switch
        {
            DeferredCanvas d => d.Measurer,
            PictureCanvas => fallback ?? ApproximateTextMeasurer.Instance,
            null => fallback ?? ApproximateTextMeasurer.Instance,
            _ => new StringSizeTextMeasurer(canvas),
        };
#endif
    }

    /// <summary>A halo under text (SVG <c>paint-order: stroke</c>): the text in <paramref name="color"/> at offsets on two
    /// rings around the glyphs (16 copies), which reads as a round-joined stroke of half width
    /// <paramref name="radius"/>.</summary>
    public static void Halo(ICanvas canvas, string? text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, Color color, float radius)
    {
        if (string.IsNullOrEmpty(text) || radius <= 0) return;
        float inner = radius * 0.5f;
        for (int k = 0; k < 12; k++)
        {
            double a = k * Math.PI / 6;
            Draw(canvas, text, x + (float)(Math.Cos(a) * radius), baseline + (float)(Math.Sin(a) * radius), align, font, size, color);
        }
        for (int k = 0; k < 4; k++)
        {
            double a = k * Math.PI / 2 + Math.PI / 4;
            Draw(canvas, text, x + (float)(Math.Cos(a) * inner), baseline + (float)(Math.Sin(a) * inner), align, font, size, color);
        }
    }
}
