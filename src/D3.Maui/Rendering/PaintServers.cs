using Microsoft.Maui.Graphics;
using MColor = Microsoft.Maui.Graphics.Color;

namespace D3Net.Maui;

/// <summary>Builds MAUI gradient paints from <c>linearGradient</c>/<c>radialGradient</c> elements.</summary>
internal static class PaintServers
{
    /// <summary>
    /// The paint for gradient <paramref name="id"/> over <paramref name="bbox"/> with <paramref name="opacity"/>
    /// applied, or null (missing element, degenerate box). <paramref name="firstStop"/> returns the first stop colour
    /// (strokes cannot take gradients on every canvas, so they use it).
    /// </summary>
    public static Paint? Create(DomCanvasRenderer r, DomElement context, string id, RectF bbox, double opacity, out MColor? firstStop)
    {
        firstStop = null;
        var g = context.NodeDocument.GetElementById(id);
        if (g is null || g.LocalName is not ("linearGradient" or "radialGradient")) return null;
        var stops = Stops(r, g, opacity);
        if (stops.Length == 0) return null;
        firstStop = stops[0].Color;
        if (stops.Length == 1) return new SolidPaint(stops[0].Color);
        bool userSpace = Attr(g, "gradientUnits") == "userSpaceOnUse";
        if (!userSpace && (bbox.Width <= 0 || bbox.Height <= 0)) return null;
        double Rel(string name, string dflt, bool horizontal)
        {
            string v = Attr(g, name) ?? dflt;
            if (!userSpace)
                return v.EndsWith('%') ? (CssValues.Number(v[..^1]) ?? 0) / 100 : CssValues.Number(v) ?? 0;
            double abs = CssValues.Length(v, 16, horizontal ? bbox.Width : bbox.Height) ?? 0;
            return horizontal ? (bbox.Width > 0 ? (abs - bbox.X) / bbox.Width : 0) : (bbox.Height > 0 ? (abs - bbox.Y) / bbox.Height : 0);
        }
        if (g.LocalName == "linearGradient")
        {
            return new LinearGradientPaint(stops,
                new Point(Rel("x1", "0%", true), Rel("y1", "0%", false)),
                new Point(Rel("x2", "100%", true), Rel("y2", "0%", false)));
        }
        double cx = Rel("cx", "50%", true), cy = Rel("cy", "50%", false);
        string rv = Attr(g, "r") ?? "50%";
        double radius = !userSpace ? (rv.EndsWith('%') ? (CssValues.Number(rv[..^1]) ?? 50) / 100 : CssValues.Number(rv) ?? 0.5)
            : (CssValues.Length(rv, 16, Math.Max(bbox.Width, bbox.Height)) ?? 0) / Math.Max(1e-9, Math.Max(bbox.Width, bbox.Height));
        return new RadialGradientPaint(stops, new Point(cx, cy), radius);
    }

    /// <summary>An attribute of the gradient or of the gradients it inherits from through <c>href</c>.</summary>
    private static string? Attr(DomElement g, string name)
    {
        for (int depth = 0; g != null && depth < 8; depth++)
        {
            if (g.GetAttribute(name) is { } v) return v.Trim();
            if (Referenced(g) is not { } next) break;
            g = next;
        }
        return null;
    }

    private static DomElement? Referenced(DomElement g)
    {
        string? href = g.GetAttribute("href") ?? g.GetAttributeNS(DomNamespaces.Xlink, "href") ?? g.GetAttribute("xlink:href");
        return href is { Length: > 1 } && href[0] == '#' ? g.NodeDocument.GetElementById(href[1..]) : null;
    }

    private static PaintGradientStop[] Stops(DomCanvasRenderer r, DomElement g, double opacity)
    {
        for (int depth = 0; g != null && depth < 8; depth++)
        {
            var list = new List<PaintGradientStop>();
            float last = 0;
            foreach (var s in g.Children)
            {
                if (s.LocalName != "stop") continue;
                string off = s.GetAttribute("offset") ?? "0";
                double o = off.EndsWith('%') ? (CssValues.Number(off[..^1]) ?? 0) / 100 : CssValues.Number(off) ?? 0;
                float offset = Math.Max(last, (float)Math.Clamp(o, 0, 1));
                last = offset;
                var color = MauiColors.ParseCss(r.Styles.ComputedValue(s, "stop-color")) ?? Colors.Black;
                double so = CssValues.Opacity(r.Styles.ComputedValue(s, "stop-opacity")) ?? 1;
                list.Add(new PaintGradientStop(offset, color.WithOpacity(so * opacity)));
            }
            if (list.Count > 0) return [.. list];
            if (Referenced(g) is not { } next) break;
            g = next;
        }
        return [];
    }
}
