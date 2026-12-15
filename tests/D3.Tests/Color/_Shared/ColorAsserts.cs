// Port of d3-color/test/asserts.js
namespace D3Net.Tests;

/// <summary>The d3-color test assertions (exact and approximate channel comparisons; NaN matches only NaN).</summary>
public static class ColorAsserts
{
    private static bool Exact(double actual, double expected) =>
        double.IsNaN(expected) ? double.IsNaN(actual) : actual == expected;

    private static bool Rounded(double actual, double expected) =>
        double.IsNaN(expected) ? double.IsNaN(actual) : Js.Round(actual) == Js.Round(expected);

    private static bool Near(double actual, double expected) =>
        double.IsNaN(expected) ? double.IsNaN(actual) : expected - 1e-6 <= actual && actual <= expected + 1e-6;

    private static string Describe(object? actual) => actual switch
    {
        null => "null",
        Rgb c => $"Rgb({Js.NumberToString(c.R)}, {Js.NumberToString(c.G)}, {Js.NumberToString(c.B)}, {Js.NumberToString(c.Opacity)})",
        Hsl c => $"Hsl({Js.NumberToString(c.H)}, {Js.NumberToString(c.S)}, {Js.NumberToString(c.L)}, {Js.NumberToString(c.Opacity)})",
        Lab c => $"Lab({Js.NumberToString(c.L)}, {Js.NumberToString(c.A)}, {Js.NumberToString(c.B)}, {Js.NumberToString(c.Opacity)})",
        Hcl c => $"Hcl({Js.NumberToString(c.H)}, {Js.NumberToString(c.C)}, {Js.NumberToString(c.L)}, {Js.NumberToString(c.Opacity)})",
        _ => actual.GetType().Name,
    };

    public static void AssertRgbEqual(object? actual, double r, double g, double b, double opacity)
    {
        Assert.True(actual is Rgb c && Exact(c.R, r) && Exact(c.G, g) && Exact(c.B, b) && Exact(c.Opacity, opacity),
            $"{Describe(actual)} != Rgb({Js.NumberToString(r)}, {Js.NumberToString(g)}, {Js.NumberToString(b)}, {Js.NumberToString(opacity)})");
    }

    public static void AssertRgbApproxEqual(object? actual, double r, double g, double b, double opacity)
    {
        Assert.True(actual is Rgb c && Rounded(c.R, r) && Rounded(c.G, g) && Rounded(c.B, b) && Exact(c.Opacity, opacity),
            $"{Describe(actual)} !~ Rgb({Js.NumberToString(r)}, {Js.NumberToString(g)}, {Js.NumberToString(b)}, {Js.NumberToString(opacity)})");
    }

    public static void AssertHclEqual(object? actual, double h, double c, double l, double opacity)
    {
        Assert.True(actual is Hcl x && Near(x.H, h) && Near(x.C, c) && Near(x.L, l) && Exact(x.Opacity, opacity),
            $"{Describe(actual)} !~ Hcl({Js.NumberToString(h)}, {Js.NumberToString(c)}, {Js.NumberToString(l)}, {Js.NumberToString(opacity)})");
    }

    public static void AssertHslEqual(object? actual, double h, double s, double l, double opacity)
    {
        Assert.True(actual is Hsl x && Near(x.H, h) && Near(x.S, s) && Near(x.L, l) && Exact(x.Opacity, opacity),
            $"{Describe(actual)} !~ Hsl({Js.NumberToString(h)}, {Js.NumberToString(s)}, {Js.NumberToString(l)}, {Js.NumberToString(opacity)})");
    }

    public static void AssertLabEqual(object? actual, double l, double a, double b, double opacity)
    {
        Assert.True(actual is Lab x && Near(x.L, l) && Near(x.A, a) && Near(x.B, b) && Exact(x.Opacity, opacity),
            $"{Describe(actual)} !~ Lab({Js.NumberToString(l)}, {Js.NumberToString(a)}, {Js.NumberToString(b)}, {Js.NumberToString(opacity)})");
    }
}

/// <summary>
/// The tests' "TestColor": a color space defined only by its rgb() conversion, whose toString throws
/// ("should use rgb, not toString").
/// </summary>
public sealed class ColorTestColor : Color
{
    protected override Rgb RgbCore() => D3.Rgb(12, 34, 56, 0.4);
    public override string ToString() => throw new InvalidOperationException("should use rgb, not toString");
    public override Color Brighter(double? k = null) => throw new NotSupportedException();
    public override Color Darker(double? k = null) => throw new NotSupportedException();
}
