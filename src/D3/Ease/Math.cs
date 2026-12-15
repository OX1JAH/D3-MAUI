// Port of d3-ease/src/math.js
namespace D3Net;

/// <summary>Shared math for d3-ease (d3-ease/src/math.js).</summary>
internal static class EaseMath
{
    /// <summary>tpmt is two power minus ten times t scaled to [0,1].</summary>
    public static double Tpmt(double x)
    {
        return (Js.Pow(2, -10 * x) - 0.0009765625) * 1.0009775171065494;
    }
}
