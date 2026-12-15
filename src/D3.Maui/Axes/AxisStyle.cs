using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// The resolved look of axes, gridlines, crosshairs and value badges for one paint, from the view's design tokens.
/// Every chart host uses the same tokens, so axes look the same on every chart:
/// <list type="bullet">
/// <item><c>--axis-label</c> (default <c>--muted</c>): tick labels; <c>--axis-title</c> (default <c>--ink-dim</c>,
/// then <c>--muted</c>): axis titles.</item>
/// <item><c>--axis-line</c> (default <c>--rule</c>): domain line and ticks; <c>--grid</c> (default
/// <c>--rule-faint</c>): major gridlines; <c>--grid-minor</c>: minor gridlines (default: <c>--grid</c> at half
/// opacity).</item>
/// <item><c>--crosshair</c> (default <c>--muted</c>): crosshair lines; <c>--badge-bg</c> / <c>--badge-ink</c>
/// (built-in: near-black with white text in light themes, near-white with black text in dark themes): value badges;
/// <c>--band-highlight</c> (default <c>--ink</c> at 5.5%, dark 8%): the hovered category.</item>
/// <item><c>--on-dark</c> / <c>--on-light</c>: text on a badge with its own colour; <c>--bg</c>: plates behind labels.</item>
/// </list>
/// Light or dark follows <see cref="DesignTokens.IsDark"/>. See <see cref="ChartTokens.Catalog"/> for every token.
/// </summary>
public sealed class AxisStyle
{
    /// <summary>Tick label colour.</summary>
    public Color Label { get; set; } = Colors.Gray;
    /// <summary>Axis title colour.</summary>
    public Color Title { get; set; } = Colors.DimGray;
    /// <summary>Second-level label colour (multi-level time labels).</summary>
    public Color Label2 { get; set; } = Colors.Black;
    /// <summary>Domain line and tick colour.</summary>
    public Color Line { get; set; } = Colors.Silver;
    /// <summary>Major gridline colour.</summary>
    public Color Grid { get; set; } = Colors.Gainsboro;
    /// <summary>Minor gridline colour.</summary>
    public Color MinorGrid { get; set; } = Colors.WhiteSmoke;
    /// <summary>Crosshair line colour.</summary>
    public Color Crosshair { get; set; } = Colors.Gray;
    /// <summary>Badge fill.</summary>
    public Color BadgeBackground { get; set; } = Color.FromRgb(0x26, 0x26, 0x28);
    /// <summary>Badge text.</summary>
    public Color BadgeInk { get; set; } = Colors.White;
    /// <summary>Band highlight (hovered category).</summary>
    public Color BandHighlight { get; set; } = new(0, 0, 0, 0.06f);
    /// <summary>The ink (plot line labels).</summary>
    public Color Ink { get; set; } = Colors.Black;
    /// <summary>The chart background (marker centres, label halos).</summary>
    public Color Background { get; set; } = Colors.White;
    /// <summary>Text on a dark badge or fill (<c>--on-dark</c>).</summary>
    public Color OnDark { get; set; } = Colors.White;
    /// <summary>Text on a light badge or fill (<c>--on-light</c>).</summary>
    public Color OnLight { get; set; } = LabelColors.Dark;
    /// <summary>Whether the theme is dark (<see cref="DesignTokens.IsDark"/>).</summary>
    public bool Dark { get; set; }
    /// <summary>Regular font.</summary>
    public IFont Font { get; set; } = Microsoft.Maui.Graphics.Font.Default;
    /// <summary>Medium font (titles).</summary>
    public IFont MediumFont { get; set; } = Microsoft.Maui.Graphics.Font.Default;
    /// <summary>Semibold font (second-level labels, badges).</summary>
    public IFont StrongFont { get; set; } = Microsoft.Maui.Graphics.Font.DefaultBold;
    /// <summary>Font for a CSS weight.</summary>
    public Func<int, IFont> FontOf { get; set; } = w => w >= 600 ? Microsoft.Maui.Graphics.Font.DefaultBold : Microsoft.Maui.Graphics.Font.Default;
    /// <summary>Badge font size.</summary>
    public float BadgeFontSize { get; set; } = 10.5f;
    /// <summary>Resolves a CSS colour (<c>var()</c> allowed).</summary>
    public Func<string?, Color?> ResolveColor { get; set; } = MauiColors.ParseCss;

    /// <summary>Builds the style from <paramref name="tokens"/> and <paramref name="fonts"/>.</summary>
    public static AxisStyle FromTokens(DesignTokens tokens, SvgFontRegistry fonts)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(fonts);
        Color? Get(string name) => tokens.Get(name) is { Length: > 0 } v ? MauiColors.ParseCss(CssValues.SubstituteVars(v, tokens.Get)) : null;
        bool dark = tokens.IsDark;
        var ink = Get(ChartTokens.Ink) ?? (dark ? Colors.White : Colors.Black);
        var muted = Get(ChartTokens.Muted) ?? ink.WithAlpha(0.6f);
        var rule = Get(ChartTokens.Rule) ?? ink.WithAlpha(0.25f);
        var grid = Get(ChartTokens.Grid) ?? Get(ChartTokens.RuleFaint) ?? ink.WithAlpha(0.1f);
        string family = ChartLabelProperties.Family(tokens);
        return new AxisStyle
        {
            Label = Get(ChartTokens.AxisLabel) ?? muted,
            Title = Get(ChartTokens.AxisTitle) ?? Get(ChartTokens.InkDim) ?? muted,
            Label2 = Get(ChartTokens.AxisLabel2) ?? Get(ChartTokens.InkDim) ?? ink,
            Line = Get(ChartTokens.AxisLine) ?? rule,
            Grid = grid,
            MinorGrid = Get(ChartTokens.GridMinor) ?? grid.WithAlpha(grid.Alpha * 0.5f),
            Crosshair = Get(ChartTokens.Crosshair) ?? muted,
            BadgeBackground = Get(ChartTokens.BadgeBackground) ?? (dark ? Color.FromRgb(0xEC, 0xEC, 0xEE) : Color.FromRgb(0x26, 0x26, 0x28)),
            BadgeInk = Get(ChartTokens.BadgeInk) ?? (dark ? Color.FromRgb(0x0A, 0x0A, 0x0A) : Colors.White),
            BandHighlight = Get(ChartTokens.BandHighlight) ?? ink.WithAlpha(ink.Alpha * (dark ? 0.08f : 0.055f)),
            OnDark = Get(ChartTokens.OnDark) ?? Colors.White,
            OnLight = Get(ChartTokens.OnLight) ?? LabelColors.Dark,
            Ink = ink,
            Background = Get(ChartTokens.Background) ?? (dark ? Colors.Black : Colors.White),
            Dark = dark,
            Font = fonts.Resolve(family, 400, false),
            MediumFont = fonts.Resolve(family, 500, false),
            StrongFont = fonts.Resolve(family, 600, false),
            FontOf = w => fonts.Resolve(family, w, false),
            ResolveColor = css => string.IsNullOrWhiteSpace(css) ? null : MauiColors.ParseCss(CssValues.SubstituteVars(css, tokens.Get)),
        };
    }
}
