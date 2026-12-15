// Port of d3-scale-chromatic/src/colors.js
namespace D3Net;

internal static class ScaleChromaticColors
{
    // export default function(specifier) {
    //   var n = specifier.length / 6 | 0, colors = new Array(n), i = 0;
    //   while (i < n) colors[i] = "#" + specifier.slice(i * 6, ++i * 6);
    //   return colors;
    // }
    internal static IReadOnlyList<string> Colors(string specifier)
    {
        int n = Js.ToInt32(specifier.Length / 6.0), i = 0;
        var colors = new string[n];
        while (i < n) colors[i] = "#" + Js.Slice(specifier, i * 6, ++i * 6);
        return System.Array.AsReadOnly(colors);
    }

    // The idiom shared by every ColorBrewer file (not a separate JS function):
    //   export var scheme = new Array(holes).concat(specifier0, specifier1, …).map(colors);
    // Array.prototype.map skips the holes, so entries 0 … holes − 1 stay holes (undefined in JS, null here) and
    // entry k is the k-color scheme.
    internal static IReadOnlyList<IReadOnlyList<string>?> Scheme(int holes, params string[] specifiers)
    {
        var scheme = new IReadOnlyList<string>?[holes + specifiers.Length];
        for (var i = 0; i < specifiers.Length; ++i) scheme[holes + i] = Colors(specifiers[i]);
        return System.Array.AsReadOnly(scheme);
    }
}
