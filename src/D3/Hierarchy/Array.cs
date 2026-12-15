// Port of d3-hierarchy/src/array.js
using System.Collections;
using System.Text.Json.Nodes;

namespace D3Net;

/// <summary>d3-hierarchy's <c>array(x)</c> and <c>shuffle(array, random)</c>, plus the JS iteration helpers they rely on.</summary>
internal static class HierarchyArray
{
    // export default function(x) {
    //   return typeof x === "object" && "length" in x ? x : Array.from(x);
    // }
    public static IReadOnlyList<T> Array<T>(IEnumerable<T> x) => x as IReadOnlyList<T> ?? x.ToList();

    // export function shuffle(array, random) { ... }
    public static List<T> Shuffle<T>(List<T> array, Func<double> random)
    {
        int m = array.Count, i;
        T t;

        while (m != 0)
        {
            i = Js.ToInt32(random() * m--);
            t = array[m];
            array[m] = array[i];
            array[i] = t;
        }

        return array;
    }

    /// <summary>
    /// JS <c>Array.from(x)</c> for an untyped value: an iterable gives its elements (a Map gives <c>[key, value]</c>
    /// entries as <c>object?[]</c>, a string its characters); a non-iterable value (a number, a plain object
    /// represented as <see cref="IDictionary{TKey, TValue}"/>/<see cref="JsonObject"/>) gives an empty array.
    /// </summary>
    public static List<object?> From(object? x)
    {
        var result = new List<object?>();
        switch (x)
        {
            case null:
                return result; // JS would throw; callers test truthiness first
            case string s:
                for (var i = 0; i < s.Length; ++i)
                {
                    // Array.from iterates code points
                    if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) { result.Add(s.Substring(i, 2)); ++i; }
                    else result.Add(s[i].ToString());
                }
                return result;
            case JsonObject:
            case IDictionary<string, object?>:
            case IReadOnlyDictionary<string, object?>:
                return result; // a plain JS object is not iterable: Array.from({}) is []
            case JsonValue jv when jv.TryGetValue(out string? js):
                return From(js);
            case IEnumerable e:
                foreach (var v in e) result.Add(Entry(v));
                return result;
            default:
                return result; // Array.from(42) is []
        }
    }

    /// <summary>A boxed <see cref="KeyValuePair{TKey, TValue}"/> (a Map entry) becomes a JS <c>[key, value]</c> array.</summary>
    private static object? Entry(object? v)
    {
        if (v is null) return null;
        var type = v.GetType();
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>))
            return new object?[] { type.GetProperty("Key")!.GetValue(v), type.GetProperty("Value")!.GetValue(v) };
        return v;
    }

    /// <summary>JS <c>x instanceof Map</c>: an <see cref="InternMap{TKey, TValue}"/> (the port's Map for D3 data).</summary>
    public static bool IsMap(object? x)
    {
        for (var type = x?.GetType(); type != null; type = type.BaseType)
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(InternMap<,>)) return true;
        return false;
    }

    /// <summary>
    /// JS property read <c>d[name]</c> on a plain object: <see cref="IDictionary{TKey, TValue}"/> /
    /// <see cref="IReadOnlyDictionary{TKey, TValue}"/> with string keys (e.g. a d3-dsv row), or a <see cref="JsonObject"/>
    /// (a JSON value is unwrapped to its .NET value). Anything else has no such property: null (undefined).
    /// </summary>
    public static object? Get(object? d, string name)
    {
        switch (d)
        {
            case null:
                throw new NullReferenceException($"Cannot read properties of null (reading '{name}')");
            case JsonObject o:
                return Unwrap(o[name]);
            case IDictionary<string, object?> od:
                return od.TryGetValue(name, out var v) ? v : null;
            case IReadOnlyDictionary<string, object?> ord:
                return ord.TryGetValue(name, out var v2) ? v2 : null;
            case IReadOnlyDictionary<string, string> sd:
                return sd.TryGetValue(name, out var s) ? s : null;
            default:
                return null;
        }
    }

    private static object? Unwrap(JsonNode? n) => n switch
    {
        null => null,
        JsonValue v when v.TryGetValue(out double dv) => dv,
        JsonValue v when v.TryGetValue(out string? sv) => sv,
        JsonValue v when v.TryGetValue(out bool bv) => bv,
        _ => n,
    };
}
