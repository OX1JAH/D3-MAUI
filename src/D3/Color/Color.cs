// Port of d3-color/src/color.js
using System.Globalization;
using System.Text.RegularExpressions;

namespace D3Net;

/// <summary>
/// Internal parts of d3-color/src/color.js: the brighter/darker factors, the CSS parsing regular expressions, the
/// named-color table and the conversion/clamping helpers. Not on <see cref="D3"/> (rules §2).
/// </summary>
internal static class ColorHelpers
{
    /// <summary>JS <c>darker</c> (0.7).</summary>
    public const double darker = 0.7;

    /// <summary>JS <c>brighter</c> (1 / darker).</summary>
    public const double brighter = 1 / darker;

    // JS "\s" is the ECMAScript WhiteSpace + LineTerminator set and "\d" is [0-9]; .NET's "\s"/"\d" are Unicode
    // classes, so both are spelled out. JS "$" (no m flag) matches only at the very end: .NET "\z".
    private const string ws = @"[\t\n\v\f\r    -     　﻿]";

    private const string reI = ws + @"*([+-]?[0-9]+)" + ws + "*";
    private const string reN = ws + @"*([+-]?(?:[0-9]*\.)?[0-9]+(?:[eE][+-]?[0-9]+)?)" + ws + "*";
    private const string reP = ws + @"*([+-]?(?:[0-9]*\.)?[0-9]+(?:[eE][+-]?[0-9]+)?)%" + ws + "*";

    private const RegexOptions options = RegexOptions.CultureInvariant;

    private static readonly Regex reHex = new(@"^#([0-9a-f]{3,8})\z", options);
    private static readonly Regex reRgbInteger = new($@"^rgb\({reI},{reI},{reI}\)\z", options);
    private static readonly Regex reRgbPercent = new($@"^rgb\({reP},{reP},{reP}\)\z", options);
    private static readonly Regex reRgbaInteger = new($@"^rgba\({reI},{reI},{reI},{reN}\)\z", options);
    private static readonly Regex reRgbaPercent = new($@"^rgba\({reP},{reP},{reP},{reN}\)\z", options);
    private static readonly Regex reHslPercent = new($@"^hsl\({reN},{reP},{reP}\)\z", options);
    private static readonly Regex reHslaPercent = new($@"^hsla\({reN},{reP},{reP},{reN}\)\z", options);

