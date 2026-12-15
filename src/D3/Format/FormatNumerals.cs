// Port of d3-format/src/formatNumerals.js
using System.Text;

namespace D3Net;

/// <summary>Builds the numeral-substitution function of a locale.</summary>
internal static class FormatNumerals
{
    /// <summary>
    /// <c>formatNumerals(numerals)</c>: replaces each ASCII digit 0–9 with <c>numerals[digit]</c>
    /// (JS <c>value.replace(/[0-9]/g, i =&gt; numerals[+i])</c>; a missing entry becomes "undefined", as in JS).
    /// </summary>
    public static Func<string, string> Create(IReadOnlyList<string> numerals)
    {
        return value =>
        {
            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                if (c >= '0' && c <= '9')
                {
                    int i = c - '0';
                    sb.Append(i < numerals.Count ? numerals[i] : "undefined");
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        };
    }
}
