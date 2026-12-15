// Extra tests for d3-format (not in upstream). Every expected value is from node d3@7.9.2 (d3-format 3.1.3);
// the large tables in data/format-extra.json are produced by data/gen-extra.mjs.
using System.Text.Json;

namespace D3Net.Tests;

public class ExtraFormatTest
{
    private static readonly Lazy<JsonDocument> Data = new(() =>
        JsonDocument.Parse(File.ReadAllText(TestPaths.Data("Format", "data", "format-extra.json"))));

    private static JsonElement Root => Data.Value.RootElement;

    private static double Num(JsonElement e) => e.GetString() is "-0" ? -0.0 : Js.ToNumber(e.GetString());

    private static FormatLocale[] Locales() =>
        Root.GetProperty("locales").EnumerateArray().Select(l => D3.FormatLocale(FormatLocaleDefinition.FromJson(l.GetRawText()))).ToArray();

    private static void Check(List<string> failures, string expected, string actual, string what)
    {
        if (!string.Equals(expected, actual, StringComparison.Ordinal) && failures.Count < 50)
            failures.Add($"{what}: expected [{expected}] got [{actual}]");
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void RandomizedSpecifiersAndValuesMatchJs()
    {
        var locales = Locales();
        var failures = new List<string>();
        int count = 0;
        string? lastSpec = null;
        int lastLocale = -1;
        NumberFormat? f = null;
        foreach (var row in Root.GetProperty("cases").EnumerateArray())
        {
            int li = row[0].GetInt32();
            string spec = row[1].GetString()!;
            if (f is null || li != lastLocale || spec != lastSpec) { f = locales[li].Format(spec); lastLocale = li; lastSpec = spec; }
            string v = row[2].GetString()!;
            Check(failures, row[3].GetString()!, f.Invoke(Num(row[2])), $"locale {li} format(\"{spec}\")({v})");
            count++;
        }
        Assert.True(count > 50000);
        Assert.Empty(failures);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void RandomizedFormatPrefixMatchesJs()
    {
        var locales = Locales();
        var failures = new List<string>();
        int count = 0;
        foreach (var row in Root.GetProperty("prefixCases").EnumerateArray())
        {
            int li = row[0].GetInt32();
            string spec = row[1].GetString()!;
            var f = locales[li].FormatPrefix(spec, Num(row[2]));
            Check(failures, row[4].GetString()!, f.Invoke(Num(row[3])), $"locale {li} formatPrefix(\"{spec}\", {row[2].GetString()})({row[3].GetString()})");
            count++;
        }
        Assert.True(count > 10000);
        Assert.Empty(failures);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void PrecisionFunctionsMatchJs()
    {
        var failures = new List<string>();
        foreach (var row in Root.GetProperty("precision").EnumerateArray())
        {
            string kind = row[0].GetString()!;
            double a = Num(row[1]), b = Num(row[2]);
            double actual = kind switch
            {
                "fixed" => D3.PrecisionFixed(a),
                "prefix" => D3.PrecisionPrefix(a, b),
                _ => D3.PrecisionRound(a, b),
            };
            // compare as JS strings (String(-0) is "0", as the generator wrote it unless it was -0)
            string got = Js.IsNegativeZero(actual) ? "-0" : Js.NumberToString(actual);
            Check(failures, row[3].GetString()!, got, $"precision{kind}({row[1].GetString()}, {row[2].GetString()})");
        }
        Assert.Empty(failures);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void SpecifierNormalizationMatchesJs()
    {
        var failures = new List<string>();
        foreach (var row in Root.GetProperty("normal").EnumerateArray())
        {
            string spec = row[0].GetString()!;
            Check(failures, row[1].GetString()!, D3.FormatSpecifier(spec).ToString(), $"formatSpecifier(\"{spec}\")");
            Check(failures, row[2].GetString()!, D3.FormatLocale(new FormatLocaleDefinition()).Format(spec).ToString(), $"format(\"{spec}\").toString()");
        }
        Assert.Empty(failures);
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void InvalidSpecifiersThrowLikeJs()
    {
        foreach (var row in Root.GetProperty("errors").EnumerateArray())
        {
            string spec = row[0].GetString()!;
            if (row[1].ValueKind == JsonValueKind.Null)
            {
                D3.FormatLocale(new FormatLocaleDefinition()).Format(spec);
            }
            else
            {
                var e = Assert.Throws<ArgumentException>(() => D3.FormatLocale(new FormatLocaleDefinition()).Format(spec));
                Assert.Equal(row[1].GetString(), e.Message);
            }
        }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void RuntimeTypedValuesAreCoercedLikeJs()
    {
        var locale = D3.FormatLocale(new FormatLocaleDefinition { Thousands = ",", Grouping = [3], Currency = ["$", ""] });
        foreach (var row in Root.GetProperty("anyCases").EnumerateArray())
        {
            string spec = row[0].GetString()!;
            object? v = row[1].ValueKind switch
            {
                JsonValueKind.String => row[1].GetString(),
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                _ => null, // JS undefined
            };
            Assert.Equal(row[2].GetString(), locale.Format(spec).Invoke(v));
            Assert.Equal(row[3].GetString(), locale.FormatPrefix(spec, 1e3).Invoke(v));
        }
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void FormatDecimalUsesTheEnLocaleStringForHugeIntegers()
    {
        Assert.Equal("1180591620717411300000", D3.Format("d").Invoke(Math.Pow(2, 70)));
        Assert.Equal("−1,000,000,000,000,000,000,000", D3.Format(",d").Invoke(-1e21));
        Assert.Equal("1,000,000,000,000,000,000,000", D3.Format("020,d").Invoke(1e21));
        Assert.Equal("3635c9adc5dea00000", D3.Format("x").Invoke(1e21));
        Assert.Equal("∞", D3.Format("d").Invoke(double.PositiveInfinity));
        Assert.Equal("−∞", D3.Format("d").Invoke(double.NegativeInfinity));
        Assert.Equal("−110", D3.Format("b").Invoke(-5.5));
        Assert.Equal("100n", D3.Format(".2s").Invoke(1e-7));
        Assert.Equal("NaN", D3.FormatPrefix(".2", 0).Invoke(5));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void SiPrefixOfANaNStringReusesTheLastPrefixExponentAsInJs()
    {
        // JS keeps prefixExponent in a module-level variable; with nan: "" the stale value leaks into the suffix.
        var f = D3.FormatLocale(new FormatLocaleDefinition { Nan = "" }).Format("s");
        Assert.Equal("1.00000k", f.Invoke(1e3));
        Assert.Equal("k", f.Invoke(double.NaN));
        Assert.Equal("1.00000µ", f.Invoke(1e-6));
        Assert.Equal("µ", f.Invoke(double.NaN));
        Assert.Equal("0.00000", f.Invoke(0));
        Assert.Equal("", f.Invoke(double.NaN));
    }

    // expected value from node d3@7.9.2: RangeError "Invalid array length"
    [Fact]
    public void HugeWidthThrowsInvalidArrayLengthAsInJs()
    {
        var e = Assert.Throws<ArgumentOutOfRangeException>(() => D3.Format("99999999999d").Invoke(1));
        Assert.Equal("Invalid array length", e.Message);
    }

    [Fact]
    public void NumberFormatConvertsToDelegates()
    {
        var format = D3.Format(".2f");
        Func<double, string> f1 = format;
        Func<double?, string> f2 = format;
        Func<object?, string> f3 = format;
        Assert.Equal("1.50", f1(1.5));
        Assert.Equal("NaN", f2(null));
        Assert.Equal("2.00", f3("2"));
        Assert.Equal(" >-.2f", format.ToString());
        Assert.Equal(" >-,.2f", D3.FormatPrefix(",.2", 1e3).ToString());
    }

    [Fact]
    public void BuiltInLocaleDefinitionsMatchTheJsonFiles()
    {
        var files = Directory.GetFiles(TestPaths.Data("Format", "data", "locale"), "*.json")
            .Select(f => System.IO.Path.GetFileNameWithoutExtension(f)).Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(59, files.Length);
        Assert.Equal(files, FormatLocaleDefinitions.Names);
        foreach (var name in files)
        {
            var a = FormatTestHelpers.Locale(name);
            var b = D3.FormatLocale(FormatLocaleDefinitions.Get(name));
            var json = FormatLocaleDefinition.FromJson(File.ReadAllText(TestPaths.Data("Format", "data", "locale", name + ".json")));
            var built = FormatLocaleDefinitions.Get(name);
            Assert.Equal(json.Decimal, built.Decimal);
            Assert.Equal(json.Thousands, built.Thousands);
            Assert.Equal(json.Grouping, built.Grouping);
            Assert.Equal(json.Currency, built.Currency);
            Assert.Equal(json.Numerals, built.Numerals);
            Assert.Equal(json.Percent, built.Percent);
            Assert.Equal(json.Minus, built.Minus);
            Assert.Equal(json.Nan, built.Nan);
            foreach (var spec in new[] { "$,.2f", ",.0%", "s", "($,d" })
                foreach (var v in new[] { -1234567.891, 0.5, double.NaN })
                    Assert.Equal(a.Format(spec).Invoke(v), b.Format(spec).Invoke(v));
        }
        Assert.Null(FormatLocaleDefinitions.TryGet("xx-XX"));
        Assert.Throws<KeyNotFoundException>(() => FormatLocaleDefinitions.Get("xx-XX"));
    }

    // expected value from node d3@7.9.2
    [Fact]
    public void FormatSpecifierObjectsCanBePassedToFormatAndFormatPrefix()
    {
        var s = D3.FormatSpecifier(",.3s");
        Assert.Equal("1.23M", D3.Format(s).Invoke(1234567));
        Assert.Equal("1,234.567k", D3.FormatPrefix(s, 1e3).Invoke(1234567));
        Assert.Equal(",.3s", s.ToString().Substring(3)); // formatPrefix does not mutate the caller's specifier
        var copy = new FormatSpecifier(s) { Type = "f" };
        Assert.Equal(" >-,.3f", copy.ToString());
    }
}
