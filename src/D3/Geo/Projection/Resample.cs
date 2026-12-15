// Port of d3-geo/src/projection/resample.js
using static D3Net.GeoCartesian;
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoResample
{
    private const int MaxDepth = 16; // maximum depth of subdivision
    private static readonly double CosMinDistance = Cos(30 * Radians); // cos(minimum angular distance)

    internal static Func<IGeoStream, IGeoStream> Resample(GeoRawProjection project, double delta2) =>
        Js.Truthy(delta2) ? ResampleCore(project, delta2) : ResampleNone(project);

    private static Func<IGeoStream, IGeoStream> ResampleNone(GeoRawProjection project) =>
        GeoTransformer.PointTransformer((stream, x, y) =>
        {
            var p = project.Invoke(x, y);
            stream.Point(p[0], p[1]);
        });

    private static Func<IGeoStream, IGeoStream> ResampleCore(GeoRawProjection project, double delta2)
    {
        void resampleLineTo(double x0, double y0, double lambda0, double a0, double b0, double c0,
            double x1, double y1, double lambda1, double a1, double b1, double c1, int depth, IGeoStream stream)
        {
            double dx = x1 - x0,
                dy = y1 - y0,
                d2 = dx * dx + dy * dy;
            if (d2 > 4 * delta2 && depth-- != 0)
            {
                double a = a0 + a1,
                    b = b0 + b1,
                    c = c0 + c1,
                    m = Sqrt(a * a + b * b + c * c),
                    phi2 = Asin(c /= m),
                    lambda2 = Abs(Abs(c) - 1) < Epsilon || Abs(lambda0 - lambda1) < Epsilon ? (lambda0 + lambda1) / 2 : Atan2(b, a);
                var p = project.Invoke(lambda2, phi2);
                double x2 = p[0],
                    y2 = p[1],
                    dx2 = x2 - x0,
                    dy2 = y2 - y0,
                    dz = dy * dx2 - dx * dy2;
                if (dz * dz / d2 > delta2 // perpendicular projected distance
                    || Abs((dx * dx2 + dy * dy2) / d2 - 0.5) > 0.3 // midpoint close to an end
                    || a0 * a1 + b0 * b1 + c0 * c1 < CosMinDistance)
                { // angular distance
                    resampleLineTo(x0, y0, lambda0, a0, b0, c0, x2, y2, lambda2, a /= m, b /= m, c, depth, stream);
                    stream.Point(x2, y2);
                    resampleLineTo(x2, y2, lambda2, a, b, c, x1, y1, lambda1, a1, b1, c1, depth, stream);
                }
            }
        }

        return stream =>
        {
            double lambda00 = double.NaN, x00 = double.NaN, y00 = double.NaN, a00 = double.NaN, b00 = double.NaN, c00 = double.NaN, // first point
                lambda0 = double.NaN, x0 = double.NaN, y0 = double.NaN, a0 = double.NaN, b0 = double.NaN, c0 = double.NaN; // previous point

            var resampleStream = new GeoStreamObject();

            void point(double x, double y, double z = double.NaN)
            {
                var p = project.Invoke(x, y);
                stream.Point(p[0], p[1]);
            }

            void lineStart()
            {
                x0 = double.NaN;
                resampleStream.Point = linePoint;
                stream.LineStart();
            }

            void linePoint(double lambda, double phi, double z = double.NaN)
            {
                double[] c = Cartesian([lambda, phi]), p = project.Invoke(lambda, phi);
                resampleLineTo(x0, y0, lambda0, a0, b0, c0, x0 = p[0], y0 = p[1], lambda0 = lambda, a0 = c[0], b0 = c[1], c0 = c[2], MaxDepth, stream);
                stream.Point(x0, y0);
            }

            void lineEnd()
            {
                resampleStream.Point = point;
                stream.LineEnd();
            }

            void ringStart()
            {
                lineStart();
                resampleStream.Point = ringPoint;
                resampleStream.LineEnd = ringEnd;
            }

            void ringPoint(double lambda, double phi, double z = double.NaN)
            {
                linePoint(lambda00 = lambda, phi);
                x00 = x0; y00 = y0; a00 = a0; b00 = b0; c00 = c0;
                resampleStream.Point = linePoint;
            }

            void ringEnd()
            {
                resampleLineTo(x0, y0, lambda0, a0, b0, c0, x00, y00, lambda00, a00, b00, c00, MaxDepth, stream);
                resampleStream.LineEnd = lineEnd;
                lineEnd();
            }

            resampleStream.Point = point;
            resampleStream.LineStart = lineStart;
            resampleStream.LineEnd = lineEnd;
            resampleStream.PolygonStart = () => { stream.PolygonStart(); resampleStream.LineStart = ringStart; };
            resampleStream.PolygonEnd = () => { stream.PolygonEnd(); resampleStream.LineStart = lineStart; };

            return resampleStream;
        };
    }
}
