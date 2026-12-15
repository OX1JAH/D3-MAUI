// Port of d3-format/src/formatTypes.js
namespace D3Net;

/// <summary>The table of format types: each takes the absolute value x and the clamped precision p.</summary>
internal static class FormatTypes
{
    private static readonly Dictionary<string, Func<double, int, string>> Table = new(StringComparer.Ordinal)
    {
        ["%"] = (x, p) => Js.ToFixed(x * 100, p),
        ["b"] = (x, _) => Js.ToStringRadix(Js.Round(x), 2),
        ["c"] = (x, _) => Js.NumberToString(x),
        ["d"] = (x, _) => FormatDecimal.Invoke(x),
        ["e"] = (x, p) => Js.ToExponential(x, p),
        ["f"] = (x, p) => Js.ToFixed(x, p),
        ["g"] = (x, p) => Js.ToPrecision(x, p),
        ["o"] = (x, _) => Js.ToStringRadix(Js.Round(x), 8),
        ["p"] = (x, p) => FormatRounded.Invoke(x * 100, p),
        ["r"] = FormatRounded.Invoke,
        ["s"] = FormatPrefixAuto.Invoke,
        ["X"] = (x, _) => Js.ToUpperCase(Js.ToStringRadix(Js.Round(x), 16)),
        ["x"] = (x, _) => Js.ToStringRadix(Js.Round(x), 16),
    };

    /// <summary><c>formatTypes[type]</c>; null when the type is not in the table (JS undefined).</summary>
    public static Func<double, int, string>? Get(string type) =>
        Table.TryGetValue(type, out var f) ? f : null;
}
