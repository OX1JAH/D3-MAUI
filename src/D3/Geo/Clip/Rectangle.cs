// Port of d3-geo/src/clip/rectangle.js
using static D3Net.GeoMath;

namespace D3Net;

internal static class GeoClipRectangleImpl
{
    private const double ClipMax = 1e9, ClipMin = -ClipMax;

    // TODO Use d3-polygon’s polygonContains here for the ring check?
    // TODO Eliminate duplicate buffering in clipBuffer and polygon.push?

    internal static Func<IGeoStream, IGeoStream> ClipRectangle(double x0, double y0, double x1, double y1)
    {
        bool visible(double x, double y) => x0 <= x && x <= x1 && y0 <= y && y <= y1;

        void interpolate(double[]? from, double[]? to, double direction, IGeoStream stream)
        {
            double a = 0, a1 = 0;
            if (from == null
                || (a = corner(from, direction)) != (a1 = corner(to!, direction))
                || (comparePoint(from, to!) < 0) ^ (direction > 0))
            {
                do stream.Point(a == 0 || a == 3 ? x0 : x1, a > 1 ? y1 : y0);
                while ((a = (a + direction + 4) % 4) != a1);
            }
            else
            {
                stream.Point(to![0], to[1]);
            }
        }

        int corner(double[] p, double direction) =>
            Abs(p[0] - x0) < Epsilon ? direction > 0 ? 0 : 3
            : Abs(p[0] - x1) < Epsilon ? direction > 0 ? 2 : 1
            : Abs(p[1] - y0) < Epsilon ? direction > 0 ? 1 : 0
            : direction > 0 ? 3 : 2; // abs(p[1] - y1) < epsilon

        double compareIntersection(GeoIntersection a, GeoIntersection b) => comparePoint(a.x, b.x);

        double comparePoint(double[] a, double[] b)
        {
            int ca = corner(a, 1),
                cb = corner(b, 1);
            return ca != cb ? ca - cb
                : ca == 0 ? b[1] - a[1]
                : ca == 1 ? a[0] - b[0]
                : ca == 2 ? a[1] - b[1]
                : b[0] - a[0];
        }

        return stream =>
        {
            IGeoStream activeStream = stream;
            var bufferStream = new GeoClipBuffer();
            List<List<List<double[]>>>? segments = null;
            List<List<double[]>>? polygon = null;
            List<double[]>? ring = null;
            double x__ = double.NaN, y__ = double.NaN, // first point
                x_ = double.NaN, y_ = double.NaN; // previous point
            bool v__ = false, v_ = false, first = false, clean = false;

            var clipStream = new GeoStreamObject();

            void point(double x, double y, double z = double.NaN)
            {
                if (visible(x, y)) activeStream.Point(x, y);
            }

            int polygonInside()
            {
                var winding = 0;

                for (int i = 0, n = polygon!.Count; i < n; ++i)
                {
                    var ring = polygon[i];
                    int j = 1, m = ring.Count;
                    var point = ring[0];
                    double a0, a1, b0 = point[0], b1 = point[1];
                    for (; j < m; ++j)
                    {
                        a0 = b0; a1 = b1; point = ring[j]; b0 = point[0]; b1 = point[1];
                        if (a1 <= y1) { if (b1 > y1 && (b0 - a0) * (y1 - a1) > (b1 - a1) * (x0 - a0)) ++winding; }
                        else { if (b1 <= y1 && (b0 - a0) * (y1 - a1) < (b1 - a1) * (x0 - a0)) --winding; }
                    }
                }

                return winding;
            }

            // Buffer geometry within a polygon and then clip it en masse.
            void polygonStart()
            {
                activeStream = bufferStream; segments = []; polygon = []; clean = true;
            }

            void polygonEnd()
            {
                int startInside = polygonInside();
                bool cleanInside = clean && startInside != 0;
                var merged = D3.Merge(segments!);
                int visible = merged.Count;
                if (cleanInside || visible != 0)
                {
                    stream.PolygonStart();
                    if (cleanInside)
                    {
                        stream.LineStart();
                        interpolate(null, null, 1, stream);
                        stream.LineEnd();
                    }
                    if (visible != 0)
                    {
                        GeoClipRejoin.Rejoin(merged, compareIntersection, startInside != 0, interpolate, stream);
                    }
                    stream.PolygonEnd();
                }
                activeStream = stream; segments = null; polygon = null; ring = null;
            }

            void lineStart()
            {
                clipStream.Point = linePoint;
                if (polygon != null) polygon.Add(ring = []);
                first = true;
                v_ = false;
                x_ = y_ = double.NaN;
            }

            // TODO rather than special-case polygons, simply handle them separately.
            // Ideally, coincident intersection points should be jittered to avoid
            // clipping issues.
            void lineEnd()
            {
                if (segments != null)
                {
                    linePoint(x__, y__);
                    if (v__ && v_) bufferStream.Rejoin();
                    segments.Add(bufferStream.Result());
                }
                clipStream.Point = point;
                if (v_) activeStream.LineEnd();
            }

            void linePoint(double x, double y, double z = double.NaN)
            {
                var v = visible(x, y);
                if (polygon != null) ring!.Add([x, y]);
                if (first)
                {
                    x__ = x; y__ = y; v__ = v;
                    first = false;
                    if (v)
                    {
                        activeStream.LineStart();
                        activeStream.Point(x, y);
                    }
                }
                else
                {
                    if (v && v_) activeStream.Point(x, y);
                    else
                    {
                        double[] a = [x_ = Js.Max(ClipMin, Js.Min(ClipMax, x_)), y_ = Js.Max(ClipMin, Js.Min(ClipMax, y_))],
                            b = [x = Js.Max(ClipMin, Js.Min(ClipMax, x)), y = Js.Max(ClipMin, Js.Min(ClipMax, y))];
                        if (GeoClipLineSegment.ClipLine(a, b, x0, y0, x1, y1))
                        {
                            if (!v_)
                            {
                                activeStream.LineStart();
                                activeStream.Point(a[0], a[1]);
                            }
                            activeStream.Point(b[0], b[1]);
                            if (!v) activeStream.LineEnd();
                            clean = false;
                        }
                        else if (v)
                        {
                            activeStream.LineStart();
                            activeStream.Point(x, y);
                            clean = false;
                        }
                    }
                }
                x_ = x; y_ = y; v_ = v;
            }

            clipStream.Point = point;
            clipStream.LineStart = lineStart;
            clipStream.LineEnd = lineEnd;
            clipStream.PolygonStart = polygonStart;
            clipStream.PolygonEnd = polygonEnd;

            return clipStream;
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Generates a clipping function which transforms a stream such that geometries are bounded by a rectangle of
    /// coordinates [[x0, y0], [x1, y1]]. Typically used for post-clipping.
    /// </summary>
    public static Func<IGeoStream, IGeoStream> GeoClipRectangle(double x0, double y0, double x1, double y1) =>
        GeoClipRectangleImpl.ClipRectangle(x0, y0, x1, y1);
}
