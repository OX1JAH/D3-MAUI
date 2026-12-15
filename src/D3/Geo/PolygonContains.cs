// Port of d3-geo/src/polygonContains.js
using static D3Net.GeoCartesian;
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoPolygonContains
{
    private static double Longitude(double[] point) =>
        Abs(point[0]) <= Pi ? point[0] : Sign(point[0]) * ((Abs(point[0]) + Pi) % Tau - Pi);

    /// <summary>Returns 1 if the spherical polygon (rings of [λ, φ] in radians) contains the point, else 0 (JS returns a number).</summary>
    internal static int Contains(IReadOnlyList<IReadOnlyList<double[]>> polygon, double[] point)
    {
        double lambda = Longitude(point),
            phi = point[1],
            sinPhi = Sin(phi);
        double[] normal = [Sin(lambda), -Cos(lambda), 0];
        double angle = 0;
        int winding = 0;

        var sum = new Adder();

        if (sinPhi == 1) phi = HalfPi + Epsilon;
        else if (sinPhi == -1) phi = -HalfPi - Epsilon;

        for (int i = 0, n = polygon.Count; i < n; ++i)
        {
            IReadOnlyList<double[]> ring;
            int m;
            if ((m = (ring = polygon[i]).Count) == 0) continue;
            double[] point0 = ring[m - 1];
            double lambda0 = Longitude(point0),
                phi0 = point0[1] / 2 + QuarterPi,
                sinPhi0 = Sin(phi0),
                cosPhi0 = Cos(phi0);

            for (int j = 0; j < m; ++j)
            {
                double[] point1 = ring[j];
                double lambda1 = Longitude(point1),
                    phi1 = point1[1] / 2 + QuarterPi,
                    sinPhi1 = Sin(phi1),
                    cosPhi1 = Cos(phi1),
                    delta = lambda1 - lambda0;
                double sign = delta >= 0 ? 1 : -1;
                double absDelta = sign * delta;
                bool antimeridian = absDelta > Pi;
                double k = sinPhi0 * sinPhi1;

                sum.Add(Atan2(k * sign * Sin(absDelta), cosPhi0 * cosPhi1 + k * Cos(absDelta)));
                angle += antimeridian ? delta + sign * Tau : delta;

                // Are the longitudes either side of the point’s meridian (lambda),
                // and are the latitudes smaller than the parallel (phi)?
                if (antimeridian ^ (lambda0 >= lambda) ^ (lambda1 >= lambda))
                {
                    var arc = CartesianCross(Cartesian(point0), Cartesian(point1));
                    CartesianNormalizeInPlace(arc);
                    var intersection = CartesianCross(normal, arc);
                    CartesianNormalizeInPlace(intersection);
                    var phiArc = ((antimeridian ^ (delta >= 0)) ? -1 : 1) * Asin(intersection[2]);
                    if (phi > phiArc || (phi == phiArc && (Js.Truthy(arc[0]) || Js.Truthy(arc[1]))))
                    {
                        winding += (antimeridian ^ (delta >= 0)) ? 1 : -1;
                    }
                }

                lambda0 = lambda1; sinPhi0 = sinPhi1; cosPhi0 = cosPhi1; point0 = point1;
            }
        }

        // First, determine whether the South pole is inside or outside:
        //
        // It is inside if:
        // * the polygon winds around it in a clockwise direction.
        // * the polygon does not (cumulatively) wind around it, but has a negative
        //   (counter-clockwise) area.
        //
        // Second, count the (signed) number of times a segment crosses a lambda
        // from the point to the South pole.  If it is zero, then the point is the
        // same side as the South pole.

        return ((angle < -Epsilon || (angle < Epsilon && sum.ValueOf() < -Epsilon2)) ? 1 : 0) ^ (winding & 1);
    }
}
