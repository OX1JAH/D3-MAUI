using System;
using System.Linq;
using D3Net.Maui;

namespace D3Gallery.Charts;

/// <summary>The gallery's theme, written into a <see cref="DesignTokens"/> set (normally <see cref="DesignTokens.Global"/>).
/// Chart scenes refer to the values as <c>var(--ink)</c>, <c>var(--accent)</c>…; canvas charts read them with
/// <c>Color("ink")</c>. See <see cref="ChartTokens.Catalog"/> for every name.</summary>
public static class GalleryTheme
{
    /// <summary>The library's built-in look, light or dark: nothing is set but <c>color-scheme</c>, so every token takes
    /// its built-in value. Clears tokens set before (one change notification).</summary>
    public static void Apply(DesignTokens tokens, bool dark)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        using (tokens.BeginUpdate())
        {
            Clear(tokens);
            tokens.Set(ChartTokens.ColorScheme, dark ? "dark" : "light");
        }
    }

    /// <summary>A sample look of a different design system, light or dark, set only through tokens: it shows that no
    /// built-in value has to remain (the snapshot mode renders it with <c>D3_GALLERY_SNAPSHOT_THEME=custom</c>).
    /// Clears tokens set before (one change notification).</summary>
    public static void ApplyCustom(DesignTokens tokens, bool dark)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        using (tokens.BeginUpdate())
        {
            Clear(tokens);
            if (dark)
            {
                tokens.Set(ChartTokens.Background, "#1B2430")
                    .Set(ChartTokens.Ink, "#F1E9D2").Set(ChartTokens.InkDim, "#D8CDB0").Set(ChartTokens.Muted, "#A99F86")
                    .Set(ChartTokens.Rule, "#4A5568").Set(ChartTokens.RuleFaint, "#2D3848")
                    .Set(ChartTokens.Accent, "#F2A65A").Set(ChartTokens.OnAccent, "#1B2430")
                    .Set(ChartTokens.Positive, "#8FD694").Set(ChartTokens.Warning, "#F6D365").Set(ChartTokens.Negative, "#FF8C82")
                    .Set(ChartTokens.OnDark, "#FFF6E0").Set(ChartTokens.OnLight, "#1B2430")
                    .Set(ChartTokens.BadgeBackground, "#F2A65A").Set(ChartTokens.BadgeInk, "#1B2430")
                    .Set(ChartTokens.TooltipBackground, "#2A3648").Set(ChartTokens.TooltipInk, "#F1E9D2")
                    .Set(ChartTokens.TooltipShadow, "rgba(8,12,20,0.6)");
                ChartTokens.SetPalette(tokens, "#F2A65A", "#7FC8A9", "#C9A0DC", "#F28C8C", "#9EC1E6", "#E2C044");
            }
            else
            {
                tokens.Set(ChartTokens.Background, "#FFF8E7")
                    .Set(ChartTokens.Ink, "#3B2F2F").Set(ChartTokens.InkDim, "#5A4A40").Set(ChartTokens.Muted, "#8A7560")
                    .Set(ChartTokens.Rule, "#CDB892").Set(ChartTokens.RuleFaint, "#EADCBE")
                    .Set(ChartTokens.Accent, "#B5651D").Set(ChartTokens.OnAccent, "#FFF8E7")
                    .Set(ChartTokens.Positive, "#2E6F40").Set(ChartTokens.Warning, "#C98B12").Set(ChartTokens.Negative, "#A63D40")
                    .Set(ChartTokens.OnDark, "#FFF8E7").Set(ChartTokens.OnLight, "#2B2222")
                    .Set(ChartTokens.BadgeBackground, "#5C3D2E").Set(ChartTokens.BadgeInk, "#FFF8E7")
                    .Set(ChartTokens.TooltipBackground, "#FFFDF6").Set(ChartTokens.TooltipInk, "#3B2F2F")
                    .Set(ChartTokens.TooltipShadow, "rgba(59,47,47,0.18)");
                ChartTokens.SetPalette(tokens, "#B5651D", "#2E6F40", "#7A4069", "#3D6E8F", "#A63D40", "#8C7A2B");
            }
            tokens.Set(ChartTokens.Font, "Georgia");
        }
    }

    private static void Clear(DesignTokens tokens)
    {
        foreach (string name in tokens.Names.ToList()) tokens.Remove(name);
    }
}
