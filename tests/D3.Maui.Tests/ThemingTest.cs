using D3Gallery.Charts;
using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui.Tests;

/// <summary>The library is not tied to its built-in look: a theme set only through <see cref="DesignTokens.Global"/>
/// replaces every built-in colour and the font in what charts draw (axes, tooltips, badges, labels, radial axes, the
/// canvas host), and with nothing set a chart draws the built-in light look.</summary>
[Collection("GlobalTokens")]
public class ThemingTest
{
    /// <summary>An axis chart with a tooltip (SVG host and canvas host), a radial chart, and two more canvas charts.</summary>
    public static TheoryData<string> Charts => new("forecast-line", "bar-axes", "score-radial", "forecast-line-canvas", "pair-bars", "burndown");

    private static readonly RectF Bounds = new(0, 0, 520, 320);

    /// <summary>The RGB of every built-in value (light and dark), alpha ignored, so "black at 14%" counts as black.</summary>
    private static HashSet<int> BuiltInRgb()
    {
        var set = new HashSet<int>();
        foreach (var info in ChartTokens.Catalog)
            foreach (bool dark in new[] { false, true })
                if (MauiColors.ParseCss(ChartTokens.BuiltIn(info.Name, dark)) is { } c) set.Add(Rgb(c));
        set.Add(Rgb(LabelColors.Dark));
        return set;
    }

    private static int Rgb(MColor c)
    {
        c.ToRgb(out byte r, out byte g, out byte b);
        return (r << 16) | (g << 8) | b;
    }

    /// <summary>Every visible colour drawn, with the operation that drew it.</summary>
    private static List<(string Op, string? Text, MColor Color)> Colours(RecordingCanvas canvas)
    {
        var list = new List<(string, string?, MColor)>();
        foreach (var call in canvas.Calls)
        {
            if (call.Alpha <= 0) continue;
            foreach (var c in new[] { call.Fill, call.Stroke })
                if (c is { Alpha: > 0 }) list.Add((call.Op, call.Text, c));
            if (call.Paint is GradientPaint g)
                foreach (var stop in g.GradientStops)
                    if (stop.Color is { Alpha: > 0 } sc) list.Add((call.Op + " gradient", null, sc));
        }
        return list;
    }

    /// <summary>Draws <paramref name="id"/> plain and with a tooltip (hover found like the other render tests).</summary>
    private static (RecordingCanvas Plain, RecordingCanvas Hover) Draw(string id)
    {
        using var scope = new DispatcherScope();
        using var timers = new TimerScope(scope.Dispatcher);
        var view = GalleryCatalog.All.Single(e => e.Id == id).Create();
        ChartHarness.Prepare(view, Bounds);
        var paint = ChartHarness.PaintOf(view);
        var plain = new RecordingCanvas();
        paint(plain, Bounds);
        var (fx, fy) = TooltipRenderTest.HoverAt[id];
        var at = ChartHarness.FindHover(view, Bounds, new PointF(Bounds.Width * fx, Bounds.Height * fy));
        Assert.True(at is not null, $"{id}: no hover position shows a tooltip");
        var hover = new RecordingCanvas();
        paint(hover, Bounds);
        return (plain, hover);
    }

    private static T WithGlobal<T>(Action<DesignTokens> theme, Func<T> body)
    {
        var global = DesignTokens.Global;
        var previous = global.Names.ToDictionary(n => n, n => global.GetExplicit(n));
        try
        {
            using (global.BeginUpdate())
            {
                foreach (var n in global.Names.ToList()) global.Remove(n);
                theme(global);
            }
            return body();
        }
        finally
        {
            using (global.BeginUpdate())
            {
                foreach (var n in global.Names.ToList()) global.Remove(n);
                foreach (var (n, v) in previous) if (v is not null) global.Set(n, v);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Charts))]
    public void A_custom_theme_set_only_through_tokens_leaves_no_built_in_colour(string id)
    {
        var builtIn = BuiltInRgb();
        foreach (bool dark in new[] { false, true })
        {
            var (plain, hover) = WithGlobal(g => GalleryTheme.ApplyCustom(g, dark), () => Draw(id));
            Assert.Contains(hover.Calls, c => c.Op == "DrawString");
            Assert.True(hover.Calls.Count > plain.Calls.Count, $"{id}: the tooltip added nothing");
            var leaks = Colours(plain).Concat(Colours(hover))
                .Where(x => builtIn.Contains(Rgb(x.Color)))
                .Select(x => $"{x.Op} '{x.Text}' {x.Color.ToArgbHex(true)}")
                .Distinct().ToList();
            Assert.True(leaks.Count == 0, $"{id} ({(dark ? "dark" : "light")}): built-in colours drawn: " + string.Join("; ", leaks.Take(12)));
            // The theme's font reaches every piece of text (axes, labels, badges, tooltip).
            var fonts = hover.Calls.Where(c => c.Op == "DrawString").Select(c => c.Font?.Name ?? "(default)").Distinct().ToList();
            Assert.True(fonts.SequenceEqual(["Georgia"]), $"{id}: fonts drawn: " + string.Join(", ", fonts) + " :: " + string.Join("; ", hover.Calls.Where(c => c.Op == "DrawString" && c.Font?.Name != "Georgia").Select(c => $"{c.Text}={c.Font?.Name}").Take(8)));
        }
    }