    /// <summary>The CSS Color Module Level 4 named colors (JS <c>named</c>), keyed by lower-case name.</summary>
    internal static readonly Dictionary<string, int> named = new(StringComparer.Ordinal)
    {
        ["aliceblue"] = 0xf0f8ff,
        ["antiquewhite"] = 0xfaebd7,
        ["aqua"] = 0x00ffff,
        ["aquamarine"] = 0x7fffd4,
        ["azure"] = 0xf0ffff,
        ["beige"] = 0xf5f5dc,
        ["bisque"] = 0xffe4c4,
        ["black"] = 0x000000,
        ["blanchedalmond"] = 0xffebcd,
        ["blue"] = 0x0000ff,
        ["blueviolet"] = 0x8a2be2,
        ["brown"] = 0xa52a2a,
        ["burlywood"] = 0xdeb887,
        ["cadetblue"] = 0x5f9ea0,
        ["chartreuse"] = 0x7fff00,
        ["chocolate"] = 0xd2691e,
        ["coral"] = 0xff7f50,
        ["cornflowerblue"] = 0x6495ed,
        ["cornsilk"] = 0xfff8dc,
        ["crimson"] = 0xdc143c,
        ["cyan"] = 0x00ffff,
        ["darkblue"] = 0x00008b,
        ["darkcyan"] = 0x008b8b,
        ["darkgoldenrod"] = 0xb8860b,
        ["darkgray"] = 0xa9a9a9,
        ["darkgreen"] = 0x006400,
        ["darkgrey"] = 0xa9a9a9,
        ["darkkhaki"] = 0xbdb76b,
        ["darkmagenta"] = 0x8b008b,
        ["darkolivegreen"] = 0x556b2f,
        ["darkorange"] = 0xff8c00,
        ["darkorchid"] = 0x9932cc,
        ["darkred"] = 0x8b0000,
        ["darksalmon"] = 0xe9967a,
        ["darkseagreen"] = 0x8fbc8f,
        ["darkslateblue"] = 0x483d8b,
        ["darkslategray"] = 0x2f4f4f,
        ["darkslategrey"] = 0x2f4f4f,
        ["darkturquoise"] = 0x00ced1,
        ["darkviolet"] = 0x9400d3,
        ["deeppink"] = 0xff1493,
        ["deepskyblue"] = 0x00bfff,
        ["dimgray"] = 0x696969,
        ["dimgrey"] = 0x696969,
        ["dodgerblue"] = 0x1e90ff,
        ["firebrick"] = 0xb22222,
        ["floralwhite"] = 0xfffaf0,
        ["forestgreen"] = 0x228b22,
        ["fuchsia"] = 0xff00ff,
        ["gainsboro"] = 0xdcdcdc,
        ["ghostwhite"] = 0xf8f8ff,
        ["gold"] = 0xffd700,
        ["goldenrod"] = 0xdaa520,
        ["gray"] = 0x808080,
        ["green"] = 0x008000,
        ["greenyellow"] = 0xadff2f,
        ["grey"] = 0x808080,
        ["honeydew"] = 0xf0fff0,
        ["hotpink"] = 0xff69b4,
        ["indianred"] = 0xcd5c5c,
        ["indigo"] = 0x4b0082,
        ["ivory"] = 0xfffff0,
        ["khaki"] = 0xf0e68c,
        ["lavender"] = 0xe6e6fa,
        ["lavenderblush"] = 0xfff0f5,
        ["lawngreen"] = 0x7cfc00,
        ["lemonchiffon"] = 0xfffacd,
        ["lightblue"] = 0xadd8e6,
        ["lightcoral"] = 0xf08080,
        ["lightcyan"] = 0xe0ffff,
        ["lightgoldenrodyellow"] = 0xfafad2,
        ["lightgray"] = 0xd3d3d3,
        ["lightgreen"] = 0x90ee90,
        ["lightgrey"] = 0xd3d3d3,
        ["lightpink"] = 0xffb6c1,
        ["lightsalmon"] = 0xffa07a,
        ["lightseagreen"] = 0x20b2aa,
        ["lightskyblue"] = 0x87cefa,
        ["lightslategray"] = 0x778899,
        ["lightslategrey"] = 0x778899,
        ["lightsteelblue"] = 0xb0c4de,
        ["lightyellow"] = 0xffffe0,
        ["lime"] = 0x00ff00,
        ["limegreen"] = 0x32cd32,
        ["linen"] = 0xfaf0e6,
        ["magenta"] = 0xff00ff,
        ["maroon"] = 0x800000,
        ["mediumaquamarine"] = 0x66cdaa,
        ["mediumblue"] = 0x0000cd,
        ["mediumorchid"] = 0xba55d3,
        ["mediumpurple"] = 0x9370db,
        ["mediumseagreen"] = 0x3cb371,
        ["mediumslateblue"] = 0x7b68ee,
        ["mediumspringgreen"] = 0x00fa9a,
        ["mediumturquoise"] = 0x48d1cc,
        ["mediumvioletred"] = 0xc71585,
        ["midnightblue"] = 0x191970,
        ["mintcream"] = 0xf5fffa,
        ["mistyrose"] = 0xffe4e1,
        ["moccasin"] = 0xffe4b5,
        ["navajowhite"] = 0xffdead,
        ["navy"] = 0x000080,
        ["oldlace"] = 0xfdf5e6,
        ["olive"] = 0x808000,
        ["olivedrab"] = 0x6b8e23,
        ["orange"] = 0xffa500,
        ["orangered"] = 0xff4500,
        ["orchid"] = 0xda70d6,
        ["palegoldenrod"] = 0xeee8aa,
        ["palegreen"] = 0x98fb98,
        ["paleturquoise"] = 0xafeeee,
        ["palevioletred"] = 0xdb7093,
        ["papayawhip"] = 0xffefd5,
        ["peachpuff"] = 0xffdab9,
        ["peru"] = 0xcd853f,
        ["pink"] = 0xffc0cb,
        ["plum"] = 0xdda0dd,
        ["powderblue"] = 0xb0e0e6,
        ["purple"] = 0x800080,
        ["rebeccapurple"] = 0x663399,
        ["red"] = 0xff0000,
        ["rosybrown"] = 0xbc8f8f,
        ["royalblue"] = 0x4169e1,
        ["saddlebrown"] = 0x8b4513,
        ["salmon"] = 0xfa8072,
        ["sandybrown"] = 0xf4a460,
        ["seagreen"] = 0x2e8b57,
        ["seashell"] = 0xfff5ee,
        ["sienna"] = 0xa0522d,
        ["silver"] = 0xc0c0c0,
        ["skyblue"] = 0x87ceeb,
        ["slateblue"] = 0x6a5acd,
        ["slategray"] = 0x708090,
        ["slategrey"] = 0x708090,
        ["snow"] = 0xfffafa,
        ["springgreen"] = 0x00ff7f,
        ["steelblue"] = 0x4682b4,
        ["tan"] = 0xd2b48c,
        ["teal"] = 0x008080,
        ["thistle"] = 0xd8bfd8,
        ["tomato"] = 0xff6347,
        ["turquoise"] = 0x40e0d0,
        ["violet"] = 0xee82ee,
        ["wheat"] = 0xf5deb3,
        ["white"] = 0xffffff,
        ["whitesmoke"] = 0xf5f5f5,
        ["yellow"] = 0xffff00,
        ["yellowgreen"] = 0x9acd32,
    };

