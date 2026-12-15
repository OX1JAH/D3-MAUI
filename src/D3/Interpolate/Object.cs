// Port of d3-interpolate/src/object.js
using System.Collections;

namespace D3Net;

internal static class InterpolateObjectHelpers
{
    // export default function(a, b) {
    //   var i = {}, c = {}, k;
    //   if (a === null || typeof a !== "object") a = {};
    //   if (b === null || typeof b !== "object") b = {};
    //   for (k in b) {
    //     if (k in a) i[k] = value(a[k], b[k]);
    //     else c[k] = b[k];
    //   }
    //   return function(t) { for (k in i) c[k] = i[k](t); return c; };
    // }
    public static Func<double, Dictionary<string, object?>> Object(object? a, object? b)
    {
        var av = JsObjectView.Of(a);
        var bv = JsObjectView.Of(b);
        var i = new List<(string k, Func<double, object?> f)>();
        var constants = new List<(string k, object? v)>();

        foreach (var k in bv.Keys)
        {
            if (av.Has(k)) i.Add((k, InterpolateValue.Value(av.Get(k), bv.Get(k))));
            else constants.Add((k, bv.Get(k)));
        }

        // c's JS property order: array-index keys ascending, then the other keys in insertion order (the constants,
        // inserted now, then the interpolated keys, inserted by the first call). Nothing can see c before the first
        // call, so the interpolated keys are inserted (with a placeholder) up front.
        var c = new Dictionary<string, object?>();
        var constantValues = constants.ToDictionary(e => e.k, e => e.v);
        foreach (var k in JsObjectView.Order(constants.Select(e => e.k).Concat(i.Select(e => e.k))))
            c[k] = constantValues.TryGetValue(k, out var v) ? v : null;

        return t =>
        {
            foreach (var (k, f) in i) c[k] = f(t);
            return c;
        };
    }
}

/// <summary>
/// The JS object view used by object.js (<c>for (k in o)</c>, <c>k in o</c>, <c>o[k]</c>) over C# values:
/// <c>IDictionary&lt;string, object?&gt;</c> (e.g. <c>Dictionary</c>, <c>ExpandoObject</c>) and non-generic
/// <see cref="IDictionary"/> are property bags; an <see cref="IList"/> has its indices (and <c>length</c> for
/// <c>in</c>); anything else that JS would call an object (dates, colors, arbitrary classes) has no enumerable
/// properties; primitives, strings, delegates (JS functions) and null are not objects and become <c>{}</c>.
/// Keys are enumerated in JS order: array-index keys ascending first, then the others in enumeration order.
/// </summary>
internal sealed class JsObjectView
{
    private readonly Func<string, bool> has;
    private readonly Func<string, object?> get;

    private JsObjectView(IEnumerable<string> keys, Func<string, bool> has, Func<string, object?> get)
    {
        Keys = Order(keys).ToList();
        this.has = has;
        this.get = get;
    }

    public List<string> Keys { get; }

    public bool Has(string k) => has(k);

    public object? Get(string k) => get(k);

    private static readonly JsObjectView Empty = new([], _ => false, _ => null);

    public static JsObjectView Of(object? o)
    {
        switch (o)
        {
            case IDictionary<string, object?> d:
                return new JsObjectView(d.Keys, d.ContainsKey, k => d.TryGetValue(k, out var v) ? v : null);
            case IDictionary d:
                {
                    var map = new Dictionary<string, object?>();
                    foreach (DictionaryEntry e in d) map[InterpolateValue.ToStr(e.Key)] = e.Value;
                    return new JsObjectView(map.Keys, map.ContainsKey, k => map.TryGetValue(k, out var v) ? v : null);
                }
            case IList l:
                return new JsObjectView(Enumerable.Range(0, l.Count).Select(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture)),
                    k => k == "length" || IndexOf(k) is { } i && i < l.Count,
                    k => k == "length" ? (double)l.Count : IndexOf(k) is { } i && i < l.Count ? l[(int)i] : null);
            default:
                return Empty;
        }
    }

    /// <summary>ECMAScript CanonicalNumericIndex for array indices: "0" … "4294967294" without leading zeros.</summary>
    private static uint? IndexOf(string k)
    {
        if (k.Length == 0 || k.Length > 10) return null;
        if (k.Length > 1 && k[0] == '0') return null;
        ulong v = 0;
        foreach (var ch in k)
        {
            if (ch < '0' || ch > '9') return null;
            v = v * 10 + (ulong)(ch - '0');
        }
        return v < 4294967295UL ? (uint)v : null;
    }

    /// <summary>JS OrdinaryOwnPropertyKeys order: array-index keys ascending, then the rest in the given order.</summary>
    public static IEnumerable<string> Order(IEnumerable<string> keys)
    {
        var list = keys.ToList();
        var indices = list.Where(k => IndexOf(k) is not null).OrderBy(k => IndexOf(k)!.Value);
        return indices.Concat(list.Where(k => IndexOf(k) is null));
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two objects a and b (JS <c>d3.interpolateObject(a, b)</c>). Objects are
    /// <c>IDictionary&lt;string, object?&gt;</c> (or non-generic <see cref="System.Collections.IDictionary"/>);
    /// anything that is not a JS object (null, numbers, strings, …) is treated as <c>{}</c>. For each property of b:
    /// if a has it, the value is interpolated with <see cref="Interpolate(object?, object?)"/>; otherwise b's value is
    /// used as a constant. Properties of a that are not in b are ignored. As in JS, the <b>same</b> result dictionary
    /// is returned on every call; its keys are in JS property order (array-index keys first).
    /// </summary>
    public static Func<double, Dictionary<string, object?>> InterpolateObject(object? a, object? b) =>
        InterpolateObjectHelpers.Object(a, b);

    /// <summary>
    /// Typed <see cref="InterpolateObject(object?, object?)"/> for dictionaries (a null dictionary is <c>{}</c>).
    /// </summary>
    public static Func<double, Dictionary<string, object?>> InterpolateObject(IDictionary<string, object?>? a, IDictionary<string, object?>? b) =>
        InterpolateObjectHelpers.Object(a, b);
}
