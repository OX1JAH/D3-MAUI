using System.Reflection;
using System.Text.RegularExpressions;
using D3Net.Maui;
using Microsoft.Maui.Graphics;
using Xunit;

namespace D3Net.Maui.Tests;

using Color = Microsoft.Maui.Graphics.Color;
using Path = System.IO.Path;

/// <summary>The token mechanism (<see cref="DesignTokens"/>) and the catalogue of every token a chart reads
/// (<see cref="ChartTokens.Catalog"/>), which the README table must match.</summary>
public class ChartTokensTest
{
    [Fact]
    public void Unset_tokens_fall_back_to_the_built_in_light_look()
    {
        var t = new DesignTokens();
        Assert.Equal("#000000", t.Get("ink"));
        Assert.Equal("#FFFFFF", t.Get("--bg"));
        Assert.Equal("#0077CC", t.Get(ChartTokens.Accent));
        Assert.Equal("light", t.Get(ChartTokens.ColorScheme));
        Assert.Equal("sans-serif", t.Get(ChartTokens.Font));
        Assert.False(t.IsDark);
        Assert.Null(t.GetExplicit("ink"));
        Assert.Null(t.Get("my-own-token"));
        Assert.Null(t.Get(ChartTokens.Grid));          // derived where it is drawn (rule-faint)
        Assert.Empty(t.Names);
    }

    [Fact]
    public void Color_scheme_ink_or_background_select_the_dark_built_ins()
    {
        Assert.Equal("#00AAFF", new DesignTokens().Set(ChartTokens.ColorScheme, "dark").Get("accent"));
        Assert.Equal("#00AAFF", new DesignTokens().Set("ink", "#FFFFFF").Get("accent"));
        Assert.Equal("#00AAFF", new DesignTokens().Set("bg", "#101010").Get("accent"));
        Assert.Equal("#FFFFFF", new DesignTokens().Set("bg", "#101010").Get("ink"));
        Assert.Equal("dark", new DesignTokens().Set("bg", "#101010").Get(ChartTokens.ColorScheme));
        Assert.Equal("#0077CC", new DesignTokens().Set("bg", "#F0F0F0").Get("accent"));
        // Within one set: color-scheme, then ink, then bg.
        Assert.False(new DesignTokens().Set(ChartTokens.ColorScheme, "light").Set("ink", "#FFFFFF").IsDark);
        Assert.True(new DesignTokens().Set("ink", "#EEEEEE").Set("bg", "#FFFFFF").IsDark);
        // var() in the deciding value resolves against set tokens.
        Assert.True(new DesignTokens().Set("brand-ink", "#FAFAFA").Set("ink", "var(--brand-ink)").IsDark);
    }

    [Fact]
    public void The_nearest_token_set_decides_light_or_dark()
    {
        var global = new DesignTokens().Set(ChartTokens.ColorScheme, "dark");
        var chart = new DesignTokens(global);
        Assert.True(chart.IsDark);
        Assert.Equal("#000000", chart.Get("bg"));
        chart.Set("ink", "#202020");                    // a chart with a dark ink of its own sits on a light surface
        Assert.False(chart.IsDark);
        Assert.Equal("#FFFFFF", chart.Get("bg"));
        Assert.Equal("#262628", chart.Get(ChartTokens.BadgeBackground));
        Assert.True(global.IsDark);
    }

    [Fact]
    public void A_change_in_a_parent_updates_the_childs_scheme_and_version()
    {
        var global = new DesignTokens();
        var chart = new DesignTokens(global);
        Assert.False(chart.IsDark);
        long v = chart.Version;
        global.Set("ink", "#FFFFFF");
        Assert.True(chart.Version > v);
        Assert.True(chart.IsDark);
        Assert.Equal("#00AAFF", chart.Get("accent"));
        using (global.BeginUpdate())
        {
            global.Remove("ink");
            global.Set(ChartTokens.ColorScheme, "light");
        }
        Assert.False(chart.IsDark);
        Assert.Equal("#0077CC", chart.Get("accent"));
    }

    [Fact]
    public void A_value_somebody_set_always_wins()
    {
        var parent = new DesignTokens().Set("accent", "#FF0000");
        var child = new DesignTokens(parent);
        Assert.Equal("#FF0000", child.Get("accent"));
        child.Set("accent", "#00FF00");
        Assert.Equal("#00FF00", child.Get("accent"));
        Assert.Equal(["accent"], child.Names);
    }