    /// <summary>JS <c>color(format)</c>: parses a CSS color specifier; null if it is not a valid color.</summary>
    public static Color? Parse(string? format)
    {
        Match m;
        // JS: format = (format + "").trim().toLowerCase(); C# null stands for JS undefined.
        format = Js.ToLowerCase(Js.Trim(format ?? "undefined"));
        if ((m = reHex.Match(format)).Success)
        {
            var l = m.Groups[1].Length;
            var n = long.Parse(m.Groups[1].Value, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
            return l == 6 ? rgbn(n) // #ff0000
                : l == 3 ? new Rgb((n >> 8 & 0xf) | (n >> 4 & 0xf0), (n >> 4 & 0xf) | (n & 0xf0), ((n & 0xf) << 4) | (n & 0xf), 1) // #f00
                : l == 8 ? rgba(n >> 24 & 0xff, n >> 16 & 0xff, n >> 8 & 0xff, (double)(n & 0xff) / 0xff) // #ff000000
                : l == 4 ? rgba((n >> 12 & 0xf) | (n >> 8 & 0xf0), (n >> 8 & 0xf) | (n >> 4 & 0xf0), (n >> 4 & 0xf) | (n & 0xf0), (double)(((n & 0xf) << 4) | (n & 0xf)) / 0xff) // #f000
                : null; // invalid hex
        }
        if ((m = reRgbInteger.Match(format)).Success) return new Rgb(N(m, 1), N(m, 2), N(m, 3), 1); // rgb(255, 0, 0)
        if ((m = reRgbPercent.Match(format)).Success) return new Rgb(N(m, 1) * 255 / 100, N(m, 2) * 255 / 100, N(m, 3) * 255 / 100, 1); // rgb(100%, 0%, 0%)
        if ((m = reRgbaInteger.Match(format)).Success) return rgba(N(m, 1), N(m, 2), N(m, 3), N(m, 4)); // rgba(255, 0, 0, 1)
        if ((m = reRgbaPercent.Match(format)).Success) return rgba(N(m, 1) * 255 / 100, N(m, 2) * 255 / 100, N(m, 3) * 255 / 100, N(m, 4)); // rgb(100%, 0%, 0%, 1)
        if ((m = reHslPercent.Match(format)).Success) return hsla(N(m, 1), N(m, 2) / 100, N(m, 3) / 100, 1); // hsl(120, 50%, 50%)
        if ((m = reHslaPercent.Match(format)).Success) return hsla(N(m, 1), N(m, 2) / 100, N(m, 3) / 100, N(m, 4)); // hsla(120, 50%, 50%, 1)
        if (named.TryGetValue(format, out var value)) return rgbn(value);
        if (format == "transparent") return new Rgb(double.NaN, double.NaN, double.NaN, 0);
        return null;
    }

    /// <summary>JS unary <c>+m[i]</c> on a regex capture.</summary>
    private static double N(Match m, int i) => Js.ToNumber(m.Groups[i].Value);

    private static Rgb rgbn(long n)
    {
        return new Rgb(n >> 16 & 0xff, n >> 8 & 0xff, n & 0xff, 1);
    }

    private static Rgb rgba(double r, double g, double b, double a)
    {
        if (a <= 0) r = g = b = double.NaN;
        return new Rgb(r, g, b, a);
    }

    /// <summary>JS <c>rgbConvert(o)</c>, with a string specifier already parsed by the caller (null = unparseable).</summary>
    public static Rgb RgbConvert(Color? o)
    {
        if (o is null) return new Rgb();
        var c = o.Rgb();
        return new Rgb(c.R, c.G, c.B, c.Opacity);
    }

    /// <summary>JS <c>clampa(opacity)</c>.</summary>
    public static double clampa(double opacity)
    {
        return double.IsNaN(opacity) ? 1 : Js.Max(0, Js.Min(1, opacity));
    }

    /// <summary>JS <c>clampi(value)</c>.</summary>
    public static double clampi(double value)
    {
        return Js.Max(0, Js.Min(255, Or0(Js.Round(value))));
    }

    /// <summary>JS <c>x || 0</c> for a number: NaN, +0 and -0 become +0.</summary>
    public static double Or0(double x) => double.IsNaN(x) || x == 0 ? 0 : x;

    /// <summary>JS <c>hex(value)</c>.</summary>
    public static string hex(double value)
    {
        value = clampi(value);
        return (value < 16 ? "0" : "") + Js.ToStringRadix(value, 16);
    }

    private static Hsl hsla(double h, double s, double l, double a)
    {
        if (a <= 0) h = s = l = double.NaN;
        else if (l <= 0 || l >= 1) h = s = double.NaN;
        else if (s <= 0) h = double.NaN;
        return new Hsl(h, s, l, a);
    }

    /// <summary>JS <c>hslConvert(o)</c>, with a string specifier already parsed by the caller (null = unparseable).</summary>
    public static Hsl HslConvert(Color? o)
    {
        if (o is Hsl hsl) return new Hsl(hsl.H, hsl.S, hsl.L, hsl.Opacity);
        if (o is null) return new Hsl();
        var c = o.Rgb();
        double r = c.R / 255,
            g = c.G / 255,
            b = c.B / 255,
            min = Js.Min(r, g, b),
            max = Js.Max(r, g, b),
            h = double.NaN,
            s = max - min,
            l = (max + min) / 2;
        if (Js.Truthy(s))
        {
            if (r == max) h = (g - b) / s + (g < b ? 1 : 0) * 6;
            else if (g == max) h = (b - r) / s + 2;
            else h = (r - g) / s + 4;
            s /= l < 0.5 ? max + min : 2 - max - min;
            h *= 60;
        }
        else
        {
            s = l > 0 && l < 1 ? 0 : h;
        }
        return new Hsl(h, s, l, c.Opacity);
    }

    /// <summary>JS <c>clamph(value)</c>.</summary>
    public static double clamph(double value)
    {
        value = Or0(value) % 360;
        return value < 0 ? value + 360 : value;
    }

    /// <summary>JS <c>clampt(value)</c>.</summary>
    public static double clampt(double value)
    {
        return Js.Max(0, Js.Min(1, Or0(value)));
    }

    /* From FvD 13.37, CSS Color Module Level 3 */
    /// <summary>JS <c>hsl2rgb(h, m1, m2)</c>.</summary>
    public static double hsl2rgb(double h, double m1, double m2)
    {
        return (h < 60 ? m1 + (m2 - m1) * h / 60
            : h < 180 ? m2
            : h < 240 ? m1 + (m2 - m1) * (240 - h) / 60
            : m1) * 255;
    }

    /// <summary>JS unary <c>+x</c> for a runtime-typed channel argument; a C# null stands for JS undefined (NaN).</summary>
    public static double Number(object? x) => x is null ? double.NaN : Js.ToNumber(x);

    /// <summary>JS <c>opacity == null ? 1 : +opacity</c> for a runtime-typed opacity argument.</summary>
    public static double Opacity(object? x) => x is null ? 1 : Js.ToNumber(x);
}

/// <summary>
/// The base type of every d3-color color (JS <c>d3.color</c> prototype): <see cref="D3Net.Rgb"/>,
/// <see cref="Hsl"/>, <see cref="Lab"/>, <see cref="Hcl"/> and <see cref="Cubehelix"/>. Subclass it to add a
/// color space: implement <see cref="RgbCore"/>, <see cref="Brighter"/> and <see cref="Darker"/>.
/// </summary>
public abstract class Color
{
    /// <summary>The opacity channel, typically in [0, 1]; NaN means undefined (treated as 1 when formatting).</summary>
    public double Opacity;

