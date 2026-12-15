// Part of the C# element tree (src/D3/Dom) — the geometry hooks of CSSOM View (getBoundingClientRect, client*) and
// SVG (getScreenCTM, getBBox). There is no layout engine here: a provider supplies these values.
using System.Globalization;

namespace D3Net;

/// <summary>
/// Supplies the geometry that a browser's layout engine would compute. Install one on
/// <see cref="DomDocument.Layout"/>: the MAUI renderer supplies real positions, tests supply stubs. Subclass
/// <see cref="DomLayout"/> to override only some members.
/// </summary>
public interface IDomLayout
{
    /// <summary>The element's border box in viewport coordinates (CSSOM View <c>getBoundingClientRect</c>).</summary>
    DomRect GetBoundingClientRect(DomElement element);
    /// <summary>The left border width (<c>clientLeft</c>).</summary>
    double GetClientLeft(DomElement element);
    /// <summary>The top border width (<c>clientTop</c>).</summary>
    double GetClientTop(DomElement element);
    /// <summary>The padding-box width (<c>clientWidth</c>).</summary>
    double GetClientWidth(DomElement element);
    /// <summary>The padding-box height (<c>clientHeight</c>).</summary>
    double GetClientHeight(DomElement element);
    /// <summary>The matrix from the element's user space to viewport coordinates (SVG <c>getScreenCTM</c>), or null.</summary>
    DomMatrix? GetScreenCTM(DomSvgElement element);
    /// <summary>The element's bounding box in its own user space (SVG <c>getBBox</c>).</summary>
    DomRect GetBBox(DomSvgElement element);
}

/// <summary>
/// The default layout: everything a document needs without a layout engine.
/// <list type="bullet">
/// <item><see cref="GetBoundingClientRect"/>: all zeros (like jsdom).</item>
/// <item><see cref="GetClientLeft"/>/<see cref="GetClientTop"/>: 0.</item>
/// <item><see cref="GetClientWidth"/>/<see cref="GetClientHeight"/>: an absolute inline <c>width</c>/<c>height</c>
/// style or attribute (px, pt, in, cm, mm, pc), else 0.</item>
/// <item><see cref="GetScreenCTM"/>: computed from the SVG structure — the outermost <c>&lt;svg&gt;</c> placed at its
/// bounding-client-rect origin, then for every SVG ancestor (and the element itself) its <c>transform</c> attribute,
/// nested <c>&lt;svg&gt;</c> <c>x</c>/<c>y</c>, and <c>viewBox</c> + <c>preserveAspectRatio</c>. When a renderer draws
/// the outermost svg at the origin, 1 CSS px = 1 device-independent unit, this is exactly the browser value.</item>
/// <item><see cref="GetBBox"/>: from geometry attributes of <c>rect</c>, <c>circle</c>, <c>ellipse</c>, <c>line</c>,
/// <c>polyline</c>, <c>polygon</c>, <c>image</c>, <c>use</c>, <c>foreignObject</c>; the union of the children for
/// containers; zero for <c>path</c> and <c>text</c> (no path/text metrics here).</item>
/// </list>
/// </summary>
public class DomLayout : IDomLayout
{
    /// <summary>The shared default instance.</summary>
    public static DomLayout Default { get; } = new();

    /// <inheritdoc/>
    public virtual DomRect GetBoundingClientRect(DomElement element) => new();

    /// <inheritdoc/>
    public virtual double GetClientLeft(DomElement element) => 0;

    /// <inheritdoc/>
    public virtual double GetClientTop(DomElement element) => 0;

    /// <inheritdoc/>
    public virtual double GetClientWidth(DomElement element) => AbsoluteSize(element, "width");

    /// <inheritdoc/>
    public virtual double GetClientHeight(DomElement element) => AbsoluteSize(element, "height");

    private static double AbsoluteSize(DomElement element, string name)
    {
        string? v = element.Style.GetPropertyValue(name);
        if (string.IsNullOrEmpty(v)) v = element.GetAttribute(name);
        return ParseAbsoluteLength(v) ?? 0;
    }

    /// <summary>
    /// Parses an absolute CSS/SVG length (<c>"12"</c>, <c>"12px"</c>, <c>"1in"</c>, <c>"2.5cm"</c>…) to CSS pixels;
    /// null for percentages, font-relative units, keywords or invalid input.
    /// </summary>
    public static double? ParseAbsoluteLength(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        string s = value.Trim();
        int i = s.Length;
        while (i > 0 && char.IsLetter(s[i - 1])) i--;
        string unit = s.Substring(i).ToLowerInvariant();
        if (!double.TryParse(s.AsSpan(0, i), NumberStyles.Float, CultureInfo.InvariantCulture, out double n)) return null;
        return unit switch
        {
            "" or "px" => n,
            "pt" => n * 4 / 3,
            "pc" => n * 16,
            "in" => n * 96,
            "cm" => n * 96 / 2.54,
            "mm" => n * 96 / 25.4,
            "q" => n * 96 / 101.6,
            _ => null,
        };
    }

