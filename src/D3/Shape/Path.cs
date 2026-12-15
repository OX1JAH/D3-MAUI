// Port of d3-shape/src/path.js
namespace D3Net;

/// <summary>
/// Internal helpers of d3-shape/src/path.js (<c>withPath</c>). In JS, <c>withPath(shape)</c> adds a
/// <c>shape.digits([digits])</c> method (default 3) and returns <c>() =&gt; new Path(digits)</c>; in C# each generator
/// keeps a <c>double? _digits</c> field (default 3), exposes <c>Digits()</c>/<c>Digits(value)</c>, validates with
/// <see cref="Digits"/> and creates its buffer with <see cref="NewPath"/>.
/// </summary>
internal static class ShapePath
{
    /// <summary>The default number of fractional digits (JS <c>let digits = 3</c>).</summary>
    internal const double DefaultDigits = 3;

    /// <summary>
    /// JS <c>shape.digits(_)</c> setter logic: null stays null (no rounding); otherwise
    /// <c>Math.floor(_)</c>, throwing <c>RangeError("invalid digits: " + _)</c> if it is not ≥ 0.
    /// </summary>
    internal static double? Digits(double? _)
    {
        if (_ is not double v) return null;
        double d = Math.Floor(v);
        if (!(d >= 0)) throw new ArgumentOutOfRangeException(null, $"invalid digits: {Js.NumberToString(v)}");
        return d;
    }

    /// <summary>JS <c>() =&gt; new Path(digits)</c>.</summary>
    internal static D3Net.Path NewPath(double? digits) => new(digits);

    /// <summary>JS <c>buffer + "" || null</c>.</summary>
    internal static string? Result(D3Net.Path buffer)
    {
        string s = buffer.ToString();
        return s.Length == 0 ? null : s;
    }
}
