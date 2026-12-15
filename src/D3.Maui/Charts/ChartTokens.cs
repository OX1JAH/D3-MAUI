namespace D3Net.Maui;

using Color = Microsoft.Maui.Graphics.Color;

/// <summary>
/// The names of the design tokens charts read (see <see cref="Catalog"/> for every one, what it colours and its
/// default). Some are also bindable properties of every chart host (bind them to the app's theme, e.g.
/// <c>chart.SetDynamicResource(D3Chart&lt;T&gt;.AccentProperty, "Color.accent")</c>); each property is mirrored into
/// the view's <see cref="DesignTokens"/> under these names, so scene code writes <c>var(--accent)</c>.
/// </summary>
public static partial class ChartTokens
{
    /// <summary><c>--ink</c>: text, primary marks, plot lines (also the chart's <c>currentColor</c>).</summary>
    public const string Ink = "ink";
    /// <summary><c>--muted</c>: secondary text (tick labels, subtitle, crosshair, leader lines by default).</summary>
    public const string Muted = "muted";
    /// <summary><c>--rule</c>: lines and borders (axis lines and ticks by default).</summary>
    public const string Rule = "rule";
    /// <summary><c>--accent</c>: the highlighted series.</summary>
    public const string Accent = "accent";
    /// <summary><c>--font</c>: the font family of all chart text (default family of the scene; built-in
    /// <c>sans-serif</c>, the system font).</summary>
    public const string Font = "font";
    /// <summary><c>--tooltip-bg</c>: tooltip panel fill (built-in: white, dark <c>#1E1E20</c>).</summary>
    public const string TooltipBackground = "tooltip-bg";
    /// <summary><c>--tooltip-ink</c>: tooltip title and value text.</summary>
    public const string TooltipInk = "tooltip-ink";
    /// <summary><c>--tooltip-muted</c>: tooltip row labels (default: <c>--tooltip-ink</c> at 62%, dark 66%).</summary>
    public const string TooltipMuted = "tooltip-muted";
    /// <summary><c>--tooltip-border</c>: tooltip panel border (default: <c>--ink</c> at 14%, dark 16%).</summary>
    public const string TooltipBorder = "tooltip-border";

    /// <summary>Creates a colour <see cref="BindableProperty"/> on <typeparamref name="TOwner"/> that writes its value
    /// into the owner's tokens under <paramref name="token"/> (and so repaints it once). While the property is null
    /// (the default) the token is not set on the view, so it comes from the parent tokens
    /// (<see cref="DesignTokens.Global"/>, i.e. the app theme). Use it to add tokens of your own to a chart subclass.</summary>
    public static BindableProperty ColorProperty<TOwner>(string propertyName, string token)
        where TOwner : BindableObject, ITokenHost =>
        BindableProperty.Create(propertyName, typeof(Color), typeof(TOwner), null,
            propertyChanged: (b, _, n) => SetOrRemove(((ITokenHost)b).Tokens, token, (n as Color)?.ToCss()));

    /// <summary>Creates a string <see cref="BindableProperty"/> mirrored into the tokens under <paramref name="token"/>
    /// (null, the default, leaves the token to the parent tokens).</summary>
    public static BindableProperty StringProperty<TOwner>(string propertyName, string token)
        where TOwner : BindableObject, ITokenHost =>
        BindableProperty.Create(propertyName, typeof(string), typeof(TOwner), null,
            propertyChanged: (b, _, n) => SetOrRemove(((ITokenHost)b).Tokens, token, n as string));

    private static void SetOrRemove(DesignTokens tokens, string token, string? value)
    {
        if (string.IsNullOrEmpty(value)) tokens.Remove(token);
        else tokens.Set(token, value);
    }
}

/// <summary>Something with design tokens (the chart hosts).</summary>
public interface ITokenHost
{
    /// <summary>The host's tokens.</summary>
    DesignTokens Tokens { get; }
}