    [Fact]
    public void A_reference_fallback_is_used_only_for_names_without_a_built_in_value()
    {
        var t = new DesignTokens();
        Assert.Equal("#0077CC", CssValues.SubstituteVars("var(--accent, red)", t.Get));
        Assert.Equal("red", CssValues.SubstituteVars("var(--grid, red)", t.Get));
        Assert.Equal("red", CssValues.SubstituteVars("var(--my-own, red)", t.Get));
    }

    [Fact]
    public void Series_colours_wrap_and_the_first_follows_the_accent()
    {
        Assert.Equal("var(--series-1)", ChartTokens.Series(0));
        Assert.Equal("var(--series-6)", ChartTokens.Series(5));
        Assert.Equal("var(--series-1)", ChartTokens.Series(6));
        var t = new DesignTokens().Set("accent", "#123456");
        Assert.Equal("#123456", t.Get("series-1"));
        Assert.Equal("#00996B", t.Get("series-2"));
        ChartTokens.SetPalette(t, "red", "blue");
        Assert.Equal("red", t.Get("series-1"));
        Assert.Equal("blue", t.Get("series-2"));
        Assert.Equal("red", t.Get("series-3"));
    }

    [Fact]
    public void Accent_dim_follows_the_accent()
    {
        var builtIn = new DesignTokens();
        Assert.Equal("rgba(0,119,204,0.10)", builtIn.Get(ChartTokens.AccentDim));
        var t = new DesignTokens().Set("accent", "#123456");
        var dim = t.GetColor(ChartTokens.AccentDim)!;
        Assert.Equal(Color.FromArgb("#123456").WithAlpha(0.1f).ToArgbHex(true), dim.ToArgbHex(true));
        t.Set(ChartTokens.ColorScheme, "dark");
        Assert.Equal(0.14f, t.GetColor(ChartTokens.AccentDim)!.Alpha, 2);
        t.Set(ChartTokens.AccentDim, "#ABCDEF");
        Assert.Equal("#ABCDEF", t.Get(ChartTokens.AccentDim));
    }

    [Fact]
    public void GetColor_resolves_var_references()
    {
        var t = new DesignTokens().Set("brand", "#336699").Set("accent", "var(--brand)");
        Assert.Equal(Color.FromArgb("#336699"), t.GetColor("accent"));
    }

    [Fact]
    public void A_custom_theme_reaches_axes_and_tooltips()
    {
        var t = new DesignTokens()
            .Set(ChartTokens.Background, "#FFF8E7").Set(ChartTokens.Ink, "#3B2F2F").Set(ChartTokens.Grid, "#FF0000")
            .Set(ChartTokens.AxisLabel, "#00FF00").Set(ChartTokens.BadgeBackground, "#0000FF")
            .Set(ChartTokens.OnDark, "#FFEEDD").Set(ChartTokens.OnLight, "#221100").Set(ChartTokens.Crosshair, "#00FFFF")
            .Set(ChartTokens.TooltipBackground, "#FFFF00").Set(ChartTokens.TooltipShadow, "transparent");
        var fonts = new SvgFontRegistry();
        var axis = AxisStyle.FromTokens(t, fonts);
        Assert.Equal(Color.FromArgb("#FF0000"), axis.Grid);
        Assert.Equal(Color.FromArgb("#00FF00"), axis.Label);
        Assert.Equal(Color.FromArgb("#0000FF"), axis.BadgeBackground);
        Assert.Equal(Color.FromArgb("#FFF8E7"), axis.Background);
        Assert.Equal(Color.FromArgb("#FFEEDD"), axis.OnDark);
        Assert.Equal(Color.FromArgb("#221100"), axis.OnLight);
        Assert.Equal(Color.FromArgb("#3B2F2F").WithAlpha(0.055f), axis.BandHighlight);
        Assert.False(axis.Dark);
        var tip = TooltipStyle.FromTokens(t, fonts);
        Assert.Equal(Color.FromArgb("#FFFF00"), tip.Background);
        Assert.Equal(Color.FromArgb("#00FFFF"), tip.Rule);
        Assert.Equal(Color.FromArgb("#3B2F2F").WithAlpha(0.14f), tip.Border);
        Assert.Equal(0f, tip.Shadow!.Alpha);
    }

