namespace D3Net.Maui;

/// <summary>One themable value: its token name, what it colours, and what is used when it is not set.</summary>
/// <param name="Name">The token name, without the leading <c>--</c>.</param>
/// <param name="Description">What the value is used for.</param>
/// <param name="Default">The built-in value (light / dark), or the rule used, when the token is not set.</param>
public sealed record ChartTokenInfo(string Name, string Description, string Default);

public static partial class ChartTokens
{
    /// <summary><c>--color-scheme</c>: <c>light</c> or <c>dark</c>, which built-in values unset tokens take. Unset,
    /// it is inferred from the nearest token set that has an <c>ink</c> (light ink: dark) or a <c>bg</c> (dark
    /// background: dark); otherwise light. See <see cref="DesignTokens.IsDark"/>.</summary>
    public const string ColorScheme = "color-scheme";
    /// <summary><c>--bg</c>: the surface the chart sits on (label halos, marker centres, plates behind labels). The
    /// chart does not paint it: set it to the colour behind the chart.</summary>
    public const string Background = "bg";
    /// <summary><c>--ink-dim</c>: strong secondary text (axis titles, second-level axis labels).</summary>
    public const string InkDim = "ink-dim";
    /// <summary><c>--rule-faint</c>: the faintest lines (grid lines unless <c>--grid</c> is set).</summary>
    public const string RuleFaint = "rule-faint";
    /// <summary><c>--on-accent</c>: text and marks drawn on top of the accent colour.</summary>
    public const string OnAccent = "on-accent";
    /// <summary><c>--accent-dim</c>: a translucent accent (bands, areas, highlights).</summary>
    public const string AccentDim = "accent-dim";
    /// <summary><c>--positive</c>: good / income / up.</summary>
    public const string Positive = "positive";
    /// <summary><c>--warning</c>: caution.</summary>
    public const string Warning = "warning";
    /// <summary><c>--negative</c>: bad / loss / down.</summary>
    public const string Negative = "negative";
    /// <summary><c>--on-dark</c>: label text on a dark fill (<c>contrast-color()</c>, labels inside bars and arcs,
    /// badges on a coloured background).</summary>
    public const string OnDark = "on-dark";
    /// <summary><c>--on-light</c>: label text on a light fill (see <see cref="OnDark"/>).</summary>
    public const string OnLight = "on-light";
    /// <summary><c>--title</c>: the chart title.</summary>
    public const string Title = "title";
    /// <summary><c>--subtitle</c>: the chart subtitle.</summary>
    public const string Subtitle = "subtitle";
    /// <summary><c>--legend</c>: legend text.</summary>
    public const string Legend = "legend";
    /// <summary><c>--leader-line</c>: the lines joining outside labels to their marks.</summary>
    public const string LeaderLine = "leader-line";
    /// <summary><c>--grid</c>: major grid lines.</summary>
    public const string Grid = "grid";
    /// <summary><c>--grid-minor</c>: minor grid lines.</summary>
    public const string GridMinor = "grid-minor";
    /// <summary><c>--axis-line</c>: axis domain lines and tick marks.</summary>
    public const string AxisLine = "axis-line";
    /// <summary><c>--axis-label</c>: tick labels.</summary>
    public const string AxisLabel = "axis-label";
    /// <summary><c>--axis-label2</c>: the second label level of a time axis (month under day, year under month).</summary>
    public const string AxisLabel2 = "axis-label2";
    /// <summary><c>--axis-title</c>: axis titles.</summary>
    public const string AxisTitle = "axis-title";
    /// <summary><c>--crosshair</c>: crosshair lines.</summary>
    public const string Crosshair = "crosshair";
    /// <summary><c>--badge-bg</c>: the value badges the crosshair puts on each axis (also colour-legend marks and
    /// axis range strips).</summary>
    public const string BadgeBackground = "badge-bg";
    /// <summary><c>--badge-ink</c>: text in those badges.</summary>
    public const string BadgeInk = "badge-ink";
    /// <summary><c>--band-highlight</c>: the highlight behind the hovered category.</summary>
    public const string BandHighlight = "band-highlight";
    /// <summary><c>--tooltip-shadow</c>: the tooltip's drop shadow (<c>transparent</c> for none).</summary>
    public const string TooltipShadow = "tooltip-shadow";

