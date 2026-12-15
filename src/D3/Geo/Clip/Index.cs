// Port of d3-geo/src/clip/index.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoClip
{
    internal static Func<IGeoStream, IGeoStream> Clip(Func<double, double, bool> pointVisible, Func<IGeoStream, GeoClipLine> clipLine,
        GeoClipInterpolate interpolate, double[] start)
    {
        return sink =>
        {
            var line = clipLine(sink);
            var ringBuffer = new GeoClipBuffer();
            var ringSink = clipLine(ringBuffer);
            var polygonStarted = false;
            List<List<double[]>>? polygon = null;
            List<List<List<double[]>>>? segments = null;
            List<double[]>? ring = null;
            IGeoStream lineS = line, ringSinkS = ringSink, sinkS = sink;

            var clip = new GeoStreamObject();

            void point(double lambda, double phi, double z = double.NaN)
            {
                if (pointVisible(lambda, phi)) sinkS.Point(lambda, phi);
            }

            void pointLine(double lambda, double phi, double z = double.NaN)
            {
                lineS.Point(lambda, phi);
            }

            void lineStart()
            {
                clip.Point = pointLine;
                lineS.LineStart();
            }

            void lineEnd()
            {
                clip.Point = point;
                lineS.LineEnd();
            }

            void pointRing(double lambda, double phi, double z = double.NaN)
            {
                ring!.Add([lambda, phi]);
                ringSinkS.Point(lambda, phi);
            }

            void ringStart()
            {
                ringSinkS.LineStart();
                ring = [];
            }

            void ringEnd()
            {
                pointRing(ring![0][0], ring[0][1]);
                ringSinkS.LineEnd();

                int clean = ringSink.Clean();
                var ringSegments = ringBuffer.Result();
                int i, n = ringSegments.Count, m;
                List<double[]> segment;
                double[] p;

                ring.RemoveAt(ring.Count - 1);
                polygon!.Add(ring);
                ring = null;

                if (n == 0) return;

                // No intersections.
                if ((clean & 1) != 0)
                {
                    segment = ringSegments[0];
                    if ((m = segment.Count - 1) > 0)
                    {
                        if (!polygonStarted) { sinkS.PolygonStart(); polygonStarted = true; }
                        sinkS.LineStart();
                        for (i = 0; i < m; ++i) sinkS.Point((p = segment[i])[0], p[1]);
                        sinkS.LineEnd();
                    }
                    return;
                }

                // Rejoin connected segments.
                // TODO reuse ringBuffer.rejoin()?
                if (n > 1 && (clean & 2) != 0)
                {
                    var last = ringSegments[^1];
                    ringSegments.RemoveAt(ringSegments.Count - 1);
                    var first = ringSegments[0];
                    ringSegments.RemoveAt(0);
                    ringSegments.Add([.. last, .. first]);
                }

                segments!.Add(ringSegments.Where(ValidSegment).ToList());
            }

            clip.Point = point;
            clip.LineStart = lineStart;
            clip.LineEnd = lineEnd;
            clip.PolygonStart = () =>
            {
                clip.Point = pointRing;
                clip.LineStart = ringStart;
                clip.LineEnd = ringEnd;
                segments = [];
                polygon = [];
            };
            clip.PolygonEnd = () =>
            {
                clip.Point = point;
                clip.LineStart = lineStart;
                clip.LineEnd = lineEnd;
                var merged = D3.Merge(segments!);
                var startInside = GeoPolygonContains.Contains(polygon!, start) != 0;
                if (merged.Count != 0)
                {
                    if (!polygonStarted) { sinkS.PolygonStart(); polygonStarted = true; }
                    GeoClipRejoin.Rejoin(merged, CompareIntersection, startInside, interpolate, sinkS);
                }
                else if (startInside)
                {
                    if (!polygonStarted) { sinkS.PolygonStart(); polygonStarted = true; }
                    sinkS.LineStart();
                    interpolate(null, null, 1, sinkS);
                    sinkS.LineEnd();
                }
                if (polygonStarted) { sinkS.PolygonEnd(); polygonStarted = false; }
                segments = null;
                polygon = null;
            };
            clip.Sphere = () =>
            {
                sinkS.PolygonStart();
                sinkS.LineStart();
                interpolate(null, null, 1, sinkS);
                sinkS.LineEnd();
                sinkS.PolygonEnd();
            };

            return clip;
        };
    }

    private static bool ValidSegment(List<double[]> segment) => segment.Count > 1;

    // Intersections are sorted along the clip edge. For both antimeridian cutting
    // and circle clipping, the same comparison is used.
    private static double CompareIntersection(GeoIntersection a, GeoIntersection b)
    {
        double[] ax = a.x, bx = b.x;
        return (ax[0] < 0 ? ax[1] - HalfPi - Epsilon : HalfPi - ax[1])
             - (bx[0] < 0 ? bx[1] - HalfPi - Epsilon : HalfPi - bx[1]);
    }
}
