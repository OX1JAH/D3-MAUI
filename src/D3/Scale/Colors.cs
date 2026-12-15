// Port of d3-scale/src/colors.js
using System.Text.RegularExpressions;

namespace D3Net;

internal static partial class ScaleColors
{
    // export default function colors(s) {
    //   return s.match(/.{6}/g).map(function(x) {
    //     return "#" + x;
    //   });
    // }
    // (Not exported by d3-scale's index.js; kept for completeness. JS "." excludes line terminators.)
    public static string[] Colors(string s)
    {
        var matches = SixChars().Matches(s);
        if (matches.Count == 0) throw new InvalidOperationException("Cannot read properties of null (reading 'map')");
        return matches.Select(m => "#" + m.Value).ToArray();
    }

    [GeneratedRegex("[^\\n\\r\\u2028\\u2029]{6}")]
    private static partial Regex SixChars();
}
