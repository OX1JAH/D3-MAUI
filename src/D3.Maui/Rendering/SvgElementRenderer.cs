using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Renders an element the built-in renderer does not know (or replaces a built-in one). Register it by local name:
/// <code>renderer.ElementRenderers["gauge"] = new GaugeRenderer();   // svg.Append("gauge").Attr("value", 0.7)</code>
/// The renderer has already applied the element's transform, clip and visibility; paint in the element's user
/// space. <see cref="Measure"/> supplies the bounding box used for <c>getBBox</c>, client rects and hit testing.
/// </summary>
public abstract class SvgElementRenderer
{
    /// <summary>The element's bounding box in its user space (null when it paints nothing).</summary>
    public abstract RectF? Measure(SvgElementRenderContext context);

    /// <summary>Paints the element.</summary>
    public abstract void Paint(ICanvas canvas, SvgElementRenderContext context);

    /// <summary>Whether <paramref name="point"/> (user space) hits the element; default: inside <see cref="Measure"/>'s box.</summary>
    public virtual bool HitTest(SvgElementRenderContext context, PointF point) =>
        Measure(context) is { } box && box.Contains(point);

    /// <summary>Whether the element's children are rendered as well (default false).</summary>
    public virtual bool RendersChildren => false;
}

/// <summary>What a <see cref="SvgElementRenderer"/> gets: the element, its resolved style and helpers.</summary>
public sealed class SvgElementRenderContext
{
    internal SvgElementRenderContext(DomCanvasRenderer renderer, DomElement element, SvgComputedStyle style, SizeF viewport)
    {
        Renderer = renderer;
        Element = element;
        Style = style;
        Viewport = viewport;
    }

    /// <summary>The renderer (fonts, tokens, measurer).</summary>
    public DomCanvasRenderer Renderer { get; }

    /// <summary>The element being rendered.</summary>
    public DomElement Element { get; }

    /// <summary>Its resolved style (fill, stroke, font…).</summary>
    public SvgComputedStyle Style { get; }

    /// <summary>The size of the nearest viewport (for percentages).</summary>
    public SizeF Viewport { get; }

    /// <summary>An attribute as a length in user units (percentages of the viewport width), or <paramref name="fallback"/>.</summary>
    public double Length(string attribute, double fallback = 0) =>
        CssValues.Length(Element.GetAttribute(attribute), Style.FontSize, Viewport.Width) ?? fallback;

    /// <summary>An attribute or style value with <c>var()</c> references substituted, or null.</summary>
    public string? Value(string name) =>
        Element.GetAttribute(name) is { } v ? Renderer.Styles.SubstituteVariables(Element, v)
        : Renderer.Styles.ComputedValue(Element, name);

    /// <summary>The font for the element's resolved font properties.</summary>
    public IFont Font => Renderer.Fonts.Resolve(Style.FontFamily, Style.FontWeight, Style.Italic);
}
