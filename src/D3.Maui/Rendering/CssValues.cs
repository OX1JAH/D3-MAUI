using System.Globalization;

namespace D3Net.Maui;

/// <summary>Parsing helpers for the CSS/SVG value syntax the renderer understands.</summary>
internal static class CssValues
{
    /// <summary>Replaces every <c>var(--name[, fallback])</c> using <paramref name="lookup"/> (nested references and
    /// fallbacks allowed). Returns null when a reference has neither a value nor a fallback (invalid value).</summary>
    public static string? SubstituteVars(string value, Func<string, string?> lookup, int depth = 0)
    {
        int i = value.IndexOf("var(", StringComparison.Ordinal);
        if (i < 0) return value;
        if (depth > 16) return null;
        var sb = new System.Text.StringBuilder();
        int pos = 0;
        while (i >= 0)
        {
            sb.Append(value, pos, i - pos);
            int open = i + 4, close = MatchParen(value, i + 3);
            if (close < 0) return null;
            string inner = value.Substring(open, close - open);
            int comma = TopLevelComma(inner);
            string name = (comma < 0 ? inner : inner[..comma]).Trim();
            string? fallback = comma < 0 ? null : inner[(comma + 1)..].Trim();
            if (name.StartsWith("--", StringComparison.Ordinal)) name = name[2..];
            string? v = lookup(name);
            v ??= fallback;
            if (v is null) return null;
            v = SubstituteVars(v, lookup, depth + 1);
            if (v is null) return null;
            sb.Append(v);
            pos = close + 1;
            i = value.IndexOf("var(", pos, StringComparison.Ordinal);
        }
        sb.Append(value, pos, value.Length - pos);
        return sb.ToString();
    }

    private static int MatchParen(string s, int openIndex)
    {
        int depth = 0;
        for (int k = openIndex; k < s.Length; k++)
        {
            if (s[k] == '(') depth++;
            else if (s[k] == ')' && --depth == 0) return k;
        }
        return -1;
    }

    private static int TopLevelComma(string s)
    {
        int depth = 0;
        for (int k = 0; k < s.Length; k++)
        {
            if (s[k] == '(') depth++;
            else if (s[k] == ')') depth--;
            else if (s[k] == ',' && depth == 0) return k;
        }
        return -1;
    }

    /// <summary>
    /// Parses a length to user units (CSS px): unitless, px, pt, pc, in, cm, mm, q, em (×<paramref name="fontSize"/>),
    /// rem (×16), ex (×½ em), % (of <paramref name="percentBase"/>). Null when invalid.
    /// </summary>
    public static double? Length(string? value, double fontSize = 16, double percentBase = 0)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var s = value.AsSpan().Trim();
        int i = s.Length;
        while (i > 0 && (char.IsAsciiLetter(s[i - 1]) || s[i - 1] == '%')) i--;
        if (!double.TryParse(s[..i], NumberStyles.Float, CultureInfo.InvariantCulture, out double n)) return null;
        string unit = s[i..].ToString().ToLowerInvariant();
        return unit switch
        {
            "" or "px" => n,
            "pt" => n * 4 / 3,
            "pc" => n * 16,
            "in" => n * 96,
            "cm" => n * 96 / 2.54,
            "mm" => n * 96 / 25.4,
            "q" => n * 96 / 101.6,
            "em" => n * fontSize,
            "rem" => n * 16,
            "ex" => n * fontSize / 2,
            "%" => n * percentBase / 100,
            _ => null,
        };
    }

    /// <summary>Parses a number (no unit), or null.</summary>
    public static double? Number(string? value) =>
        double.TryParse(value?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double n) ? n : null;

    /// <summary>Parses an opacity: a number or a percentage, clamped to [0, 1].</summary>
    public static double? Opacity(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var t = value.Trim();
        double? n = t.EndsWith('%') ? Number(t[..^1]) / 100 : Number(t);
        return n is { } v && !double.IsNaN(v) ? Math.Clamp(v, 0, 1) : null;
    }

    /// <summary>Splits a comma/whitespace separated list of tokens (SVG list syntax).</summary>
    public static List<string> SplitList(string? value)
    {
        var result = new List<string>();
        if (string.IsNullOrWhiteSpace(value)) return result;
        foreach (var part in value.Split([',', ' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)) result.Add(part);
        return result;
    }

    /// <summary>Parses a list of numbers (e.g. <c>points</c>); stops at the first invalid entry.</summary>
    public static List<double> NumberList(string? value)
    {
        var result = new List<double>();
        if (string.IsNullOrWhiteSpace(value)) return result;
        int i = 0, n = value.Length;
        while (i < n)
        {
            while (i < n && (char.IsWhiteSpace(value[i]) || value[i] == ',')) i++;
            if (i >= n) break;
            int start = i;
            if (value[i] is '+' or '-') i++;
            while (i < n && (char.IsAsciiDigit(value[i]) || value[i] == '.')) i++;
            if (i < n && value[i] is 'e' or 'E')
            {
                i++;
                if (i < n && value[i] is '+' or '-') i++;
                while (i < n && char.IsAsciiDigit(value[i])) i++;
            }
            if (i == start || !double.TryParse(value.AsSpan(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) break;
            result.Add(v);
        }
        return result;
    }

    /// <summary>The id in <c>url(#id)</c> (quotes allowed), or null.</summary>
    public static string? UrlId(string? value)
    {
        if (value is null) return null;
        var t = value.Trim();
        if (!t.StartsWith("url(", StringComparison.OrdinalIgnoreCase)) return null;
        int close = t.IndexOf(')', StringComparison.Ordinal);
        if (close < 0) return null;
        var inner = t[4..close].Trim().Trim('"', '\'').Trim();
        int hash = inner.IndexOf('#', StringComparison.Ordinal);
        return hash < 0 ? null : inner[(hash + 1)..];
    }

    /// <summary>The fallback after <c>url(#id)</c> (e.g. <c>url(#g) red</c>), or null.</summary>
    public static string? UrlFallback(string value)
    {
        int close = value.IndexOf(')', StringComparison.Ordinal);
        if (close < 0 || close + 1 >= value.Length) return null;
        var rest = value[(close + 1)..].Trim();
        return rest.Length == 0 ? null : rest;
    }

    /// <summary>Splits CSS declarations (<c>a: b; c: d</c>) into name/value pairs (names lower-cased except custom
    /// properties; <c>!important</c> is dropped).</summary>
    public static List<(string Name, string Value)> Declarations(string text)
    {
        var result = new List<(string, string)>();
        int depth = 0, start = 0;
        for (int k = 0; k <= text.Length; k++)
        {
            if (k < text.Length)
            {
                char c = text[k];
                if (c == '(') depth++;
                else if (c == ')') depth--;
                if (c != ';' || depth != 0) continue;
            }
            var decl = text.AsSpan(start, k - start).Trim();
            start = k + 1;
            int colon = decl.IndexOf(':');
            if (colon <= 0) continue;
            string name = decl[..colon].Trim().ToString();
            string value = decl[(colon + 1)..].Trim().ToString();
            int imp = value.IndexOf("!important", StringComparison.OrdinalIgnoreCase);
            if (imp >= 0) value = value[..imp].Trim();
            if (!name.StartsWith("--", StringComparison.Ordinal)) name = name.ToLowerInvariant();
            if (value.Length > 0) result.Add((name, value));
        }
        return result;
    }
}
