using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// The resolved look of a tooltip (colours, fonts, metrics) for one paint. Colours come from the view's design
/// tokens: <c>--tooltip-bg</c>, <c>--tooltip-ink</c>, <c>--tooltip-muted</c>, <c>--tooltip-border</c> (set them with
/// the views' <c>TooltipBackground</c>/<c>TooltipInk</c>/<c>TooltipBorder</c> properties or app-wide in
/// <see cref="DesignTokens.Global"/>), plus <c>--tooltip-shadow</c>, <c>--crosshair</c> (the rules of charts without
/// axes), <c>--accent</c> (default marker) and <c>--bg</c> (marker centres). Unset ones take the built-in light or
/// dark look (<see cref="DesignTokens.IsDark"/>): white panel and near-black text, or a near-black panel and white
/// text. See <see cref="ChartTokens.Catalog"/>.
/// </summary>
public sealed class TooltipStyle
{
    /// <summary>Panel fill.</summary>
    public Color Background { get; set; } = Colors.White;
    /// <summary>Panel border (null: none).</summary>
    public Color? Border { get; set; }
    /// <summary>Title and value text.</summary>
    public Color Ink { get; set; } = Colors.Black;
    /// <summary>Row labels.</summary>
    public Color Muted { get; set; } = Colors.Gray;
    /// <summary>Crosshair rules (charts without axes).</summary>
    public Color Rule { get; set; } = Colors.Gray;
    /// <summary>Default marker / swatch colour.</summary>
    public Color Accent { get; set; } = Colors.SteelBlue;
    /// <summary>Marker centre (the chart background).</summary>
    public Color MarkerFill { get; set; } = Colors.White;
    /// <summary>Shadow colour (null: no shadow).</summary>
    public Color? Shadow { get; set; } = new(0, 0, 0, 0.18f);
    /// <summary>Text font (regular).</summary>
    public IFont Font { get; set; } = Microsoft.Maui.Graphics.Font.Default;
    /// <summary>Title and value font (semibold).</summary>
    public IFont StrongFont { get; set; } = Microsoft.Maui.Graphics.Font.DefaultBold;
    /// <summary>Row font size.</summary>
    public float FontSize { get; set; } = 12;
    /// <summary>Title font size.</summary>
    public float TitleFontSize { get; set; } = 12;
    /// <summary>Corner radius.</summary>
    public float CornerRadius { get; set; } = 6;
    /// <summary>Horizontal padding.</summary>
    public float PaddingX { get; set; } = 10;
    /// <summary>Vertical padding.</summary>
    public float PaddingY { get; set; } = 7;
    /// <summary>Swatch size.</summary>
    public float SwatchSize { get; set; } = 8;
    /// <summary>Caret size (0: none).</summary>
    public float CaretSize { get; set; } = 6;
    /// <summary>Widest panel; longer labels are truncated with an ellipsis.</summary>
    public float MaxWidth { get; set; } = 260;
    /// <summary>Resolves a CSS colour (with <c>var()</c>) against the view's tokens.</summary>
    public Func<string?, Color?> ResolveColor { get; set; } = MauiColors.ParseCss;

    /// <summary>Builds the style for a view from its tokens and fonts.</summary>
    public static TooltipStyle FromTokens(DesignTokens tokens, SvgFontRegistry fonts, float fontSize = 12, float cornerRadius = 6)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(fonts);
        Color? Get(string name) => MauiColors.ParseCss(CssValues.SubstituteVars(tokens.Get(name) ?? "", tokens.Get));
        bool darkTheme = tokens.IsDark;
        var ink = Get(ChartTokens.Ink) ?? (darkTheme ? Colors.White : Colors.Black);
        var bgToken = Get(ChartTokens.Background);
        var muted = Get(ChartTokens.Muted) ?? ink.WithAlpha(0.5f);
        string family = tokens.Get(ChartTokens.Font) is { Length: > 0 } f ? CssValues.SubstituteVars(f, tokens.Get) ?? "sans-serif" : "sans-serif";
        var style = new TooltipStyle
        {
            Background = Get(ChartTokens.TooltipBackground) ?? (darkTheme ? Color.FromRgb(0x1E, 0x1E, 0x20) : Colors.White),
            Ink = Get(ChartTokens.TooltipInk) ?? (darkTheme ? Colors.White : Color.FromRgb(0x11, 0x11, 0x11)),
            Border = Get(ChartTokens.TooltipBorder) ?? ink.WithAlpha(ink.Alpha * (darkTheme ? 0.16f : 0.14f)),
            Rule = Get(ChartTokens.Crosshair) ?? muted.WithAlpha(Math.Min(muted.Alpha, 0.55f)),
            Accent = Get(ChartTokens.Accent) ?? Colors.SteelBlue,
            MarkerFill = bgToken ?? (darkTheme ? Colors.Black : Colors.White),
            Shadow = Get(ChartTokens.TooltipShadow) ?? (darkTheme ? new Color(0, 0, 0, 0.5f) : new Color(0, 0, 0, 0.16f)),
            Font = fonts.Resolve(family, 400, false),
            StrongFont = fonts.Resolve(family, 600, false),
            FontSize = fontSize,
            TitleFontSize = fontSize,
            CornerRadius = cornerRadius,
            ResolveColor = css => string.IsNullOrWhiteSpace(css) ? null : MauiColors.ParseCss(CssValues.SubstituteVars(css, tokens.Get)),
        };
        style.Muted = Get(ChartTokens.TooltipMuted) ?? style.Ink.WithAlpha(darkTheme ? 0.66f : 0.62f);
        return style;
    }
}
