using System.Globalization;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui;

/// <summary>
/// Conversions between D3 colours (<see cref="D3Net.Color"/> and CSS colour strings, as d3-color, d3-interpolate and
/// d3-scale-chromatic produce them) and <see cref="Microsoft.Maui.Graphics.Color"/>.
/// </summary>
public static class MauiColors
{
    /// <summary>Converts a D3 colour (any space) to a MAUI colour; channels are clamped, NaN channels become 0.</summary>
    public static MColor ToMauiColor(this D3Net.Color color)
    {
        ArgumentNullException.ThrowIfNull(color);
        var rgb = color.Rgb();
        return new MColor(Channel(rgb.R), Channel(rgb.G), Channel(rgb.B), Alpha(rgb.Opacity));
    }

    /// <summary>Converts a MAUI colour to a D3 <see cref="Rgb"/> (0–255 channels, opacity 0–1).</summary>
    public static Rgb ToD3Color(this MColor color)
    {
        ArgumentNullException.ThrowIfNull(color);
        return new Rgb(color.Red * 255.0, color.Green * 255.0, color.Blue * 255.0, color.Alpha);
    }

    /// <summary>
    /// The CSS form of a MAUI colour, <c>rgb(r, g, b)</c> or <c>rgba(r, g, b, a)</c> (what d3-color's
    /// <c>formatRgb</c> writes), for use in D3 attributes and interpolators.
    /// </summary>
    public static string ToCss(this MColor color) => color.ToD3Color().FormatRgb();

    /// <summary>
    /// Parses a CSS colour (named colours, <c>#rgb</c>, <c>#rgba</c>, <c>#rrggbb</c>, <c>#rrggbbaa</c>, <c>rgb()</c>,
    /// <c>rgba()</c>, <c>hsl()</c>, <c>hsla()</c>, <c>transparent</c>) with d3-color's parser.
    /// </summary>
    /// <returns>False for null, <c>none</c>, <c>currentColor</c>, <c>var()</c> or anything else d3-color rejects.</returns>
    public static bool TryParseCss(string? css, out MColor color)
    {
        color = Microsoft.Maui.Graphics.Colors.Transparent;
        if (string.IsNullOrWhiteSpace(css)) return false;
        var c = D3.Color(css);
        if (c is null) return false;
        var rgb = c.Rgb();
        if (double.IsNaN(rgb.R) && double.IsNaN(rgb.G) && double.IsNaN(rgb.B))
        {
            // d3-color parses "transparent" as rgb(NaN, NaN, NaN, 0).
            color = new MColor(0, 0, 0, Alpha(rgb.Opacity));
            return true;
        }
        color = c.ToMauiColor();
        return true;
    }

    /// <summary>Parses a CSS colour (see <see cref="TryParseCss"/>), or returns null.</summary>
    public static MColor? ParseCss(string? css) => TryParseCss(css, out var c) ? c : null;

    /// <summary>Returns <paramref name="color"/> with its alpha multiplied by <paramref name="opacity"/>.</summary>
    public static MColor WithOpacity(this MColor color, double opacity)
    {
        ArgumentNullException.ThrowIfNull(color);
        return opacity >= 1 ? color : new MColor(color.Red, color.Green, color.Blue, (float)(color.Alpha * Math.Clamp(opacity, 0, 1)));
    }

    /// <summary>Formats a number for CSS/SVG text (invariant culture, no exponent for ordinary values).</summary>
    internal static string Css(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);

    private static float Channel(double v) => double.IsNaN(v) ? 0 : (float)(Math.Clamp(Math.Round(v), 0, 255) / 255.0);

    private static float Alpha(double v) => double.IsNaN(v) ? 1 : (float)Math.Clamp(v, 0, 1);
}