    /// <summary>
    /// Returns a copy of this color (JS <c>color.copy(values)</c>). If <paramref name="channels"/> is specified,
    /// each entry (channel name as in JS, e.g. "r", "h", "opacity") overrides the copied value. Each subclass also
    /// has a strongly typed <c>Copy(…)</c> with optional named channel arguments.
    /// </summary>
    /// <exception cref="ArgumentException">A key is not a channel of this color space.</exception>
    public Color Copy(IReadOnlyDictionary<string, double>? channels = null)
    {
        var copy = (Color)MemberwiseClone();
        if (channels != null)
            foreach (var (name, value) in channels)
                if (!copy.SetChannel(name, value))
                    throw new ArgumentException($"Unknown channel \"{name}\" for {GetType().Name}.", nameof(channels));
        return copy;
    }

    /// <summary>Sets the channel with the given JS name; returns false if there is no such channel.</summary>
    protected virtual bool SetChannel(string name, double value)
    {
        if (name != "opacity") return false;
        Opacity = value;
        return true;
    }

    /// <summary>
    /// Returns a brighter copy of this color. If k is not specified, it defaults to 1. The behavior of this method
    /// depends on the implementing color space.
    /// </summary>
    public abstract Color Brighter(double? k = null);

    /// <summary>
    /// Returns a darker copy of this color. If k is not specified, it defaults to 1. The behavior of this method
    /// depends on the implementing color space.
    /// </summary>
    public abstract Color Darker(double? k = null);