    /// <inheritdoc/>
    public virtual DomMatrix? GetScreenCTM(DomSvgElement element)
    {
        var chain = new List<DomSvgElement>();
        for (DomNode? n = element; n is DomSvgElement s; n = n.ParentNode) chain.Add(s);
        var outermost = chain[^1];
        var rect = outermost.NodeDocument.Layout.GetBoundingClientRect(outermost);
        var m = new DomMatrix(1, 0, 0, 1, rect.Left, rect.Top);
        for (int k = chain.Count - 1; k >= 0; k--)
        {
            var e = chain[k];
            if (e is DomSvgSvgElement svg)
            {
                if (k != chain.Count - 1)
                    m = m.Translate(ParseAbsoluteLength(svg.GetAttribute("x")) ?? 0, ParseAbsoluteLength(svg.GetAttribute("y")) ?? 0);
                if (DomSvgTransform.ParseViewBox(svg.GetAttribute("viewBox")) is { } vb)
                    m = m.Multiply(DomSvgTransform.ViewBoxTransform(vb, svg.Width.BaseVal.Value, svg.Height.BaseVal.Value, svg.GetAttribute("preserveAspectRatio")));
            }
            else if (DomSvgTransform.Parse(e.GetAttribute("transform")) is { } t)
            {
                m = m.Multiply(t);
            }
        }
        return m;
    }

    /// <inheritdoc/>
    public virtual DomRect GetBBox(DomSvgElement element)
    {
        double A(string name) => ParseAbsoluteLength(element.GetAttribute(name)) ?? 0;
        switch (element.LocalName)
        {
            case "rect" or "image" or "use" or "foreignObject":
                return new DomRect(A("x"), A("y"), A("width"), A("height"));
            case "circle":
            {
                double r = A("r");
                return new DomRect(A("cx") - r, A("cy") - r, 2 * r, 2 * r);
            }
            case "ellipse":
            {
                double rx = A("rx"), ry = A("ry");
                return new DomRect(A("cx") - rx, A("cy") - ry, 2 * rx, 2 * ry);
            }
            case "line":
                return FromPoints(new[] { (A("x1"), A("y1")), (A("x2"), A("y2")) });
            case "polyline" or "polygon":
            {
                var nums = (element.GetAttribute("points") ?? "").Split(new[] { ' ', ',', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(p => double.TryParse(p, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : double.NaN).ToList();
                var pts = new List<(double, double)>();
                for (int i = 0; i + 1 < nums.Count; i += 2) pts.Add((nums[i], nums[i + 1]));
                return FromPoints(pts);
            }
            case "g" or "svg" or "a" or "switch" or "symbol" or "defs" or "marker" or "clipPath" or "mask" or "pattern":
            {
                var pts = new List<(double, double)>();
                foreach (var child in element.Children)
                {
                    if (child is not DomSvgElement c || c.LocalName is "defs" or "clipPath" or "mask" or "pattern" or "marker" or "linearGradient" or "radialGradient" or "style" or "title" or "desc") continue;
                    var b = c.NodeDocument.Layout.GetBBox(c);
                    if (b.Width == 0 && b.Height == 0 && b.X == 0 && b.Y == 0 && c.ChildElementCount == 0) continue;
                    var t = DomSvgTransform.Parse(c.GetAttribute("transform")) ?? DomMatrix.Identity;
                    foreach (var (x, y) in new[] { (b.Left, b.Top), (b.Right, b.Top), (b.Left, b.Bottom), (b.Right, b.Bottom) })
                    {
                        var p = new DomPoint(x, y).MatrixTransform(t);
                        pts.Add((p.X, p.Y));
                    }
                }
                return FromPoints(pts);
            }
            default:
                return new DomRect();
        }
    }

    private static DomRect FromPoints(IEnumerable<(double X, double Y)> points)
    {
        double x0 = double.PositiveInfinity, y0 = double.PositiveInfinity, x1 = double.NegativeInfinity, y1 = double.NegativeInfinity;
        foreach (var (x, y) in points)
        {
            if (double.IsNaN(x) || double.IsNaN(y)) continue;
            if (x < x0) x0 = x;
            if (y < y0) y0 = y;
            if (x > x1) x1 = x;
            if (y > y1) y1 = y;
        }
        return x0 > x1 ? new DomRect() : new DomRect(x0, y0, x1 - x0, y1 - y0);
    }
}
