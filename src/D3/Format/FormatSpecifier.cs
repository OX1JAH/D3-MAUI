// Port of d3-format/src/formatSpecifier.js
using System.Text.RegularExpressions;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Parses the specified specifier, returning an object with exposed fields that correspond to the format
    /// specification mini-language and a <see cref="FormatSpecifier.ToString"/> method that reconstructs the specifier.
    /// Throws an <see cref="ArgumentException"/> with message "invalid format: …" for an invalid specifier.
    /// A null specifier stands for JS undefined (it is parsed as the string "undefined", which is invalid).
    /// </summary>
    public static D3Net.FormatSpecifier FormatSpecifier(string? specifier)
    {
        return FormatSpecifierParser.Parse(specifier);
    }
}

/// <summary>The regular expression and parser behind <c>formatSpecifier</c>.</summary>
internal static class FormatSpecifierParser
{
    // [[fill]align][sign][symbol][0][width][,][.precision][~][type]
    // JS: /^(?:(.)?([<>=^]))?([+\-( ])?([$#])?(0)?(\d+)?(,)?(\.\d+)?(~)?([a-z%])?$/i
    // Translated for .NET: JS "." excludes \n, \r, U+2028 and U+2029; JS \d is [0-9]; with the i flag, [a-z] matches
    // exactly a-z and A-Z; JS "$" (no m flag) is the very end of the input (\z in .NET).
    private static readonly Regex Re = new(
        "^(?:([^\\n\\r" + (char)0x2028 + (char)0x2029 + "])?([<>=^]))?([+\\-( ])?([$#])?(0)?([0-9]+)?(,)?(\\.[0-9]+)?(~)?([a-zA-Z%])?\\z",
        RegexOptions.CultureInvariant);

    public static FormatSpecifier Parse(string? specifier)
    {
        specifier ??= "undefined";
        Match match = Re.Match(specifier);
        if (!match.Success) throw new ArgumentException("invalid format: " + specifier);
        return new FormatSpecifier(
            fill: G(match, 1),
            align: G(match, 2),
            sign: G(match, 3),
            symbol: G(match, 4),
            zero: G(match, 5) != null,
            width: G(match, 6) is { } w ? Js.ToNumber(w) : null,
            comma: G(match, 7) != null,
            precision: G(match, 8) is { } p ? Js.ToNumber(p.Substring(1)) : null,
            trim: G(match, 9) != null,
            type: G(match, 10));
    }

    private static string? G(Match m, int i) => m.Groups[i].Success ? m.Groups[i].Value : null;
}

/// <summary>
/// The fields of a JS object passed to <c>new FormatSpecifier({…})</c>. Each property is a JS value that the
/// constructor coerces exactly as JS does (<c>value + ""</c> for strings, <c>!!value</c> for booleans,
/// <c>+value</c> for numbers). A null property means the field is absent (JS undefined).
/// </summary>
public sealed class FormatSpecifierOptions
{
    /// <summary>The fill character (coerced to a string; default " ").</summary>
    public object? Fill { get; set; }
    /// <summary>The alignment: "&gt;", "&lt;", "^" or "=" (coerced to a string; default "&gt;").</summary>
    public object? Align { get; set; }
    /// <summary>The sign: "-", "+", "(" or " " (coerced to a string; default "-").</summary>
    public object? Sign { get; set; }
    /// <summary>The symbol: "$", "#" or "" (coerced to a string; default "").</summary>
    public object? Symbol { get; set; }
    /// <summary>Zero padding (coerced with JS truthiness).</summary>
    public object? Zero { get; set; }
    /// <summary>The minimum field width (coerced to a number).</summary>
    public object? Width { get; set; }
    /// <summary>Whether to use a group separator (coerced with JS truthiness).</summary>
    public object? Comma { get; set; }
    /// <summary>The precision (coerced to a number).</summary>
    public object? Precision { get; set; }
    /// <summary>Whether to trim insignificant trailing zeros (coerced with JS truthiness).</summary>
    public object? Trim { get; set; }
    /// <summary>The format type (coerced to a string; default "").</summary>
    public object? Type { get; set; }
}

