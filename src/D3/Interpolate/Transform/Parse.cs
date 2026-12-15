// Port of d3-interpolate/src/transform/parse.js
//
// var svgNode;
// export function parseCss(value) {
//   const m = new (typeof DOMMatrix === "function" ? DOMMatrix : WebKitCSSMatrix)(value + "");
//   return m.isIdentity ? identity : decompose(m.a, m.b, m.c, m.d, m.e, m.f);
// }
// export function parseSvg(value) {
//   if (value == null) return identity;
//   if (!svgNode) svgNode = document.createElementNS("http://www.w3.org/2000/svg", "g");
//   svgNode.setAttribute("transform", value);
//   if (!(value = svgNode.transform.baseVal.consolidate())) return identity;
//   value = value.matrix;
//   return decompose(value.a, value.b, value.c, value.d, value.e, value.f);
// }
//
// The JS delegates the parsing to the browser (DOMMatrix, SVGTransformList). There is no DOM here, so this file
// contains pure C# parsers that produce the matrix a browser produces:
// - CssTransform: the DOMMatrix(string) algorithm of the Geometry Interfaces spec — the CSS <transform-list> grammar
//   (CSS Transforms 1 and 2), absolute lengths only, post-multiplied 4×4 matrices in double precision.
// - SvgTransform: the SVG 1.1 transform attribute grammar (with Blink's parsing rules), the spec matrix of each
//   transform function, and SVGTransformList.consolidate() (arguments are stored as float like SVGTransform does in
//   browsers, invalid lists are empty).
// Angles: degrees → radians as deg * (π / 180); CSS sin/cos are exact for multiples of 90° (as Chromium's
// gfx::SinCosDegrees), SVG uses plain cos/sin. Browser engines differ among themselves in such last-bit details;
// see docs/port/reports/Interpolate.md.
namespace D3Net;

internal static class TransformParse
{
    public static TransformDecomposition ParseCss(string? value)
    {
        var m = CssTransform.Parse(value ?? "null"); // JS value + "" (null and undefined both fail to parse)
        return CssTransform.IsIdentity(m) ? TransformDecompose.Identity : TransformDecompose.Decompose(m[0], m[1], m[4], m[5], m[12], m[13]);
    }

    public static TransformDecomposition ParseSvg(string? value)
    {
        if (value == null) return TransformDecompose.Identity;
        var m = SvgTransform.Consolidate(value);
        if (m is not { } v) return TransformDecompose.Identity;
        return TransformDecompose.Decompose(v.A, v.B, v.C, v.D, v.E, v.F);
    }
}

/// <summary>
/// <c>new DOMMatrix(transformList)</c>: parses a CSS transform list into a 4×4 matrix (column-major, the DOMMatrix
/// m11, m12, m13, m14, m21, … order; a = m11, b = m12, c = m21, d = m22, e = m41, f = m42).
/// </summary>
internal static class CssTransform
{
    private const double PxPerIn = 96, PxPerCm = 96 / 2.54, PxPerMm = 96 / 25.4, PxPerQ = PxPerMm / 4, PxPerPt = 96.0 / 72, PxPerPc = 16;
    private const double DegToRadFactor = Math.PI / 180;

    private static readonly HashSet<string> RelativeLengthUnits = new(StringComparer.Ordinal)
    {
        "em", "rem", "ex", "rex", "cap", "rcap", "ch", "rch", "ic", "ric", "lh", "rlh",
        "vw", "vh", "vi", "vb", "vmin", "vmax", "svw", "svh", "svi", "svb", "svmin", "svmax",
        "lvw", "lvh", "lvi", "lvb", "lvmin", "lvmax", "dvw", "dvh", "dvi", "dvb", "dvmin", "dvmax",
        "cqw", "cqh", "cqi", "cqb", "cqmin", "cqmax",
    };

    private static double[] IdentityMatrix() => [1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1];

