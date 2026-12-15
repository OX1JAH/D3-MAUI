// Part of the C# element tree (src/D3/Dom) — mirrors CSSOM §9 getComputedStyle (a simplified cascade: no stylesheets).
namespace D3Net;

/// <summary>
/// Supplies computed style values for elements — the hook through which an application's design system (or a real
/// stylesheet engine) feeds <c>getComputedStyle</c>. Set it on <see cref="DomWindow.StyleResolver"/>.
/// </summary>
public interface IDomStyleResolver
{
    /// <summary>The value of <paramref name="property"/> (a hyphenated CSS name) for <paramref name="element"/>, or
    /// null to fall through to presentation attributes, inheritance and defaults.</summary>
    string? Resolve(DomElement element, string property);
}

/// <summary>
/// Optional companion of <see cref="IDomStyleResolver"/>: when the installed <see cref="DomWindow.StyleResolver"/>
/// also implements this interface, every computed value (inline style included) passes through
/// <see cref="Filter"/> before <see cref="DomWindow.GetComputedStyle"/> returns it. A renderer uses it to report the
/// values it actually paints, e.g. with <c>var(--name)</c> and <c>currentColor</c> substituted.
/// </summary>
public interface IDomComputedValueFilter
{
    /// <summary>Returns the value to report for <paramref name="property"/> (a hyphenated CSS name) of
    /// <paramref name="element"/>; <paramref name="value"/> is the value computed by the default rules.</summary>
    string Filter(DomElement element, string property, string value);
}

/// <summary>A style resolver built from a delegate.</summary>
public sealed class DomStyleResolver(Func<DomElement, string, string?> resolve) : IDomStyleResolver
{
    /// <inheritdoc/>
    public string? Resolve(DomElement element, string property) => resolve(element, property);
}

/// <summary>
/// The read-only declaration returned by <see cref="DomWindow.GetComputedStyle"/>. Each lookup walks: inline style →
/// <see cref="DomWindow.StyleResolver"/> → SVG presentation attribute (e.g. <c>fill="red"</c>) → the parent's
/// computed value for inherited properties → <see cref="DomWindow.ComputedStyleDefaults"/> → "".
/// Values are returned as specified (no colour/unit resolution).
/// </summary>
public sealed class DomComputedStyle : DomStyleDeclaration
{
    private readonly DomElement _element;
    private readonly DomWindow _window;

    internal DomComputedStyle(DomElement element, DomWindow window)
    {
        _element = element;
        _window = window;
    }

    /// <inheritdoc/>
    protected override bool ReadOnly => true;

    /// <inheritdoc/>
    public override int Length => _window.ComputedStyleDefaults.Count;

    /// <inheritdoc/>
    public override string Item(int index) =>
        index >= 0 && index < _window.ComputedStyleDefaults.Count ? _window.ComputedStyleDefaults.Keys.ElementAt(index) : "";

    /// <inheritdoc/>
    public override string GetPropertyPriority(string property) => "";

    /// <inheritdoc/>
    public override string GetPropertyValue(string property)
    {
        string name = DomCss.NormalizeName(property);
        string value = Resolve(_element, name);
        return _window.StyleResolver is IDomComputedValueFilter filter ? filter.Filter(_element, name, value) : value;
    }

    private string Resolve(DomElement element, string name)
    {
        string inline = element.Style.GetPropertyValue(name);
        if (inline.Length > 0) return inline;
        if (_window.StyleResolver?.Resolve(element, name) is { } resolved) return resolved;
        if (element is DomSvgElement && DomCssDefaults.IsPresentationAttribute(name) && element.GetAttribute(name) is { Length: > 0 } attr)
            return attr;
        if (DomCssDefaults.IsInherited(name) && element.ParentElement is { } parent) return Resolve(parent, name);
        return _window.ComputedStyleDefaults.TryGetValue(name, out var d) ? d : "";
    }

    /// <inheritdoc/>
    public override string CssText { get => ""; set => base.CssText = value; }
}

