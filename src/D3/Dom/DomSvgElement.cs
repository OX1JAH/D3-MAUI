// Part of the C# element tree (src/D3/Dom) — mirrors SVG 2 §4.9 SVGElement/SVGGraphicsElement and §5.11
// SVGSVGElement (the members D3 uses: ownerSVGElement, getScreenCTM, getBBox, createSVGPoint, viewBox, width/height).
using System.Globalization;

namespace D3Net;

/// <summary>
/// An element in the SVG namespace (SVG <c>SVGElement</c>, with the <c>SVGGraphicsElement</c> geometry methods).
/// Geometry comes from the document's <see cref="DomDocument.Layout"/>.
/// </summary>
public class DomSvgElement : DomElement
{
    /// <summary>Creates an SVG element (normally via <c>CreateElementNS(DomNamespaces.Svg, name)</c>).</summary>
    public DomSvgElement(DomDocument ownerDocument, string? prefix, string localName)
        : base(ownerDocument, DomNamespaces.Svg, prefix, localName) { }

    /// <summary>The nearest ancestor <c>&lt;svg&gt;</c> element; null for the outermost one (SVG <c>ownerSVGElement</c>).</summary>
    public DomSvgSvgElement? OwnerSVGElement
    {
        get
        {
            for (var n = ParentNode; n is DomSvgElement e; n = n.ParentNode)
                if (e is DomSvgSvgElement svg) return svg;
            return null;
        }
    }

    /// <summary>The element that establishes this element's viewport (same as <see cref="OwnerSVGElement"/> here).</summary>
    public DomSvgSvgElement? ViewportElement => OwnerSVGElement;

    /// <summary>The matrix from this element's user space to viewport (client) coordinates (SVG <c>getScreenCTM</c>).</summary>
    public virtual DomMatrix? GetScreenCTM() => NodeDocument.Layout.GetScreenCTM(this);

    /// <summary>The bounding box in this element's user space (SVG <c>getBBox</c>).</summary>
    public virtual DomRect GetBBox() => NodeDocument.Layout.GetBBox(this);
}

/// <summary>An <c>&lt;svg&gt;</c> element (SVG <c>SVGSVGElement</c>).</summary>
public class DomSvgSvgElement : DomSvgElement
{
    /// <summary>Creates an <c>&lt;svg&gt;</c> element.</summary>
    public DomSvgSvgElement(DomDocument ownerDocument, string? prefix = null) : base(ownerDocument, prefix, "svg") { }

    /// <summary>A new point (0, 0) (SVG <c>createSVGPoint</c>); d3.pointer uses it with <see cref="DomPoint.MatrixTransform"/>.</summary>
    public DomPoint CreateSVGPoint() => new();

    /// <summary>A new identity matrix (SVG <c>createSVGMatrix</c>).</summary>
    public DomMatrix CreateSVGMatrix() => new();

    /// <summary>A new empty rectangle (SVG <c>createSVGRect</c>).</summary>
    public DomRect CreateSVGRect() => new();

    /// <summary>The <c>viewBox</c> attribute (<c>ViewBox.BaseVal</c> is the parsed rectangle; zeros when absent or invalid).</summary>
    public DomSvgAnimatedRect ViewBox => new(this);

    /// <summary>The <c>width</c> attribute as a length (default 100%).</summary>
    public DomSvgAnimatedLength Width => new(this, "width", horizontal: true, defaultValue: "100%");

    /// <summary>The <c>height</c> attribute as a length (default 100%).</summary>
    public DomSvgAnimatedLength Height => new(this, "height", horizontal: false, defaultValue: "100%");

    /// <summary>The <c>x</c> attribute as a length (default 0).</summary>
    public DomSvgAnimatedLength X => new(this, "x", horizontal: true, defaultValue: "0");

    /// <summary>The <c>y</c> attribute as a length (default 0).</summary>
    public DomSvgAnimatedLength Y => new(this, "y", horizontal: false, defaultValue: "0");
}

/// <summary>An animatable rectangle attribute (SVG <c>SVGAnimatedRect</c>); there is no animation, so <see cref="AnimVal"/> = <see cref="BaseVal"/>.</summary>
public sealed class DomSvgAnimatedRect
{
    private readonly DomElement _element;

    internal DomSvgAnimatedRect(DomElement element) => _element = element;

    /// <summary>The parsed <c>viewBox</c> (a fresh object each time; zeros when absent or invalid).</summary>
    public DomRect BaseVal => DomSvgTransform.ParseViewBox(_element.GetAttribute("viewBox")) ?? new DomRect();

    /// <summary>Same as <see cref="BaseVal"/>.</summary>
    public DomRect AnimVal => BaseVal;
}

/// <summary>An animatable length attribute (SVG <c>SVGAnimatedLength</c>); <see cref="AnimVal"/> = <see cref="BaseVal"/>.</summary>
public sealed class DomSvgAnimatedLength
{
    internal DomSvgAnimatedLength(DomElement element, string attribute, bool horizontal, string defaultValue)
    {
        BaseVal = new DomSvgLength(element, attribute, horizontal, defaultValue);
    }

    /// <summary>The attribute's length.</summary>
    public DomSvgLength BaseVal { get; }

    /// <summary>Same as <see cref="BaseVal"/>.</summary>
    public DomSvgLength AnimVal => BaseVal;
}

/// <summary>
/// A length attribute value (SVG <c>SVGLength</c>). <see cref="Value"/> is in user units (CSS px): absolute units are
/// converted; <c>em</c>/<c>ex</c> use a 16px font; percentages (and the 100% default of <c>width</c>/<c>height</c>)
/// resolve through the layout's client width/height of the element.
/// </summary>
public sealed class DomSvgLength
{
    private readonly DomElement _element;
    private readonly string _attribute;
    private readonly bool _horizontal;
    private readonly string _default;

    internal DomSvgLength(DomElement element, string attribute, bool horizontal, string defaultValue)
    {
        _element = element;
        _attribute = attribute;
        _horizontal = horizontal;
        _default = defaultValue;
    }

    /// <summary>The attribute text (or the default when absent).</summary>
    public string ValueAsString
    {
        get => _element.GetAttribute(_attribute) ?? _default;
        set => _element.SetAttribute(_attribute, value);
    }

    /// <summary>The value in user units; setting it writes the attribute as a plain number.</summary>
    public double Value
    {
        get
        {
            string s = ValueAsString.Trim();
            if (DomLayout.ParseAbsoluteLength(s) is { } abs) return abs;
            if (s.EndsWith('%') && double.TryParse(s.AsSpan(0, s.Length - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out double pct))
            {
                var layout = _element.NodeDocument.Layout;
                double size = _horizontal ? layout.GetClientWidth(_element) : layout.GetClientHeight(_element);
                return pct == 100 ? size : size * pct / 100;
            }
            if (s.EndsWith("em", StringComparison.OrdinalIgnoreCase) && double.TryParse(s.AsSpan(0, s.Length - 2), NumberStyles.Float, CultureInfo.InvariantCulture, out double em))
                return em * 16;
            if (s.EndsWith("ex", StringComparison.OrdinalIgnoreCase) && double.TryParse(s.AsSpan(0, s.Length - 2), NumberStyles.Float, CultureInfo.InvariantCulture, out double ex))
                return ex * 8;
            return 0;
        }
        set => _element.SetAttribute(_attribute, Js.NumberToString(value));
    }
}