    /// <summary>How many series colours there are (<c>--series-1</c> … <c>--series-6</c>); further series wrap around.</summary>
    public const int SeriesCount = 6;

    /// <summary>The token name of series colour <paramref name="index"/> (0-based, wraps): <c>series-1</c> …</summary>
    public static string SeriesName(int index) => "series-" + (((index % SeriesCount) + SeriesCount) % SeriesCount + 1);

    /// <summary>A CSS reference to series colour <paramref name="index"/> (0-based, wraps): <c>var(--series-1)</c> …</summary>
    public static string Series(int index) => "var(--" + SeriesName(index) + ")";

    /// <summary>Sets the series colours on <paramref name="tokens"/>. Fewer than <see cref="SeriesCount"/> colours
    /// are repeated, so every <c>--series-n</c> is yours.</summary>
    public static DesignTokens SetPalette(DesignTokens tokens, params string[] colors)
    {
        ArgumentNullException.ThrowIfNull(tokens);
        ArgumentNullException.ThrowIfNull(colors);
        if (colors.Length == 0) throw new ArgumentException("At least one colour is needed.", nameof(colors));
        using (tokens.BeginUpdate())
            for (int i = 0; i < Math.Max(SeriesCount, colors.Length); i++)
                tokens.Set("series-" + (i + 1), colors[i % colors.Length]);
        return tokens;
    }

    // The built-in look (light, dark), used for any of these names that nobody has set. Names that are not here are
    // derived from other tokens where they are drawn (see Catalog).
    private static readonly Dictionary<string, (string Light, string Dark)> s_builtIn = new(StringComparer.Ordinal)
    {
        [ColorScheme] = ("light", "dark"),
        [Background] = ("#FFFFFF", "#000000"),
        [Ink] = ("#000000", "#FFFFFF"),
        [InkDim] = ("rgba(0,0,0,0.72)", "rgba(255,255,255,0.70)"),
        [Muted] = ("#666666", "rgba(255,255,255,0.56)"),
        [Rule] = ("#C0C0C0", "rgba(255,255,255,0.22)"),
        [RuleFaint] = ("#E0E0E0", "rgba(255,255,255,0.10)"),
        [Accent] = ("#0077CC", "#00AAFF"),
        [OnAccent] = ("#FFFFFF", "#000000"),
        [AccentDim] = ("rgba(0,119,204,0.10)", "rgba(0,170,255,0.14)"),
        [Positive] = ("#00843F", "#3CCF7A"),
        [Warning] = ("#F0A020", "#FFB020"),
        [Negative] = ("#D23A3A", "#FF5A5A"),
        ["series-2"] = ("#00996B", "#00996B"),
        ["series-3"] = ("#B57500", "#B57500"),
        ["series-4"] = ("#7A40C2", "#7A40C2"),
        ["series-5"] = ("#C8391E", "#C8391E"),
        ["series-6"] = ("#6A9A00", "#6A9A00"),
        [OnDark] = ("#FFFFFF", "#FFFFFF"),
        [OnLight] = ("#141414", "#141414"),
        [Font] = ("sans-serif", "sans-serif"),
        [BadgeBackground] = ("#262628", "#ECECEE"),
        [BadgeInk] = ("#FFFFFF", "#0A0A0A"),
        [TooltipBackground] = ("#FFFFFF", "#1E1E20"),
        [TooltipInk] = ("#111111", "#FFFFFF"),
        [TooltipShadow] = ("rgba(0,0,0,0.16)", "rgba(0,0,0,0.50)"),
    };