    [Theory]
    [MemberData(nameof(Charts))]
    public void With_nothing_set_a_chart_draws_the_built_in_light_look(string id)
    {
        static List<string> Signature(RecordingCanvas c) => [.. Colours(c).Select(x => x.Op + " " + x.Color.ToArgbHex(true))];

        var (plain, hover) = WithGlobal(_ => { }, () => Draw(id));
        // The same as the built-in light values written out one by one…
        var (plainExplicit, hoverExplicit) = WithGlobal(g =>
        {
            foreach (var info in ChartTokens.Catalog)
                if (ChartTokens.BuiltIn(info.Name, false) is { } v) g.Set(info.Name, v);
        }, () => Draw(id));
        Assert.Equal(Signature(plainExplicit), Signature(plain));
        Assert.Equal(Signature(hoverExplicit), Signature(hover));
        // …and not the dark look.
        var (_, hoverDark) = WithGlobal(g => g.Set(ChartTokens.ColorScheme, "dark"), () => Draw(id));
        Assert.NotEqual(Signature(hoverDark), Signature(hover));
        // Built-in light colours are what is drawn.
        var rgb = Colours(hover).Select(x => Rgb(x.Color)).ToHashSet();
        Assert.Contains(0x666666, rgb);       // muted tick labels
        Assert.Contains(0x262628, rgb);       // axis badge or tooltip text area
    }

    /// <summary>The README "Theming" example, verbatim.</summary>
    [Fact]
    public void The_readme_theming_example_works()
    {
        bool dark = WithGlobal(_ =>
        {
            DesignTokens.Global.Set(ChartTokens.ColorScheme, "dark");
        }, () => new DesignTokens(DesignTokens.Global).IsDark);
        Assert.True(dark);

        var style = WithGlobal(_ =>
        {
            using (DesignTokens.Global.BeginUpdate())          // one repaint for the whole change
            {
                DesignTokens.Global
                    .Set(ChartTokens.Background, "#FFF8E7").Set(ChartTokens.Ink, "#3B2F2F")
                    .Set(ChartTokens.Muted, "#8A7560").Set(ChartTokens.Rule, "#CDB892").Set(ChartTokens.RuleFaint, "#EADCBE")
                    .Set(ChartTokens.Accent, "#B5651D").Set(ChartTokens.Font, "Georgia")
                    .Set(ChartTokens.BadgeBackground, "#5C3D2E").Set(ChartTokens.BadgeInk, "#FFF8E7")
                    .Set(ChartTokens.TooltipBackground, "#FFFDF6").Set(ChartTokens.TooltipInk, "#3B2F2F");
                ChartTokens.SetPalette(DesignTokens.Global, "#B5651D", "#2E6F40", "#7A4069");
            }
        }, () =>
        {
            var chart = new DesignTokens(DesignTokens.Global);
            Assert.Equal("#7A4069", chart.Get("series-6"));
            return AxisStyle.FromTokens(chart, new SvgFontRegistry());
        });
        Assert.Equal(MColor.FromArgb("#EADCBE"), style.Grid);
        Assert.Equal(MColor.FromArgb("#8A7560"), style.Label);
        Assert.Equal(MColor.FromArgb("#5C3D2E"), style.BadgeBackground);
        Assert.Equal("Georgia", style.Font.Name);
        Assert.False(style.Dark);
    }
}
