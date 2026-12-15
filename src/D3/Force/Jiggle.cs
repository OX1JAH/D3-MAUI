// Port of d3-force/src/jiggle.js
namespace D3Net;

internal static class ForceJiggle
{
    public static double Jiggle(Func<double> random)
    {
        return (random() - 0.5) * 1e-6;
    }
}
