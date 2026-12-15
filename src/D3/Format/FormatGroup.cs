// Port of d3-format/src/formatGroup.js
namespace D3Net;

/// <summary>Builds the digit-grouping function of a locale.</summary>
internal static class FormatGroup
{
    /// <summary>
    /// <c>formatGroup(grouping, thousands)</c>: returns <c>(value, width) =&gt; grouped</c>. Group sizes are JS numbers;
    /// an index past the end of <paramref name="grouping"/> reads as undefined (NaN), exactly as in JS.
    /// </summary>
    public static Func<string, double, string> Create(IReadOnlyList<double> grouping, string thousands)
    {
        return (value, width) =>
        {
            double i = value.Length,
                g = At(grouping, 0),
                length = 0;
            int j = 0;
            var t = new List<string>();

            while (i > 0 && g > 0)
            {
                if (length + g + 1 > width) g = Js.Max(1, width - length);
                t.Add(Substring(value, i -= g, i + g));
                if ((length += g + 1) > width) break;
                g = At(grouping, j = (j + 1) % grouping.Count);
            }

            t.Reverse();
            return string.Join(thousands, t);
        };
    }

    private static double At(IReadOnlyList<double> list, int index) =>
        index >= 0 && index < list.Count ? list[index] : double.NaN;

    /// <summary>JS <c>String.prototype.substring(start, end)</c> with number arguments.</summary>
    internal static string Substring(string s, double start, double end)
    {
        int len = s.Length;
        int a = (int)Math.Min(Math.Max(Js.ToIntegerOrInfinity(start), 0), len);
        int b = (int)Math.Min(Math.Max(Js.ToIntegerOrInfinity(end), 0), len);
        int from = Math.Min(a, b), to = Math.Max(a, b);
        return s.Substring(from, to - from);
    }
}
