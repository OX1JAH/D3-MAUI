using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// Readable label colours over a fill. Luminance and contrast follow WCAG 2 on the colour converted with the ported
/// d3-color (<c>d3.rgb</c>). The renderer also understands <c>fill="contrast-color(var(--accent))"</c> (CSS Color 5):
/// it resolves at paint time, so a theme switch keeps labels readable without re-rendering.
/// </summary>
public static class LabelColors
{
    /// <summary>The WCAG relative luminance (0 black … 1 white) of <paramref name="color"/> (alpha ignored).</summary>
    public static double Luminance(Color color)
    {
        ArgumentNullException.ThrowIfNull(color);
        var rgb = color.ToD3Color();
        return Luminance(rgb.R, rgb.G, rgb.B);
    }

    /// <summary>The WCAG relative luminance of a CSS colour (parsed with d3-color); NaN if it does not parse.</summary>
    public static double Luminance(string css)
    {
        var c = D3.Color(css);
        if (c is null) return double.NaN;
        var rgb = c.Rgb();
        return Luminance(rgb.R, rgb.G, rgb.B);
    }

    /// <summary>The WCAG contrast ratio (1…21) between two colours.</summary>
    public static double ContrastRatio(Color a, Color b)
    {
        double la = Luminance(a), lb = Luminance(b);
        return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
    }

    /// <summary>White or near-black, whichever reads better on <paramref name="background"/> (a semi-transparent
    /// background is composited over <paramref name="backdrop"/>, white by default).</summary>
    public static Color Contrast(Color background, Color? backdrop = null) => Contrast(background, Colors.White, Dark, backdrop);

    /// <summary><paramref name="onDark"/> or <paramref name="onLight"/> (the <c>--on-dark</c> / <c>--on-light</c>
    /// tokens), whichever has the higher contrast with <paramref name="background"/> (a semi-transparent background is
    /// composited over <paramref name="backdrop"/>, white by default).</summary>
    public static Color Contrast(Color background, Color onDark, Color onLight, Color? backdrop = null)
    {
        ArgumentNullException.ThrowIfNull(background);
        ArgumentNullException.ThrowIfNull(onDark);
        ArgumentNullException.ThrowIfNull(onLight);
        var bg = Composite(background, backdrop ?? Colors.White);
        return ContrastRatio(bg, onDark) >= ContrastRatio(bg, onLight) ? onDark : onLight;
    }

    /// <summary>The colour used for dark labels (near-black, softer than pure black on saturated fills).</summary>
    public static Color Dark { get; } = Color.FromRgb(0x14, 0x14, 0x14);

    internal static Color Composite(Color c, Color backdrop)
    {
        float a = c.Alpha;
        if (a >= 1) return c;
        return new Color(c.Red * a + backdrop.Red * (1 - a), c.Green * a + backdrop.Green * (1 - a), c.Blue * a + backdrop.Blue * (1 - a), 1);
    }

    private static double Luminance(double r, double g, double b)
    {
        static double Lin(double v)
        {
            v = double.IsNaN(v) ? 0 : Math.Clamp(v, 0, 255) / 255;
            return v <= 0.03928 ? v / 12.92 : Math.Pow((v + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Lin(r) + 0.7152 * Lin(g) + 0.0722 * Lin(b);
    }
}
