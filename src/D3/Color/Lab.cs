// Port of d3-color/src/lab.js
namespace D3Net;

/// <summary>Internal parts of d3-color/src/lab.js (CIELAB constants and conversions).</summary>
internal static class LabHelpers
{
    // https://observablehq.com/@mbostock/lab-and-rgb
    public const double K = 18,
        Xn = 0.96422,
        Yn = 1,
        Zn = 0.82521,
        t0 = 4.0 / 29,
        t1 = 6.0 / 29,
        t2 = 3 * t1 * t1,
        t3 = t1 * t1 * t1;

    /// <summary>JS <c>labConvert(o)</c>, with a string specifier already parsed by the caller (null = unparseable).</summary>
    public static Lab LabConvert(Color? o)
    {
        if (o is Lab lab) return new Lab(lab.L, lab.A, lab.B, lab.Opacity);
        if (o is Hcl hcl) return hcl2lab(hcl);
        if (o is not Rgb c) c = ColorHelpers.RgbConvert(o);
        double r = rgb2lrgb(c.R),
            g = rgb2lrgb(c.G),
            b = rgb2lrgb(c.B),
            y = xyz2lab((0.2225045 * r + 0.7168786 * g + 0.0606169 * b) / Yn), x, z;
        if (r == g && g == b) x = z = y;
        else
        {
            x = xyz2lab((0.4360747 * r + 0.3850649 * g + 0.1430804 * b) / Xn);
            z = xyz2lab((0.0139322 * r + 0.0971045 * g + 0.7141733 * b) / Zn);
        }
        return new Lab(116 * y - 16, 500 * (x - y), 200 * (y - z), c.Opacity);
    }

    public static double xyz2lab(double t)
    {
        return t > t3 ? Js.Pow(t, 1.0 / 3) : t / t2 + t0;
    }

    public static double lab2xyz(double t)
    {
        return t > t1 ? t * t * t : t2 * (t - t0);
    }

    public static double lrgb2rgb(double x)
    {
        return 255 * (x <= 0.0031308 ? 12.92 * x : 1.055 * Js.Pow(x, 1 / 2.4) - 0.055);
    }

    public static double rgb2lrgb(double x)
    {
        return (x /= 255) <= 0.04045 ? x / 12.92 : Js.Pow((x + 0.055) / 1.055, 2.4);
    }

    /// <summary>JS <c>hclConvert(o)</c>, with a string specifier already parsed by the caller (null = unparseable).</summary>
    public static Hcl HclConvert(Color? o)
    {
        if (o is Hcl hcl) return new Hcl(hcl.H, hcl.C, hcl.L, hcl.Opacity);
        if (o is not Lab lab) lab = LabConvert(o);
        if (lab.A == 0 && lab.B == 0) return new Hcl(double.NaN, 0 < lab.L && lab.L < 100 ? 0 : double.NaN, lab.L, lab.Opacity);
        var h = Js.Atan2(lab.B, lab.A) * ColorMath.degrees;
        return new Hcl(h < 0 ? h + 360 : h, Math.Sqrt(lab.A * lab.A + lab.B * lab.B), lab.L, lab.Opacity);
    }

    public static Lab hcl2lab(Hcl o)
    {
        if (double.IsNaN(o.H)) return new Lab(o.L, 0, 0, o.Opacity);
        var h = o.H * ColorMath.radians;
        return new Lab(o.L, Js.Cos(h) * o.C, Js.Sin(h) * o.C, o.Opacity);
    }
}

/// <summary>
/// A color in the CIELAB color space (JS <c>d3.lab</c>), using the D50 reference white. Channels are public and
/// mutable, as in JS.
/// </summary>
public class Lab : Color
{
    /// <summary>Lightness, typically in [0, 100]; NaN means undefined.</summary>
    public double L;

    /// <summary>The a* (green–red) channel, typically in [-160, +160]; NaN means undefined (treated as 0).</summary>
    public double A;

    /// <summary>The b* (blue–yellow) channel, typically in [-160, +160]; NaN means undefined (treated as 0).</summary>
    public double B;

    /// <summary>JS <c>new Lab</c> with no arguments: every channel, including opacity, is NaN.</summary>
    public Lab() : this(double.NaN, double.NaN, double.NaN, double.NaN)
    {
    }

    /// <summary>JS <c>new Lab(l, a, b, opacity)</c>: stores the channels as given.</summary>
    public Lab(double l, double a, double b, double opacity)
    {
        L = l;
        A = a;
        B = b;
        Opacity = opacity;
    }

