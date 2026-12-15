using System.Globalization;
using System.Numerics;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Data labels from D3 code. Each helper data-joins <c>&lt;text&gt;</c> elements (enter / update / exit, keyed, so
/// they follow data updates and can transition) into a labels layer kept above the marks, sets their fill from the
/// design tokens (SVG text is black by default), measures them with the view's text measurer and runs
/// <see cref="LabelLayout"/> to keep them inside the view and resolve overlaps. Labels have
/// <c>pointer-events: none</c>, so they never steal hover or taps from the marks underneath.
/// <code>
/// var bars = svg.SelectAll("rect").Data(rows).Join("rect").Attr(...);
/// bars.Labels((Row r) => D3.Format("$,.0f").Invoke(r.Value), LabelPosition.Inside);   // value labels
/// </code>
/// </summary>
public static class LabelSelectionExtensions
{
    /// <summary>
    /// Labels for the marks in <paramref name="marks"/> (rect, circle, ellipse, line, path, polygon, g…), placed from
    /// each mark's geometry. <see cref="LabelPosition.Inside"/> puts the label inside a bar's value end in
    /// <c>contrast-color(&lt;bar fill&gt;)</c> and switches to outside (in ink) when the bar is too short or narrow.
    /// Pass <paramref name="box"/> when the marks are animating (their attributes are not final yet), and
    /// <paramref name="priority"/> to decide which label wins a collision (higher wins; ties: document order).
    /// </summary>
    /// <returns>The label <c>text</c> elements.</returns>
    public static Selection Labels<T>(this Selection marks, Func<T, string?> text, LabelPosition position = LabelPosition.Top,
        double offset = 4, string? anchor = null, string cssClass = "label", LabelOptions? options = null, Func<T, RectF>? box = null,
        Func<T, double>? priority = null)
    {
        ArgumentNullException.ThrowIfNull(marks);
        ArgumentNullException.ThrowIfNull(text);
        var o = options ?? new LabelOptions();
        var nodes = marks.Nodes().OfType<DomElement>().ToList();
        var parent = (marks.Parents.Count > 0 ? marks.Parents[0] as DomElement : null) ?? (nodes.Count > 0 ? nodes[0].ParentElement : null);
        if (parent is null) return marks;
        var ctx = Context(parent);
        var labels = new List<SvgLabel>();
        int index = 0;
        foreach (var node in nodes)
        {
            if (node.Datum is not T d) { index++; continue; }
            string? s = text(d);
            var rect = box is not null ? box(d) : MarkBox(node);
            if (s is null || rect is not { } r) { index++; continue; }
            var item = new LabelItem(s, 0, 0) { FontSize = o.FontSize, FontWeight = o.FontWeight, Tag = d, Priority = priority?.Invoke(d) ?? 0 };
            item.Width = ctx.Measurer.Measure(s, ctx.Font(o.FontWeight), o.FontSize).Width;
            string fill = o.Fill ?? "var(--ink)";
            string? halo = o.Halo;
            var pos = position;
            if (pos == LabelPosition.Inside)
            {
                bool fits = o.Horizontal
                    ? r.Width >= item.Width + 2 * offset && r.Height >= o.FontSize * 1.1f
                    : r.Height >= o.FontSize * 1.2f + 2 * offset && r.Width >= item.Width + 2;
                if (fits)
                {
                    fill = o.Fill ?? ContrastOf(node, ctx);
                    halo = null;
                }
                else if (o.InsideOnly)
                {
                    index++;
                    continue;
                }
                else
                {
                    pos = LabelPosition.Outside;
                }
            }
            Place(item, r, pos, (float)offset, o.Horizontal);
            if (anchor is not null) item.TextAnchor = anchor;
            labels.Add(new SvgLabel(item, fill, KeyOf(node, d, index), halo, null));
            index++;
        }
        return JoinLabels(parent, cssClass, labels, o, ctx);
    }

    /// <summary>Labels at points: <paramref name="at"/> gives each datum's point in <paramref name="parent"/>'s
    /// coordinates; <paramref name="position"/> puts the text around it (Top, Bottom, Left, Right, Center).
    /// Use it for scatter/line point labels and map regions (<c>path.Centroid(feature)</c>).</summary>
    public static Selection PointLabels<T>(this Selection parent, IEnumerable<T> data, Func<T, string?> text, Func<T, PointF> at,
        LabelPosition position = LabelPosition.Top, double offset = 6, string cssClass = "point-label", LabelOptions? options = null,
        Func<T, object?>? key = null, Func<T, double>? priority = null, Func<T, string?>? fill = null)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(at);
        var o = options ?? new LabelOptions();
        var node = Parent(parent);
        var ctx = Context(node);
        var labels = new List<SvgLabel>();
        int i = 0;
        foreach (var d in data)
        {
            string? s = text(d);
            var p = at(d);
            if (s is null || float.IsNaN(p.X) || float.IsNaN(p.Y)) { i++; continue; }
            var item = new LabelItem(s, 0, 0) { FontSize = o.FontSize, FontWeight = o.FontWeight, Tag = d, Priority = priority?.Invoke(d) ?? 0 };
            Place(item, new RectF(p.X, p.Y, 0, 0), position, (float)offset, o.Horizontal);
            labels.Add(new SvgLabel(item, fill?.Invoke(d) ?? o.Fill ?? "var(--ink)", key?.Invoke(d) ?? i, o.Halo, null));
            i++;
        }
        return JoinLabels(node, cssClass, labels, o, ctx);
    }

    /// <summary>Direct labels at the end of each series (line/area charts): right of the series' last point
    /// (<paramref name="end"/>), in the series colour (<paramref name="color"/>) with a background halo; overlapping
    /// labels are nudged apart vertically (or hidden when there is no room).</summary>
    public static Selection EndLabels<T>(this Selection parent, IEnumerable<T> series, Func<T, string?> text, Func<T, PointF> end,
        Func<T, string?>? color = null, double offset = 6, string cssClass = "end-label", LabelOptions? options = null)
    {
        var o = (options ?? new LabelOptions()).Clone();
        if (options is null)
        {
            o.Collision = LabelCollision.Nudge;
            o.Halo = LabelOptions.BackgroundHalo;
            o.FontWeight = 600;
        }
        return parent.PointLabels(series, text, end, LabelPosition.End, offset, cssClass, o, null, null, color);
    }

    /// <summary>
    /// Labels for arcs (pie, donut, chord groups). <see cref="LabelPosition.Inside"/> (or Center) puts each label at
    /// the arc centroid at <paramref name="radius"/> — the same point <c>d3.arc().centroid</c> gives for an arc whose
    /// inner and outer radius are <paramref name="radius"/> — in <c>contrast-color(fill)</c>.
    /// <see cref="LabelPosition.Outside"/> puts it beyond <paramref name="radius"/> (the outer radius) on the side
    /// of the arc, with a leader line, nudging labels apart vertically. Arcs narrower than
    /// <paramref name="minAngle"/> radians get no label. Angles follow d3 (0 at 12 o'clock, clockwise).
    /// </summary>
    public static Selection ArcLabels<T>(this Selection parent, IReadOnlyList<T> arcs, Func<T, string?> text,
        Func<T, double> startAngle, Func<T, double> endAngle, double radius, LabelPosition position = LabelPosition.Outside,
        Func<T, string?>? fill = null, double minAngle = 0.08, string cssClass = "arc-label", LabelOptions? options = null,
        Func<T, object?>? key = null)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(arcs);
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(startAngle);
        ArgumentNullException.ThrowIfNull(endAngle);
        var o = (options ?? new LabelOptions()).Clone();
        if (options is null && position == LabelPosition.Outside) o.Collision = LabelCollision.Nudge;
        var node = Parent(parent);
        var ctx = Context(node);
        bool outside = position == LabelPosition.Outside;
        var labels = new List<SvgLabel>();
        for (int i = 0; i < arcs.Count; i++)
        {
            var d = arcs[i];
            double a0 = startAngle(d), a1 = endAngle(d);
            string? s = text(d);
            if (s is null || Math.Abs(a1 - a0) < minAngle) continue;
            double mid = (a0 + a1) / 2 - Math.PI / 2;
            double cos = Math.Cos(mid), sin = Math.Sin(mid);
            var item = new LabelItem(s, 0, 0) { FontSize = o.FontSize, FontWeight = o.FontWeight, Tag = d, Priority = Math.Abs(a1 - a0) };
            string labelFill;
            if (outside)
            {
                // Near its arc: a short angled leader to an elbow just outside the radius, then a few px level into
                // the text (arcs at the top and bottom keep their labels close instead of running to a side column);
                // crowded labels stack away from the centre.
                double side = cos >= 0 ? 1 : -1;
                item.X = (float)(cos * (radius + 10) + side * 8);
                item.Y = (float)(sin * (radius + 10));
                item.TextAnchor = side > 0 ? "start" : "end";
                item.NudgeDirection = sin < 0 ? -1 : 1;
                labelFill = o.Fill ?? "var(--ink)";
            }
            else
            {
                item.X = (float)(cos * radius);
                item.Y = (float)(sin * radius);
                item.TextAnchor = "middle";
                labelFill = o.Fill ?? (fill?.Invoke(d) is { } f ? "contrast-color(" + f + ")" : "var(--ink)");
            }
            labels.Add(new SvgLabel(item, labelFill, key?.Invoke(d) ?? i, o.Halo, outside ? new LeaderInfo(cos, sin, radius) : null));
        }
        return JoinLabels(node, cssClass, labels, o, ctx);
    }

    /// <summary>
    /// Labels inside cells (treemap, pack, heatmap): up to several lines (<paramref name="lines"/>, e.g. name and
    /// value) at the top-left of each cell's box, in <c>contrast-color(fill)</c>. A line that does not fit the cell
    /// width is shortened with an ellipsis (or dropped when fewer than three characters fit); lines that do not fit
    /// the cell height are dropped.
    /// </summary>
    public static Selection CellLabels<T>(this Selection parent, IEnumerable<T> cells, Func<T, IReadOnlyList<string>> lines,
        Func<T, RectF> box, Func<T, string?>? fill = null, float padding = 5, string cssClass = "cell-label", LabelOptions? options = null,
        Func<T, object?>? key = null)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(cells);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(box);
        var o = (options ?? new LabelOptions()).Clone();
        o.Collision = LabelCollision.None;
        var node = Parent(parent);
        var ctx = Context(node);
        var labels = new List<SvgLabel>();
        int i = 0;
        foreach (var d in cells)
        {
            var r = box(d);
            float y = r.Top + padding;
            var ls = lines(d);
            string labelFill = o.Fill ?? (fill?.Invoke(d) is { } f ? "contrast-color(" + f + ")" : "var(--ink)");
            for (int k = 0; k < ls.Count; k++)
            {
                float size = k == 0 ? o.FontSize : Math.Max(8, o.FontSize - 1);
                int weight = k == 0 ? Math.Max(600, o.FontWeight) : 400;
                float lineH = size * 1.25f;
                if (y + lineH > r.Bottom - padding + 1) break;
                string fitted = Ellipsize(ls[k], r.Width - 2 * padding, ctx.Font(weight), size, ctx.Measurer);
                if (fitted.Length == 0) break;
                var item = new LabelItem(fitted, r.Left + padding, y + lineH / 2, "start") { FontSize = size, FontWeight = weight, Tag = d };
                labels.Add(new SvgLabel(item, labelFill, (key?.Invoke(d) ?? i) + "#" + k.ToString(CultureInfo.InvariantCulture), o.Halo, null,
                    k == 0 ? null : 0.85));
                y += lineH;
            }
            i++;
        }
        return JoinLabels(node, cssClass, labels, o, ctx);
    }

    /// <summary>A centre label (radial gauges, donuts): a large value with an optional caption under it, centred on
    /// <paramref name="center"/>.</summary>
    public static Selection CenterLabel(this Selection parent, string value, string? caption, PointF center, float valueSize = 28,
        float captionSize = 11, string cssClass = "center-label", string? fill = null)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var node = Parent(parent);
        var o = new LabelOptions { Collision = LabelCollision.None, FontSize = valueSize, FontWeight = 600 };
        float total = valueSize * 1.05f + (caption is null ? 0 : captionSize * 1.5f);
        float top = center.Y - total / 2;
        var labels = new List<SvgLabel>
        {
            new(new LabelItem(value, center.X, top + valueSize * 0.55f) { FontSize = valueSize, FontWeight = 600 }, fill ?? "var(--ink)", "value", null, null),
        };
        if (caption is not null)
            labels.Add(new(new LabelItem(caption, center.X, top + valueSize * 1.05f + captionSize * 0.75f) { FontSize = captionSize, FontWeight = 400 },
                "var(--muted)", "caption", null, null));
        return JoinLabels(node, cssClass, labels, o, Context(node));
    }

    // ----------------------------------------------------------------------------------------------------------

    internal sealed record LeaderInfo(double Cos, double Sin, double Radius);

    private sealed record SvgLabel(LabelItem Item, string Fill, object? Key, string? Halo, LeaderInfo? Leader, double? Opacity = null);

    internal sealed record LabelContext(ITextMeasurer Measurer, Func<int, IFont> Font, SvgStyleResolver? Styles, RectF LocalView);

    /// <summary>Sets <paramref name="item"/>'s anchor around <paramref name="r"/> for <paramref name="position"/>.</summary>
    internal static void Place(LabelItem item, RectF r, LabelPosition position, float offset, bool horizontal)
    {
        float half = item.FontSize * 0.6f;
        float cx = r.Center.X, cy = r.Center.Y;
        switch (position)
        {
            case LabelPosition.Top:
                (item.X, item.Y, item.TextAnchor) = (cx, r.Top - offset - half, "middle");
                break;
            case LabelPosition.Bottom:
                (item.X, item.Y, item.TextAnchor) = (cx, r.Bottom + offset + half, "middle");
                break;
            case LabelPosition.Left:
                (item.X, item.Y, item.TextAnchor) = (r.Left - offset, cy, "end");
                break;
            case LabelPosition.Right or LabelPosition.End:
                (item.X, item.Y, item.TextAnchor) = (r.Right + offset, cy, "start");
                break;
            case LabelPosition.Center:
                (item.X, item.Y, item.TextAnchor) = (cx, cy, "middle");
                break;
            case LabelPosition.Inside:
                if (horizontal) (item.X, item.Y, item.TextAnchor) = (r.Right - offset, cy, "end");
                else (item.X, item.Y, item.TextAnchor) = (cx, r.Top + offset + half, "middle");
                break;
            case LabelPosition.Outside:
                if (horizontal) (item.X, item.Y, item.TextAnchor) = (r.Right + offset, cy, "start");
                else (item.X, item.Y, item.TextAnchor) = (cx, r.Top - offset - half, "middle");
                break;
        }
    }

    private static Selection JoinLabels(DomElement parent, string cssClass, List<SvgLabel> labels, LabelOptions o, LabelContext ctx)
    {
        LabelLayout.Arrange([.. labels.Select(l => l.Item)], ctx.Measurer, ctx.Font, o.Bounds ?? ctx.LocalView, o.Collision, o.Padding);
        var layer = Layer(parent, cssClass);
        var texts = layer.SelectAll("text").Data(labels, (SvgLabel l) => l.Key).Join("text")
            .Attr("class", cssClass)
            .Attr("text-anchor", (SvgLabel l) => l.Item.TextAnchor)
            .Attr("dominant-baseline", "central")
            .Attr("font-size", (SvgLabel l) => Css(l.Item.FontSize))
            .Attr("font-weight", (SvgLabel l) => l.Item.FontWeight)
            .Attr("fill", (SvgLabel l) => l.Fill)
            .Attr("fill-opacity", (SvgLabel l) => l.Opacity is { } op ? Css(op) : null)
            .Attr("display", (SvgLabel l) => l.Item.Visible ? null : "none")
            .Attr("paint-order", (SvgLabel l) => l.Halo is null ? null : "stroke")
            .Attr("stroke", (SvgLabel l) => l.Halo)
            .Attr("stroke-width", (SvgLabel l) => l.Halo is null ? null : Css(o.HaloWidth))
            .Attr("stroke-linejoin", (SvgLabel l) => l.Halo is null ? null : "round")
            .Text((SvgLabel l) => l.Item.Text);
        if (o.Duration > 0)
            texts.Transition().Duration(o.Duration)
                .Attr("x", (SvgLabel l) => Css(l.Item.X)).Attr("y", (SvgLabel l) => Css(l.Item.Y));
        else
            texts.Attr("x", (SvgLabel l) => Css(l.Item.X)).Attr("y", (SvgLabel l) => Css(l.Item.Y));

        var leaders = labels.Where(l => l.Leader is not null && l.Item.Visible).ToList();
        layer.SelectAll("polyline").Data(leaders, (SvgLabel l) => l.Key).Join("polyline")
            .Attr("fill", "none").Attr("stroke", "var(--" + ChartTokens.LeaderLine + ", var(--" + ChartTokens.Muted + "))").Attr("stroke-width", 1).Attr("stroke-opacity", 0.7)
            .Attr("points", (SvgLabel l) => LeaderPoints(l));
        _ = ctx;
        return texts;
    }

    private static string LeaderPoints(SvgLabel l)
    {
        var (cos, sin, r) = (l.Leader!.Cos, l.Leader.Sin, l.Leader.Radius);
        double side = l.Item.TextAnchor == "start" ? 1 : -1;
        double x0 = cos * (r + 2), y0 = sin * (r + 2);
        double ey = l.Item.Y, ex = cos * (r + 10);
        // The elbow follows the (possibly nudged) label height; the last segment runs level into the text.
        double tx = l.Item.X - side * 3;
        if (side * ex > side * tx - 4) ex = tx - side * 4;
        return string.Create(CultureInfo.InvariantCulture, $"{x0:0.##},{y0:0.##} {ex:0.##},{ey:0.##} {tx:0.##},{ey:0.##}");
    }

    private static Selection Layer(DomElement parent, string cssClass)
    {
        DomElement? g = null;
        foreach (var child in parent.Children)
            if (child.LocalName == "g" && child.GetAttribute("data-labels") == cssClass) g = child;
        if (g is null)
            return D3.Select(parent).Append("g").Attr("class", "d3-labels").Attr("data-labels", cssClass).Attr("pointer-events", "none");
        if (!ReferenceEquals(parent.LastElementChild, g)) parent.AppendChild(g); // keep labels above marks added later
        return D3.Select(g);
    }

    private static DomElement Parent(Selection parent) =>
        parent.Node() as DomElement ?? throw new ArgumentException("The selection is empty.", nameof(parent));

    private static object KeyOf(DomElement node, object? d, int index) => (object?)d ?? node.GetHashCode() + index;

    private static string ContrastOf(DomElement mark, LabelContext ctx)
    {
        string? fill = ctx.Styles?.Specified(mark, "fill");
        for (var e = mark.ParentElement; fill is null && e is DomSvgElement; e = e.ParentElement) fill = ctx.Styles?.Specified(e, "fill");
        if (fill is null || fill.StartsWith("url(", StringComparison.Ordinal) || fill == "none") return "var(--ink)";
        return "contrast-color(" + fill + ")";
    }

    /// <summary>The bounding box of a mark in its parent's coordinates (its own transform applied), from its
    /// attributes (no layout pass), or null.</summary>
    internal static RectF? MarkBox(DomElement e)
    {
        static double A(DomElement e, string n) => CssValues.Length(e.GetAttribute(n)) ?? 0;
        RectF? r = e.LocalName switch
        {
            "rect" => new RectF((float)A(e, "x"), (float)A(e, "y"), (float)A(e, "width"), (float)A(e, "height")),
            "circle" => Square(A(e, "cx"), A(e, "cy"), A(e, "r"), A(e, "r")),
            "ellipse" => Square(A(e, "cx"), A(e, "cy"), A(e, "rx"), A(e, "ry")),
            "line" => FromPoints(A(e, "x1"), A(e, "y1"), A(e, "x2"), A(e, "y2")),
            "path" => PathBox(SvgPathParser.Parse(e.GetAttribute("d"))),
            "polygon" or "polyline" => PolyBox(CssValues.NumberList(e.GetAttribute("points"))),
            _ => e is DomSvgElement svg && e.NodeDocument.Layout is RenderLayout ? BBox(svg) : null,
        };
        if (r is not { } box) return null;
        var m = SceneBuilder.ElementTransform(e);
        return m.IsIdentity ? box : SceneBuilder.TransformRect(box, m);
    }

    private static RectF? BBox(DomSvgElement e)
    {
        var b = e.GetBBox();
        return b.Width > 0 || b.Height > 0 ? new RectF((float)b.X, (float)b.Y, (float)b.Width, (float)b.Height) : null;
    }

    private static RectF Square(double cx, double cy, double rx, double ry) => new((float)(cx - rx), (float)(cy - ry), (float)(2 * rx), (float)(2 * ry));

    private static RectF FromPoints(double x1, double y1, double x2, double y2) =>
        new((float)Math.Min(x1, x2), (float)Math.Min(y1, y2), (float)Math.Abs(x2 - x1), (float)Math.Abs(y2 - y1));

    private static RectF? PolyBox(List<double> n)
    {
        if (n.Count < 2) return null;
        double l = double.MaxValue, t = double.MaxValue, r = double.MinValue, b = double.MinValue;
        for (int i = 0; i + 1 < n.Count; i += 2)
        {
            l = Math.Min(l, n[i]); r = Math.Max(r, n[i]);
            t = Math.Min(t, n[i + 1]); b = Math.Max(b, n[i + 1]);
        }
        return new RectF((float)l, (float)t, (float)(r - l), (float)(b - t));
    }

    internal static RectF? PathBox(PathF path)
    {
        if (path.Count == 0) return null;
        float l = float.MaxValue, t = float.MaxValue, r = float.MinValue, b = float.MinValue;
        foreach (var poly in PathFlattener.Flatten(path, 0.25f))
            foreach (var p in poly.Points)
            {
                l = Math.Min(l, p.X); r = Math.Max(r, p.X);
                t = Math.Min(t, p.Y); b = Math.Max(b, p.Y);
            }
        return l > r ? null : new RectF(l, t, r - l, b - t);
    }

    /// <summary>Measurer, fonts and the view rectangle in <paramref name="e"/>'s coordinates.</summary>
    internal static LabelContext Context(DomElement e)
    {
        ITextMeasurer measurer = ApproximateTextMeasurer.Instance;
        Func<int, IFont> font = w => new Microsoft.Maui.Graphics.Font("sans-serif", w);
        SvgStyleResolver? styles = null;
        if (e.NodeDocument.Layout is RenderLayout rl)
        {
            var r = rl.Renderer;
            measurer = r.TextMeasurer;
            styles = r.Styles;
            string family = FirstFamily(r.Styles.ComputedValue(e, "font-family") ?? "sans-serif");
            var fonts = r.Fonts;
            font = w => fonts.Resolve(family, w, false);
        }
        // The view: the outermost svg's size, mapped into e's coordinates through the transforms on the way.
        DomElement? root = null;
        var toView = Matrix3x2.Identity;
        for (var a = e; a is DomSvgElement; a = a.ParentElement)
        {
            if (a.LocalName == "svg") root = a;
            else toView *= SceneBuilder.ElementTransform(a);
        }
        float w = (float)(CssValues.Length(root?.GetAttribute("width")) ?? 0), h = (float)(CssValues.Length(root?.GetAttribute("height")) ?? 0);
        var view = w > 0 && h > 0 ? new RectF(0, 0, w, h) : new RectF(-1e5f, -1e5f, 2e5f, 2e5f);
        if (!toView.IsIdentity && Matrix3x2.Invert(toView, out var inv)) view = SceneBuilder.TransformRect(view, inv);
        return new LabelContext(measurer, font, styles, view);
    }

    internal static string Ellipsize(string text, float width, IFont font, float size, ITextMeasurer measurer)
    {
        if (measurer.Measure(text, font, size).Width <= width) return text;
        for (int n = text.Length - 1; n >= 3; n--)
        {
            string t = text[..n].TrimEnd() + "…";
            if (measurer.Measure(t, font, size).Width <= width) return t;
        }
        return "";
    }

    private static string FirstFamily(string value)
    {
        int comma = value.IndexOf(',', StringComparison.Ordinal);
        return (comma < 0 ? value : value[..comma]).Trim().Trim('"', '\'').Trim();
    }

    private static string Css(double v) => MauiColors.Css(v);
}
