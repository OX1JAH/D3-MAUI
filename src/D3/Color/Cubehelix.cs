// Port of d3-color/src/cubehelix.js
namespace D3Net;

/// <summary>Internal parts of d3-color/src/cubehelix.js (Green's cubehelix constants and conversion).</summary>
internal static class CubehelixHelpers
{
    public const double A = -0.14861,
        B = +1.78277,
        C = -0.29227,
        D = -0.90649,
        E = +1.97294,
        ED = E * D,
        EB = E * B,
        BC_DA = B * C - D * A;

    /// <summary>JS <c>cubehelixConvert(o)</c>, with a string specifier already parsed by the caller (null = unparseable).</summary>
    public static Cubehelix CubehelixConvert(Color? o)
    {
        if (o is Cubehelix ch) return new Cubehelix(ch.H, ch.S, ch.L, ch.Opacity);
        if (o is not Rgb c) c = ColorHelpers.RgbConvert(o);
        double r = c.R / 255,
            g = c.G / 255,
            b = c.B / 255,
            l = (BC_DA * b + ED * r - EB * g) / (BC_DA + ED - EB),
            bl = b - l,
            k = (E * (g - l) - C * bl) / D,
            s = Math.Sqrt(k * k + bl * bl) / (E * l * (1 - l)), // NaN if l=0 or l=1
            h = Js.Truthy(s) ? Js.Atan2(k, bl) * ColorMath.degrees - 120 : double.NaN;
        return new Cubehelix(h < 0 ? h + 360 : h, s, l, c.Opacity);
    }
}

/// <summary>
/// A color in Dave Green's cubehelix color space (JS <c>d3.cubehelix</c>). Channels are public and mutable, as
/// in JS.
/// </summary>
public class Cubehelix : Color
{
    /// <summary>Hue in degrees; NaN means undefined.</summary>
    public double H;

    /// <summary>Saturation; NaN means undefined (treated as 0).</summary>
    public double S;

    /// <summary>Lightness, typically in [0, 1].</summary>
    public double L;

    /// <summary>JS <c>new Cubehelix</c> with no arguments: every channel, including opacity, is NaN.</summary>
    public Cubehelix() : this(double.NaN, double.NaN, double.NaN, double.NaN)
    {
    }

    /// <summary>JS <c>new Cubehelix(h, s, l, opacity)</c>: stores the channels as given.</summary>
    public Cubehelix(double h, double s, double l, double opacity)
    {
        H = h;
        S = s;
        L = l;
        Opacity = opacity;
    }

    /// <summary>Returns a copy with the given channels replaced (JS <c>cubehelix.copy({h, s, l, opacity})</c>).</summary>
    public Cubehelix Copy(double? h = null, double? s = null, double? l = null, double? opacity = null)
    {
        var c = (Cubehelix)Copy((IReadOnlyDictionary<string, double>?)null);
        if (h is { } hv) c.H = hv;
        if (s is { } sv) c.S = sv;
        if (l is { } lv) c.L = lv;
        if (opacity is { } ov) c.Opacity = ov;
        return c;
    }

    /// <inheritdoc/>
    protected override bool SetChannel(string name, double value)
    {
        switch (name)
        {
            case "h": H = value; return true;
            case "s": S = value; return true;
            case "l": L = value; return true;
            default: return base.SetChannel(name, value);
        }
    }

    /// <summary>Multiplies l by (1 / 0.7)^k (k defaults to 1).</summary>
    public override Cubehelix Brighter(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.brighter, kv) : ColorHelpers.brighter;
        return new Cubehelix(H, S, L * f, Opacity);
    }

    /// <summary>Multiplies l by 0.7^k (k defaults to 1).</summary>
    public override Cubehelix Darker(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.darker, kv) : ColorHelpers.darker;
        return new Cubehelix(H, S, L * f, Opacity);
    }

    /// <inheritdoc/>
    protected override Rgb RgbCore()
    {
        double h = double.IsNaN(H) ? 0 : (H + 120) * ColorMath.radians,
            l = +L,
            a = double.IsNaN(S) ? 0 : S * l * (1 - l),
            cosh = Js.Cos(h),
            sinh = Js.Sin(h);
        return new Rgb(
            255 * (l + a * (CubehelixHelpers.A * cosh + CubehelixHelpers.B * sinh)),
            255 * (l + a * (CubehelixHelpers.C * cosh + CubehelixHelpers.D * sinh)),
            255 * (l + a * (CubehelixHelpers.E * cosh)),
            Opacity
        );
    }
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new cubehelix color from channel values; opacity defaults to 1 when null.
    /// (JS <c>d3.cubehelix(h, s, l[, opacity])</c>.)
    /// </summary>
    public static D3Net.Cubehelix Cubehelix(double h, double s, double l, double? opacity = null) =>
        new D3Net.Cubehelix(h, s, l, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.cubehelix(h, s, l[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C#
    /// null channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Cubehelix Cubehelix(object? h, object? s, object? l, object? opacity = null) =>
        new D3Net.Cubehelix(ColorHelpers.Number(h), ColorHelpers.Number(s), ColorHelpers.Number(l), ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Parses the specifier and converts it to cubehelix; an invalid specifier gives all-NaN channels.
    /// (JS <c>d3.cubehelix(specifier)</c>.)
    /// </summary>
    public static D3Net.Cubehelix Cubehelix(string? specifier) => CubehelixHelpers.CubehelixConvert(ColorHelpers.Parse(specifier));

    /// <summary>Converts the color to cubehelix (always a new instance). (JS <c>d3.cubehelix(color)</c>.)</summary>
    public static D3Net.Cubehelix Cubehelix(D3Net.Color? color) => CubehelixHelpers.CubehelixConvert(color);
}
