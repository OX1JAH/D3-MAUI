// Extra tests for d3-color (not in upstream). Expected values from node d3@7.9.2 (d3-color 3.1.0).
using System.Text.Json;
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ExtraColorTest
{
    private const double NaN = double.NaN;

    private static readonly Lazy<JsonElement> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Color", "data", "extra.json"))).RootElement);

    private static string Space(Color c) => c switch
    {
        Rgb => "rgb",
        Hsl => "hsl",
        Hcl => "hcl",
        Lab => "lab",
        Cubehelix => "cubehelix",
        _ => "?",
    };

    /// <summary>[space, channel…, opacity] as JS String() values, like ch() in gen-extra.mjs.</summary>
    private static string?[]? Ch(Color? c) => c switch
    {
        null => null,
        Rgb x => ["rgb", S(x.R), S(x.G), S(x.B), S(x.Opacity)],
        Hsl x => ["hsl", S(x.H), S(x.S), S(x.L), S(x.Opacity)],
        Hcl x => ["hcl", S(x.H), S(x.C), S(x.L), S(x.Opacity)],
        Lab x => ["lab", S(x.L), S(x.A), S(x.B), S(x.Opacity)],
        Cubehelix x => ["cubehelix", S(x.H), S(x.S), S(x.L), S(x.Opacity)],
        _ => [Space(c)],
    };

    private static string S(double x) => Js.NumberToString(x);

    private static string?[] Formats(Color c) =>
        [c.FormatHex(), c.FormatHex8(), c.FormatHsl(), c.FormatRgb(), c + "", c.Displayable() ? "true" : "false"];

    private static string?[]? Expected(JsonElement e) => e.ValueKind == JsonValueKind.Null
        ? null
        : e.EnumerateArray().Select(x => x.ValueKind switch
        {
            JsonValueKind.True => "true",
            JsonValueKind.False => "false",
            JsonValueKind.Null => null,
            _ => x.GetString(),
        }).ToArray();

    private static void Check(List<string> failures, string label, JsonElement expected, string?[]? actual)
    {
        var e = Expected(expected);
        var ok = e is null ? actual is null : actual is not null && e.SequenceEqual(actual);
        if (!ok)
            failures.Add($"{label}: expected [{(e is null ? "null" : string.Join(", ", e))}] got [{(actual is null ? "null" : string.Join(", ", actual))}]");
    }

    private static void AssertNoFailures(List<string> failures, int checks)
    {
        Assert.True(checks > 0);
        Assert.True(failures.Count == 0, $"{failures.Count} of {checks} mismatches:\n" + string.Join("\n", failures.Take(40)));
    }

    // expected value from node d3@7.9.2
    // Every named color plus ~75 other specifiers (hex lengths, percentages, exponents, signs, Unicode white space,
    // invalid forms): color(), rgb(), hsl(), lab(), hcl(), lch(), cubehelix() channels compared bit for bit, and
    // formatHex/formatHex8/formatHsl/formatRgb/toString/displayable of each.
    [Fact]
    public void SpecifiersParseAndConvertExactlyAsJs()
    {
        var failures = new List<string>();
        var checks = 0;
        foreach (var c in Data.Value.GetProperty("specCases").EnumerateArray())
        {
            var s = c.GetProperty("s").GetString()!;
            var parsed = D3.Color(s);
            Check(failures, $"color({s})", c.GetProperty("color"), Ch(parsed));
            Check(failures, $"color({s}) formats", c.GetProperty("formats"), parsed is null ? null : Formats(parsed));
            Check(failures, $"rgb({s})", c.GetProperty("rgb"), Ch(D3.Rgb(s)));
            Check(failures, $"hsl({s})", c.GetProperty("hsl"), Ch(D3.Hsl(s)));
            Check(failures, $"lab({s})", c.GetProperty("lab"), Ch(D3.Lab(s)));
            Check(failures, $"hcl({s})", c.GetProperty("hcl"), Ch(D3.Hcl(s)));
            Check(failures, $"lch({s})", c.GetProperty("lch"), Ch(D3.Lch(s)));
            Check(failures, $"cubehelix({s})", c.GetProperty("cubehelix"), Ch(D3.Cubehelix(s)));
            Check(failures, $"rgb({s}) formats", c.GetProperty("rgbFormats"), Formats(D3.Rgb(s)));
            Check(failures, $"hsl({s}) formats", c.GetProperty("hslFormats"), Formats(D3.Hsl(s)));
            Check(failures, $"lab({s}) formats", c.GetProperty("labFormats"), Formats(D3.Lab(s)));
            Check(failures, $"hcl({s}) formats", c.GetProperty("hclFormats"), Formats(D3.Hcl(s)));
            Check(failures, $"cubehelix({s}) formats", c.GetProperty("cubehelixFormats"), Formats(D3.Cubehelix(s)));
            checks += 13;
        }
        AssertNoFailures(failures, checks);
    }

    // expected value from node d3@7.9.2
    // 120 random/special channel tuples per color space (including ±0, NaN, ±Infinity, out-of-range values and
    // opacities): conversions to every space, formats, brighter/darker with k = default, 0.5, 2 and NaN, clamp.
    [Fact]
    public void ChannelConstructionsConvertAndFormatExactlyAsJs()
    {
        var failures = new List<string>();
        var checks = 0;
        foreach (var c in Data.Value.GetProperty("channelCases").EnumerateArray())
        {
            var space = c.GetProperty("space").GetString()!;
            var a = c.GetProperty("args").EnumerateArray().Select(x => Js.ToNumber(x.GetString())).ToArray();
            Color color = space switch
            {
                "rgb" => D3.Rgb(a[0], a[1], a[2], a[3]),
                "hsl" => D3.Hsl(a[0], a[1], a[2], a[3]),
                "lab" => D3.Lab(a[0], a[1], a[2], a[3]),
                "hcl" => D3.Hcl(a[0], a[1], a[2], a[3]),
                "cubehelix" => D3.Cubehelix(a[0], a[1], a[2], a[3]),
                _ => throw new InvalidOperationException(space),
            };
            var label = $"{space}({string.Join(", ", a.Select(S))})";
            Check(failures, label + " formats", c.GetProperty("formats"), Formats(color));
            Check(failures, label + " -> rgb", c.GetProperty("rgb"), Ch(D3.Rgb(color)));
            Check(failures, label + " -> hsl", c.GetProperty("hsl"), Ch(D3.Hsl(color)));
            Check(failures, label + " -> lab", c.GetProperty("lab"), Ch(D3.Lab(color)));
            Check(failures, label + " -> hcl", c.GetProperty("hcl"), Ch(D3.Hcl(color)));
            Check(failures, label + " -> cubehelix", c.GetProperty("cubehelix"), Ch(D3.Cubehelix(color)));
            Check(failures, label + ".rgb()", c.GetProperty("self"), Ch(color.Rgb()));
            Check(failures, label + ".brighter()", c.GetProperty("brighter"), Ch(color.Brighter()));
            Check(failures, label + ".brighter(0.5)", c.GetProperty("brighterHalf"), Ch(color.Brighter(0.5)));
            Check(failures, label + ".darker()", c.GetProperty("darker"), Ch(color.Darker()));
            Check(failures, label + ".darker(2)", c.GetProperty("darker2"), Ch(color.Darker(2)));
            Check(failures, label + ".darker(NaN)", c.GetProperty("darkerNaN"), Ch(color.Darker(NaN)));
            Color? clamped = color switch { Rgb r => r.Clamp(), Hsl h => h.Clamp(), _ => null };
            Check(failures, label + ".clamp()", c.GetProperty("clamp"), Ch(clamped));
            checks += 13;
        }
        AssertNoFailures(failures, checks);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void GrayAndLchMatchJs()
    {
        var failures = new List<string>();
        var checks = 0;
        foreach (var c in Data.Value.GetProperty("grayCases").EnumerateArray())
        {
            var l = Js.ToNumber(c.GetProperty("l").GetString());
            Check(failures, $"gray({S(l)})", c.GetProperty("lab"), Ch(D3.Gray(l)));
            Check(failures, $"gray({S(l)}).rgb()", c.GetProperty("rgb"), Ch(D3.Gray(l).Rgb()));
            if (D3.Gray(l, 0.5).FormatHex8() != c.GetProperty("hex").GetString()) failures.Add($"gray({S(l)}, 0.5).formatHex8()");
            checks += 3;
        }
        foreach (var c in Data.Value.GetProperty("lchCases").EnumerateArray())
        {
            var a = c.GetProperty("args").EnumerateArray().Select(x => Js.ToNumber(x.GetString())).ToArray();
            Check(failures, $"lch({string.Join(", ", a.Select(S))})", c.GetProperty("hcl"), Ch(D3.Lch(a[0], a[1], a[2])));
            Check(failures, $"lch({string.Join(", ", a.Select(S))}).rgb()", c.GetProperty("rgb"), Ch(D3.Lch(a[0], a[1], a[2]).Rgb()));
            checks += 2;
        }
        AssertNoFailures(failures, checks);
    }

    // expected value from node d3@7.9.2:
    // d3.rgb(70, 130, 180, 0.4).copy({r: 1, opacity: 0.5}) + "" === "rgba(1, 130, 180, 0.5)"
    // d3.hcl(10, 20, 30).copy({h: 40, c: 50, l: 60}) -> {h: 40, c: 50, l: 60, opacity: 1}
    [Fact]
    public void CopyWithChannelDictionary()
    {
        Color c = D3.Rgb(70, 130, 180, 0.4);
        var copy = c.Copy(new Dictionary<string, double> { ["r"] = 1, ["opacity"] = 0.5 });
        Assert.IsType<Rgb>(copy);
        Assert.NotSame(c, copy);
        Assert.Equal("rgba(1, 130, 180, 0.5)", copy + "");
        Assert.Equal("rgba(70, 130, 180, 0.4)", c + "");
        AssertHclEqual(((Color)D3.Hcl(10, 20, 30)).Copy(new Dictionary<string, double> { ["h"] = 40, ["c"] = 50, ["l"] = 60 }), 40, 50, 60, 1);
        AssertLabEqual(D3.Lab(10, 20, 30).Copy(b: -5), 10, 20, -5, 1);
        var ch = D3.Cubehelix(300, 0.5, 0.5).Copy(l: 0.25, opacity: 0.1);
        Assert.Equal(300, ch.H);
        Assert.Equal(0.25, ch.L);
        Assert.Equal(0.1, ch.Opacity);
        // A key that is not a channel of the color space: JS would add an unrelated property; the port throws.
        Assert.Throws<ArgumentException>(() => c.Copy(new Dictionary<string, double> { ["x"] = 1 }));
    }

    // expected value from node d3@7.9.2:
    // d3.cubehelix("steelblue") -> {h: 202.84837896488932, s: 0.6273147230777709, l: 0.460784355920337, opacity: 1}
    // d3.cubehelix("black") -> {h: NaN, s: NaN, l: 0, opacity: 1}; d3.cubehelix("white") -> {h: NaN, s: NaN, l: 1, opacity: 1}
    // d3.cubehelix(300, 0.5, 0.0) + "" === "rgb(0, 0, 0)"; d3.cubehelix(-240, 0.5, 0.5) + "" === "rgb(81, 157, 96)"
    [Fact]
    public void CubehelixConversions()
    {
        var c = D3.Cubehelix("steelblue");
        Assert.Equal("202.84837896488932", Js.NumberToString(c.H));
        Assert.Equal("0.6273147230777709", Js.NumberToString(c.S));
        Assert.Equal("0.460784355920337", Js.NumberToString(c.L));
        Assert.Equal(1, c.Opacity);
        var black = D3.Cubehelix("black");
        Assert.True(double.IsNaN(black.H) && double.IsNaN(black.S) && black.L == 0);
        var white = D3.Cubehelix("white");
        Assert.True(double.IsNaN(white.H) && double.IsNaN(white.S) && white.L == 1);
        Assert.Equal("rgb(0, 0, 0)", D3.Cubehelix(300, 0.5, 0.0) + "");
        Assert.Equal("rgb(81, 157, 96)", D3.Cubehelix(-240, 0.5, 0.5) + "");
        Assert.Equal("rgb(70, 130, 180)", D3.Cubehelix(D3.Cubehelix("steelblue")) + "");
    }

    // expected value from node d3@7.9.2:
    // d3.rgb(null) / d3.hsl(null) / d3.lab(null) -> all channels and opacity NaN (String(null) is not a color)
    // d3.color(null) === null; d3.color(undefined) === null
    [Fact]
    public void NullSpecifierAndNullColor()
    {
        Assert.Null(D3.Color(null));
        AssertRgbEqual(D3.Rgb((string?)null), NaN, NaN, NaN, NaN);
        AssertRgbEqual(D3.Rgb((Color?)null), NaN, NaN, NaN, NaN);
        AssertHslEqual(D3.Hsl((Color?)null), NaN, NaN, NaN, NaN);
        AssertLabEqual(D3.Lab((Color?)null), NaN, NaN, NaN, NaN);
        AssertHclEqual(D3.Hcl((Color?)null), NaN, NaN, NaN, NaN);
        var ch = D3.Cubehelix((Color?)null);
        Assert.True(double.IsNaN(ch.H) && double.IsNaN(ch.S) && double.IsNaN(ch.L) && double.IsNaN(ch.Opacity));
    }

    // expected value from node d3@7.9.2:
    // d3.lab(d3.hcl(NaN, 20, 50)) -> {l: 50, a: 0, b: 0}; d3.hcl(d3.lab(50, 3, 4)) -> {h: 53.13010235415598, c: 5, l: 50}
    // d3.hsl(d3.hsl(1, 2, 3)) is a copy; d3.rgb(c) !== c
    [Fact]
    public void ConversionsAlwaysReturnNewInstances()
    {
        AssertLabEqual(D3.Lab(D3.Hcl(NaN, 20, 50)), 50, 0, 0, 1);
        var hcl = D3.Hcl(D3.Lab(50, 3, 4));
        Assert.Equal("53.13010235415598", Js.NumberToString(hcl.H));
        Assert.Equal(5, hcl.C);
        Assert.Equal(50, hcl.L);
        var h = D3.Hsl(1, 2, 3);
        Assert.NotSame(h, D3.Hsl(h));
        var r = D3.Rgb(1, 2, 3);
        Assert.NotSame(r, D3.Rgb(r));
        Assert.Same(r, r.Rgb());
    }
}