    public static bool IsIdentity(double[] m)
    {
        for (var i = 0; i < 16; ++i) if (m[i] != (i % 5 == 0 ? 1 : 0)) return false;
        return true;
    }

    private static Exception Failure(string value) =>
        new ArgumentException($"Failed to construct 'DOMMatrix': Failed to parse '{value}'.");

    private static Exception RelativeFailure() =>
        new ArgumentException("Failed to construct 'DOMMatrix': Lengths must be absolute, not relative units.");

    private enum Kind { Number, Percentage, Dimension, Ident }

    private readonly record struct Token(Kind Kind, double Value, string Unit);

    /// <summary>Parses a transform list; throws <see cref="ArgumentException"/> (the DOMMatrix SyntaxError) on failure.</summary>
    public static double[] Parse(string value)
    {
        // 1. If transformList is the empty string, set it to "matrix(1, 0, 0, 1, 0, 0)".
        if (value.Length == 0) return IdentityMatrix();

        var p = new Reader(value);
        p.SkipWhitespace();
        if (p.AtEnd) throw Failure(value);

        // 3. If parsedValue is none, set parsedValue to a <transform-list> containing a single identity matrix.
        var save = p.Pos;
        if (p.TryIdent(out var keyword) && !p.Peek('('))
        {
            p.SkipWhitespace();
            if (keyword == "none" && p.AtEnd) return IdentityMatrix();
            throw Failure(value);
        }
        p.Pos = save;

        var matrix = IdentityMatrix();
        bool relative = false;
        while (!p.AtEnd)
        {
            if (!p.TryIdent(out var name) || !p.Peek('(')) throw Failure(value);
            p.Pos++;
            var args = new List<Token>();
            p.SkipWhitespace();
            if (!p.Peek(')'))
            {
                while (true)
                {
                    if (!p.TryToken(out var token)) throw Failure(value);
                    args.Add(token);
                    p.SkipWhitespace();
                    if (p.Peek(',')) { p.Pos++; p.SkipWhitespace(); continue; }
                    if (p.Peek(')')) break;
                    throw Failure(value);
                }
            }
            p.Pos++; // ')'
            var f = FunctionMatrix(name, args, value, ref relative);
            matrix = Multiply(matrix, f);
            p.SkipWhitespace();
        }
        if (relative) throw RelativeFailure();
        return matrix;
    }