/// <summary>
/// A parsed format specifier (JS <c>FormatSpecifier</c>). All fields are mutable; <see cref="ToString"/> reflects
/// their current values, and a <see cref="FormatSpecifier"/> can be passed to <c>D3.Format</c> /
/// <c>FormatLocale.Format</c>, which (as in JS) formats it back to a string and parses that.
/// </summary>
public sealed class FormatSpecifier
{
    /// <summary>The fill character (default " ").</summary>
    public string Fill { get; set; }
    /// <summary>The alignment: "&gt;" (default), "&lt;", "^" or "=".</summary>
    public string Align { get; set; }
    /// <summary>The sign: "-" (default), "+", "(" or " ".</summary>
    public string Sign { get; set; }
    /// <summary>The symbol: "$", "#" or "" (default).</summary>
    public string Symbol { get; set; }
    /// <summary>Zero padding.</summary>
    public bool Zero { get; set; }
    /// <summary>The minimum field width; null when unspecified (JS undefined).</summary>
    public double? Width { get; set; }
    /// <summary>Whether to use a group separator.</summary>
    public bool Comma { get; set; }
    /// <summary>The precision; null when unspecified (JS undefined).</summary>
    public double? Precision { get; set; }
    /// <summary>Whether to trim insignificant trailing zeros.</summary>
    public bool Trim { get; set; }
    /// <summary>The format type (default "").</summary>
    public string Type { get; set; }

    /// <summary>JS <c>new FormatSpecifier({…})</c>: absent (null) fields get their defaults; others are coerced.</summary>
    public FormatSpecifier(FormatSpecifierOptions specifier)
    {
        ArgumentNullException.ThrowIfNull(specifier);
        Fill = specifier.Fill is null ? " " : Js.ToJsString(specifier.Fill);
        Align = specifier.Align is null ? ">" : Js.ToJsString(specifier.Align);
        Sign = specifier.Sign is null ? "-" : Js.ToJsString(specifier.Sign);
        Symbol = specifier.Symbol is null ? "" : Js.ToJsString(specifier.Symbol);
        Zero = specifier.Zero is not null && Js.Truthy(specifier.Zero);
        Width = specifier.Width is null ? null : Js.ToNumber(specifier.Width);
        Comma = specifier.Comma is not null && Js.Truthy(specifier.Comma);
        Precision = specifier.Precision is null ? null : Js.ToNumber(specifier.Precision);
        Trim = specifier.Trim is not null && Js.Truthy(specifier.Trim);
        Type = specifier.Type is null ? "" : Js.ToJsString(specifier.Type);
    }

    /// <summary>JS <c>new FormatSpecifier(otherSpecifier)</c>: copies the fields of another specifier.</summary>
    public FormatSpecifier(FormatSpecifier specifier)
    {
        ArgumentNullException.ThrowIfNull(specifier);
        Fill = specifier.Fill;
        Align = specifier.Align;
        Sign = specifier.Sign;
        Symbol = specifier.Symbol;
        Zero = specifier.Zero;
        Width = specifier.Width;
        Comma = specifier.Comma;
        Precision = specifier.Precision;
        Trim = specifier.Trim;
        Type = specifier.Type;
    }

    /// <summary>The typed form of the JS constructor used by the parser (null string fields = undefined).</summary>
    internal FormatSpecifier(string? fill, string? align, string? sign, string? symbol, bool zero, double? width,
        bool comma, double? precision, bool trim, string? type)
    {
        Fill = fill ?? " ";
        Align = align ?? ">";
        Sign = sign ?? "-";
        Symbol = symbol ?? "";
        Zero = zero;
        Width = width;
        Comma = comma;
        Precision = precision;
        Trim = trim;
        Type = type ?? "";
    }

    /// <summary>Returns the specifier string these fields describe, e.g. " &gt;-d".</summary>
    public override string ToString()
    {
        return Fill
            + Align
            + Sign
            + Symbol
            + (Zero ? "0" : "")
            + (Width is not { } width ? "" : Js.NumberToString(Math.Max(1, Js.ToInt32(width))))
            + (Comma ? "," : "")
            + (Precision is not { } precision ? "" : "." + Js.NumberToString(Math.Max(0, Js.ToInt32(precision))))
            + (Trim ? "~" : "")
            + Type;
    }
}
