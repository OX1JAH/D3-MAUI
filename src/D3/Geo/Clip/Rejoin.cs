// Port of d3-geo/src/clip/rejoin.js
using static D3Net.GeoMath;

namespace D3Net;

internal sealed class GeoIntersection(double[] point, List<double[]>? points, GeoIntersection? other, bool entry)
{
    internal double[] x = point;
    internal List<double[]>? z = points;
    internal GeoIntersection? o = other; // another intersection
    internal bool e = entry; // is an entry?
    internal bool v = false; // visited
    internal GeoIntersection? n = null, p = null; // next & previous
}

internal static class GeoClipRejoin
{
    private static bool Flag(double[] p) => p.Length > 2 && Js.Truthy(p[2]);

    // A generalized polygon clipping algorithm: given a polygon that has been cut
    // into its visible line segments, and rejoins the segments by interpolating
    // along the clip edge.
    internal static void Rejoin(List<List<double[]>> segments, Func<GeoIntersection, GeoIntersection, double> compareIntersection,
        bool startInside, GeoClipInterpolate interpolate, IGeoStream stream)
    {
        var subject = new List<GeoIntersection>();
        var clip = new List<GeoIntersection>();
        int i, n;

        foreach (var segment in segments)
        {
            if ((n = segment.Count - 1) <= 0) continue;
            double[] p0 = segment[0], p1 = segment[n];
            GeoIntersection x;

            if (GeoPointEqual.PointEqual(p0, p1))
            {
                if (!Flag(p0) && !Flag(p1))
                {
                    stream.LineStart();
                    for (i = 0; i < n; ++i) stream.Point((p0 = segment[i])[0], p0[1]);
                    stream.LineEnd();
                    continue;
                }
                // handle degenerate cases by moving the point
                p1[0] += 2 * Epsilon;
            }

            subject.Add(x = new GeoIntersection(p0, segment, null, true));
            clip.Add(x.o = new GeoIntersection(p0, null, x, false));
            subject.Add(x = new GeoIntersection(p1, segment, null, false));
            clip.Add(x.o = new GeoIntersection(p1, null, x, true));
        }

        if (subject.Count == 0) return;

        Js.StableSort(clip, compareIntersection);
        Link(subject);
        Link(clip);

        for (i = 0, n = clip.Count; i < n; ++i)
        {
            clip[i].e = startInside = !startInside;
        }

        var start = subject[0];
        List<double[]>? points;
        double[] point;

        while (true)
        {
            // Find first unvisited intersection.
            var current = start;
            var isSubject = true;
            while (current.v) if ((current = current.n!) == start) return;
            points = current.z;
            stream.LineStart();
            do
            {
                current.v = current.o!.v = true;
                if (current.e)
                {
                    if (isSubject)
                    {
                        for (i = 0, n = points!.Count; i < n; ++i) stream.Point((point = points[i])[0], point[1]);
                    }
                    else
                    {
                        interpolate(current.x, current.n!.x, 1, stream);
                    }
                    current = current.n!;
                }
                else
                {
                    if (isSubject)
                    {
                        points = current.p!.z!;
                        for (i = points.Count - 1; i >= 0; --i) stream.Point((point = points[i])[0], point[1]);
                    }
                    else
                    {
                        interpolate(current.x, current.p!.x, -1, stream);
                    }
                    current = current.p!;
                }
                current = current.o!;
                points = current.z;
                isSubject = !isSubject;
            } while (!current.v);
            stream.LineEnd();
        }
    }

    private static void Link(List<GeoIntersection> array)
    {
        int n;
        if ((n = array.Count) == 0) return;
        int i = 0;
        GeoIntersection a = array[0], b;
        while (++i < n)
        {
            a.n = b = array[i];
            b.p = a;
            a = b;
        }
        a.n = b = array[0];
        b.p = a;
    }
}
