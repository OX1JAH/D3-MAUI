// Part of the C# element tree (src/D3/Dom) — small CSS helpers: declaration-list parsing (CSS Syntax §5.3.8, simplified),
// camel-case ↔ hyphenated names (CSSOM §6.6.1), and a light value validator for numeric properties.
using System.Text;
using System.Text.RegularExpressions;

namespace D3Net;

/// <summary>
/// CSS helpers used by <see cref="DomStyleDeclaration"/> and the computed-style machinery. Public so renderers and
/// style resolvers can reuse the exact same parsing rules.
/// </summary>
public static partial class DomCss
{
    private enum Kind { Any, Number, Length, LengthOrNumber }

    private static readonly Dictionary<string, Kind> Kinds = Build();

    private static Dictionary<string, Kind> Build()
    {
        var d = new Dictionary<string, Kind>(StringComparer.Ordinal);
        foreach (var p in new[] { "opacity", "fill-opacity", "stroke-opacity", "flood-opacity", "stop-opacity",
                     "z-index", "order", "flex-grow", "flex-shrink", "stroke-miterlimit", "font-weight", "line-height" })
            d[p] = Kind.Number;
        foreach (var p in new[] { "width", "height", "min-width", "min-height", "max-width", "max-height",
                     "top", "left", "right", "bottom", "margin", "margin-top", "margin-right", "margin-bottom", "margin-left",
                     "padding", "padding-top", "padding-right", "padding-bottom", "padding-left", "font-size",
                     "border-width", "border-top-width", "border-right-width", "border-bottom-width", "border-left-width",
                     "border-radius", "outline-width", "gap", "row-gap", "column-gap", "text-indent" })
            d[p] = Kind.Length;
        foreach (var p in new[] { "stroke-width", "stroke-dashoffset", "r", "rx", "ry", "cx", "cy", "x", "y",
                     "letter-spacing", "word-spacing" })
            d[p] = Kind.LengthOrNumber;
        d["line-height"] = Kind.LengthOrNumber;
        return d;
    }