    /// <summary>Returns a copy with the given channels replaced (JS <c>lab.copy({l, a, b, opacity})</c>).</summary>
    public Lab Copy(double? l = null, double? a = null, double? b = null, double? opacity = null)
    {
        var c = (Lab)Copy((IReadOnlyDictionary<string, double>?)null);
        if (l is { } lv) c.L = lv;
        if (a is { } av) c.A = av;
        if (b is { } bv) c.B = bv;
        if (opacity is { } ov) c.Opacity = ov;
        return c;
    }

    /// <inheritdoc/>
    protected override bool SetChannel(string name, double value)
    {
        switch (name)
        {
            case "l": L = value; return true;
            case "a": A = value; return true;
            case "b": B = value; return true;
            default: return base.SetChannel(name, value);
        }
    }

    /// <summary>Adds 18 × k to the lightness (k defaults to 1).</summary>
    public override Lab Brighter(double? k = null)
    {
        return new Lab(L + LabHelpers.K * (k ?? 1), A, B, Opacity);
    }

    /// <summary>Subtracts 18 × k from the lightness (k defaults to 1).</summary>
    public override Lab Darker(double? k = null)
    {
        return new Lab(L - LabHelpers.K * (k ?? 1), A, B, Opacity);
    }

    /// <inheritdoc/>
    protected override Rgb RgbCore()
    {
        double y = (L + 16) / 116,
            x = double.IsNaN(A) ? y : y + A / 500,
            z = double.IsNaN(B) ? y : y - B / 200;
        x = LabHelpers.Xn * LabHelpers.lab2xyz(x);
        y = LabHelpers.Yn * LabHelpers.lab2xyz(y);
        z = LabHelpers.Zn * LabHelpers.lab2xyz(z);
        return new Rgb(
            LabHelpers.lrgb2rgb(3.1338561 * x - 1.6168667 * y - 0.4906146 * z),
            LabHelpers.lrgb2rgb(-0.9787684 * x + 1.9161415 * y + 0.0334540 * z),
            LabHelpers.lrgb2rgb(0.0719453 * x - 0.2289914 * y + 1.4052427 * z),
            Opacity
        );
    }
}

/// <summary>
/// A color in the CIELCh_ab color space (JS <c>d3.hcl</c> / <c>d3.lch</c>), the polar form of
/// <see cref="Lab"/>. Channels are public and mutable, as in JS.
/// </summary>
public class Hcl : Color
{
    /// <summary>Hue in degrees (not wrapped); NaN means undefined (achromatic).</summary>
    public double H;

    /// <summary>Chroma, typically in [0, 230]; NaN means undefined.</summary>
    public double C;

    /// <summary>Luminance, typically in [0, 100]; NaN means undefined.</summary>
    public double L;

    /// <summary>JS <c>new Hcl</c> with no arguments: every channel, including opacity, is NaN.</summary>
    public Hcl() : this(double.NaN, double.NaN, double.NaN, double.NaN)
    {
    }

    /// <summary>JS <c>new Hcl(h, c, l, opacity)</c>: stores the channels as given.</summary>
    public Hcl(double h, double c, double l, double opacity)
    {
        H = h;
        C = c;
        L = l;
        Opacity = opacity;
    }

    /// <summary>Returns a copy with the given channels replaced (JS <c>hcl.copy({h, c, l, opacity})</c>).</summary>
    public Hcl Copy(double? h = null, double? c = null, double? l = null, double? opacity = null)
    {
        var x = (Hcl)Copy((IReadOnlyDictionary<string, double>?)null);
        if (h is { } hv) x.H = hv;
        if (c is { } cv) x.C = cv;
        if (l is { } lv) x.L = lv;
        if (opacity is { } ov) x.Opacity = ov;
        return x;
    }

    /// <inheritdoc/>
    protected override bool SetChannel(string name, double value)
    {
        switch (name)
        {
            case "h": H = value; return true;
            case "c": C = value; return true;
            case "l": L = value; return true;
            default: return base.SetChannel(name, value);
        }
    }

    /// <summary>Adds 18 × k to the luminance (k defaults to 1).</summary>
    public override Hcl Brighter(double? k = null)
    {
        return new Hcl(H, C, L + LabHelpers.K * (k ?? 1), Opacity);
    }

    /// <summary>Subtracts 18 × k from the luminance (k defaults to 1).</summary>
    public override Hcl Darker(double? k = null)
    {
        return new Hcl(H, C, L - LabHelpers.K * (k ?? 1), Opacity);
    }

