// Port of d3-format/src/locale.js
using System.Text;
using System.Text.Json;

namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Returns a <see cref="D3Net.FormatLocale"/> object for the specified definition with
    /// <see cref="D3Net.FormatLocale.Format(string, FormatOptions?)"/> and
    /// <see cref="D3Net.FormatLocale.FormatPrefix(string, double)"/> methods. Every field of the definition is optional.
    /// </summary>
    public static D3Net.FormatLocale FormatLocale(FormatLocaleDefinition locale)
    {
        return new D3Net.FormatLocale(locale);
    }
}

/// <summary>
/// A d3-format locale definition (the JS object passed to <c>d3.formatLocale</c>). A null property means the field is
/// absent (JS undefined) and its default applies.
/// </summary>
public sealed class FormatLocaleDefinition
{
    /// <summary>The decimal point (e.g., "."). Default ".".</summary>
    public string? Decimal { get; set; }
    /// <summary>The group separator (e.g., ","). Grouping is off unless both this and <see cref="Grouping"/> are set.</summary>
    public string? Thousands { get; set; }
    /// <summary>The array of group sizes (e.g., [3]), cycled as needed.</summary>
    public IReadOnlyList<double>? Grouping { get; set; }
    /// <summary>The currency prefix and suffix (e.g., ["$", ""]).</summary>
    public IReadOnlyList<string>? Currency { get; set; }
    /// <summary>Optional; an array of ten strings to replace the numerals 0-9.</summary>
    public IReadOnlyList<string>? Numerals { get; set; }
    /// <summary>Optional; the percent sign (defaults to "%").</summary>
    public string? Percent { get; set; }
    /// <summary>Optional; the minus sign (defaults to "−", U+2212).</summary>
    public string? Minus { get; set; }
    /// <summary>Optional; the not-a-number value (defaults "NaN").</summary>
    public string? Nan { get; set; }

    /// <summary>
    /// Parses a locale definition from JSON, such as the files in d3-format's <c>locale/</c> folder (shipped in
    /// <c>src/D3/Format/locale/</c> and built in as <see cref="FormatLocaleDefinitions"/>). Unknown keys are ignored.
    /// Values are coerced as the JS <c>formatLocale</c> does (<c>String(x)</c> / <c>Number(x)</c>).
    /// </summary>
    public static FormatLocaleDefinition FromJson(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new ArgumentException("A locale definition must be a JSON object.");
        var d = new FormatLocaleDefinition();
        foreach (var p in root.EnumerateObject())
        {
            switch (p.Name)
            {
                case "decimal": d.Decimal = Str(p.Value); break;
                case "thousands": d.Thousands = Str(p.Value); break;
                case "grouping": d.Grouping = p.Value.EnumerateArray().Select(Num).ToArray(); break;
                case "currency": d.Currency = p.Value.EnumerateArray().Select(Str).ToArray(); break;
                case "numerals": d.Numerals = p.Value.EnumerateArray().Select(Str).ToArray(); break;
                case "percent": d.Percent = Str(p.Value); break;
                case "minus": d.Minus = Str(p.Value); break;
                case "nan": d.Nan = Str(p.Value); break;
            }
        }
        return d;
    }

    private static string Str(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => e.GetString()!,
        JsonValueKind.Number => Js.NumberToString(e.GetDouble()),
        JsonValueKind.True => "true",
        JsonValueKind.False => "false",
        JsonValueKind.Null => "null",
        _ => e.GetRawText(),
    };

    private static double Num(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Number => e.GetDouble(),
        JsonValueKind.String => Js.ToNumber(e.GetString()),
        JsonValueKind.True => 1,
        JsonValueKind.False => 0,
        JsonValueKind.Null => 0,
        _ => double.NaN,
    };
}

/// <summary>
/// Options of <see cref="FormatLocale.Format(string, FormatOptions?)"/> (the undocumented second argument of the JS
/// <c>locale.format(specifier, options)</c>, used by <c>formatPrefix</c>): a fixed prefix and suffix.
/// </summary>
public sealed class FormatOptions
{
    /// <summary>A string prepended to the value's prefix (null = absent).</summary>
    public string? Prefix { get; set; }
    /// <summary>A string appended to the value's suffix (null = absent).</summary>
    public string? Suffix { get; set; }
}