    private static readonly HashSet<string> Keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "inherit", "initial", "unset", "revert", "revert-layer", "auto", "normal", "none", "thin", "medium", "thick",
        "xx-small", "x-small", "small", "large", "x-large", "xx-large", "xxx-large", "smaller", "larger", "bold",
        "bolder", "lighter", "min-content", "max-content", "fit-content", "content",
    };

    [GeneratedRegex(@"^[+-]?(\d+\.?\d*|\.\d+)([eE][+-]?\d+)?([a-zA-Z]+|%)?$", RegexOptions.CultureInvariant)]
    private static partial Regex NumericToken();

    /// <summary>
    /// Whether <paramref name="value"/> is acceptable for <paramref name="property"/>. Only numeric properties are
    /// checked (opacity, widths, font-size, stroke-width…): every space-separated part must be a CSS number (with a
    /// unit or <c>%</c> where a length is required; 0 is always allowed), a common keyword, or a function such as
    /// <c>calc()</c>/<c>var()</c>. Everything else is accepted as long as it is not empty.
    /// </summary>
    public static bool IsValidValue(string property, string value)
    {
        if (value.Length == 0) return false;
        if (!Kinds.TryGetValue(property, out var kind) || kind == Kind.Any) return true;
        if (value.Contains('(')) return true; // calc(), var(), min(), env() …
        foreach (var part in value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == "/") continue;
            if (Keywords.Contains(part)) continue;
            var m = NumericToken().Match(part);
            if (!m.Success) return false;
            bool hasUnit = m.Groups[3].Success;
            switch (kind)
            {
                case Kind.Number:
                    if (hasUnit && property is not "line-height") return false;
                    break;
                case Kind.Length:
                    if (!hasUnit && Js.ToNumber(part) != 0) return false;
                    break;
            }
        }
        return true;
    }

    /// <summary>Lower-cases a property name, except custom properties (<c>--name</c>) which are case-sensitive.</summary>
    public static string NormalizeName(string property) =>
        property.StartsWith("--", StringComparison.Ordinal) ? property : property.ToLowerInvariant();

    /// <summary>
    /// Converts a JS camel-case style attribute (<c>fontSize</c>, <c>MozUserSelect</c>, <c>webkitTapHighlightColor</c>,
    /// <c>cssFloat</c>) to the CSS property name (<c>font-size</c>, <c>-moz-user-select</c>,
    /// <c>-webkit-tap-highlight-color</c>, <c>float</c>). Names containing a hyphen are returned as is.
    /// </summary>
    public static string CamelToCss(string name)
    {
        if (name.Contains('-')) return name;
        if (name == "cssFloat") return "float";
        var sb = new StringBuilder();
        if (name.StartsWith("webkit", StringComparison.Ordinal)) sb.Append('-');
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if (c is >= 'A' and <= 'Z') sb.Append('-').Append((char)(c + 32));
            else sb.Append(c);
        }
        return sb.ToString();
    }

    /// <summary>Converts a CSS property name to its camel-case form (<c>font-size</c> → <c>fontSize</c>).</summary>
    public static string CssToCamel(string name)
    {
        if (name == "float") return "cssFloat";
        var sb = new StringBuilder();
        bool upper = false;
        for (int i = 0; i < name.Length; i++)
        {
            char c = name[i];
            if (c == '-') { upper = true; continue; }
            sb.Append(upper ? char.ToUpperInvariant(c) : c);
            upper = false;
        }
        return sb.ToString();
    }

    internal static string TrimValue(string value)
    {
        int s = 0, e = value.Length;
        while (s < e && IsCssWhitespace(value[s])) s++;
        while (e > s && IsCssWhitespace(value[e - 1])) e--;
        return value.Substring(s, e - s);
    }

    private static bool IsCssWhitespace(char c) => c is ' ' or '\t' or '\n' or '\r' or '\f';

    /// <summary>
    /// Parses a declaration list such as the <c>style</c> attribute (<c>"color: red; opacity: .5 !important"</c>)
    /// into (name, value, important) triples. Semicolons inside parentheses or quotes do not split; comments are
    /// removed; declarations without a colon are skipped.
    /// </summary>
    public static IEnumerable<(string Name, string Value, bool Important)> ParseDeclarations(string text)
    {
        var result = new List<(string, string, bool)>();
        var sb = new StringBuilder();
        int depth = 0;
        char quote = '\0';
        void Flush()
        {
            string decl = sb.ToString();
            sb.Clear();
            int colon = decl.IndexOf(':');
            if (colon < 0) return;
            string name = TrimValue(decl.Substring(0, colon));
            string value = TrimValue(decl.Substring(colon + 1));
            if (name.Length == 0) return;
            bool important = false;
            int bang = value.LastIndexOf('!');
            if (bang >= 0 && TrimValue(value.Substring(bang + 1)).Equals("important", StringComparison.OrdinalIgnoreCase))
            {
                important = true;
                value = TrimValue(value.Substring(0, bang));
            }
            if (value.Length == 0) return;
            result.Add((NormalizeName(name), value, important));
        }
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (quote != '\0')
            {
                sb.Append(c);
                if (c == '\\' && i + 1 < text.Length) { sb.Append(text[++i]); continue; }
                if (c == quote) quote = '\0';
                continue;
            }
            if (c == '/' && i + 1 < text.Length && text[i + 1] == '*')
            {
                int end = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = end < 0 ? text.Length : end + 1;
                continue;
            }
            switch (c)
            {
                case '"' or '\'': quote = c; sb.Append(c); break;
                case '(': depth++; sb.Append(c); break;
                case ')': if (depth > 0) depth--; sb.Append(c); break;
                case ';' when depth == 0: Flush(); break;
                default: sb.Append(c); break;
            }
        }
        Flush();
        return result;
    }
}
