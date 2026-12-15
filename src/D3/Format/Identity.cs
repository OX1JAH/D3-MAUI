// Port of d3-format/src/identity.js
namespace D3Net;

/// <summary>The identity function of d3-format (used for the group and numerals hooks of a locale).</summary>
internal static class FormatIdentity
{
    /// <summary><c>identity(x)</c> for the numerals hook: returns <paramref name="x"/> unchanged.</summary>
    public static string Invoke(string x) => x;

    /// <summary><c>identity(x)</c> for the group hook (the width argument is ignored, as in JS).</summary>
    public static string Invoke(string x, double width) => x;
}