    /// <summary>Returns the RGB equivalent of this color (JS <c>color.rgb()</c>). For RGB colors, that's this.</summary>
    public Rgb Rgb() => RgbCore();

    /// <summary>The color-space specific implementation of <see cref="Rgb()"/>.</summary>
    protected abstract Rgb RgbCore();

    /// <summary>
    /// Returns true if and only if the color is displayable on standard hardware: rounded RGB channel values are
    /// in [0, 255] and the opacity is in [0, 1].
    /// </summary>
    public virtual bool Displayable()
    {
        return Rgb().Displayable();
    }

    /// <summary>Deprecated alias of <see cref="FormatHex"/>.</summary>
    public string Hex() => FormatHex();

    /// <summary>Returns a hexadecimal string "#rrggbb" for this color's RGB equivalent (opacity ignored).</summary>
    public virtual string FormatHex()
    {
        return Rgb().FormatHex();
    }

    /// <summary>Returns a hexadecimal string "#rrggbbaa" for this color's RGB equivalent, including opacity.</summary>
    public virtual string FormatHex8()
    {
        return Rgb().FormatHex8();
    }

    /// <summary>Returns a string "hsl(…)" or "hsla(…)" for this color's HSL equivalent.</summary>
    public virtual string FormatHsl()
    {
        return ColorHelpers.HslConvert(this).FormatHsl();
    }