    /// <summary>The built-in value of <paramref name="name"/> for a light or dark chart, or null when the name has
    /// none (values derived from other tokens, such as <c>--grid</c>, and names of your own). <c>series-1</c> is
    /// the accent.</summary>
    public static string? BuiltIn(string name, bool dark)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (name.StartsWith("--", StringComparison.Ordinal)) name = name[2..];
        if (name == "series-1") name = Accent;
        return s_builtIn.TryGetValue(name, out var v) ? (dark ? v.Dark : v.Light) : null;
    }

    private static ChartTokenInfo Fixed(string name, string description) =>
        new(name, description, s_builtIn[name] is var (l, d) && l == d ? l : l + " / " + d);

    /// <summary>Every value a chart reads from its tokens, in the order the README lists them. Set any of them on
    /// <see cref="DesignTokens.Global"/> (the whole app), on one chart's <c>Tokens</c>, or through the chart's
    /// matching property; values are CSS (<c>#RRGGBB</c>, <c>rgba()</c>, names, <c>var(--other)</c>). A token
    /// nobody sets takes the built-in value (light / dark, see <see cref="ColorScheme"/>) or the rule shown.
    /// Names of your own work too: write <c>var(--my-name)</c> in a chart and set <c>my-name</c>.</summary>
    public static IReadOnlyList<ChartTokenInfo> Catalog { get; } =
    [
        new(ColorScheme, "Which built-in values unset tokens take: light or dark.", "dark when the nearest ink set is light or the nearest bg set is dark, else light"),
        Fixed(Background, "The surface the chart sits on (the chart does not paint it): label halos, marker centres, plates behind axis labels."),
        Fixed(Ink, "Text, primary marks, currentColor, plot lines."),
        Fixed(InkDim, "Strong secondary text: axis titles, second time-axis labels."),
        Fixed(Muted, "Secondary text: tick labels, subtitle, crosshair, leader lines."),
        Fixed(Rule, "Lines and borders: axis lines and ticks."),
        Fixed(RuleFaint, "Faintest lines: grid lines."),
        Fixed(Accent, "The highlighted series, series-1, the default tooltip marker."),
        Fixed(OnAccent, "For chart code: text and marks on the accent colour."),
        new(AccentDim, "For chart code: translucent accent for bands and areas.", "accent at 10% / 14%"),
        Fixed(Positive, "For chart code: good, income, up."),
        Fixed(Warning, "For chart code: caution."),
        Fixed(Negative, "For chart code: bad, loss, down."),
        new("series-1", "Series colour 1: series added without a colour take series-1, series-2, ... in order.", "accent"),
        Fixed("series-2", "Series colour 2."),
        Fixed("series-3", "Series colour 3."),
        Fixed("series-4", "Series colour 4."),
        Fixed("series-5", "Series colour 5."),
        Fixed("series-6", "Series colour 6 (a seventh series takes series-1 again)."),
        Fixed(OnDark, "Label text on dark fills: contrast-color(), labels inside bars and arcs, badges on a coloured background."),
        Fixed(OnLight, "Label text on light fills (see on-dark)."),
        Fixed(Font, "Font family of all chart text (generic names map to the system font)."),
        new(Title, "Chart title.", "ink"),
        new(Subtitle, "Chart subtitle.", "muted"),
        new(Legend, "Legend text.", "ink"),
        new(LeaderLine, "Lines from outside labels to their marks (drawn at 70% opacity in SVG charts).", "muted (SVG charts); ink at 45% (canvas charts)"),
        new(Grid, "Major grid lines.", "rule-faint"),
        new(GridMinor, "Minor grid lines.", "grid at half strength"),
        new(AxisLine, "Axis lines, tick marks, radial axis rings.", "rule"),
        new(AxisLabel, "Tick labels.", "muted"),
        new(AxisLabel2, "Second label level of a time axis.", "ink-dim"),
        new(AxisTitle, "Axis titles (ChartAxis titles; the chart's XAxisTitle / YAxisTitle use muted when unset).", "ink-dim"),
        new(Crosshair, "Crosshair lines.", "muted (at most 55% strength on charts without axes)"),
        Fixed(BadgeBackground, "Axis value badges, colour-legend marks, axis range strips."),
        Fixed(BadgeInk, "Text in axis value badges."),
        new(BandHighlight, "Highlight behind the hovered category.", "ink at 5.5% / 8%"),
        Fixed(TooltipBackground, "Tooltip panel."),
        Fixed(TooltipInk, "Tooltip title and values."),
        new(TooltipMuted, "Tooltip row labels.", "tooltip-ink at 62% / 66%"),
        new(TooltipBorder, "Tooltip border.", "ink at 14% / 16%"),
        Fixed(TooltipShadow, "Tooltip drop shadow (transparent for none)."),
    ];
}