/// <summary>
/// A number format function (the function returned by <c>d3.format</c>, <c>locale.format</c> and
/// <c>locale.formatPrefix</c>). C# objects cannot be called, so the call is <see cref="Invoke(double)"/>.
/// Like the JS function, it accepts any value: numbers directly, <c>double?</c> (null = JS undefined → NaN), and
/// <c>object?</c> (coerced like JS <c>+value</c>; null = undefined). The "c" type formats the value as a string
/// (JS <c>value + ""</c>). <see cref="ToString"/> returns the normalized specifier.
/// </summary>
public sealed class NumberFormat
{
    private readonly Func<double, string> _number;
    private readonly Func<object?, string> _value;
    private readonly Func<string> _toString;

    internal NumberFormat(Func<double, string> number, Func<object?, string> value, Func<string> toString)
    {
        _number = number;
        _value = value;
        _toString = toString;
    }

    /// <summary>Formats the number.</summary>
    public string Invoke(double value) => _number(value);

    /// <summary>Formats the number; null stands for JS undefined (formatted as NaN, or "undefined" for type "c").</summary>
    public string Invoke(double? value) => value is { } v ? _number(v) : _value(null);

    /// <summary>
    /// Formats any JS-like value: it is coerced with JS <c>+value</c> semantics (strings are parsed, booleans are 0/1,
    /// dates are epoch milliseconds; null stands for JS undefined → NaN). For the "c" type the value is converted to a
    /// string instead (JS <c>value + ""</c>; null → "undefined").
    /// </summary>
    public string Invoke(object? value) => _value(value);

    /// <summary>Returns the normalized specifier of this format (JS <c>format.toString()</c>).</summary>
    public override string ToString() => _toString();

    /// <summary>The format as a <c>Func&lt;double, string&gt;</c>.</summary>
    public static implicit operator Func<double, string>(NumberFormat format) => format._number;

    /// <summary>The format as a <c>Func&lt;double?, string&gt;</c>.</summary>
    public static implicit operator Func<double?, string>(NumberFormat format) => format.Invoke;

    /// <summary>The format as a <c>Func&lt;object?, string&gt;</c>.</summary>
    public static implicit operator Func<object?, string>(NumberFormat format) => format._value;
}

/// <summary>A d3-format locale: the object returned by <c>d3.formatLocale(definition)</c>.</summary>
public sealed class FormatLocale
{
    private static readonly string[] Prefixes =
        ["y", "z", "a", "f", "p", "n", ((char)0xB5).ToString(), "m", "", "k", "M", "G", "T", "P", "E", "Z", "Y"];

    private readonly Func<string, double, string> group;
    private readonly string currencyPrefix;
    private readonly string currencySuffix;
    private readonly string @decimal;
    private readonly Func<string, string> numerals;
    private readonly string percent;
    private readonly string minus;
    private readonly string nan;

    /// <summary>Creates a locale from the specified definition (JS <c>formatLocale(locale)</c>).</summary>
    public FormatLocale(FormatLocaleDefinition locale)
    {
        ArgumentNullException.ThrowIfNull(locale);
        group = locale.Grouping is null || locale.Thousands is null ? FormatIdentity.Invoke : FormatGroup.Create(locale.Grouping.ToArray(), locale.Thousands);
        currencyPrefix = locale.Currency is null ? "" : Item(locale.Currency, 0);
        currencySuffix = locale.Currency is null ? "" : Item(locale.Currency, 1);
        @decimal = locale.Decimal ?? ".";
        numerals = locale.Numerals is null ? FormatIdentity.Invoke : FormatNumerals.Create(locale.Numerals.ToArray());
        percent = locale.Percent ?? "%";
        minus = locale.Minus ?? ((char)0x2212).ToString();
        nan = locale.Nan ?? "NaN";
    }

    // JS `array[i] + ""`, where a missing element is undefined → "undefined".
    private static string Item(IReadOnlyList<string> list, int i) => i < list.Count ? list[i] ?? "null" : "undefined";

