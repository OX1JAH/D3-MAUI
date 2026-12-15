// Port of d3-geo/src/clip/antimeridian.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoClipAntimeridianImpl
{
    internal static readonly Func<IGeoStream, IGeoStream> ClipAntimeridian = GeoClip.Clip(
        (_, _) => true,
        ClipAntimeridianLine,
        ClipAntimeridianInterpolate,
        [-Pi, -HalfPi]
    );

    // Takes a line and cuts into visible segments. Return values: 0 - there were
    // intersections or the line was empty; 1 - no intersections; 2 - there were
    // intersections, and the first and last segments should be rejoined.
    private static GeoClipLine ClipAntimeridianLine(IGeoStream stream)
    {
        double lambda0 = double.NaN,
            phi0 = double.NaN,
            sign0 = double.NaN;
        int clean = 0; // no intersections

        return new GeoClipLine
        {
            LineStart = () =>
            {
                stream.LineStart();
                clean = 1;
            },
            Point = (lambda1, phi1, _) =>
            {
                double sign1 = lambda1 > 0 ? Pi : -Pi,
                    delta = Abs(lambda1 - lambda0);
                if (Abs(delta - Pi) < Epsilon)
                { // line crosses a pole
                    stream.Point(lambda0, phi0 = (phi0 + phi1) / 2 > 0 ? HalfPi : -HalfPi);
                    stream.Point(sign0, phi0);
                    stream.LineEnd();
                    stream.LineStart();
                    stream.Point(sign1, phi0);
                    stream.Point(lambda1, phi0);
                    clean = 0;
                }
                else if (sign0 != sign1 && delta >= Pi)
                { // line crosses antimeridian
                    if (Abs(lambda0 - sign0) < Epsilon) lambda0 -= sign0 * Epsilon; // handle degeneracies
                    if (Abs(lambda1 - sign1) < Epsilon) lambda1 -= sign1 * Epsilon;
                    phi0 = ClipAntimeridianIntersect(lambda0, phi0, lambda1, phi1);
                    stream.Point(sign0, phi0);
                    stream.LineEnd();
                    stream.LineStart();
                    stream.Point(sign1, phi0);
                    clean = 0;
                }
                stream.Point(lambda0 = lambda1, phi0 = phi1);
                sign0 = sign1;
            },
            LineEnd = () =>
            {
                stream.LineEnd();
                lambda0 = phi0 = double.NaN;
            },
            Clean = () => 2 - clean // if intersections, rejoin first and last segments
        };
    }

    private static double ClipAntimeridianIntersect(double lambda0, double phi0, double lambda1, double phi1)
    {
        double cosPhi0,
            cosPhi1,
            sinLambda0Lambda1 = Sin(lambda0 - lambda1);
        return Abs(sinLambda0Lambda1) > Epsilon
            ? Atan((Sin(phi0) * (cosPhi1 = Cos(phi1)) * Sin(lambda1)
                - Sin(phi1) * (cosPhi0 = Cos(phi0)) * Sin(lambda0))
                / (cosPhi0 * cosPhi1 * sinLambda0Lambda1))
            : (phi0 + phi1) / 2;
    }

    private static void ClipAntimeridianInterpolate(double[]? from, double[]? to, double direction, IGeoStream stream)
    {
        double phi;
        if (from == null)
        {
            phi = direction * HalfPi;
            stream.Point(-Pi, phi);
            stream.Point(0, phi);
            stream.Point(Pi, phi);
            stream.Point(Pi, 0);
            stream.Point(Pi, -phi);
            stream.Point(0, -phi);
            stream.Point(-Pi, -phi);
            stream.Point(-Pi, 0);
            stream.Point(-Pi, phi);
        }
        else if (Abs(from[0] - to![0]) > Epsilon)
        {
            var lambda = from[0] < to[0] ? Pi : -Pi;
            phi = direction * lambda / 2;
            stream.Point(-lambda, phi);
            stream.Point(0, phi);
            stream.Point(lambda, phi);
        }
        else
        {
            stream.Point(to[0], to[1]);
        }
    }
}

public static partial class D3
{
    /// <summary>
    /// A clipping function which transforms a stream such that geometries (lines or polygons) that cross the
    /// antimeridian line are cut in two, one on each side. Typically used for pre-clipping (the default preclip of
    /// projections).
    /// </summary>
    public static IGeoStream GeoClipAntimeridian(IGeoStream stream) => GeoClipAntimeridianImpl.ClipAntimeridian(stream);
}