/// <summary>Initial values, inherited properties and SVG presentation attributes used by computed styles.</summary>
public static class DomCssDefaults
{
    /// <summary>Browser-like initial values (as Chrome reports them) for the CSS and SVG properties charts use.</summary>
    public static IReadOnlyDictionary<string, string> Browser { get; } = new Dictionary<string, string>
    {
        ["color"] = "rgb(0, 0, 0)", ["display"] = "inline", ["visibility"] = "visible", ["opacity"] = "1",
        ["fill"] = "rgb(0, 0, 0)", ["fill-opacity"] = "1", ["fill-rule"] = "nonzero", ["stroke"] = "none",
        ["stroke-width"] = "1px", ["stroke-opacity"] = "1", ["stroke-linecap"] = "butt", ["stroke-linejoin"] = "miter",
        ["stroke-miterlimit"] = "4", ["stroke-dasharray"] = "none", ["stroke-dashoffset"] = "0px",
        ["font-family"] = "serif", ["font-size"] = "16px", ["font-style"] = "normal", ["font-weight"] = "400",
        ["font-variant"] = "normal", ["line-height"] = "normal", ["letter-spacing"] = "normal",
        ["word-spacing"] = "0px", ["text-anchor"] = "start", ["dominant-baseline"] = "auto",
        ["alignment-baseline"] = "auto", ["text-decoration"] = "none", ["text-align"] = "start",
        ["white-space"] = "normal", ["direction"] = "ltr", ["writing-mode"] = "horizontal-tb",
        ["pointer-events"] = "auto", ["cursor"] = "auto", ["transform"] = "none", ["overflow"] = "visible",
        ["position"] = "static", ["width"] = "auto", ["height"] = "auto", ["shape-rendering"] = "auto",
        ["text-rendering"] = "auto", ["paint-order"] = "normal", ["vector-effect"] = "none", ["clip-path"] = "none",
        ["mask"] = "none", ["filter"] = "none", ["stop-color"] = "rgb(0, 0, 0)", ["stop-opacity"] = "1",
        ["flood-color"] = "rgb(0, 0, 0)", ["flood-opacity"] = "1", ["touch-action"] = "auto",
        ["user-select"] = "auto", ["mix-blend-mode"] = "normal", ["marker-start"] = "none", ["marker-mid"] = "none",
        ["marker-end"] = "none",
    };

    /// <summary>Close to jsdom 21, which resolves only <c>visibility</c>; everything else computes to "".</summary>
    public static IReadOnlyDictionary<string, string> Minimal { get; } = new Dictionary<string, string>
    {
        ["visibility"] = "visible",
    };

    private static readonly HashSet<string> Inherited = new(StringComparer.Ordinal)
    {
        "color", "cursor", "direction", "visibility", "white-space", "writing-mode", "quotes", "pointer-events",
        "font", "font-family", "font-size", "font-style", "font-variant", "font-weight", "font-stretch",
        "font-size-adjust", "line-height", "letter-spacing", "word-spacing", "text-align", "text-anchor",
        "text-indent", "text-transform", "text-rendering", "text-shadow", "dominant-baseline", "fill",
        "fill-opacity", "fill-rule", "stroke", "stroke-width", "stroke-opacity", "stroke-dasharray",
        "stroke-dashoffset", "stroke-linecap", "stroke-linejoin", "stroke-miterlimit", "paint-order",
        "shape-rendering", "color-interpolation", "color-interpolation-filters", "image-rendering", "clip-rule",
        "marker", "marker-start", "marker-mid", "marker-end", "list-style", "list-style-type", "border-collapse",
        "caption-side", "empty-cells", "user-select",
    };

    private static readonly HashSet<string> Presentation = new(StringComparer.Ordinal)
    {
        "alignment-baseline", "baseline-shift", "clip-path", "clip-rule", "color", "color-interpolation",
        "color-interpolation-filters", "cursor", "cx", "cy", "d", "direction", "display", "dominant-baseline",
        "fill", "fill-opacity", "fill-rule", "filter", "flood-color", "flood-opacity", "font-family", "font-size",
        "font-size-adjust", "font-stretch", "font-style", "font-variant", "font-weight", "height", "image-rendering",
        "letter-spacing", "lighting-color", "marker-end", "marker-mid", "marker-start", "mask", "mask-type",
        "opacity", "overflow", "paint-order", "pointer-events", "r", "rx", "ry", "shape-rendering", "stop-color",
        "stop-opacity", "stroke", "stroke-dasharray", "stroke-dashoffset", "stroke-linecap", "stroke-linejoin",
        "stroke-miterlimit", "stroke-opacity", "stroke-width", "text-anchor", "text-decoration", "text-overflow",
        "text-rendering", "transform", "transform-origin", "unicode-bidi", "vector-effect", "visibility",
        "white-space", "width", "word-spacing", "writing-mode", "x", "y",
    };

    /// <summary>Whether <paramref name="property"/> is inherited by default (CSS/SVG property definitions).</summary>
    public static bool IsInherited(string property) => Inherited.Contains(property);

    /// <summary>Whether <paramref name="property"/> can be set as an SVG presentation attribute (SVG 2 §6.6).</summary>
    public static bool IsPresentationAttribute(string property) => Presentation.Contains(property);
}