    [Fact]
    public void The_built_in_axis_and_tooltip_look_is_unchanged()
    {
        var fonts = new SvgFontRegistry();
        foreach (bool dark in new[] { false, true })
        {
            var t = new DesignTokens().Set(ChartTokens.ColorScheme, dark ? "dark" : "light");
            var axis = AxisStyle.FromTokens(t, fonts);
            Assert.Equal(dark, axis.Dark);
            Assert.Equal(dark ? Color.FromRgb(0xEC, 0xEC, 0xEE) : Color.FromRgb(0x26, 0x26, 0x28), axis.BadgeBackground);
            Assert.Equal(dark ? Color.FromRgb(0x0A, 0x0A, 0x0A) : Colors.White, axis.BadgeInk);
            Assert.Equal(dark ? new Color(1, 1, 1, 0.08f) : new Color(0, 0, 0, 0.055f), axis.BandHighlight);
            Assert.Equal(dark ? Colors.Black : Colors.White, axis.Background);
            var tip = TooltipStyle.FromTokens(t, fonts);
            Assert.Equal(dark ? Color.FromRgb(0x1E, 0x1E, 0x20) : Colors.White, tip.Background);
            Assert.Equal(dark ? Colors.White : Color.FromRgb(0x11, 0x11, 0x11), tip.Ink);
            Assert.Equal(dark ? new Color(1, 1, 1, 0.16f) : new Color(0, 0, 0, 0.14f), tip.Border);
            Assert.Equal(dark ? 0.5f : 0.16f, tip.Shadow!.Alpha, 3);
        }
    }

    [Fact]
    public void Contrast_labels_use_the_on_dark_and_on_light_colours()
    {
        var light = Color.FromArgb("#FFEEDD");
        var dark = Color.FromArgb("#221100");
        Assert.Equal(light, LabelColors.Contrast(Color.FromArgb("#102030"), light, dark));
        Assert.Equal(dark, LabelColors.Contrast(Color.FromArgb("#F0F0C0"), light, dark));
        Assert.Equal(Colors.White, LabelColors.Contrast(Color.FromArgb("#102030")));
    }

    // ---- The catalogue is the single source of truth --------------------------------------------------------------

    private static readonly string[] SeriesNames = [.. Enumerable.Range(1, ChartTokens.SeriesCount).Select(i => "series-" + i)];

    private static Dictionary<string, string> Constants() =>
        typeof(ChartTokens).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .ToDictionary(f => f.Name, f => (string)f.GetRawConstantValue()!);

    private static IEnumerable<(string File, string Code)> CodeLines(string dir)
    {
        foreach (string file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
        {
            string sep = Path.DirectorySeparatorChar.ToString();
            if (file.Contains(sep + "obj" + sep) || file.Contains(sep + "bin" + sep)) continue;
            foreach (string line in File.ReadLines(file))
            {
                string code = line.TrimStart();
                if (code.StartsWith("//", StringComparison.Ordinal)) continue;       // comments and doc examples
                yield return (file, code);
            }
        }
    }

    /// <summary>Token names read in <paramref name="dir"/>: <c>var(--x</c> in code, <c>Tokens.Get("x")</c> /
    /// <c>GetColor("x")</c> / <c>Color("x")</c> / <c>Token("x")</c> with a literal, and <c>ChartTokens.X</c> constants
    /// (mapped to their names). Files whose name starts with <paramref name="skipPrefix"/> are left out.</summary>
    private static SortedSet<string> TokenReads(string dir, string? skipPrefix = null)
    {
        var constants = Constants();
        var read = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var (file, code) in CodeLines(dir))
        {
            if (skipPrefix is not null && Path.GetFileName(file).StartsWith(skipPrefix, StringComparison.Ordinal)) continue;
            foreach (Match m in Regex.Matches(code, @"var\(--([a-z0-9-]+)")) read.Add(m.Groups[1].Value);
            foreach (Match m in Regex.Matches(code, @"\b(?:[Tt]okens\??\.(?:Get|GetColor|GetExplicit)|Color|Token)\(""([a-z][a-z0-9-]*)""")) read.Add(m.Groups[1].Value);
            foreach (Match m in Regex.Matches(code, @"\bChartTokens\.([A-Z][A-Za-z0-9]*)\b"))
                if (constants.TryGetValue(m.Groups[1].Value, out var name)) read.Add(name);
            if (code.Contains("ChartTokens.Series(", StringComparison.Ordinal) || code.Contains("ChartTokens.SeriesName(", StringComparison.Ordinal))
                read.UnionWith(SeriesNames);
        }
        return read;
    }

