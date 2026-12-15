// Port of d3-format/src/formatTrim.js
namespace D3Net;

/// <summary>Trims insignificant zeros, e.g., replaces 1.2000k with 1.2k.</summary>
internal static class FormatTrim
{
    public static string Invoke(string s)
    {
        int n = s.Length, i = 1, i0 = -1, i1 = 0;
        for (; i < n; ++i)
        {
            switch (s[i])
            {
                case '.': i0 = i1 = i; break;
                case '0': if (i0 == 0) i0 = i; i1 = i; break;
                default:
                    if (!Js.Truthy(Js.ToNumber(s[i].ToString()))) goto @out;
                    if (i0 > 0) i0 = 0;
                    break;
            }
        }
        @out:
        return i0 > 0 ? s.Substring(0, i0) + s.Substring(i1 + 1) : s;
    }
}
