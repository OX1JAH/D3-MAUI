// Port of d3-geo/src/clip/circle.js
using static D3Net.GeoCartesian;
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoClipCircleImpl
{
    internal static Func<IGeoStream, IGeoStream> ClipCircle(double radius)
    {
        double cr = Cos(radius),
            delta = 2 * Radians;
        bool smallRadius = cr > 0,
            notHemisphere = Abs(cr) > Epsilon; // TODO optimise for this common case

        void interpolate(double[]? from, double[]? to, double direction, IGeoStream stream)
        {
            GeoCircleStream.CircleStream(stream, radius, delta, direction, from, to);
        }

        bool visible(double lambda, double phi) => Cos(lambda) * Cos(phi) > cr;

        // Takes a line and cuts into visible segments. Return values used for polygon
        // clipping: 0 - there were intersections or the line was empty; 1 - no
        // intersections 2 - there were intersections, and the first and last segments
        // should be rejoined.
        GeoClipLine clipLine(IGeoStream stream)
        {
            double[]? point0 = null; // previous point
            int c0 = 0; // code for previous point
            bool v0 = false, // visibility of previous point
                v00 = false; // visibility of first point
            int clean = 0; // no intersections
            return new GeoClipLine
            {
                LineStart = () =>
                {
                    v00 = v0 = false;
                    clean = 1;
                },
                Point = (lambda, phi, _) =>
                {
                    double[] point1 = [lambda, phi, double.NaN];
                    double[]? point2;
                    bool v = visible(lambda, phi);
                    int c = smallRadius
                        ? v ? 0 : code(lambda, phi)
                        : v ? code(lambda + (lambda < 0 ? Pi : -Pi), phi) : 0;
                    if (point0 == null && (v00 = v0 = v)) stream.LineStart();
                    if (v != v0)
                    {
                        point2 = intersect(point0!, point1);
                        if (point2 == null || GeoPointEqual.PointEqual(point0!, point2) || GeoPointEqual.PointEqual(point1, point2))
                            point1[2] = 1;
                    }
                    if (v != v0)
                    {
                        clean = 0;
                        if (v)
                        {
                            // outside going in
                            stream.LineStart();
                            point2 = intersect(point1, point0!)!;
                            stream.Point(point2[0], point2[1]);
                        }
                        else
                        {
                            // inside going out
                            point2 = intersect(point0!, point1)!;
                            stream.Point(point2[0], point2[1], 2);
                            stream.LineEnd();
                        }
                        point0 = point2;
                    }
                    else if (notHemisphere && point0 != null && smallRadius ^ v)
                    {
                        double[][]? t;
                        // If the codes for two points are different, or are both zero,
                        // and there this segment intersects with the small circle.
                        if ((c & c0) == 0 && (t = intersectTwo(point1, point0)) != null)
                        {
                            clean = 0;
                            if (smallRadius)
                            {
                                stream.LineStart();
                                stream.Point(t[0][0], t[0][1]);
                                stream.Point(t[1][0], t[1][1]);
                                stream.LineEnd();
                            }
                            else
                            {
                                stream.Point(t[1][0], t[1][1]);
                                stream.LineEnd();
                                stream.LineStart();
                                stream.Point(t[0][0], t[0][1], 3);
                            }
                        }
                    }
                    if (v && (point0 == null || !GeoPointEqual.PointEqual(point0, point1)))
                    {
                        stream.Point(point1[0], point1[1]);
                    }
                    point0 = point1; v0 = v; c0 = c;
                },
                LineEnd = () =>
                {
                    if (v0) stream.LineEnd();
                    point0 = null;
                },
                // Rejoin first and last segments if there were intersections and the first
                // and last points were visible.
                Clean = () => clean | ((v00 && v0) ? 1 << 1 : 0)
            };
        }

        // Intersects the great circle between a and b with the clip circle.
        // JS intersect(a, b) (two falsy): returns q, or a for two polar points, or undefined.
        double[]? intersect(double[] a, double[] b) => IntersectCore(a, b, false, out var q, out _) switch
        {
            IntersectResult.Polar => a,
            IntersectResult.One or IntersectResult.Two => q,
            _ => null
        };

        // JS intersect(a, b, true): returns [q, q1], or a falsy value.
        double[][]? intersectTwo(double[] a, double[] b) =>
            IntersectCore(a, b, true, out var q, out var q1) == IntersectResult.Two ? [q!, q1!] : null;

        IntersectResult IntersectCore(double[] a, double[] b, bool two, out double[]? q, out double[]? q1)
        {
            q = q1 = null;
            double[] pa = Cartesian(a),
                pb = Cartesian(b);

            // We have two planes, n1.p = d1 and n2.p = d2.
            // Find intersection line p(t) = c1 n1 + c2 n2 + t (n1 ⨯ n2).
            double[] n1 = [1, 0, 0], // normal
                n2 = CartesianCross(pa, pb);
            double n2n2 = CartesianDot(n2, n2),
                n1n2 = n2[0], // cartesianDot(n1, n2),
                determinant = n2n2 - n1n2 * n1n2;

            // Two polar points.
            if (!Js.Truthy(determinant)) return IntersectResult.Polar;

            double c1 = cr * n2n2 / determinant,
                c2 = -cr * n1n2 / determinant;
            double[] n1xn2 = CartesianCross(n1, n2),
                A = CartesianScale(n1, c1),
                B = CartesianScale(n2, c2);
            CartesianAddInPlace(A, B);

            // Solve |p(t)|^2 = 1.
            double[] u = n1xn2;
            double w = CartesianDot(A, u),
                uu = CartesianDot(u, u),
                t2 = w * w - uu * (CartesianDot(A, A) - 1);

            if (t2 < 0) return IntersectResult.None;

            double t = Sqrt(t2);
            double[] qq = CartesianScale(u, (-w - t) / uu);
            CartesianAddInPlace(qq, A);
            q = qq = Spherical(qq);

            if (!two) return IntersectResult.One;

            // Two intersection points.
            double lambda0 = a[0],
                lambda1 = b[0],
                phi0 = a[1],
                phi1 = b[1],
                z;

            if (lambda1 < lambda0) { z = lambda0; lambda0 = lambda1; lambda1 = z; }

            double delta = lambda1 - lambda0;
            bool polar = Abs(delta - Pi) < Epsilon,
                meridian = polar || delta < Epsilon;

            if (!polar && phi1 < phi0) { z = phi0; phi0 = phi1; phi1 = z; }

            // Check that the first point is between a and b.
            if (meridian
                ? polar
                    ? (phi0 + phi1 > 0) ^ (qq[1] < (Abs(qq[0] - lambda0) < Epsilon ? phi0 : phi1))
                    : phi0 <= qq[1] && qq[1] <= phi1
                : (delta > Pi) ^ (lambda0 <= qq[0] && qq[0] <= lambda1))
            {
                var qq1 = CartesianScale(u, (-w + t) / uu);
                CartesianAddInPlace(qq1, A);
                q1 = Spherical(qq1);
                return IntersectResult.Two;
            }
            return IntersectResult.None;
        }

        // Generates a 4-bit vector representing the location of a point relative to
        // the small circle's bounding box.
        int code(double lambda, double phi)
        {
            double r = smallRadius ? radius : Pi - radius;
            int result = 0; // JS: var code = 0
            if (lambda < -r) result |= 1; // left
            else if (lambda > r) result |= 2; // right
            if (phi < -r) result |= 4; // below
            else if (phi > r) result |= 8; // above
            return result;
        }

        return GeoClip.Clip(visible, clipLine, interpolate, smallRadius ? [0, -radius] : [-Pi, radius - Pi]);
    }

    private enum IntersectResult { None, Polar, One, Two }
}

public static partial class D3
{
    /// <summary>
    /// Generates a clipping function which transforms a stream such that geometries are bounded by a small circle of
    /// radius angle around the projection’s center. Typically used for pre-clipping.
    /// </summary>
    /// <param name="angle">The clip radius in radians.</param>
    public static Func<IGeoStream, IGeoStream> GeoClipCircle(double angle) => GeoClipCircleImpl.ClipCircle(angle);
}
