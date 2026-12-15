// Port of d3-interpolate/src/transform/index.js
namespace D3Net;

internal static class InterpolateTransformHelpers
{
    public static Func<string?, string?, Func<double, string>> InterpolateTransform(
        Func<string?, TransformDecomposition> parse, string pxComma, string pxParen, string degParen)
    {
        static string pop(List<string?> s)
        {
            if (s.Count == 0) return "";
            var last = s[^1];
            s.RemoveAt(s.Count - 1);
            return last + " ";
        }

        // Array.prototype.push: appends and returns the new length.
        static int push(List<string?> s, params string?[] items)
        {
            s.AddRange(items);
            return s.Count;
        }

        static string str(double x) => Js.NumberToString(x);

        void translate(double xa, double ya, double xb, double yb, List<string?> s, List<(int i, Func<double, double> x)> q)
        {
            if (xa != xb || ya != yb)
            {
                var i = push(s, "translate(", null, pxComma, null, pxParen);
                q.Add((i - 4, InterpolateNumberHelpers.Number(xa, xb)));
                q.Add((i - 2, InterpolateNumberHelpers.Number(ya, yb)));
            }
            else if (InterpolateValue.Truthy(xb) || InterpolateValue.Truthy(yb))
            {
                push(s, "translate(" + str(xb) + pxComma + str(yb) + pxParen);
            }
        }

        void rotate(double a, double b, List<string?> s, List<(int i, Func<double, double> x)> q)
        {
            if (a != b)
            {
                if (a - b > 180) b += 360; else if (b - a > 180) a += 360; // shortest path
                q.Add((push(s, pop(s) + "rotate(", null, degParen) - 2, InterpolateNumberHelpers.Number(a, b)));
            }
            else if (InterpolateValue.Truthy(b))
            {
                push(s, pop(s) + "rotate(" + str(b) + degParen);
            }
        }

        void skewX(double a, double b, List<string?> s, List<(int i, Func<double, double> x)> q)
        {
            if (a != b)
            {
                q.Add((push(s, pop(s) + "skewX(", null, degParen) - 2, InterpolateNumberHelpers.Number(a, b)));
            }
            else if (InterpolateValue.Truthy(b))
            {
                push(s, pop(s) + "skewX(" + str(b) + degParen);
            }
        }

        static void scale(double xa, double ya, double xb, double yb, List<string?> s, List<(int i, Func<double, double> x)> q)
        {
            if (xa != xb || ya != yb)
            {
                var i = push(s, pop(s) + "scale(", null, ",", null, ")");
                q.Add((i - 4, InterpolateNumberHelpers.Number(xa, xb)));
                q.Add((i - 2, InterpolateNumberHelpers.Number(ya, yb)));
            }
            else if (xb != 1 || yb != 1)
            {
                push(s, pop(s) + "scale(" + str(xb) + "," + str(yb) + ")");
            }
        }

        return (a0, b0) =>
        {
            var s = new List<string?>(); // string constants and placeholders
            var q = new List<(int i, Func<double, double> x)>(); // number interpolators
            TransformDecomposition a = parse(a0), b = parse(b0);
            translate(a.TranslateX, a.TranslateY, b.TranslateX, b.TranslateY, s, q);
            rotate(a.Rotate, b.Rotate, s, q);
            skewX(a.SkewX, b.SkewX, s, q);
            scale(a.ScaleX, a.ScaleY, b.ScaleX, b.ScaleY, s, q);
            var parts = s.ToArray();
            var qa = q.ToArray();
            return t =>
            {
                // JS writes into the shared s and joins it; a per-call copy gives the same string (thread-safe).
                var o = (string?[])parts.Clone();
                foreach (var (i, x) in qa) o[i] = str(x(t));
                return string.Concat(o);
            };
        };
    }

    public static readonly Func<string?, string?, Func<double, string>> Css =
        InterpolateTransform(TransformParse.ParseCss, "px, ", "px)", "deg)");

    public static readonly Func<string?, string?, Func<double, string>> Svg =
        InterpolateTransform(TransformParse.ParseSvg, ", ", ")", ")");
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two 2D CSS transforms a and b (e.g. <c>"translateY(12px) scale(2)"</c>,
    /// a computed <c>"matrix(…)"</c>, <c>"none"</c> or <c>""</c>). Each transform is parsed like
    /// <c>new DOMMatrix(string)</c> into a matrix, decomposed into translate, rotate, skewX and scale, and those are
    /// interpolated; the result is a CSS transform string such as
    /// <c>"translate(24px, 6px) rotate(2.5deg) scale(1.5,1.5)"</c>. Unparseable transforms (and relative units such
    /// as em or %) throw <see cref="ArgumentException"/>, like the DOMMatrix SyntaxError.
    /// (JS <c>d3.interpolateTransformCss(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateTransformCss(string? a, string? b) => InterpolateTransformHelpers.Css(a, b);

    /// <summary>
    /// Returns an interpolator between the two 2D SVG transform attribute values a and b (e.g.
    /// <c>"rotate(30, 10, 10) scale(2)"</c>). Each list is parsed and consolidated like
    /// <c>transform.baseVal.consolidate()</c> (null, empty or invalid lists are the identity), decomposed, and
    /// interpolated; the result is an SVG transform string such as <c>"translate(4, 5) rotate(30) scale(2,2)"</c>.
    /// (JS <c>d3.interpolateTransformSvg(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateTransformSvg(string? a, string? b) => InterpolateTransformHelpers.Svg(a, b);
}
