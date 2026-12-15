// Port of d3-geo/src/projection/naturalEarth1.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoNaturalEarth1
{
    private static double[] Forward(double lambda, double phi)
    {
        double phi2 = phi * phi, phi4 = phi2 * phi2;
        return
        [
            lambda * (0.8707 - 0.131979 * phi2 + phi4 * (-0.013791 + phi4 * (0.003971 * phi2 - 0.001529 * phi4))),
            phi * (1.007226 + phi2 * (0.015085 + phi4 * (-0.044475 + 0.028874 * phi2 - 0.005916 * phi4)))
        ];
    }

    private static double[] Invert(double x, double y)
    {
        double phi = y, delta, phi2;
        int i = 25;
        do
        {
            double phi4;
            phi2 = phi * phi; phi4 = phi2 * phi2;
            phi -= delta = (phi * (1.007226 + phi2 * (0.015085 + phi4 * (-0.044475 + 0.028874 * phi2 - 0.005916 * phi4))) - y) /
                (1.007226 + phi2 * (0.015085 * 3 + phi4 * (-0.044475 * 7 + 0.028874 * 9 * phi2 - 0.005916 * 11 * phi4)));
        } while (Abs(delta) > Epsilon && --i > 0);
        return
        [
            x / (0.8707 + (phi2 = phi * phi) * (-0.131979 + phi2 * (-0.013791 + phi2 * phi2 * phi2 * (0.003971 - 0.001529 * phi2)))),
            phi
        ];
    }

    internal static readonly GeoRawProjection Raw = new(Forward, Invert);
}

public static partial class D3
{
    /// <summary>The raw Natural Earth projection.</summary>
    public static GeoRawProjection GeoNaturalEarth1Raw => D3Net.GeoNaturalEarth1.Raw;

    /// <summary>The Natural Earth projection, a pseudocylindrical projection designed by Tom Patterson.</summary>
    public static D3Net.GeoProjection GeoNaturalEarth1() =>
        GeoProjection(GeoNaturalEarth1Raw)
            .Scale(175.295);
}
