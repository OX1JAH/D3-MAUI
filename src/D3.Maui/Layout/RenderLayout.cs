using System.Numerics;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// The element tree's geometry as last laid out by a <see cref="DomCanvasRenderer"/> (an <see cref="IDomLayout"/>;
/// install it with <see cref="DomCanvasRenderer.Attach"/>). Client coordinates are view coordinates (device-independent
/// units inside the hosting view). Queries re-run the layout first when the tree changed since the last pass, so
/// <c>getBBox()</c> right after appending text is correct. Elements outside the rendered svg fall back to
/// <see cref="DomLayout"/>'s defaults.
/// </summary>
public sealed class RenderLayout : DomLayout
{
    private readonly DomCanvasRenderer _renderer;

    internal RenderLayout(DomCanvasRenderer renderer) => _renderer = renderer;

    /// <summary>The renderer this layout belongs to.</summary>
    internal DomCanvasRenderer Renderer => _renderer;

    /// <inheritdoc/>
    public override DomRect GetBoundingClientRect(DomElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        _renderer.EnsureCurrent();
        if (ReferenceEquals(element, _renderer.Root))
        {
            var v = _renderer.Viewport;
            var root = _renderer.NodeOf(element);
            if (root?.ViewportClip is { } clip)
            {
                var r = SceneBuilder.TransformRect(clip, root.ToView);
                return new DomRect(r.X, r.Y, r.Width, r.Height);
            }
            return new DomRect(v.X, v.Y, v.Width, v.Height);
        }
        if (_renderer.NodeOf(element) is { BBox: { } box } node)
        {
            var r = SceneBuilder.TransformRect(box, node.ToView);
            return new DomRect(r.X, r.Y, r.Width, r.Height);
        }
        return base.GetBoundingClientRect(element);
    }

    /// <inheritdoc/>
    public override double GetClientWidth(DomElement element)
    {
        _renderer.EnsureCurrent();
        return ReferenceEquals(element, _renderer.Root) ? GetBoundingClientRect(element).Width : base.GetClientWidth(element);
    }

    /// <inheritdoc/>
    public override double GetClientHeight(DomElement element)
    {
        _renderer.EnsureCurrent();
        return ReferenceEquals(element, _renderer.Root) ? GetBoundingClientRect(element).Height : base.GetClientHeight(element);
    }

    /// <inheritdoc/>
    public override DomMatrix? GetScreenCTM(DomSvgElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        _renderer.EnsureCurrent();
        if (_renderer.NodeOf(element) is { } node)
        {
            var m = node.ToView;
            return new DomMatrix(m.M11, m.M12, m.M21, m.M22, m.M31, m.M32);
        }
        return base.GetScreenCTM(element);
    }

    /// <inheritdoc/>
    public override DomRect GetBBox(DomSvgElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        _renderer.EnsureCurrent();
        if (_renderer.NodeOf(element) is { } node)
            return node.BBox is { } b ? new DomRect(b.X, b.Y, b.Width, b.Height) : new DomRect();
        return base.GetBBox(element);
    }

    /// <summary>
    /// The topmost element painted at (<paramref name="x"/>, <paramref name="y"/>) in view coordinates, honouring
    /// <c>pointer-events</c>, <c>visibility</c>, <c>display</c>, transforms and clipping (like
    /// <c>document.elementFromPoint</c>). Empty space inside the root svg hits the svg element; null outside it.
    /// </summary>
    public DomElement? ElementFromPoint(double x, double y)
    {
        _renderer.EnsureCurrent();
        if (_renderer.Scene is not { } scene) return null;
        var p = new Vector2((float)x, (float)y);
        if (Hit(scene, p) is { } hit) return hit;
        return InsideViewport(scene, p) ? scene.Element : null;
    }

    /// <summary>Every element under the point, topmost first (painted leaves and their ancestors are not repeated).</summary>
    public IReadOnlyList<DomElement> ElementsFromPoint(double x, double y)
    {
        _renderer.EnsureCurrent();
        var result = new List<DomElement>();
        if (_renderer.Scene is not { } scene) return result;
        HitAll(scene, new Vector2((float)x, (float)y), result);
        if (InsideViewport(scene, new Vector2((float)x, (float)y)) && !result.Contains(scene.Element)) result.Add(scene.Element);
        return result;
    }

    private static bool InsideViewport(SceneNode root, Vector2 p) =>
        root.ViewportClip is not { } clip || ToUser(root, p) is { } u && clip.Contains(u.X, u.Y);

    private static PointF? ToUser(SceneNode node, Vector2 viewPoint)
    {
        if (!Matrix3x2.Invert(node.ToView, out var inv)) return null;
        var u = Vector2.Transform(viewPoint, inv);
        return new PointF(u.X, u.Y);
    }

    private static DomElement? Hit(SceneNode node, Vector2 p)
    {
        if (ToUser(node, p) is not { } u) return null;
        if (node.ViewportClip is { } vc && !vc.Contains(u)) return null;
        if (node.ClipPath is { } cp && !HitTesting.Inside(PathFlattener.Flatten(cp, 0.5f), u, node.ClipRule)) return null;
        for (int i = node.Children.Count - 1; i >= 0; i--)
        {
            var child = node.Children[i];
            if (child.PaintedByParent) continue;
            if (Hit(child, p) is { } h) return h;
        }
        return HitSelf(node, u);
    }

    private static void HitAll(SceneNode node, Vector2 p, List<DomElement> result)
    {
        if (ToUser(node, p) is not { } u) return;
        if (node.ViewportClip is { } vc && !vc.Contains(u)) return;
        if (node.ClipPath is { } cp && !HitTesting.Inside(PathFlattener.Flatten(cp, 0.5f), u, node.ClipRule)) return;
        for (int i = node.Children.Count - 1; i >= 0; i--)
            if (!node.Children[i].PaintedByParent) HitAll(node.Children[i], p, result);
        if (HitSelf(node, u) is { } self && !result.Contains(self)) result.Add(self);
    }

    private static DomElement? HitSelf(SceneNode node, PointF u)
    {
        var s = node.Style;
        string pe = s.PointerEvents;
        if (pe == "none") return null;
        bool needsVisible = pe is "visiblePainted" or "visibleFill" or "visibleStroke" or "visible" or "auto";
        if (needsVisible && !s.Visible) return null;
        bool paintedOnly = pe is "visiblePainted" or "painted" or "auto";
        bool fill = paintedOnly ? s.Fill.IsVisible : pe is "visibleFill" or "fill" or "visible" or "all";
        bool stroke = paintedOnly ? s.Stroke.IsVisible : pe is "visibleStroke" or "stroke" or "visible" or "all";
        switch (node.Kind)
        {
            case SceneKind.Shape:
                var flat = node.Flattened;
                if (fill && node.Element.LocalName != "line" && HitTesting.Inside(flat, u, s.FillRule)) return node.Element;
                if (stroke && s.StrokeWidth > 0 && HitTesting.NearStroke(flat, u, (float)Math.Max(s.StrokeWidth / 2, 0.5))) return node.Element;
                return null;
            case SceneKind.Text:
                if (!fill && !stroke || node.Runs is null) return null;
                foreach (var run in Enumerable.Reverse(node.Runs))
                    if (new RectF(run.X, run.Y - run.Ascent, run.Width, run.Ascent + run.Descent).Contains(u)) return run.Owner;
                return null;
            case SceneKind.Image:
                return node.BBox is { } b && b.Contains(u) ? node.Element : null;
            case SceneKind.Custom when node.Custom is { } c:
                return c.Renderer.HitTest(c.Context, u) ? node.Element : null;
            default:
                return null;
        }
    }
}