    private static double[] FunctionMatrix(string name, List<Token> args, string value, ref bool relative)
    {
        var m = IdentityMatrix();
        int n = args.Count;
        double Num(int i) => args[i].Kind == Kind.Number ? args[i].Value : throw Failure(value);
        double NumOrPct(int i) => args[i].Kind switch
        {
            Kind.Number => args[i].Value,
            Kind.Percentage => args[i].Value / 100,
            _ => throw Failure(value),
        };
        double Length(int i, bool allowPercentage, ref bool rel)
        {
            var t = args[i];
            switch (t.Kind)
            {
                case Kind.Number when t.Value == 0: return 0;
                case Kind.Percentage when allowPercentage: rel = true; return 0;
                case Kind.Dimension:
                    switch (t.Unit)
                    {
                        case "px": return t.Value;
                        case "cm": return t.Value * PxPerCm;
                        case "mm": return t.Value * PxPerMm;
                        case "q": return t.Value * PxPerQ;
                        case "in": return t.Value * PxPerIn;
                        case "pt": return t.Value * PxPerPt;
                        case "pc": return t.Value * PxPerPc;
                    }
                    if (RelativeLengthUnits.Contains(t.Unit)) { rel = true; return 0; }
                    break;
            }
            throw Failure(value);
        }
        double Angle(int i)
        {
            var t = args[i];
            switch (t.Kind)
            {
                case Kind.Number when t.Value == 0: return 0;
                case Kind.Dimension:
                    switch (t.Unit)
                    {
                        case "deg": return t.Value;
                        case "rad": return t.Value * (180.0 / Math.PI);
                        case "grad": return t.Value * (360.0 / 400.0);
                        case "turn": return t.Value * 360.0;
                    }
                    break;
            }
            throw Failure(value);
        }
        void Count(int min, int max)
        {
            if (n < min || n > max) throw Failure(value);
        }

        switch (name)
        {
            case "matrix":
                Count(6, 6);
                m[0] = Num(0); m[1] = Num(1); m[4] = Num(2); m[5] = Num(3); m[12] = Num(4); m[13] = Num(5);
                break;
            case "matrix3d":
                Count(16, 16);
                for (var i = 0; i < 16; ++i) m[i] = Num(i);
                break;
            case "translate":
                Count(1, 2);
                m[12] = Length(0, true, ref relative);
                if (n > 1) m[13] = Length(1, true, ref relative);
                break;
            case "translatex":
                Count(1, 1);
                m[12] = Length(0, true, ref relative);
                break;
            case "translatey":
                Count(1, 1);
                m[13] = Length(0, true, ref relative);
                break;
            case "translatez":
                Count(1, 1);
                m[14] = Length(0, false, ref relative);
                break;
            case "translate3d":
                Count(3, 3);
                m[12] = Length(0, true, ref relative);
                m[13] = Length(1, true, ref relative);
                m[14] = Length(2, false, ref relative);
                break;
            case "scale":
                Count(1, 2);
                m[0] = NumOrPct(0);
                m[5] = n > 1 ? NumOrPct(1) : m[0];
                break;
            case "scalex":
                Count(1, 1);
                m[0] = NumOrPct(0);
                break;
            case "scaley":
                Count(1, 1);
                m[5] = NumOrPct(0);
                break;
            case "scalez":
                Count(1, 1);
                m[10] = NumOrPct(0);
                break;
            case "scale3d":
                Count(3, 3);
                m[0] = NumOrPct(0); m[5] = NumOrPct(1); m[10] = NumOrPct(2);
                break;
            case "rotate":
            case "rotatez":
                {
                    Count(1, 1);
                    var (sin, cos) = SinCosDegrees(Angle(0));
                    m[0] = cos; m[1] = sin; m[4] = -sin; m[5] = cos;
                    break;
                }
            case "rotatex":
                {
                    Count(1, 1);
                    var (sin, cos) = SinCosDegrees(Angle(0));
                    m[5] = cos; m[6] = sin; m[9] = -sin; m[10] = cos;
                    break;
                }
            case "rotatey":
                {
                    Count(1, 1);
                    var (sin, cos) = SinCosDegrees(Angle(0));
                    m[0] = cos; m[2] = -sin; m[8] = sin; m[10] = cos;
                    break;
                }
            case "rotate3d":
                {
                    Count(4, 4);
                    double x = Num(0), y = Num(1), z = Num(2), angle = Angle(3);
                    var length = Math.Sqrt(x * x + y * y + z * z);
                    if (length == 0) break; // a direction vector that cannot be normalized: no rotation
                    if (length != 1) { x /= length; y /= length; z /= length; }
                    var (s, c) = SinCosDegrees(angle);
                    var k = 1 - c;
                    m[0] = c + x * x * k; m[1] = y * x * k + z * s; m[2] = z * x * k - y * s;
                    m[4] = x * y * k - z * s; m[5] = c + y * y * k; m[6] = z * y * k + x * s;
                    m[8] = x * z * k + y * s; m[9] = y * z * k - x * s; m[10] = c + z * z * k;
                    break;
                }
            case "skew":
                Count(1, 2);
                m[4] = Js.Tan(Angle(0) * DegToRadFactor);
                if (n > 1) m[1] = Js.Tan(Angle(1) * DegToRadFactor);
                break;
            case "skewx":
                Count(1, 1);
                m[4] = Js.Tan(Angle(0) * DegToRadFactor);
                break;
            case "skewy":
                Count(1, 1);
                m[1] = Js.Tan(Angle(0) * DegToRadFactor);
                break;
            case "perspective":
                {
                    Count(1, 1);
                    if (args[0].Kind == Kind.Ident)
                    {
                        if (args[0].Unit != "none") throw Failure(value);
                        break;
                    }
                    var d = Length(0, false, ref relative);
                    if (d < 0) throw Failure(value);
                    m[11] = -1 / Math.Max(d, 1); // depths below 1px are treated as 1px (CSS Transforms 2)
                    break;
                }
            default:
                throw Failure(value);
        }
        return m;
    }

