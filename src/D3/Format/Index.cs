// Port of d3-format/src/index.js
// index.js only re-exports; in C# every export is a member of the partial class D3 or a public type:
//   formatDefaultLocale, format, formatPrefix → D3.FormatDefaultLocale, D3.Format, D3.FormatPrefix (DefaultLocale.cs)
//   formatLocale                             → D3.FormatLocale, class FormatLocale (Locale.cs)
//   formatSpecifier, FormatSpecifier         → D3.FormatSpecifier, class FormatSpecifier (FormatSpecifier.cs)
//   precisionFixed, precisionPrefix, precisionRound → D3.PrecisionFixed / PrecisionPrefix / PrecisionRound
namespace D3Net;

/// <summary>
/// The D3 API. d3-format contributes <c>Format</c>, <c>FormatPrefix</c>, <c>FormatDefaultLocale</c>,
/// <c>FormatLocale</c>, <c>FormatSpecifier</c>, <c>PrecisionFixed</c>, <c>PrecisionPrefix</c> and <c>PrecisionRound</c>.
/// </summary>
public static partial class D3
{
}
