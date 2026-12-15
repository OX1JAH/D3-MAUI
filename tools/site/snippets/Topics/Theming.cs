using D3Net;
using D3Net.Maui;

namespace MyApp.Topics;

public static class ThemingSnippets
{
    public static void Global()
    {
        // [snippet:theme-global]
        // Built-in look, dark. Every token you do not set takes its built-in dark value.
        DesignTokens.Global.Set(ChartTokens.ColorScheme, "dark");

        // Your own look, app-wide.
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
        // [/snippet]
    }

    public static void PerChart(SpendChart chart)
    {
        // [snippet:theme-chart]
        // One chart only: its own Tokens, or its token properties (the most specific wins).
        chart.Tokens.Set(ChartTokens.Accent, "#7A40C2");
        chart.Accent = Colors.DarkOrange;                                   // beats the chart's Tokens
        chart.SetDynamicResource(SpendChart.AccentProperty, "AccentColor"); // from a ResourceDictionary

        // Names of your own: write var(--highlight) in the chart, set "highlight" anywhere.
        DesignTokens.Global.Set("highlight", "#FFB000");
        // [/snippet]
    }

    public static void Fonts()
    {
        // [snippet:theme-font]
        // Map a CSS family name to a font registered with MAUI (PostScript name on Apple), then use it.
        SvgFontRegistry.Global.Register("IBM Plex Mono", new Microsoft.Maui.Graphics.Font("IBMPlexMono-Regular"));
        DesignTokens.Global.Set(ChartTokens.Font, "IBM Plex Mono");
        // [/snippet]
    }
}