    /// <summary>Sine and cosine of an angle in degrees, exact for multiples of 90° (as Chromium's gfx::SinCosDegrees).</summary>
    private static (double sin, double cos) SinCosDegrees(double degrees)
    {
        var n90 = degrees / 90.0;
        if (Math.Abs(n90) < int.MaxValue && n90 == Math.Truncate(n90))
        {
            var n = (int)n90 % 4;
            if (n < 0) n += 4;
            return n switch { 0 => (0, 1), 1 => (1, 0), 2 => (0, -1), _ => (-1, 0) };
        }
        var rad = degrees * DegToRadFactor;
        return (Js.Sin(rad), Js.Cos(rad));
    }

    /// <summary>Post-multiplies: returns a × b (column-major 4×4).</summary>
    private static double[] Multiply(double[] a, double[] b)
    {
        var r = new double[16];
        for (var col = 0; col < 4; ++col)
            for (var row = 0; row < 4; ++row)
            {
                double sum = 0;
                for (var k = 0; k < 4; ++k) sum += a[k * 4 + row] * b[col * 4 + k];
                r[col * 4 + row] = sum;
            }
        return r;
    }

    /// <summary>A minimal CSS tokenizer for transform lists (whitespace, comments, idents, numbers, dimensions).</summary>
    private sealed class Reader(string s)
    {
        public int Pos;

        public bool AtEnd => Pos >= s.Length;

        public bool Peek(char c) => Pos < s.Length && s[Pos] == c;

        public void SkipWhitespace()
        {
            while (Pos < s.Length)
            {
                var c = s[Pos];
                if (c is ' ' or '\t' or '\n' or '\r' or '\f') Pos++;
                else if (c == '/' && Pos + 1 < s.Length && s[Pos + 1] == '*')
                {
                    var end = s.IndexOf("*/", Pos + 2, StringComparison.Ordinal);
                    Pos = end < 0 ? s.Length : end + 2;
                }
                else break;
            }
        }

        private static bool IsNameStart(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_';

        private static bool IsName(char c) => IsNameStart(c) || c is >= '0' and <= '9' or '-';

        private static bool IsDigit(char c) => c is >= '0' and <= '9';

        /// <summary>Reads an identifier (ASCII-lowercased).</summary>
        public bool TryIdent(out string ident)
        {
            var start = Pos;
            var i = Pos;
            if (i < s.Length && s[i] == '-') i++;
            if (i >= s.Length || !IsNameStart(s[i])) { ident = ""; return false; }
            while (i < s.Length && IsName(s[i])) i++;
            ident = Js.ToLowerCase(s.Substring(start, i - start));
            Pos = i;
            return true;
        }

        /// <summary>Reads a number, percentage, dimension or identifier token.</summary>
        public bool TryToken(out Token token)
        {
            token = default;
            var start = Pos;
            var i = Pos;
            if (i < s.Length && (s[i] == '+' || s[i] == '-')) i++;
            var digits = false;
            while (i < s.Length && IsDigit(s[i])) { i++; digits = true; }
            if (i + 1 < s.Length && s[i] == '.' && IsDigit(s[i + 1]))
            {
                i++;
                while (i < s.Length && IsDigit(s[i])) i++;
                digits = true;
            }
            if (!digits)
            {
                Pos = start;
                if (TryIdent(out var ident)) { token = new Token(Kind.Ident, double.NaN, ident); return true; }
                return false;
            }
            if (i < s.Length && (s[i] == 'e' || s[i] == 'E'))
            {
                if (i + 1 < s.Length && IsDigit(s[i + 1])) i += 1;
                else if (i + 2 < s.Length && (s[i + 1] == '+' || s[i + 1] == '-') && IsDigit(s[i + 2])) i += 2;
                else goto noExponent;
                while (i < s.Length && IsDigit(s[i])) i++;
            }
        noExponent:
            var number = Js.ToNumber(s.Substring(start, i - start));
            Pos = i;
            if (Peek('%')) { Pos++; token = new Token(Kind.Percentage, number, "%"); return true; }
            if (TryIdent(out var unit)) { token = new Token(Kind.Dimension, number, unit); return true; }
            token = new Token(Kind.Number, number, "");
            return true;
        }
    }
}

/// <summary>A 2D affine matrix [a b c d e f] with the operations needed to build and consolidate SVG transforms.</summary>
internal struct SvgAffine
{
    public double A, B, C, D, E, F;

