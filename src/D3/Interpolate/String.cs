// Port of d3-interpolate/src/string.js
using System.Text.RegularExpressions;

namespace D3Net;

internal static class InterpolateStringHelpers
{
    // var reA = /[-+]?(?:\d+\.?\d*|\.?\d+)(?:[eE][-+]?\d+)?/g, reB = new RegExp(reA.source, "g");
    // (\d is spelled [0-9]: JS \d is ASCII-only, .NET's is Unicode-wide.)
    private static readonly Regex reA = new(@"[-+]?(?:[0-9]+\.?[0-9]*|\.?[0-9]+)(?:[eE][-+]?[0-9]+)?", RegexOptions.CultureInvariant);
    private static readonly Regex reB = reA;

    private static Func<double, string> Zero(string b)
    {
        return _ => b;
    }

    private static Func<double, string> One(Func<double, double> b)
    {
        return t => Js.NumberToString(b(t));
    }

    public static Func<double, string> String(string a, string b)
    {
        int bi = 0, // scan index for next number in b
            aLastIndex = 0, bLastIndex = 0, // reA.lastIndex, reB.lastIndex
            i = -1; // index in s
        Match am, bm; // current match in a, b
        var s = new List<string?>(); // string constants and placeholders
        var q = new List<(int i, Func<double, double> x)>(); // number interpolators

        bool Truthy(int k) => k >= 0 && !string.IsNullOrEmpty(s[k]);

        void Put(string str)
        {
            if (Truthy(i)) s[i] += str; // coalesce with previous string
            else { ++i; s.Add(str); }
        }

        // Interpolate pairs of numbers in a & b.
        while ((am = reA.Match(a, aLastIndex)).Success
            && (bm = reB.Match(b, bLastIndex)).Success)
        {
            aLastIndex = am.Index + am.Length;
            bLastIndex = bm.Index + bm.Length;
            int bs;
            if ((bs = bm.Index) > bi) // a string precedes the next number in b
            {
                Put(b.Substring(bi, bs - bi));
            }
            string amv = am.Value, bmv = bm.Value;
            if (amv == bmv) // numbers in a & b match
            {
                Put(bmv);
            }
            else // interpolate non-matching numbers
            {
                ++i; s.Add(null);
                q.Add((i, InterpolateNumberHelpers.Number(Js.ToNumber(amv), Js.ToNumber(bmv))));
            }
            bi = bLastIndex;
        }

        // Add remains of b.
        if (bi < b.Length)
        {
            Put(b.Substring(bi));
        }

        // Special optimization for only a single match.
        // Otherwise, interpolate each of the numbers and rejoin the string.
        if (s.Count < 2) return q.Count > 0 ? One(q[0].x) : Zero(b);
        var parts = s.ToArray();
        var qa = q.ToArray();
        return t =>
        {
            // JS writes the numbers into the shared s and joins it; a per-call copy gives the same strings and keeps
            // the interpolator safe to call from several threads.
            var o = (string?[])parts.Clone();
            foreach (var (k, x) in qa) o[k] = Js.NumberToString(x(t));
            return string.Concat(o);
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two strings a and b: numbers embedded in a and b (matched by
    /// <c>/[-+]?(?:\d+\.?\d*|\.?\d+)(?:[eE][-+]?\d+)?/</c>) are paired in order and interpolated; for each such number
    /// in b without a pair in a, and for all other parts, b's text is used. Interpolated numbers are written with JS
    /// <c>String(number)</c>. A null a or b is JS undefined (the string "undefined").
    /// (JS <c>d3.interpolateString(a, b)</c>.)
    /// </summary>
    public static Func<double, string> InterpolateString(string? a, string? b) =>
        InterpolateStringHelpers.String(a ?? "undefined", b ?? "undefined");

    /// <summary>
    /// JS <c>d3.interpolateString(a, b)</c> with runtime-typed ends coerced to strings like JS <c>x + ""</c>
    /// (numbers with JS formatting, <see cref="IValueOf"/> through its value, other objects through
    /// <c>ToString()</c>).
    /// </summary>
    public static Func<double, string> InterpolateString(object? a, object? b) =>
        InterpolateStringHelpers.String(InterpolateValue.ToStr(a), InterpolateValue.ToStr(b));
}