    [Fact]
    public void Every_named_constant_is_in_the_catalogue_and_back()
    {
        var names = ChartTokens.Catalog.Select(c => c.Name).ToList();
        Assert.Equal(names.Count, names.Distinct().Count());
        var constants = Constants().Values.ToHashSet();
        Assert.All(constants, c => Assert.Contains(c, names));
        Assert.All(names.Where(n => !SeriesNames.Contains(n)), n => Assert.Contains(n, constants));
        Assert.All(SeriesNames, n => Assert.Contains(n, names));
        foreach (var info in ChartTokens.Catalog)
        {
            Assert.False(string.IsNullOrWhiteSpace(info.Description), info.Name);
            Assert.False(string.IsNullOrWhiteSpace(info.Default), info.Name);
            Assert.DoesNotContain("|", info.Description + info.Default);
            // A built-in value is what the catalogue says.
            if (ChartTokens.BuiltIn(info.Name, false) is { } light && info.Name is not "series-1" and not ChartTokens.ColorScheme and not ChartTokens.AccentDim)
            {
                string dark = ChartTokens.BuiltIn(info.Name, true)!;
                Assert.Equal(light == dark ? light : light + " / " + dark, info.Default);
            }
        }
    }

    [Fact]
    public void Every_token_the_library_reads_is_in_the_catalogue()
    {
        var known = ChartTokens.Catalog.Select(c => c.Name).ToHashSet();
        var read = TokenReads(Path.Combine(PngRenderer.RepoRoot, "src", "D3.Maui"));
        Assert.NotEmpty(read);
        Assert.DoesNotContain(read, n => !known.Contains(n));
    }

    [Fact]
    public void Every_catalogue_entry_is_read_by_the_library_or_by_chart_code()
    {
        // The catalogue's own file only lists names; a token counts as read when other library code refers to it,
        // or, for the palette values offered to chart code (positive, warning…), when the gallery's charts use it.
        var read = TokenReads(Path.Combine(PngRenderer.RepoRoot, "src", "D3.Maui"), skipPrefix: "ChartTokens");
        read.UnionWith(TokenReads(Path.Combine(PngRenderer.RepoRoot, "samples", "D3.Gallery"), skipPrefix: "GalleryTheme"));
        var unread = ChartTokens.Catalog.Select(c => c.Name).Where(n => !read.Contains(n)).ToList();
        Assert.True(unread.Count == 0, "catalogue entries nothing reads: " + string.Join(", ", unread));
    }

    [Fact]
    public void Every_token_the_gallery_reads_is_in_the_catalogue()
    {
        var known = ChartTokens.Catalog.Select(c => c.Name).ToHashSet();
        var read = TokenReads(Path.Combine(PngRenderer.RepoRoot, "samples", "D3.Gallery"));
        Assert.Contains("positive", read);
        Assert.DoesNotContain(read, n => !known.Contains(n));
    }

    [Fact]
    public void The_readme_token_table_matches_the_catalogue()
    {
        string readme = File.ReadAllText(Path.Combine(PngRenderer.RepoRoot, "README.md"));
        int start = readme.IndexOf("\n## Theming", StringComparison.Ordinal);
        Assert.True(start >= 0, "README has no ## Theming section");
        int end = readme.IndexOf("\n## ", start + 5, StringComparison.Ordinal);
        string section = end < 0 ? readme[start..] : readme[start..end];
        var rows = section.Split('\n').Where(l => l.StartsWith("| `", StringComparison.Ordinal)).ToList();
        var expected = ChartTokens.Catalog.Select(c => $"| `{c.Name}` | {c.Description} | {c.Default} |").ToList();
        // The table as it should read (also for the website), in .work/theming/token-table.md.
        string work = Path.Combine(PngRenderer.RepoRoot, ".work", "theming");
        Directory.CreateDirectory(work);
        File.WriteAllLines(Path.Combine(work, "token-table.md"),
            ["| Token | Used for | When not set (light / dark) |", "|---|---|---|", .. expected]);
        Assert.Equal(expected, rows);
    }
}
