// Port of d3-dsv/src/autoType.js
namespace D3Net;

/// <summary>Internal implementation of d3-dsv/src/autoType.js.</summary>
internal static class DsvAutoType
{
    // The body of the for…in loop: the inferred value of one field, or `continue` (keep) → returns false.
    internal static bool Infer(string raw, out object? result)
    {
        string value = Js.Trim(raw);
        double number;
        if (value.Length == 0) result = null;
        else if (value == "true") result = true;
        else if (value == "false") result = false;
        else if (value == "NaN") result = double.NaN;
        else if (!double.IsNaN(number = Js.ToNumber(value))) result = number;
        else if (DsvDate.AutoTypeDate.IsMatch(value))
        {
            // JS: if (fixtz && !!m[4] && !m[7]) value = value.replace(/-/g, "/").replace(/T/, " ");
            // fixtz works around engines that parse "2019-01-01T00:00" as UTC (old Safari). V8, whose Date parsing
            // DsvDate.ParseIso reproduces, parses it as local time, so fixtz is always false here.
            // JS: value = new Date(value). A JS Date that is invalid or outside the DateTime range cannot be
            // represented as a DateTime: the field is then left unchanged (see the d3-dsv port report).
            // The Date is built with Core's JsDate (local forms in JsDate.LocalTimeZone) and returned as a Utc DateTime.
            DateTime? date = new JsDate(DsvDate.ParseIso(value)).ToDateTimeOrNull();
            if (date == null)
            {
                result = raw;
                return false;
            }
            result = date.Value;
        }
        else
        {
            result = raw;
            return false;
        }
        return true;
    }

    internal static string AsString(object? value) =>
        value as string ?? throw new InvalidCastException("autoType: object[key].trim is not a function (value is not a string)");
}

public static partial class D3
{
    /// <summary>
    /// Given a parsed row, infers the types of its values and returns a new <see cref="DsvObject"/> with the same
    /// keys and inferred values (in JS, <c>autoType</c> mutates the object in place; a <see cref="DsvRow"/> holds
    /// only strings, so the typed copy is returned instead). Use it as a row conversion function:
    /// <c>D3.CsvParse(text, D3.AutoType)</c>.
    /// </summary>
    /// <remarks>
    /// Each value is trimmed (JS whitespace), then: empty → null; exactly <c>"true"</c> → true; exactly
    /// <c>"false"</c> → false; exactly <c>"NaN"</c> → <see cref="double.NaN"/>; a JS number (<c>+value</c> not NaN)
    /// → double; an ISO 8601 date matching <c>[±YY]YYYY[-MM[-DD]][THH:MM[:SS[.MMM]][Z|±HH:MM]]</c> → a UTC
    /// <see cref="DateTime"/> (date-only forms are UTC, date-times without an offset are local time); otherwise the
    /// original (untrimmed) string is kept.
    /// </remarks>
    public static DsvObject AutoType(DsvRow row)
    {
        var @object = new DsvObject();
        foreach (var (key, value) in row)
        {
            DsvAutoType.Infer(value, out var result);
            @object[key] = result;
        }
        return @object;
    }

    /// <summary>
    /// Infers the types of the values of <paramref name="object"/> in place (see <see cref="AutoType(DsvRow)"/>) and
    /// returns it. Every value must be a string.
    /// </summary>
    public static DsvObject AutoType(DsvObject @object)
    {
        AutoType((IDictionary<string, object?>)@object);
        return @object;
    }

    /// <summary>
    /// Infers the types of the values of <paramref name="object"/> in place (see <see cref="AutoType(DsvRow)"/>) and
    /// returns it. Every value must be a string.
    /// </summary>
    public static IDictionary<string, object?> AutoType(IDictionary<string, object?> @object)
    {
        foreach (var key in @object.Keys.ToList())
        {
            if (DsvAutoType.Infer(DsvAutoType.AsString(@object[key]), out var value)) @object[key] = value;
        }
        return @object;
    }

    /// <summary>
    /// Infers the types of the elements of <paramref name="array"/> in place (see <see cref="AutoType(DsvRow)"/>) and
    /// returns it. Every element must be a string.
    /// </summary>
    public static IList<object?> AutoType(IList<object?> array)
    {
        for (int key = 0; key < array.Count; key++)
        {
            if (DsvAutoType.Infer(DsvAutoType.AsString(array[key]), out var value)) array[key] = value;
        }
        return array;
    }
}