    /// <summary>Returns a string "rgb(…)" or "rgba(…)" for this color's RGB equivalent.</summary>
    public virtual string FormatRgb()
    {
        return Rgb().FormatRgb();
    }

    /// <summary>Same as <see cref="FormatRgb"/> (JS <c>color.toString()</c>, also used by <c>color + ""</c>).</summary>
    public override string ToString() => FormatRgb();
}

/// <summary>A color in the RGB color space (JS <c>d3.rgb</c>). Channels are public and mutable, as in JS.</summary>
public class Rgb : Color
{
    /// <summary>Red channel, typically in [0, 255]; NaN means undefined.</summary>
    public double R;

    /// <summary>Green channel, typically in [0, 255]; NaN means undefined.</summary>
    public double G;

    /// <summary>Blue channel, typically in [0, 255]; NaN means undefined.</summary>
    public double B;

    /// <summary>JS <c>new Rgb</c> with no arguments: every channel, including opacity, is NaN.</summary>
    public Rgb() : this(double.NaN, double.NaN, double.NaN, double.NaN)
    {
    }

    /// <summary>JS <c>new Rgb(r, g, b, opacity)</c>: stores the channels as given (no defaulting, no clamping).</summary>
    public Rgb(double r, double g, double b, double opacity)
    {
        R = r;
        G = g;
        B = b;
        Opacity = opacity;
    }

    /// <summary>Returns a copy with the given channels replaced (JS <c>rgb.copy({r, g, b, opacity})</c>).</summary>
    public Rgb Copy(double? r = null, double? g = null, double? b = null, double? opacity = null)
    {
        var c = (Rgb)Copy((IReadOnlyDictionary<string, double>?)null);
        if (r is { } rv) c.R = rv;
        if (g is { } gv) c.G = gv;
        if (b is { } bv) c.B = bv;
        if (opacity is { } ov) c.Opacity = ov;
        return c;
    }

    /// <inheritdoc/>
    protected override bool SetChannel(string name, double value)
    {
        switch (name)
        {
            case "r": R = value; return true;
            case "g": G = value; return true;
            case "b": B = value; return true;
            default: return base.SetChannel(name, value);
        }
    }

    /// <summary>Multiplies r, g and b by (1 / 0.7)^k (k defaults to 1).</summary>
    public override Rgb Brighter(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.brighter, kv) : ColorHelpers.brighter;
        return new Rgb(R * f, G * f, B * f, Opacity);
    }

    /// <summary>Multiplies r, g and b by 0.7^k (k defaults to 1).</summary>
    public override Rgb Darker(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.darker, kv) : ColorHelpers.darker;
        return new Rgb(R * f, G * f, B * f, Opacity);
    }

    /// <summary>Returns this.</summary>
    protected override Rgb RgbCore()
    {
        return this;
    }

    /// <summary>
    /// Returns a new RGB color where r, g and b are rounded and clamped to [0, 255] and opacity is clamped to
    /// [0, 1] (undefined channels become 0; undefined opacity becomes 1).
    /// </summary>
    public Rgb Clamp()
    {
        return new Rgb(ColorHelpers.clampi(R), ColorHelpers.clampi(G), ColorHelpers.clampi(B), ColorHelpers.clampa(Opacity));
    }

    /// <inheritdoc/>
    public override bool Displayable()
    {
        return (-0.5 <= R && R < 255.5)
            && (-0.5 <= G && G < 255.5)
            && (-0.5 <= B && B < 255.5)
            && (0 <= Opacity && Opacity <= 1);
    }

    /// <inheritdoc/>
    public override string FormatHex()
    {
        return "#" + ColorHelpers.hex(R) + ColorHelpers.hex(G) + ColorHelpers.hex(B);
    }

    /// <inheritdoc/>
    public override string FormatHex8()
    {
        return "#" + ColorHelpers.hex(R) + ColorHelpers.hex(G) + ColorHelpers.hex(B)
            + ColorHelpers.hex((double.IsNaN(Opacity) ? 1 : Opacity) * 255);
    }

    /// <inheritdoc/>
    public override string FormatRgb()
    {
        var a = ColorHelpers.clampa(Opacity);
        return (a == 1 ? "rgb(" : "rgba(")
            + Js.NumberToString(ColorHelpers.clampi(R)) + ", "
            + Js.NumberToString(ColorHelpers.clampi(G)) + ", "
            + Js.NumberToString(ColorHelpers.clampi(B))
            + (a == 1 ? ")" : ", " + Js.NumberToString(a) + ")");
    }
}

