using System.Numerics;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>What a scene node draws.</summary>
internal enum SceneKind
{
    Container,
    Shape,
    Text,
    TextSpan,
    Image,
    Custom,
}

/// <summary>One positioned run of text (a text node's characters between position changes).</summary>
internal sealed record TextRun(string Text, float X, float Y, float Width, float Ascent, float Descent, IFont Font,
    float FontSize, SvgComputedStyle Style, DomElement Owner);

/// <summary>
/// One rendered element of the last layout pass: its resolved style, transform, geometry (in its own user space)
/// and bounding box. Painting and hit testing both read these, so what is hit is what was painted.
/// </summary>
internal sealed class SceneNode(DomElement element, SceneNode? parent, SvgComputedStyle style)
{
    public DomElement Element { get; } = element;
    public SceneNode? Parent { get; } = parent;
    public SvgComputedStyle Style { get; } = style;
    public List<SceneNode> Children { get; } = [];
    public SceneKind Kind { get; set; } = SceneKind.Container;

    /// <summary>The element's own transform (transform attribute; for svg also x/y and the viewBox mapping).</summary>
    public Matrix3x2 Local { get; set; } = Matrix3x2.Identity;

    /// <summary>Maps this element's user space (after <see cref="Local"/>) to view coordinates.</summary>
    public Matrix3x2 ToView { get; set; } = Matrix3x2.Identity;

    /// <summary>Shape geometry in user space.</summary>
    public PathF? Geometry { get; set; }

    /// <summary>The rectangle clipped to (nested svg viewports), in user space.</summary>
    public RectF? ViewportClip { get; set; }

    /// <summary>The <c>clip-path</c> region in user space.</summary>
    public PathF? ClipPath { get; set; }

    /// <summary>The clip rule of <see cref="ClipPath"/>.</summary>
    public WindingMode ClipRule { get; set; } = WindingMode.NonZero;

    /// <summary>Text runs (text: all runs of the element and its tspans; tspan: its own runs).</summary>
    public List<TextRun>? Runs { get; set; }

    /// <summary>The image and its destination rectangle (image elements).</summary>
    public (IImage Image, RectF Dest)? Image { get; set; }

    /// <summary>The custom renderer and its context (custom elements).</summary>
    public (SvgElementRenderer Renderer, SvgElementRenderContext Context)? Custom { get; set; }

    /// <summary>The bounding box in user space (getBBox), or null when empty.</summary>
    public RectF? BBox { get; set; }

    /// <summary>Whether this node is drawn by an ancestor (tspans are painted by their text element).</summary>
    public bool PaintedByParent { get; set; }

    private List<Polyline>? _flat;

    /// <summary>The geometry flattened for hit testing (cached).</summary>
    public List<Polyline> Flattened => _flat ??= Geometry is null ? [] : PathFlattener.Flatten(Geometry, 0.5f);
}