    /// <summary>
    /// Returns a new format function for the given string specifier. The returned function takes a number as the only
    /// argument, and returns a string representing the formatted number. Throws an <see cref="ArgumentException"/>
    /// ("invalid format: …") for an invalid specifier.
    /// </summary>
    public NumberFormat Format(string specifier, FormatOptions? options = null) =>
        NewFormat(FormatSpecifierParser.Parse(specifier), options);

    /// <summary>
    /// Returns a new format function for the given specifier object; as in JS, the object is converted to its string
    /// form (<see cref="D3Net.FormatSpecifier.ToString"/>) and parsed again.
    /// </summary>
    public NumberFormat Format(FormatSpecifier specifier, FormatOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(specifier);
        return NewFormat(FormatSpecifierParser.Parse(specifier.ToString()), options);
    }

    private NumberFormat NewFormat(FormatSpecifier specifier, FormatOptions? options)
    {
        string fill = specifier.Fill,
            align = specifier.Align,
            sign = specifier.Sign,
            symbol = specifier.Symbol;
        bool zero = specifier.Zero;
        double? width = specifier.Width;
        bool comma = specifier.Comma;
        double? precision = specifier.Precision;
        bool trim = specifier.Trim;
        string type = specifier.Type;

        // The "n" type is an alias for ",g".
        if (type == "n") { comma = true; type = "g"; }

        // The "" type, and any invalid type, is an alias for ".12~g".
        else if (FormatTypes.Get(type) is null) { precision ??= 12; trim = true; type = "g"; }

        // If zero fill is specified, padding goes after sign and before digits.
        if (zero || (fill == "0" && align == "=")) { zero = true; fill = "0"; align = "="; }

        // Compute the prefix and suffix.
        // For SI-prefix, the suffix is lazily computed.
        string prefix = (options is not null && options.Prefix is not null ? options.Prefix : "") + (symbol == "$" ? currencyPrefix : symbol == "#" && Test("boxX", type) ? "0" + Js.ToLowerCase(type) : ""),
            suffix = (symbol == "$" ? currencySuffix : Test("%p", type) ? percent : "") + (options is not null && options.Suffix is not null ? options.Suffix : "");

        // What format function should we use?
        // Is this an integer type?
        // Can this type generate exponential notation?
        Func<double, int, string> formatType = FormatTypes.Get(type)!;
        bool maybeSuffix = Test("defgprs%", type);

        // Set the default precision if not specified,
        // or clamp the specified precision to the supported range.
        // For significant precision, it must be in [1, 21].
        // For fixed precision, it must be in [0, 20].
        int p = precision is not { } pr ? 6
            : Test("gprs", type) ? (int)Math.Max(1, Math.Min(21, pr))
            : (int)Math.Max(0, Math.Min(20, pr));

        string FormatValue(bool isNumber, double number, object? raw)
        {
            string valuePrefix = prefix,
                valueSuffix = suffix,
                value;
            int i, n, c;

            if (type == "c")
            {
                valueSuffix = (isNumber ? Js.NumberToString(number) : raw is null ? "undefined" : Js.ToJsString(raw)) + valueSuffix;
                value = "";
            }
            else
            {
                double x = isNumber ? number : raw is null ? double.NaN : Js.ToNumber(raw);

                // Determine the sign. -0 is not less than 0, but 1 / -0 is!
                bool valueNegative = x < 0 || 1 / x < 0;

                // Perform the initial formatting.
                value = double.IsNaN(x) ? nan : formatType(Math.Abs(x), p);

                // Trim insignificant zeros.
                if (trim) value = FormatTrim.Invoke(value);

                // If a negative value rounds to zero after formatting, and no explicit positive sign is requested, hide the sign.
                if (valueNegative && Js.ToNumber(value) == 0 && sign != "+") valueNegative = false;

                // Compute the prefix and suffix.
                valuePrefix = (valueNegative ? (sign == "(" ? sign : minus) : sign == "-" || sign == "(" ? "" : sign) + valuePrefix;
                valueSuffix = (type == "s" && !double.IsNaN(Js.ToNumber(value)) && FormatPrefixAuto.PrefixExponent is { } pe ? Prefixes[8 + (int)(pe / 3)] : "") + valueSuffix + (valueNegative && sign == "(" ? ")" : "");

                // Break the formatted value into the integer “value” part that can be
                // grouped, and fractional or exponential “suffix” part that is not.
                if (maybeSuffix)
                {
                    i = -1; n = value.Length;
                    while (++i < n)
                    {
                        if ((c = value[i]) < 48 || c > 57)
                        {
                            valueSuffix = (c == 46 ? @decimal + value.Substring(i + 1) : value.Substring(i)) + valueSuffix;
                            value = value.Substring(0, i);
                            break;
                        }
                    }
                }
            }

            // If the fill character is not "0", grouping is applied before padding.
            if (comma && !zero) value = group(value, double.PositiveInfinity);

            // Compute the padding.
            double length = valuePrefix.Length + value.Length + valueSuffix.Length;
            string padding = length < width ? Repeat(fill, width.Value - length) : "";

            // If the fill character is "0", grouping is applied after padding.
            if (comma && zero) { value = group(padding + value, padding.Length != 0 ? width!.Value - valueSuffix.Length : double.PositiveInfinity); padding = ""; }

            // Reconstruct the final output based on the desired alignment.
            switch (align)
            {
                case "<": value = valuePrefix + value + valueSuffix + padding; break;
                case "=": value = valuePrefix + padding + value + valueSuffix; break;
                case "^": { int half = padding.Length >> 1; value = padding.Substring(0, half) + valuePrefix + value + valueSuffix + padding.Substring(half); break; }
                default: value = padding + valuePrefix + value + valueSuffix; break;
            }

            return numerals(value);
        }

        string text = specifier.ToString();
        return new NumberFormat(x => FormatValue(true, x, null), v => FormatValue(false, 0, v), () => text);
    }