/// <summary>A color in the HSL color space (JS <c>d3.hsl</c>). Channels are public and mutable, as in JS.</summary>
public class Hsl : Color
{
    /// <summary>Hue in degrees (not wrapped); NaN means undefined (achromatic).</summary>
    public double H;

    /// <summary>Saturation, typically in [0, 1]; NaN means undefined.</summary>
    public double S;

    /// <summary>Lightness, typically in [0, 1]; NaN means undefined.</summary>
    public double L;

    /// <summary>JS <c>new Hsl</c> with no arguments: every channel, including opacity, is NaN.</summary>
    public Hsl() : this(double.NaN, double.NaN, double.NaN, double.NaN)
    {
    }

    /// <summary>JS <c>new Hsl(h, s, l, opacity)</c>: stores the channels as given.</summary>
    public Hsl(double h, double s, double l, double opacity)
    {
        H = h;
        S = s;
        L = l;
        Opacity = opacity;
    }

    /// <summary>Returns a copy with the given channels replaced (JS <c>hsl.copy({h, s, l, opacity})</c>).</summary>
    public Hsl Copy(double? h = null, double? s = null, double? l = null, double? opacity = null)
    {
        var c = (Hsl)Copy((IReadOnlyDictionary<string, double>?)null);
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
    public override Hsl Brighter(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.brighter, kv) : ColorHelpers.brighter;
        return new Hsl(H, S, L * f, Opacity);
    }

    /// <summary>Multiplies l by 0.7^k (k defaults to 1).</summary>
    public override Hsl Darker(double? k = null)
    {
        var f = k is { } kv ? Js.Pow(ColorHelpers.darker, kv) : ColorHelpers.darker;
        return new Hsl(H, S, L * f, Opacity);
    }

    /// <inheritdoc/>
    protected override Rgb RgbCore()
    {
        double h = H % 360 + (H < 0 ? 1 : 0) * 360,
            s = double.IsNaN(h) || double.IsNaN(S) ? 0 : S,
            l = L,
            m2 = l + (l < 0.5 ? l : 1 - l) * s,
            m1 = 2 * l - m2;
        return new Rgb(
            ColorHelpers.hsl2rgb(h >= 240 ? h - 240 : h + 120, m1, m2),
            ColorHelpers.hsl2rgb(h, m1, m2),
            ColorHelpers.hsl2rgb(h < 120 ? h + 240 : h - 120, m1, m2),
            Opacity
        );
    }

    /// <summary>
    /// Returns a new HSL color where h is wrapped to [0, 360), s and l are clamped to [0, 1] and opacity is clamped
    /// to [0, 1] (undefined channels become 0; undefined opacity becomes 1).
    /// </summary>
    public Hsl Clamp()
    {
        return new Hsl(ColorHelpers.clamph(H), ColorHelpers.clampt(S), ColorHelpers.clampt(L), ColorHelpers.clampa(Opacity));
    }