    public static SvgAffine Identity => new() { A = 1, D = 1 };

    private readonly bool IsIdentityOrTranslation => A == 1 && B == 0 && C == 0 && D == 1;

    public void Translate(double tx, double ty)
    {
        if (IsIdentityOrTranslation) { E += tx; F += ty; return; }
        E += tx * A + ty * C;
        F += tx * B + ty * D;
    }

    public void Rotate(double degrees)
    {
        var rad = degrees * (Math.PI / 180);
        double cos = Js.Cos(rad), sin = Js.Sin(rad);
        Multiply(new SvgAffine { A = cos, B = sin, C = -sin, D = cos });
    }

    /// <summary>this = this × other.</summary>
    public void Multiply(SvgAffine other)
    {
        var r = new SvgAffine
        {
            A = other.A * A + other.B * C,
            B = other.A * B + other.B * D,
            C = other.C * A + other.D * C,
            D = other.C * B + other.D * D,
            E = other.E * A + other.F * C + E,
            F = other.E * B + other.F * D + F,
        };
        this = r;
    }
}

/// <summary>
/// The SVG <c>transform</c> attribute: parses the transform list (SVG 1.1 grammar: matrix, translate, scale,
/// rotate, skewX, skewY; comma-wsp separators; case-sensitive names; no units) and consolidates it into one matrix
/// (<c>transform.baseVal.consolidate()</c>). As in browsers, an invalid list is empty, and the arguments are
/// stored as 32-bit floats.
/// </summary>
internal static class SvgTransform
{
    private static readonly (string name, int required, int optional)[] Types =
    [
        ("matrix", 6, 0), ("translate", 1, 1), ("scale", 1, 1), ("rotate", 1, 2), ("skewX", 1, 0), ("skewY", 1, 0),
    ];

    /// <summary>The consolidated matrix, or null when the list is empty (or invalid, which empties it).</summary>
    public static SvgAffine? Consolidate(string value)
    {
        var list = Parse(value);
        if (list is null || list.Count == 0) return null;
        var result = SvgAffine.Identity;
        foreach (var m in list) result.Multiply(m);
        return result;
    }

    private static bool IsSpace(char c) => c is ' ' or '\t' or '\n' or '\r';

