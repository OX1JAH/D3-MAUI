// Port of d3-scale/src/tickFormat.js
namespace D3Net;

internal static class ScaleTickFormat
{
    // export default function tickFormat(start, stop, count, specifier) {
    //   var step = tickStep(start, stop, count),
    //       precision;
    //   specifier = formatSpecifier(specifier == null ? ",f" : specifier);
    //   switch (specifier.type) {
    //     case "s": {
    //       var value = Math.max(Math.abs(start), Math.abs(stop));
    //       if (specifier.precision == null && !isNaN(precision = precisionPrefix(step, value))) specifier.precision = precision;
    //       return formatPrefix(specifier, value);
    //     }
    //     case "":
    //     case "e":
    //     case "g":
    //     case "p":
    //     case "r": {
    //       if (specifier.precision == null && !isNaN(precision = precisionRound(step, Math.max(Math.abs(start), Math.abs(stop))))) specifier.precision = precision - (specifier.type === "e");
    //       break;
    //     }
    //     case "f":
    //     case "%": {
    //       if (specifier.precision == null && !isNaN(precision = precisionFixed(step))) specifier.precision = precision - (specifier.type === "%") * 2;
    //       break;
    //     }
    //   }
    //   return format(specifier);
    // }
    public static NumberFormat TickFormat(double start, double stop, double count, string? specifierString)
    {
        var step = D3.TickStep(start, stop, count);
        double precision;
        var specifier = D3.FormatSpecifier(specifierString ?? ",f");
        switch (specifier.Type)
        {
            case "s":
                {
                    var value = Js.Max(Math.Abs(start), Math.Abs(stop));
                    if (specifier.Precision == null && !double.IsNaN(precision = D3.PrecisionPrefix(step, value))) specifier.Precision = precision;
                    return D3.FormatPrefix(specifier, value);
                }
            case "":
            case "e":
            case "g":
            case "p":
            case "r":
                {
                    if (specifier.Precision == null && !double.IsNaN(precision = D3.PrecisionRound(step, Js.Max(Math.Abs(start), Math.Abs(stop))))) specifier.Precision = precision - (specifier.Type == "e" ? 1 : 0);
                    break;
                }
            case "f":
            case "%":
                {
                    if (specifier.Precision == null && !double.IsNaN(precision = D3.PrecisionFixed(step))) specifier.Precision = precision - (specifier.Type == "%" ? 1 : 0) * 2;
                    break;
                }
        }
        return D3.Format(specifier);
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns a number format function suitable for displaying a tick value, automatically computing the
    /// appropriate precision based on the fixed interval between tick values, as determined by
    /// <see cref="TickStep"/>. An optional <paramref name="specifier"/> allows a custom format where the precision
    /// of the format is automatically set by the scale as appropriate for the tick interval (default ",f").
    /// (JS <c>d3.tickFormat(start, stop, count[, specifier])</c>.)
    /// </summary>
    public static NumberFormat TickFormat(double start, double stop, double count, string? specifier = null) =>
        ScaleTickFormat.TickFormat(start, stop, count, specifier);
}