    /// <inheritdoc/>
    protected override Rgb RgbCore()
    {
        return LabHelpers.hcl2lab(this).Rgb();
    }
}

public static partial class D3
{
    /// <summary>
    /// Constructs a new achromatic CIELAB color with lightness l and a = b = 0; opacity defaults to 1 when null.
    /// (JS <c>d3.gray(l[, opacity])</c>.)
    /// </summary>
    public static D3Net.Lab Gray(double l, double? opacity = null) => new D3Net.Lab(l, 0, 0, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.gray(l[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C# null l stands
    /// for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Lab Gray(object? l, object? opacity = null) =>
        new D3Net.Lab(ColorHelpers.Number(l), 0, 0, ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Constructs a new CIELAB color from channel values; opacity defaults to 1 when null.
    /// (JS <c>d3.lab(l, a, b[, opacity])</c>.)
    /// </summary>
    public static D3Net.Lab Lab(double l, double a, double b, double? opacity = null) =>
        new D3Net.Lab(l, a, b, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.lab(l, a, b[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C# null
    /// channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Lab Lab(object? l, object? a, object? b, object? opacity = null) =>
        new D3Net.Lab(ColorHelpers.Number(l), ColorHelpers.Number(a), ColorHelpers.Number(b), ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Parses the specifier and converts it to CIELAB; an invalid specifier gives all-NaN channels.
    /// (JS <c>d3.lab(specifier)</c>.)
    /// </summary>
    public static D3Net.Lab Lab(string? specifier) => LabHelpers.LabConvert(ColorHelpers.Parse(specifier));

    /// <summary>Converts the color to CIELAB (always a new instance). (JS <c>d3.lab(color)</c>.)</summary>
    public static D3Net.Lab Lab(D3Net.Color? color) => LabHelpers.LabConvert(color);

    /// <summary>
    /// Constructs a new CIELCh_ab color from channel values; opacity defaults to 1 when null.
    /// (JS <c>d3.hcl(h, c, l[, opacity])</c>.)
    /// </summary>
    public static D3Net.Hcl Hcl(double h, double c, double l, double? opacity = null) =>
        new D3Net.Hcl(h, c, l, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.hcl(h, c, l[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C# null
    /// channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Hcl Hcl(object? h, object? c, object? l, object? opacity = null) =>
        new D3Net.Hcl(ColorHelpers.Number(h), ColorHelpers.Number(c), ColorHelpers.Number(l), ColorHelpers.Opacity(opacity));

    /// <summary>
    /// Parses the specifier and converts it to CIELCh_ab; an invalid specifier gives all-NaN channels.
    /// (JS <c>d3.hcl(specifier)</c>.)
    /// </summary>
    public static D3Net.Hcl Hcl(string? specifier) => LabHelpers.HclConvert(ColorHelpers.Parse(specifier));

    /// <summary>Converts the color to CIELCh_ab (always a new instance). (JS <c>d3.hcl(color)</c>.)</summary>
    public static D3Net.Hcl Hcl(D3Net.Color? color) => LabHelpers.HclConvert(color);

    /// <summary>
    /// Equivalent to <see cref="Hcl(double, double, double, double?)"/> with the channel order reversed.
    /// (JS <c>d3.lch(l, c, h[, opacity])</c>.)
    /// </summary>
    public static D3Net.Hcl Lch(double l, double c, double h, double? opacity = null) =>
        new D3Net.Hcl(h, c, l, opacity ?? 1);

    /// <summary>
    /// JS <c>d3.lch(l, c, h[, opacity])</c> with runtime-typed arguments coerced like JS unary plus; a C# null
    /// channel stands for JS undefined (NaN), a null opacity means 1.
    /// </summary>
    public static D3Net.Hcl Lch(object? l, object? c, object? h, object? opacity = null) =>
        new D3Net.Hcl(ColorHelpers.Number(h), ColorHelpers.Number(c), ColorHelpers.Number(l), ColorHelpers.Opacity(opacity));

    /// <summary>Equivalent to <see cref="Hcl(string?)"/>. (JS <c>d3.lch(specifier)</c>.)</summary>
    public static D3Net.Hcl Lch(string? specifier) => LabHelpers.HclConvert(ColorHelpers.Parse(specifier));

    /// <summary>Equivalent to <see cref="Hcl(D3Net.Color?)"/>. (JS <c>d3.lch(color)</c>.)</summary>
    public static D3Net.Hcl Lch(D3Net.Color? color) => LabHelpers.HclConvert(color);
}