    /// <inheritdoc/>
    public override bool Displayable()
    {
        return (0 <= S && S <= 1 || double.IsNaN(S))
            && (0 <= L && L <= 1)
            && (0 <= Opacity && Opacity <= 1);
    }

    /// <inheritdoc/>
    public override string FormatHsl()
    {
        var a = ColorHelpers.clampa(Opacity);
        return (a == 1 ? "hsl(" : "hsla(")
            + Js.NumberToString(ColorHelpers.clamph(H)) + ", "
            + Js.NumberToString(ColorHelpers.clampt(S) * 100) + "%, "
            + Js.NumberToString(ColorHelpers.clampt(L) * 100) + "%"
            + (a == 1 ? ")" : ", " + Js.NumberToString(a) + ")");
    }
}

public static partial class D3
{
    /// <summary>
    /// Parses the specified CSS Color Module Level 3 specifier string, returning an <see cref="D3Net.Rgb"/> or
    /// <see cref="D3Net.Hsl"/> color, or null if the specifier is not valid. Accepts rgb(…), rgba(…), hsl(…),
    /// hsla(…), #rgb, #rgba, #rrggbb, #rrggbbaa, named colors and "transparent"; leading/trailing white space and
    /// case are ignored. (JS <c>d3.color(specifier)</c>.)
    /// </summary>
    public static D3Net.Color? Color(string? specifier) => ColorHelpers.Parse(specifier);

    /// <summary>
    /// Constructs a new RGB color from channel values; opacity defaults to 1 when null. Channels are neither
    /// rounded nor clamped. (JS <c>d3.rgb(r, g, b[, opacity])</c>.)
    /// </summary>
    public static D3Net.Rgb Rgb(double r, double g, double b, double? opacity = null) =>
        new D3Net.Rgb(r, g, b, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.rgb(r, g, b[, opacity])</c> with runtime-typed arguments coerced like JS unary plus (strings are
    /// parsed); a C# null channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Rgb Rgb(object? r, object? g, object? b, object? opacity = null) =>
        new D3Net.Rgb(ColorHelpers.Number(r), ColorHelpers.Number(g), ColorHelpers.Number(b), ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Parses the specifier with <see cref="Color(string?)"/> and converts it to RGB. If it is not valid, every
    /// channel (including opacity) is NaN. (JS <c>d3.rgb(specifier)</c>.)
    /// </summary>
    public static D3Net.Rgb Rgb(string? specifier) => ColorHelpers.RgbConvert(ColorHelpers.Parse(specifier));

    /// <summary>
    /// Converts the color to RGB (a new instance, even if it already is RGB); a null color gives all-NaN channels.
    /// (JS <c>d3.rgb(color)</c>.)
    /// </summary>
    public static D3Net.Rgb Rgb(D3Net.Color? color) => ColorHelpers.RgbConvert(color);

    /// <summary>
    /// Constructs a new HSL color from channel values; opacity defaults to 1 when null.
    /// (JS <c>d3.hsl(h, s, l[, opacity])</c>.)
    /// </summary>
    public static D3Net.Hsl Hsl(double h, double s, double l, double? opacity = null) =>
        new D3Net.Hsl(h, s, l, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.hsl(h, s, l[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C# null
    /// channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Hsl Hsl(object? h, object? s, object? l, object? opacity = null) =>
        new D3Net.Hsl(ColorHelpers.Number(h), ColorHelpers.Number(s), ColorHelpers.Number(l), ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Parses the specifier and converts it to HSL; an invalid specifier gives all-NaN channels. Achromatic colors
    /// get an undefined (NaN) hue, and black and white an undefined saturation. (JS <c>d3.hsl(specifier)</c>.)
    /// </summary>
    public static D3Net.Hsl Hsl(string? specifier) => ColorHelpers.HslConvert(ColorHelpers.Parse(specifier));

    /// <summary>Converts the color to HSL (always a new instance). (JS <c>d3.hsl(color)</c>.)</summary>
    public static D3Net.Hsl Hsl(D3Net.Color? color) => ColorHelpers.HslConvert(color);
}