    private static List<SvgAffine>? Parse(string s)
    {
        var list = new List<SvgAffine>();
        int p = 0;
        bool SkipSpaces()
        {
            while (p < s.Length && IsSpace(s[p])) p++;
            return p < s.Length;
        }

        var delimParsed = false;
        while (SkipSpaces())
        {
            delimParsed = false;
            var type = -1;
            for (var k = 0; k < Types.Length; ++k)
                if (string.CompareOrdinal(s, p, Types[k].name, 0, Types[k].name.Length) == 0) { type = k; break; }
            if (type < 0) return null;
            p += Types[type].name.Length;
            if (!SkipSpaces() || s[p] != '(') return null;
            p++;

            var (_, required, optional) = Types[type];
            var args = new List<double>();
            var trailingDelimiter = false;
            while (args.Count < required + optional)
            {
                if (!ParseNumber(s, ref p, out var v)) break;
                args.Add(v);
                trailingDelimiter = false;
                if (args.Count == required + optional) break;
                if (SkipSpaces() && s[p] == ',') { p++; trailingDelimiter = true; }
            }
            if (args.Count != required && args.Count != required + optional) return null;
            if (trailingDelimiter) return null;

            if (!SkipSpaces() || s[p] != ')') return null;
            p++;
            list.Add(Create(Types[type].name, args));
            if (SkipSpaces() && s[p] == ',') { p++; delimParsed = true; }
        }
        if (delimParsed) return null;
        return list;
    }

    private static SvgAffine Create(string type, List<double> a)
    {
        var m = SvgAffine.Identity;
        switch (type)
        {
            case "matrix":
                m = new SvgAffine { A = a[0], B = a[1], C = a[2], D = a[3], E = a[4], F = a[5] };
                break;
            case "translate":
                m = new SvgAffine { A = 1, D = 1, E = a[0], F = a.Count > 1 ? a[1] : 0 };
                break;
            case "scale":
                m = new SvgAffine { A = a[0], D = a.Count > 1 ? a[1] : a[0] };
                break;
            case "rotate":
                {
                    // rotate(a, cx, cy) = translate(cx, cy) rotate(a) translate(-cx, -cy)
                    double cx = a.Count > 1 ? a[1] : 0, cy = a.Count > 1 ? a[2] : 0;
                    m.Translate(cx, cy);
                    m.Rotate(a[0]);
                    m.Translate(-cx, -cy);
                    break;
                }
            case "skewX":
                m = new SvgAffine { A = 1, C = Js.Tan(a[0] * (Math.PI / 180)), D = 1 };
                break;
            case "skewY":
                m = new SvgAffine { A = 1, B = Js.Tan(a[0] * (Math.PI / 180)), D = 1 };
                break;
        }
        return m;
    }

    private static bool IsDigit(char c) => c is >= '0' and <= '9';

    /// <summary>
    /// An SVG number (leading white space allowed): [+-]? (digits ("." digits)? | "." digits) exponent?, where an
    /// "e" not followed by "x" or "m" must start a valid exponent. The value is rounded to float, as SVGTransform
    /// stores it.
    /// </summary>
    private static bool ParseNumber(string s, ref int p, out double value)
    {
        value = 0;
        var i = p;
        while (i < s.Length && IsSpace(s[i])) i++;
        var start = i;
        if (i < s.Length && (s[i] == '+' || s[i] == '-')) i++;
        if (i == s.Length || (!IsDigit(s[i]) && s[i] != '.')) return false;
        while (i < s.Length && IsDigit(s[i])) i++;
        if (i < s.Length && s[i] == '.')
        {
            i++;
            if (i >= s.Length || !IsDigit(s[i])) return false; // there must be a least one digit following the .
            while (i < s.Length && IsDigit(s[i])) i++;
        }
        if (i + 1 < s.Length && (s[i] == 'e' || s[i] == 'E') && s[i + 1] != 'x' && s[i + 1] != 'm')
        {
            i++;
            if (s[i] == '+' || s[i] == '-') i++;
            if (i >= s.Length || !IsDigit(s[i])) return false;
            while (i < s.Length && IsDigit(s[i])) i++;
        }
        var number = (float)Js.ToNumber(s.Substring(start, i - start));
        if (!float.IsFinite(number)) return false;
        value = number;
        p = i;
        return true;
    }
}
