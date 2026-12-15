#if IOS || MACCATALYST
using System.Collections.Concurrent;
using CoreGraphics;
using Foundation;
using Microsoft.Maui.Graphics.Platform;
using UIKit;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// Text on iOS / Mac Catalyst: real UIFonts for CSS families, weights and styles (the system font through the system
/// font API — never by its private ".SFNS" name, which CoreText answers with Times), measured and drawn with UIKit
/// string drawing so layout and pixels agree.
/// </summary>
internal static class AppleText
{
    private static readonly ConcurrentDictionary<(string Name, int Weight, bool Italic, float Size), UIFont> Fonts = new();

    private static bool IsSystem(string name) =>
        name.Length == 0 || name.StartsWith('.') || name.Equals("sans-serif", StringComparison.OrdinalIgnoreCase)
        || name.Equals("system-ui", StringComparison.OrdinalIgnoreCase) || name.Equals("-apple-system", StringComparison.OrdinalIgnoreCase)
        || name.Equals("BlinkMacSystemFont", StringComparison.OrdinalIgnoreCase) || name.Equals("ui-sans-serif", StringComparison.OrdinalIgnoreCase)
        || name.Equals("San Francisco", StringComparison.OrdinalIgnoreCase) || name.Equals("SF Pro", StringComparison.OrdinalIgnoreCase);

    private static UIFontWeight Weight(int w) => w switch
    {
        <= 150 => UIFontWeight.UltraLight,
        <= 250 => UIFontWeight.Thin,
        <= 350 => UIFontWeight.Light,
        <= 450 => UIFontWeight.Regular,
        <= 550 => UIFontWeight.Medium,
        <= 650 => UIFontWeight.Semibold,
        <= 750 => UIFontWeight.Bold,
        <= 850 => UIFontWeight.Heavy,
        _ => UIFontWeight.Black,
    };

    /// <summary>The UIFont for a MAUI font description: the system font (by weight) for unnamed / generic families; a
    /// registered or installed font by PostScript name, else by family with the weight and style applied.</summary>
    public static UIFont FontFor(IFont? font, float size)
    {
        string name = font?.Name ?? "";
        int weight = font?.Weight ?? 400;
        bool italic = font?.StyleType is FontStyleType.Italic or FontStyleType.Oblique;
        size = Math.Max(1, size);
        return Fonts.GetOrAdd((name, weight, italic, size), static key =>
        {
            var (n, w, it, s) = key;
            UIFont f;
            if (IsSystem(n))
            {
                f = UIFont.SystemFontOfSize(s, Weight(w));
            }
            else
            {
                f = UIFont.FromName(n, s) ?? FromFamily(n, w, s) ?? UIFont.SystemFontOfSize(s, Weight(w));
            }
            var traits = f.FontDescriptor.SymbolicTraits;
            var wanted = traits;
            if (it) wanted |= UIFontDescriptorSymbolicTraits.Italic;
            // A named face without its own bold cut: ask the family for the bold trait.
            if (!IsSystem(n) && w >= 600) wanted |= UIFontDescriptorSymbolicTraits.Bold;
            if (wanted != traits && f.FontDescriptor.CreateWithTraits(wanted) is { } d) f = UIFont.FromDescriptor(d, s);
            return f;
        });
    }

    private static UIFont? FromFamily(string family, int weight, float size)
    {
        var names = UIFont.FontNamesForFamilyName(family);
        if (names is null || names.Length == 0) return null;
        // The face whose weight is closest (regular first for 400).
        UIFont? best = null;
        double bestScore = double.MaxValue;
        foreach (var n in names)
        {
            if (UIFont.FromName(n, size) is not { } f) continue;
            bool bold = f.FontDescriptor.SymbolicTraits.HasFlag(UIFontDescriptorSymbolicTraits.Bold);
            bool italic = f.FontDescriptor.SymbolicTraits.HasFlag(UIFontDescriptorSymbolicTraits.Italic);
            double score = Math.Abs((bold ? 700 : 400) - weight) + (italic ? 1000 : 0);
            if (score < bestScore) { bestScore = score; best = f; }
        }
        return best;
    }

    private static UIStringAttributes Attributes(UIFont font, Color color) => new()
    {
        Font = font,
        ForegroundColor = UIColor.FromRGBA(color.Red, color.Green, color.Blue, color.Alpha),
    };

    /// <summary>The advance width and line height (UIKit's own measure of what it draws).</summary>
    public static Microsoft.Maui.Graphics.SizeF Measure(string text, IFont? font, float size)
    {
        var f = FontFor(font, size);
        if (string.IsNullOrEmpty(text)) return new Microsoft.Maui.Graphics.SizeF(0, (float)f.LineHeight);
        using var s = new NSString(text);
        var r = s.GetSizeUsingAttributes(new UIStringAttributes { Font = f });
        return new Microsoft.Maui.Graphics.SizeF((float)r.Width, (float)f.LineHeight);
    }

    /// <summary>The font's ascent and descent (positive, px).</summary>
    public static (float Ascent, float Descent) Metrics(IFont? font, float size)
    {
        var f = FontFor(font, size);
        return ((float)f.Ascender, (float)-f.Descender);
    }

    private static CGContext? ContextOf(ICanvas canvas)
    {
        for (int i = 0; i < 4; i++)
        {
            switch (canvas)
            {
                case PlatformCanvas pc:
                    return pc.Context;
                case ScalingCanvas sc:
                    canvas = sc.ParentCanvas;
                    continue;
                default:
                    return null;
            }
        }
        return null;
    }

    /// <summary>Draws natively when <paramref name="canvas"/> is the CoreGraphics platform canvas; false otherwise.</summary>
    public static bool TryDraw(ICanvas canvas, string text, float x, float baseline, HorizontalAlignment align, IFont? font, float size, Color color)
    {
        if (ContextOf(canvas) is not { } ctx) return false;
        var f = FontFor(font, size);
        using var s = new NSString(text);
        var attrs = Attributes(f, color);
        double w = s.GetSizeUsingAttributes(attrs).Width;
        double left = align switch
        {
            HorizontalAlignment.Center => x - w / 2,
            HorizontalAlignment.Right => x - w,
            _ => x,
        };
        // UIKit draws at the top of the line box: the baseline is Ascender below it. The canvas' CGContext is
        // flipped like a UIKit context, so this also honours the canvas' transform (rotated axis titles), alpha and
        // clip.
        UIGraphics.PushContext(ctx);
        try
        {
            s.DrawString(new CGPoint(left, baseline - f.Ascender), attrs);
        }
        finally
        {
            UIGraphics.PopContext();
        }
        return true;
    }
}

/// <summary>The default measurer on iOS / Mac Catalyst (see <see cref="AppleText"/>).</summary>
internal sealed class AppleTextMeasurer : ITextMeasurer
{
    public static AppleTextMeasurer Instance { get; } = new();

    public Microsoft.Maui.Graphics.SizeF Measure(string text, IFont font, float fontSize) => AppleText.Measure(text, font, fontSize);
}
#endif
