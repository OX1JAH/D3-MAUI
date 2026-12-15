// Part of the C# element tree (src/D3/Dom) — parses the SVG `transform` attribute (SVG 1.1 §7.6 transform list grammar)
// and the `viewBox`/`preserveAspectRatio` mapping (SVG 1.1 §7.7–7.8) for the default layout's getScreenCTM.
using System.Globalization;

namespace D3Net;

/// <summary>SVG transform-list and viewBox helpers used by <see cref="DomLayout"/> (public for renderers).</summary>
public static class DomSvgTransform
{
    /// <summary>
    /// Parses a transform list such as <c>"translate(10,20) rotate(45) scale(2)"</c> into one matrix. Returns
    /// null for an invalid list (an SVG user agent then ignores the attribute) and the identity for empty input.
    /// </summary>
    public static DomMatrix? Parse(string? text)
    {
        var m = DomMatrix.Identity;
        if (string.IsNullOrWhiteSpace(text)) return m;
        int i = 0, n = text.Length;
        void SkipWsp() { while (i < n && (char.IsWhiteSpace(text[i]) || text[i] == ',')) i++; }
        while (true)
        {
            SkipWsp();
            if (i >= n) return m;
            int start = i;
            while (i < n && char.IsLetter(text[i])) i++;
            string name = text.Substring(start, i - start);
            while (i < n && char.IsWhiteSpace(text[i])) i++;
            if (i >= n || text[i] != '(') return null;
            i++;
            var args = new List<double>();
            while (true)
            {
                while (i < n && (char.IsWhiteSpace(text[i]) || text[i] == ',')) i++;
                if (i < n && text[i] == ')') { i++; break; }
                int ns = i;
                if (i < n && (text[i] == '+' || text[i] == '-')) i++;
                while (i < n && (char.IsDigit(text[i]) || text[i] == '.')) i++;
                if (i < n && (text[i] == 'e' || text[i] == 'E'))
                {
                    i++;
                    if (i < n && (text[i] == '+' || text[i] == '-')) i++;
                    while (i < n && char.IsDigit(text[i])) i++;
                }
                if (i == ns || !double.TryParse(text.AsSpan(ns, i - ns), NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                    return null;
                args.Add(v);
            }
            DomMatrix t;
            switch (name)
            {
                case "matrix" when args.Count == 6: t = new DomMatrix(args[0], args[1], args[2], args[3], args[4], args[5]); break;
                case "translate" when args.Count is 1 or 2: t = new DomMatrix(1, 0, 0, 1, args[0], args.Count == 2 ? args[1] : 0); break;
                case "scale" when args.Count is 1 or 2: t = new DomMatrix(args[0], 0, 0, args.Count == 2 ? args[1] : args[0], 0, 0); break;
                case "rotate" when args.Count is 1 or 3:
                    t = DomMatrix.Identity;
                    if (args.Count == 3) t = t.Translate(args[1], args[2]);
                    t = t.Rotate(args[0]);
                    if (args.Count == 3) t = t.Translate(-args[1], -args[2]);
                    break;
                case "skewX" when args.Count == 1: t = new DomMatrix(1, 0, Js.Tan(args[0] * Math.PI / 180), 1, 0, 0); break;
                case "skewY" when args.Count == 1: t = new DomMatrix(1, Js.Tan(args[0] * Math.PI / 180), 0, 1, 0, 0); break;
                default: return null;
            }
            m = m.Multiply(t);
        }
    }

    /// <summary>
    /// Parses a <c>viewBox</c> attribute (<c>"minX minY width height"</c>, separated by white space and/or commas);
    /// null when absent or invalid (four numbers are required, width and height must not be negative).
    /// </summary>
    public static DomRect? ParseViewBox(string? text)
    {
        if (text is null) return null;
        var parts = text.Split(new[] { ' ', ',', '\t', '\n', '\r', '\f' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 4) return null;
        var v = new double[4];
        for (int k = 0; k < 4; k++)
            if (!double.TryParse(parts[k], NumberStyles.Float, CultureInfo.InvariantCulture, out v[k])) return null;
        if (v[2] < 0 || v[3] < 0) return null;
        return new DomRect(v[0], v[1], v[2], v[3]);
    }

    /// <summary>
    /// The matrix that maps <paramref name="viewBox"/> onto a viewport of the given size according to
    /// <paramref name="preserveAspectRatio"/> (default <c>"xMidYMid meet"</c>).
    /// </summary>
    public static DomMatrix ViewBoxTransform(DomRect viewBox, double width, double height, string? preserveAspectRatio)
    {
        if (viewBox.Width == 0 || viewBox.Height == 0) return DomMatrix.Identity;
        double sx = width / viewBox.Width, sy = height / viewBox.Height;
        var parts = (preserveAspectRatio ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        int idx = parts.Length > 0 && parts[0] == "defer" ? 1 : 0;
        string align = parts.Length > idx ? parts[idx] : "xMidYMid";
        bool slice = parts.Length > idx + 1 && parts[idx + 1] == "slice";
        if (align == "none") return new DomMatrix(sx, 0, 0, sy, -viewBox.X * sx, -viewBox.Y * sy);
        double s = slice ? Math.Max(sx, sy) : Math.Min(sx, sy);
        double tx = -viewBox.X * s, ty = -viewBox.Y * s;
        double dx = width - viewBox.Width * s, dy = height - viewBox.Height * s;
        if (align.Contains("xMid")) tx += dx / 2; else if (align.Contains("xMax")) tx += dx;
        if (align.Contains("YMid")) ty += dy / 2; else if (align.Contains("YMax")) ty += dy;
        return new DomMatrix(s, 0, 0, s, tx, ty);
    }
}