    /// <summary>
    /// Equivalent to <see cref="Format(string, FormatOptions?)"/>, except the returned function will convert values to
    /// the units of the appropriate SI prefix for the specified numeric reference value before formatting in fixed
    /// point notation. The type of the specifier is always replaced by "f".
    /// </summary>
    public NumberFormat FormatPrefix(string specifier, double value) =>
        FormatPrefixCore(FormatSpecifierParser.Parse(specifier), value);

    /// <summary>
    /// As <see cref="FormatPrefix(string, double)"/>, for a specifier object (converted to its string form and parsed
    /// again, as in JS).
    /// </summary>
    public NumberFormat FormatPrefix(FormatSpecifier specifier, double value)
    {
        ArgumentNullException.ThrowIfNull(specifier);
        return FormatPrefixCore(FormatSpecifierParser.Parse(specifier.ToString()), value);
    }

    private NumberFormat FormatPrefixCore(FormatSpecifier specifier, double value)
    {
        double e = Js.Max(-8, Js.Min(8, Math.Floor(FormatExponent.Invoke(value) / 3))) * 3,
            k = Js.Pow(10, -e);
        specifier.Type = "f";
        double index = 8 + e / 3;
        NumberFormat f = Format(specifier, new FormatOptions { Suffix = double.IsNaN(index) ? null : Prefixes[(int)index] });
        return new NumberFormat(
            x => f.Invoke(k * x),
            v => f.Invoke(k * (v is null ? double.NaN : Js.ToNumber(v))),
            f.ToString);
    }

    // `/[chars]/.test(type)`
    private static bool Test(string chars, string type)
    {
        foreach (char c in type) if (chars.Contains(c, StringComparison.Ordinal)) return true;
        return false;
    }

    // JS `new Array(count + 1).join(s)`: throws RangeError "Invalid array length" past 2^32 - 1 elements.
    private static string Repeat(string s, double count)
    {
        if (count + 1 > 4294967295d) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        int n = (int)count;
        if (n <= 0 || s.Length == 0) return "";
        var sb = new StringBuilder(s.Length * n);
        for (int i = 0; i < n; i++) sb.Append(s);
        return sb.ToString();
    }
}
