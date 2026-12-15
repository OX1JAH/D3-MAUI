using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>The layout pass: walks an SVG subtree once and produces the scene (styles, transforms, geometry, text
/// runs, boxes) that painting, layout queries and hit testing share.</summary>
internal sealed class SceneBuilder
{
    /// <summary>Elements never rendered where they appear (only through references, or not at all).</summary>
    private static readonly HashSet<string> NonRendered = new(StringComparer.Ordinal)
    {
        "defs", "clipPath", "mask", "pattern", "marker", "symbol", "linearGradient", "radialGradient", "stop",
        "style", "script", "title", "desc", "metadata", "filter", "foreignObject", "animate", "animateTransform",
        "animateMotion", "set",
    };

    private static readonly ConditionalWeakTable<DomElement, Tuple<string, PathF>> PathCache = new();

    private readonly DomCanvasRenderer _r;
    private readonly ITextMeasurer _measurer;
    private readonly Dictionary<DomElement, SceneNode> _map;

    public SceneBuilder(DomCanvasRenderer renderer, ITextMeasurer measurer, Dictionary<DomElement, SceneNode> map)
    {
        _r = renderer;
        _measurer = measurer;
        _map = map;
    }

    /// <summary>Builds the scene for <paramref name="root"/> placed in <paramref name="viewport"/>.</summary>
    public SceneNode? Build(DomElement root, RectF viewport)
    {
        var vp = new SizeF(viewport.Width, viewport.Height);
        var origin = Matrix3x2.CreateTranslation(viewport.X, viewport.Y);
        return Node(root, null, null, origin, vp, isRoot: true, uses: null);
    }

    private SceneNode? Node(DomElement e, SceneNode? parent, SvgComputedStyle? parentStyle, Matrix3x2 parentToView,
        SizeF vp, bool isRoot, HashSet<DomElement>? uses)
    {
        if (e is not DomSvgElement) return null;
        string name = e.LocalName;
        bool custom = _r.ElementRenderers.TryGetValue(name, out var customRenderer);
        if (!custom && !isRoot && NonRendered.Contains(name)) return null;
        double diag = Math.Sqrt((vp.Width * (double)vp.Width + vp.Height * (double)vp.Height) / 2);
        var style = SvgComputedStyle.Compute(_r.Styles, e, parentStyle, diag);
        if (!style.Displayed) return null;
        var node = new SceneNode(e, parent, style);
        node.Local = ElementTransform(e);

        var innerVp = vp;
        switch (name)
        {
            case "svg":
            {
                double x = isRoot ? 0 : Len(e, "x", style, vp.Width) ?? 0;
                double y = isRoot ? 0 : Len(e, "y", style, vp.Height) ?? 0;
                double w = Len(e, "width", style, vp.Width) ?? vp.Width;
                double h = Len(e, "height", style, vp.Height) ?? vp.Height;
                var m = Matrix3x2.CreateTranslation((float)x, (float)y);
                RectF clip = new(0, 0, (float)w, (float)h);
                if (DomSvgTransform.ParseViewBox(e.GetAttribute("viewBox")) is { Width: > 0, Height: > 0 } vb)
                {
                    var vbm = ToMatrix(DomSvgTransform.ViewBoxTransform(vb, w, h, e.GetAttribute("preserveAspectRatio")));
                    m = vbm * m;
                    if (Matrix3x2.Invert(vbm, out var inv)) clip = TransformRect(clip, inv);
                    innerVp = new SizeF((float)vb.Width, (float)vb.Height);
                }
                else
                {
                    innerVp = new SizeF((float)w, (float)h);
                }
                node.Local = m;
                string overflow = (_r.Styles.Specified(e, "overflow") ?? "hidden").Trim();
                if ((overflow is "hidden" or "clip" or "auto" or "scroll") && (!isRoot || _r.ClipToViewport)) node.ViewportClip = clip;
                break;
            }
            case "use":
            {
                double x = Len(e, "x", style, vp.Width) ?? 0, y = Len(e, "y", style, vp.Height) ?? 0;
                node.Local = Matrix3x2.CreateTranslation((float)x, (float)y) * node.Local;
                break;
            }
        }
        node.ToView = node.Local * parentToView;
        _map[e] = node;

        if (custom)
        {
            var ctx = new SvgElementRenderContext(_r, e, style, vp);
            node.Kind = SceneKind.Custom;
            node.Custom = (customRenderer!, ctx);
            node.BBox = customRenderer!.Measure(ctx);
            if (customRenderer.RendersChildren) Children(node, innerVp, uses);
        }
        else
        {
            switch (name)
            {
                case "svg" or "g" or "a":
                    Children(node, innerVp, uses);
                    break;
                case "switch":
                    foreach (var child in e.Children)
                        if (Node(child, node, style, node.ToView, innerVp, false, uses) is { } c) { node.Children.Add(c); break; }
                    break;
                case "use":
                    UseTarget(node, vp, uses);
                    break;
                case "path" or "rect" or "circle" or "ellipse" or "line" or "polyline" or "polygon":
                    node.Kind = SceneKind.Shape;
                    node.Geometry = Shape(e, style, vp);
                    if (node.Geometry is null) return null;
                    node.BBox = Bounds(node.Geometry);
                    break;
                case "text":
                    node.Kind = SceneKind.Text;
                    Text(node, vp);
                    break;
                case "image":
                    node.Kind = SceneKind.Image;
                    Image(node, vp);
                    break;
                default:
                    _map.Remove(e);
                    return null; // unknown element: skipped, like a browser
            }
        }

        if (node.Kind == SceneKind.Container) node.BBox = UnionChildren(node);
        if (style.ClipPathId is { } clipId) ResolveClip(node, clipId, vp);
        return node;
    }

    private void Children(SceneNode node, SizeF vp, HashSet<DomElement>? uses)
    {
        foreach (var child in node.Element.Children)
            if (Node(child, node, node.Style, node.ToView, vp, false, uses) is { } c) node.Children.Add(c);
    }

    private void UseTarget(SceneNode node, SizeF vp, HashSet<DomElement>? uses)
    {
        var e = node.Element;
        string? href = e.GetAttribute("href") ?? e.GetAttributeNS(DomNamespaces.Xlink, "href") ?? e.GetAttribute("xlink:href");
        if (href is null || !href.StartsWith('#')) return;
        var target = e.NodeDocument.GetElementById(href[1..]);
        if (target is null || ReferenceEquals(target, e)) return;
        uses ??= new HashSet<DomElement>();
        if (!uses.Add(target)) return; // reference cycle
        try
        {
            if (target.LocalName == "symbol")
            {
                // A referenced symbol renders like a group of its children.
                var sym = new SceneNode(target, node, SvgComputedStyle.Compute(_r.Styles, target, node.Style, vp.Width));
                sym.ToView = node.ToView;
                foreach (var child in target.Children)
                    if (Node(child, sym, sym.Style, sym.ToView, vp, false, uses) is { } c) sym.Children.Add(c);
                sym.BBox = UnionChildren(sym);
                node.Children.Add(sym);
            }
            else if (Node(target, node, node.Style, node.ToView, vp, false, uses) is { } c)
            {
                node.Children.Add(c);
            }
            // The target's own map entry describes its use instance; keep the definition's geometry queries
            // pointing at the original only when it is rendered on its own (it is re-added there).
        }
        finally
        {
            uses.Remove(target);
        }
    }

    // ----------------------------------------------------------------------------------------------------------
    // Shapes
    // ----------------------------------------------------------------------------------------------------------

    private static PathF? Shape(DomElement e, SvgComputedStyle s, SizeF vp)
    {
        double diag = Math.Sqrt((vp.Width * (double)vp.Width + vp.Height * (double)vp.Height) / 2);
        switch (e.LocalName)
        {
            case "path":
            {
                string? d = e.GetAttribute("d");
                if (string.IsNullOrWhiteSpace(d)) return null;
                if (PathCache.TryGetValue(e, out var cached) && cached.Item1 == d) return cached.Item2;
                var p = SvgPathParser.Parse(d);
                PathCache.AddOrUpdate(e, Tuple.Create(d, p));
                return p;
            }
            case "rect":
            {
                double x = Len(e, "x", s, vp.Width) ?? 0, y = Len(e, "y", s, vp.Height) ?? 0;
                double w = Len(e, "width", s, vp.Width) ?? 0, h = Len(e, "height", s, vp.Height) ?? 0;
                if (!(w > 0) || !(h > 0)) return null;
                double? rxa = Len(e, "rx", s, vp.Width), rya = Len(e, "ry", s, vp.Height);
                double rx = rxa is { } a && a > 0 ? a : rya is { } b0 && b0 > 0 ? b0 : 0;
                double ry = rya is { } b && b > 0 ? b : rxa is { } a1 && a1 > 0 ? a1 : 0;
                rx = Math.Min(rx, w / 2);
                ry = Math.Min(ry, h / 2);
                var p = new PathF();
                if (rx <= 0 || ry <= 0)
                {
                    p.MoveTo((float)x, (float)y);
                    p.LineTo((float)(x + w), (float)y);
                    p.LineTo((float)(x + w), (float)(y + h));
                    p.LineTo((float)x, (float)(y + h));
                    p.Close();
                    return p;
                }
                p.MoveTo((float)(x + rx), (float)y);
                p.LineTo((float)(x + w - rx), (float)y);
                ArcGeometry.AppendEllipticalArc(p, x + w - rx, y + ry, rx, ry, 0, -Math.PI / 2, Math.PI / 2);
                p.LineTo((float)(x + w), (float)(y + h - ry));
                ArcGeometry.AppendEllipticalArc(p, x + w - rx, y + h - ry, rx, ry, 0, 0, Math.PI / 2);
                p.LineTo((float)(x + rx), (float)(y + h));
                ArcGeometry.AppendEllipticalArc(p, x + rx, y + h - ry, rx, ry, 0, Math.PI / 2, Math.PI / 2);
                p.LineTo((float)x, (float)(y + ry));
                ArcGeometry.AppendEllipticalArc(p, x + rx, y + ry, rx, ry, 0, Math.PI, Math.PI / 2);
                p.Close();
                return p;
            }
            case "circle":
            {
                double cx = Len(e, "cx", s, vp.Width) ?? 0, cy = Len(e, "cy", s, vp.Height) ?? 0, r = Len(e, "r", s, diag) ?? 0;
                return r > 0 ? Ellipse(cx, cy, r, r) : null;
            }
            case "ellipse":
            {
                double cx = Len(e, "cx", s, vp.Width) ?? 0, cy = Len(e, "cy", s, vp.Height) ?? 0;
                double? rxa = Len(e, "rx", s, vp.Width), rya = Len(e, "ry", s, vp.Height);
                double rx = rxa ?? rya ?? 0, ry = rya ?? rxa ?? 0;
                return rx > 0 && ry > 0 ? Ellipse(cx, cy, rx, ry) : null;
            }
            case "line":
            {
                var p = new PathF();
                p.MoveTo((float)(Len(e, "x1", s, vp.Width) ?? 0), (float)(Len(e, "y1", s, vp.Height) ?? 0));
                p.LineTo((float)(Len(e, "x2", s, vp.Width) ?? 0), (float)(Len(e, "y2", s, vp.Height) ?? 0));
                return p;
            }
            case "polyline" or "polygon":
            {
                var n = CssValues.NumberList(e.GetAttribute("points"));
                if (n.Count < 2) return null;
                var p = new PathF();
                p.MoveTo((float)n[0], (float)n[1]);
                for (int i = 2; i + 1 < n.Count; i += 2) p.LineTo((float)n[i], (float)n[i + 1]);
                if (e.LocalName == "polygon") p.Close();
                return p;
            }
            default:
                return null;
        }
    }

    private static PathF Ellipse(double cx, double cy, double rx, double ry)
    {
        var p = new PathF();
        p.MoveTo((float)(cx + rx), (float)cy);
        ArcGeometry.AppendEllipticalArc(p, cx, cy, rx, ry, 0, 0, 2 * Math.PI);
        p.Close();
        return p;
    }

    // ----------------------------------------------------------------------------------------------------------
    // Text
    // ----------------------------------------------------------------------------------------------------------

    private sealed class TextState
    {
        public double X, Y;
        public List<TextRun> Runs = [];
        public List<int> ChunkStarts = [0];
        public bool PendingSpace;
        public bool AtStart = true;
    }

    private void Text(SceneNode node, SizeF vp)
    {
        var st = new TextState();
        Spans(node, node.Element, node.Style, st, vp);
        // text-anchor applies per chunk (a run of text started by an absolute x).
        st.ChunkStarts.Add(st.Runs.Count);
        for (int c = 0; c + 1 < st.ChunkStarts.Count; c++)
        {
            int from = st.ChunkStarts[c], to = st.ChunkStarts[c + 1];
            if (from >= to) continue;
            float left = float.MaxValue, right = float.MinValue;
            for (int i = from; i < to; i++)
            {
                left = Math.Min(left, st.Runs[i].X);
                right = Math.Max(right, st.Runs[i].X + st.Runs[i].Width);
            }
            string anchor = st.Runs[from].Style.TextAnchor;
            float shift = anchor == "middle" ? -(right - left) / 2 : anchor == "end" ? -(right - left) : 0;
            if (shift == 0) continue;
            for (int i = from; i < to; i++) st.Runs[i] = st.Runs[i] with { X = st.Runs[i].X + shift };
        }
        node.Runs = st.Runs;
        node.BBox = RunBounds(st.Runs);
        // tspans: their own runs, for getBBox and hit testing.
        foreach (var span in node.Children)
        {
            span.Runs = st.Runs.Where(r => IsWithin(r.Owner, span.Element)).ToList();
            span.BBox = RunBounds(span.Runs);
        }
    }

    private void Spans(SceneNode textNode, DomElement e, SvgComputedStyle style, TextState st, SizeF vp)
    {
        // Positioning attributes (first value of each list).
        double? x = FirstLen(e, "x", style, vp.Width), y = FirstLen(e, "y", style, vp.Height);
        double dx = FirstLen(e, "dx", style, vp.Width) ?? 0, dy = FirstLen(e, "dy", style, vp.Height) ?? 0;
        if (x is { } ax)
        {
            if (st.Runs.Count > 0) st.ChunkStarts.Add(st.Runs.Count);
            st.X = ax;
        }
        if (y is { } ay) st.Y = ay;
        st.X += dx;
        st.Y += dy;
        for (DomNode? child = e.FirstChild; child != null; child = child.NextSibling)
        {
            if (child is DomText t)
            {
                AddText(t.Data, e, style, st);
            }
            else if (child is DomSvgElement ce && ce.LocalName is "tspan" or "a" or "textPath")
            {
                double diag = Math.Sqrt((vp.Width * (double)vp.Width + vp.Height * (double)vp.Height) / 2);
                var cs = SvgComputedStyle.Compute(_r.Styles, ce, style, diag);
                if (!cs.Displayed) continue;
                var spanNode = new SceneNode(ce, textNode, cs) { Kind = SceneKind.TextSpan, PaintedByParent = true, ToView = textNode.ToView };
                textNode.Children.Add(spanNode);
                _map[ce] = spanNode;
                Spans(textNode, ce, cs, st, vp);
            }
        }
    }

    private void AddText(string data, DomElement owner, SvgComputedStyle style, TextState st)
    {
        // xml:space="default": newlines removed, tabs to spaces, runs of spaces collapsed, leading space dropped.
        var sb = new StringBuilder(data.Length);
        foreach (char ch in data)
        {
            if (ch is '\n' or '\r') continue;
            char c = ch == '\t' ? ' ' : ch;
            if (c == ' ')
            {
                if (st.AtStart || st.PendingSpace) continue;
                st.PendingSpace = true;
                sb.Append(' ');
                continue;
            }
            st.PendingSpace = false;
            st.AtStart = false;
            sb.Append(c);
        }
        if (sb.Length == 0) return;
        string text = sb.ToString();
        var font = _r.Fonts.Resolve(style.FontFamily, style.FontWeight, style.Italic);
        float size = (float)style.FontSize;
        float width = _measurer.Measure(text, font, size).Width;
        float baselineShift = (float)(BaselineOffset(style.Baseline) * size);
        st.Runs.Add(new TextRun(text, (float)st.X, (float)st.Y + baselineShift, width, size * 0.8f, size * 0.2f, font, size, style, owner));
        st.X += width;
    }

    /// <summary>Where the alphabetic baseline sits relative to the requested baseline, in em.</summary>
    private static double BaselineOffset(string baseline) => baseline switch
    {
        "middle" => 0.32,
        "central" => 0.35,
        "hanging" or "text-before-edge" or "before-edge" or "text-top" => 0.8,
        "mathematical" => 0.25,
        "text-after-edge" or "after-edge" or "ideographic" or "text-bottom" => -0.2,
        _ => 0,
    };

    private static RectF? RunBounds(List<TextRun> runs)
    {
        if (runs.Count == 0) return null;
        float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
        foreach (var run in runs)
        {
            l = Math.Min(l, run.X);
            r = Math.Max(r, run.X + run.Width);
            t = Math.Min(t, run.Y - run.Ascent);
            b = Math.Max(b, run.Y + run.Descent);
        }
        return new RectF(l, t, r - l, b - t);
    }

    private static bool IsWithin(DomNode node, DomElement ancestor)
    {
        for (DomNode? n = node; n != null; n = n.ParentNode) if (ReferenceEquals(n, ancestor)) return true;
        return false;
    }

    // ----------------------------------------------------------------------------------------------------------
    // Images
    // ----------------------------------------------------------------------------------------------------------

    private void Image(SceneNode node, SizeF vp)
    {
        var e = node.Element;
        var s = node.Style;
        double x = Len(e, "x", s, vp.Width) ?? 0, y = Len(e, "y", s, vp.Height) ?? 0;
        double? w = Len(e, "width", s, vp.Width), h = Len(e, "height", s, vp.Height);
        string? href = e.GetAttribute("href") ?? e.GetAttributeNS(DomNamespaces.Xlink, "href") ?? e.GetAttribute("xlink:href");
        var image = href is null ? null : _r.ImageResolver?.Resolve(href);
        double iw = image?.Width ?? 0, ih = image?.Height ?? 0;
        double width = w ?? iw, height = h ?? ih;
        node.BBox = width > 0 && height > 0 ? new RectF((float)x, (float)y, (float)width, (float)height) : null;
        if (image is null || !(width > 0) || !(height > 0) || iw <= 0 || ih <= 0) return;
        var dest = new RectF((float)x, (float)y, (float)width, (float)height);
        string par = e.GetAttribute("preserveAspectRatio") ?? "xMidYMid meet";
        if (!par.Trim().StartsWith("none", StringComparison.Ordinal))
        {
            var m = DomSvgTransform.ViewBoxTransform(new DomRect(0, 0, iw, ih), width, height, par);
            dest = new RectF((float)(x + m.E), (float)(y + m.F), (float)(iw * m.A), (float)(ih * m.D));
        }
        node.Image = (image, dest);
    }

    // ----------------------------------------------------------------------------------------------------------
    // Clip paths
    // ----------------------------------------------------------------------------------------------------------

    private void ResolveClip(SceneNode node, string id, SizeF vp)
    {
        var clip = node.Element.NodeDocument.GetElementById(id);
        if (clip is null || clip.LocalName != "clipPath") return;
        var path = new PathF();
        var rule = WindingMode.NonZero;
        var unitsBox = clip.GetAttribute("clipPathUnits") == "objectBoundingBox";
        var clipTransform = ElementTransform(clip);
        foreach (var child in clip.Children)
        {
            if (child is not DomSvgElement) continue;
            var cs = SvgComputedStyle.Compute(_r.Styles, child, null, vp.Width);
            if (!cs.Displayed) continue;
            var target = child;
            var t = ElementTransform(child);
            if (child.LocalName == "use")
            {
                string? href = child.GetAttribute("href") ?? child.GetAttributeNS(DomNamespaces.Xlink, "href");
                if (href is null || !href.StartsWith('#') || child.NodeDocument.GetElementById(href[1..]) is not { } referenced) continue;
                t = ElementTransform(referenced) * Matrix3x2.CreateTranslation((float)(Len(child, "x", cs, vp.Width) ?? 0), (float)(Len(child, "y", cs, vp.Height) ?? 0)) * t;
                target = referenced;
            }
            if (Shape(target, cs, vp) is not { } geometry) continue;
            if (_r.Styles.ComputedValue(target, "clip-rule") == "evenodd") rule = WindingMode.EvenOdd;
            var g = Copy(geometry);
            var m = t * clipTransform;
            if (unitsBox && node.BBox is { } box)
                m *= new Matrix3x2(box.Width, 0, 0, box.Height, box.X, box.Y);
            if (!m.IsIdentity) g.Transform(m);
            Append(path, g);
        }
        node.ClipPath = path;
        node.ClipRule = rule;
    }

    // ----------------------------------------------------------------------------------------------------------
    // Helpers
    // ----------------------------------------------------------------------------------------------------------

    private static double? Len(DomElement e, string attr, SvgComputedStyle s, double percentBase)
    {
        string? v = e.GetAttribute(attr);
        if (v is null && DomCssDefaults.IsPresentationAttribute(attr) && e.HasAttribute("style"))
        {
            string inline = e.Style.GetPropertyValue(attr);
            if (inline.Length > 0) v = inline;
        }
        return CssValues.Length(v, s.FontSize, percentBase);
    }

    private static double? FirstLen(DomElement e, string attr, SvgComputedStyle s, double percentBase)
    {
        var list = CssValues.SplitList(e.GetAttribute(attr));
        return list.Count == 0 ? null : CssValues.Length(list[0], s.FontSize, percentBase);
    }

    internal static Matrix3x2 ElementTransform(DomElement e) =>
        DomSvgTransform.Parse(e.GetAttribute("transform")) is { } m ? ToMatrix(m) : Matrix3x2.Identity;

    internal static Matrix3x2 ToMatrix(DomMatrix m) => new((float)m.A, (float)m.B, (float)m.C, (float)m.D, (float)m.E, (float)m.F);

    internal static RectF TransformRect(RectF r, Matrix3x2 m)
    {
        var p1 = Vector2.Transform(new Vector2(r.Left, r.Top), m);
        var p2 = Vector2.Transform(new Vector2(r.Right, r.Top), m);
        var p3 = Vector2.Transform(new Vector2(r.Left, r.Bottom), m);
        var p4 = Vector2.Transform(new Vector2(r.Right, r.Bottom), m);
        float l = Math.Min(Math.Min(p1.X, p2.X), Math.Min(p3.X, p4.X)), t = Math.Min(Math.Min(p1.Y, p2.Y), Math.Min(p3.Y, p4.Y));
        float rr = Math.Max(Math.Max(p1.X, p2.X), Math.Max(p3.X, p4.X)), b = Math.Max(Math.Max(p1.Y, p2.Y), Math.Max(p3.Y, p4.Y));
        return new RectF(l, t, rr - l, b - t);
    }

    private static RectF? Bounds(PathF path)
    {
        if (path.Count == 0) return null;
        float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
        foreach (var poly in PathFlattener.Flatten(path, 0.1f))
        {
            foreach (var p in poly.Points)
            {
                l = Math.Min(l, p.X);
                t = Math.Min(t, p.Y);
                r = Math.Max(r, p.X);
                b = Math.Max(b, p.Y);
            }
        }
        return l > r ? null : new RectF(l, t, r - l, b - t);
    }

    private static RectF? UnionChildren(SceneNode node)
    {
        RectF? acc = null;
        foreach (var c in node.Children)
        {
            if (c.BBox is not { } b || c.PaintedByParent) continue;
            var r = c.Local.IsIdentity ? b : TransformRect(b, c.Local);
            acc = acc is { } a ? Union(a, r) : r;
        }
        return acc;
    }

    private static RectF Union(RectF a, RectF b)
    {
        float l = Math.Min(a.Left, b.Left), t = Math.Min(a.Top, b.Top);
        return new RectF(l, t, Math.Max(a.Right, b.Right) - l, Math.Max(a.Bottom, b.Bottom) - t);
    }

    private static PathF Copy(PathF source)
    {
        var p = new PathF();
        Append(p, source);
        return p;
    }

    private static void Append(PathF target, PathF source)
    {
        var pts = source.Points.ToArray();
        int pi = 0;
        foreach (var op in source.SegmentTypes)
        {
            switch (op)
            {
                case PathOperation.Move: target.MoveTo(pts[pi++]); break;
                case PathOperation.Line: target.LineTo(pts[pi++]); break;
                case PathOperation.Quad: target.QuadTo(pts[pi], pts[pi + 1]); pi += 2; break;
                case PathOperation.Cubic: target.CurveTo(pts[pi], pts[pi + 1], pts[pi + 2]); pi += 3; break;
                case PathOperation.Close: target.Close(); break;
                default: pi += 2; break;
            }
        }
    }
}
