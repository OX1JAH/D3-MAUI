// Port of d3-dsv/test/table.js, plus the helpers that stand in for JS literals and assert.deepStrictEqual.
using System.Collections;
using System.Text;
using System.Text.Json;

namespace D3Net.Tests;

/// <summary>Test helpers for d3-dsv: JS-literal builders and a JS-like deep strict equality.</summary>
public static class DsvAssert
{
    /// <summary>JS <c>table(rows, columns)</c>: sets <c>rows.columns</c> and returns rows.</summary>
    public static DsvRowList<object?> Table(IEnumerable<object?> rows, params string[] columns)
    {
        var table = new DsvRowList<object?>();
        table.AddRange(rows);
        table.Columns = columns;
        return table;
    }

    /// <summary>A JS object literal <c>{k: v, …}</c>.</summary>
    public static DsvObject O(params (string Key, object? Value)[] properties)
    {
        var o = new DsvObject();
        foreach (var (k, v) in properties) o[k] = v;
        return o;
    }

    /// <summary>JS <c>new Date(2018, 0, 1)</c> as run by d3-dsv's tests (<c>TZ=America/Los_Angeles</c>, UTC−8 in January).</summary>
    public static readonly DateTimeOffset LosAngelesMidnight20180101 = new(2018, 1, 1, 0, 0, 0, TimeSpan.FromHours(-8));

    /// <summary>
    /// JS <c>JSON.parse(text)</c> for any JSON value: objects become <see cref="DsvObject"/> (key order kept), arrays
    /// <c>List&lt;object?&gt;</c>, strings <c>string</c>, numbers <c>double</c>, booleans <c>bool</c>, null <c>null</c>.
    /// </summary>
    public static object? JsonParse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return FromJson(doc.RootElement);
    }

    private static object? FromJson(JsonElement e)
    {
        switch (e.ValueKind)
        {
            case JsonValueKind.Object:
                var o = new DsvObject();
                foreach (var p in e.EnumerateObject()) o[p.Name] = FromJson(p.Value);
                return o;
            case JsonValueKind.Array:
                var a = new List<object?>();
                foreach (var x in e.EnumerateArray()) a.Add(FromJson(x));
                return a;
            case JsonValueKind.String: return e.GetString();
            case JsonValueKind.Number: return e.GetDouble();
            case JsonValueKind.True: return true;
            case JsonValueKind.False: return false;
            default: return null;
        }
    }

    /// <summary>
    /// JS <c>assert.deepStrictEqual(actual, expected)</c> for the value shapes of d3-dsv: records compare by own
    /// keys regardless of order, lists element-wise, <see cref="DsvRowList{T}"/> also by <c>Columns</c>, numbers with
    /// Object.is semantics (NaN equals NaN, 0 differs from -0; int and double are both JS numbers), dates by time value.
    /// </summary>
    public static void DeepStrictEqual(object? expected, object? actual) =>
        Assert.Equal(Canonical(expected), Canonical(actual));

    private static string Canonical(object? value)
    {
        var sb = new StringBuilder();
        Write(sb, value);
        return sb.ToString();
    }

    private static void Write(StringBuilder sb, object? value)
    {
        switch (value)
        {
            case null: sb.Append("null"); return;
            case string s: sb.Append(JsonSerializer.Serialize(s)); return;
            case bool b: sb.Append(b ? "true" : "false"); return;
            case double or int or long or float:
                double d = Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
                sb.Append("n:").Append(Js.IsNegativeZero(d) ? "-0" : Js.NumberToString(d));
                return;
            case DateTime or DateTimeOffset: sb.Append("date:").Append(Js.NumberToString(Js.ToNumber(value))); return;
            case DsvRecord<string> r: WriteRecord(sb, r.Select(kv => new KeyValuePair<string, object?>(kv.Key, kv.Value))); return;
            case IEnumerable<KeyValuePair<string, object?>> r: WriteRecord(sb, r); return;
            case IEnumerable e:
                sb.Append('[');
                foreach (var x in e) { Write(sb, x); sb.Append(','); }
                sb.Append(']');
                if (value.GetType().IsGenericType && value.GetType().GetGenericTypeDefinition() == typeof(DsvRowList<>))
                {
                    sb.Append("columns:");
                    Write(sb, value.GetType().GetProperty("Columns")!.GetValue(value));
                }
                return;
            default: sb.Append("other:").Append(value); return;
        }
    }

    private static void WriteRecord(StringBuilder sb, IEnumerable<KeyValuePair<string, object?>> record)
    {
        sb.Append('{');
        foreach (var kv in record.OrderBy(kv => kv.Key, StringComparer.Ordinal))
        {
            sb.Append(JsonSerializer.Serialize(kv.Key)).Append(':');
            Write(sb, kv.Value);
            sb.Append(',');
        }
        sb.Append('}');
    }
}

/// <summary>A JS object <c>{toString: function() { return text; }}</c>.</summary>
public sealed class ToStringObject(string text)
{
    /// <inheritdoc/>
    public override string ToString() => text;
}
