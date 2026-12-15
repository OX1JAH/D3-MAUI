// Port of d3-interpolate/test/asserts.js (+ a node:assert deepStrictEqual equivalent for interpolator results)
using System.Collections;
using System.Collections.Generic;

namespace D3Net.Tests;

/// <summary>The d3-interpolate test assertions.</summary>
public static class InterpolateAsserts
{
    /// <summary>assertInDelta(actual, expected, delta = 1e-6) for numbers.</summary>
    public static void AssertInDelta(double actual, double expected, double delta = 1e-6)
    {
        Assert.True(InDeltaNumber(actual, expected, delta),
            $"{Js.NumberToString(actual)} should be within {Js.NumberToString(delta)} of {Js.NumberToString(expected)}");
    }

    /// <summary>assertInDelta(actual, expected, delta = 1e-6) for arrays of numbers.</summary>
    public static void AssertInDelta(IReadOnlyList<double> actual, IReadOnlyList<double> expected, double delta = 1e-6)
    {
        Assert.True(InDeltaArray(actual, expected, delta),
            $"[{Js.Join(actual)}] should be within {Js.NumberToString(delta)} of [{Js.Join(expected)}]");
    }

    private static bool InDeltaArray(IReadOnlyList<double> actual, IReadOnlyList<double> expected, double delta)
    {
        int n = expected.Count, i = -1;
        if (actual.Count != n) return false;
        while (++i < n) if (!InDeltaNumber(actual[i], expected[i], delta)) return false;
        return true;
    }

    private static bool InDeltaNumber(double actual, double expected, double delta) =>
        actual >= expected - delta && actual <= expected + delta;

    /// <summary>
    /// node:assert deepStrictEqual for interpolator results: numbers compare with Object.is (NaN equals NaN, 0 and
    /// -0 differ), typed arrays must have the same element type, lists compare element-wise, dictionaries by key set
    /// and values, everything else with Equals.
    /// </summary>
    public static void DeepStrictEqual(object? expected, object? actual)
    {
        var path = new List<string>();
        Assert.True(Equal(expected, actual, path), $"deepStrictEqual failed at {string.Join("", path)}: expected {Show(expected)}, got {Show(actual)}");
    }

    private static bool IsNumber(object? x) => x is double or float or int or uint or short or ushort or sbyte or byte or long;

    private static bool IsTypedArray(object? x) => x is double[] or float[] or int[] or uint[] or short[] or ushort[] or sbyte[] or byte[];

    private static bool Equal(object? e, object? a, List<string> path)
    {
        if (e is null || a is null) return e is null && a is null;
        if (IsNumber(e) && IsNumber(a)) return Js.ObjectIs(Convert.ToDouble(e), Convert.ToDouble(a));
        if (e is string es) return a is string s && es == s;
        if (IsTypedArray(e) || IsTypedArray(a))
        {
            if (e.GetType() != a.GetType()) { path.Add(" (array type)"); return false; }
        }
        if (e is IDictionary<string, object?> ed)
        {
            if (a is not IDictionary<string, object?> ad) return false;
            if (ed.Count != ad.Count || ed.Keys.Any(k => !ad.ContainsKey(k))) { path.Add(" (keys)"); return false; }
            foreach (var k in ed.Keys)
            {
                path.Add("." + k);
                if (!Equal(ed[k], ad[k], path)) return false;
                path.RemoveAt(path.Count - 1);
            }
            return true;
        }
        if (e is IList el)
        {
            if (a is not IList al || al.Count != el.Count) { path.Add(" (length)"); return false; }
            for (var i = 0; i < el.Count; ++i)
            {
                path.Add($"[{i}]");
                if (!Equal(el[i], al[i], path)) return false;
                path.RemoveAt(path.Count - 1);
            }
            return true;
        }
        return Equals(e, a);
    }

    private static string Show(object? x) => x switch
    {
        null => "null",
        string s => "\"" + s + "\"",
        IDictionary<string, object?> d => "{" + string.Join(", ", d.Select(kv => kv.Key + ": " + Show(kv.Value))) + "}",
        IList l => x.GetType().Name + "[" + string.Join(", ", l.Cast<object?>().Select(Show)) + "]",
        double d => Js.NumberToString(d),
        _ => x.ToString() ?? "",
    };
}

/// <summary>An object with a JS <c>valueOf</c> (e.g. <c>{valueOf: () =&gt; 3}</c>, <c>new Number(2)</c>, <c>new String("2")</c>).</summary>
public sealed class InterpolateValueOfObject(object? value) : IValueOf
{
    public object? ValueOf() => value;
}

/// <summary>An object with a JS <c>toString</c> (e.g. <c>{toString: () =&gt; "2px"}</c>).</summary>
public sealed class InterpolateToStringObject(string value)
{
    public override string ToString() => value;
}

/// <summary>
/// A JS-like object for the value-test cases built with <c>Object.assign(Object.create(proto), properties)</c>: the
/// own properties followed by the prototype's (enumerable) properties, as <c>for…in</c> sees them. A "valueOf" or
/// "toString" property holding a <c>Func&lt;InterpolateJsObject, object?&gt;</c> is used for coercion, as in JS.
/// </summary>
public sealed class InterpolateJsObject : Dictionary<string, object?>, IValueOf
{
    public object? ValueOf() =>
        TryGetValue("valueOf", out var f) && f is Func<InterpolateJsObject, object?> fn ? fn(this) : this;

    public override string ToString() =>
        TryGetValue("toString", out var f) && f is Func<InterpolateJsObject, object?> fn ? (string)fn(this)! : "[object Object]";
}
