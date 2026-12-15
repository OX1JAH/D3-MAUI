namespace D3Net.Maui;

/// <summary>
/// Resolves SVG/CSS properties for the element tree exactly as <see cref="DomCanvasRenderer"/> paints them:
/// inline <c>style</c> → <see cref="StyleSheet"/> rules → SVG presentation attributes → inheritance → initial
/// values, with <c>var(--name)</c> references substituted from ancestors' custom properties and
/// <see cref="Tokens"/>, and <c>currentColor</c> resolved.
/// <para>Installed as the document window's <see cref="DomWindow.StyleResolver"/> (by
/// <see cref="DomCanvasRenderer.Attach"/>), so <c>window.GetComputedStyle(element)</c> — and therefore d3's
/// <c>selection.style(name)</c> getter and transition start values — report the painted values.</para>
/// </summary>
public sealed class SvgStyleResolver : IDomStyleResolver, IDomComputedValueFilter
{
    private static readonly HashSet<string> ColorProperties = new(StringComparer.Ordinal)
    {
        "fill", "stroke", "color", "stop-color", "flood-color", "lighting-color",
    };

    /// <summary>Creates a resolver over <paramref name="tokens"/> (a new set falling back to
    /// <see cref="DesignTokens.Global"/> when null).</summary>
    public SvgStyleResolver(DesignTokens? tokens = null, SvgStyleSheet? styleSheet = null)
    {
        Tokens = tokens ?? new DesignTokens(DesignTokens.Global);
        StyleSheet = styleSheet ?? new SvgStyleSheet();
    }

    /// <summary>The design tokens <c>var(--name)</c> resolves against.</summary>
    public DesignTokens Tokens { get; }

    /// <summary>Author rules applied between inline style and presentation attributes.</summary>
    public SvgStyleSheet StyleSheet { get; }

    /// <summary>The initial value of <c>color</c> (what <c>currentColor</c> means when nothing sets it), e.g.
    /// <c>"var(--ink)"</c>. Default <c>black</c>.</summary>
    public string DefaultColor { get; set; } = "black";

    /// <summary>The initial <c>font-family</c>. Default <c>sans-serif</c> (the platform UI font).</summary>
    public string DefaultFontFamily { get; set; } = "sans-serif";

    /// <summary>The initial <c>font-size</c> in px. Default 16 (browsers' default).</summary>
    public double DefaultFontSize { get; set; } = 16;

    /// <summary>The SVG initial value of <paramref name="property"/> (hyphenated), or null for properties the
    /// renderer does not use.</summary>
    public string? InitialValue(string property) => property switch
    {
        "fill" => "black",
        "fill-opacity" or "stroke-opacity" or "opacity" or "stop-opacity" or "flood-opacity" => "1",
        "fill-rule" or "clip-rule" => "nonzero",
        "stroke" => "none",
        "stroke-width" => "1",
        "stroke-linecap" => "butt",
        "stroke-linejoin" => "miter",
        "stroke-miterlimit" => "4",
        "stroke-dasharray" => "none",
        "stroke-dashoffset" => "0",
        "color" => DefaultColor,
        "font-family" => DefaultFontFamily,
        "font-size" => MauiColors.Css(DefaultFontSize),
        "font-weight" => "normal",
        "font-style" => "normal",
        "text-anchor" => "start",
        "dominant-baseline" or "alignment-baseline" => "auto",
        "visibility" => "visible",
        "display" => "inline",
        "pointer-events" => "visiblePainted",
        "cursor" => "auto",
        "paint-order" => "normal",
        "clip-path" => "none",
        "stop-color" => "black",
        "shape-rendering" => "auto",
        _ => null,
    };

    /// <summary>The value written for <paramref name="property"/> on <paramref name="element"/> itself (inline style,
    /// then style-sheet rules, then the presentation attribute), before <c>var()</c> substitution; null if none.</summary>
    public string? Specified(DomElement element, string property)
    {
        ArgumentNullException.ThrowIfNull(element);
        if (element.HasAttribute("style"))
        {
            string inline = element.Style.GetPropertyValue(property);
            if (inline.Length > 0) return inline;
        }
        if (StyleSheet.Count > 0 && StyleSheet.Find(element, property) is { } rule) return rule;
        if (element is DomSvgElement && !property.StartsWith("--", StringComparison.Ordinal)
            && DomCssDefaults.IsPresentationAttribute(property) && element.GetAttribute(property) is { Length: > 0 } attr)
            return attr;
        return null;
    }

    /// <summary>Substitutes <c>var(--name[, fallback])</c> references in <paramref name="value"/> as seen from
    /// <paramref name="element"/>; null when a reference cannot be resolved.</summary>
    public string? SubstituteVariables(DomElement? element, string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return CssValues.SubstituteVars(value, name => LookupVariable(element, name));
    }

    /// <summary>The value of custom property <c>--<paramref name="name"/></c> for <paramref name="element"/>: its own or
    /// an ancestor's declaration, else the token.</summary>
    public string? LookupVariable(DomElement? element, string name)
    {
        string prop = "--" + name;
        for (var e = element; e != null; e = e.ParentElement)
            if (Specified(e, prop) is { } v) return v;
        return Tokens.Get(name);
    }

    /// <summary>
    /// The computed value of <paramref name="property"/> for <paramref name="element"/> as painted (variables and
    /// <c>currentColor</c> substituted, inheritance applied); null for properties the renderer does not know.
    /// </summary>
    public string? ComputedValue(DomElement element, string property)
    {
        ArgumentNullException.ThrowIfNull(element);
        string? initial = InitialValue(property);
        if (initial is null) return null;
        string? v = Specified(element, property);
        if (v is not null) v = SubstituteVariables(element, v);
        if (v is null || v == "inherit")
        {
            bool inherits = v == "inherit" || DomCssDefaults.IsInherited(property);
            if (inherits && element.ParentElement is { } parent) return ComputedValue(parent, property) ?? initial;
            v = CssValues.SubstituteVars(initial, n => Tokens.Get(n)) ?? initial;
        }
        if (ColorProperties.Contains(property) && property != "color" && v.Equals("currentColor", StringComparison.OrdinalIgnoreCase))
            return ComputedValue(element, "color");
        return v;
    }

    /// <inheritdoc/>
    string? IDomStyleResolver.Resolve(DomElement element, string property) =>
        element is DomSvgElement ? ComputedValue(element, property) : null;

    /// <inheritdoc/>
    string IDomComputedValueFilter.Filter(DomElement element, string property, string value)
    {
        if (value.Contains("var(", StringComparison.Ordinal)) value = SubstituteVariables(element, value) ?? "";
        if (element is not DomSvgElement || !ColorProperties.Contains(property)) return value;
        if (property != "color" && value.Equals("currentColor", StringComparison.OrdinalIgnoreCase))
            value = ComputedValue(element, "color") ?? value;
        return NormalizeColor(value);
    }

    /// <summary>Browsers report computed colours as <c>rgb()</c>/<c>rgba()</c>; paint servers (<c>url(...)</c>),
    /// <c>none</c> and unparseable values are returned unchanged.</summary>
    private static string NormalizeColor(string value)
    {
        string v = value.Trim();
        if (v.Length == 0 || v.Equals("none", StringComparison.OrdinalIgnoreCase) || v.StartsWith("url(", StringComparison.OrdinalIgnoreCase))
            return value;
        if (v.Equals("transparent", StringComparison.OrdinalIgnoreCase)) return "rgba(0, 0, 0, 0)";
        return D3.Color(v) is { } c && c.Displayable() ? c.FormatRgb() : value;
    }
}
