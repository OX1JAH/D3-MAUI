// Port of robust-predicates/src/orient2d.js (v3.0.3), translated from its compile.js macro expansion esm/orient2d.js
// (identical to d3-main/node_modules/robust-predicates/esm/orient2d.js). Statement order and floating-point operation
// order are preserved exactly; do not reformat the arithmetic.
using static D3Net.RobustPredicatesUtil;

namespace D3Net;

public static partial class RobustPredicates
{
    private static readonly double ccwerrboundA = (3 + 16 * epsilon) * epsilon;
    private static readonly double ccwerrboundB = (2 + 12 * epsilon) * epsilon;
    private static readonly double ccwerrboundC = (9 + 64 * epsilon) * epsilon * epsilon;

    /// <summary>
    /// The module-level state of orient2d.js (its preallocated expansion buffers and the internal functions that
    /// use them). JS has one copy per module; here there is one copy per thread so concurrent callers can't corrupt
    /// each other's buffers. The arithmetic is unaffected.
    /// </summary>
    private sealed class Orient2DState
    {
        [ThreadStatic] private static Orient2DState? current;

        internal static Orient2DState Current => current ??= new Orient2DState();

        internal double[] B = Vec(4);
        internal double[] C1 = Vec(8);
        internal double[] C2 = Vec(12);
        internal double[] D = Vec(16);
        internal double[] u = Vec(4);

        internal double Orient2DAdapt(double ax, double ay, double bx, double by, double cx, double cy, double detsum)
        {
            double acxtail, acytail, bcxtail, bcytail;
            double bvirt, c, ahi, alo, bhi, blo, _i, _j, _0, s1, s0, t1, t0, u3;

            var acx = ax - cx;
            var bcx = bx - cx;
            var acy = ay - cy;
            var bcy = by - cy;

            s1 = acx * bcy;
            c = splitter * acx;
            ahi = c - (c - acx);
            alo = acx - ahi;
            c = splitter * bcy;
            bhi = c - (c - bcy);
            blo = bcy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = acy * bcx;
            c = splitter * acy;
            ahi = c - (c - acy);
            alo = acy - ahi;
            c = splitter * bcx;
            bhi = c - (c - bcx);
            blo = bcx - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            B[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            B[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            B[2] = _j - (u3 - bvirt) + (_i - bvirt);
            B[3] = u3;

            var det = Estimate(4, B);
            var errbound = ccwerrboundB * detsum;
            if (det >= errbound || -det >= errbound) {
                return det;
            }

            bvirt = ax - acx;
            acxtail = ax - (acx + bvirt) + (bvirt - cx);
            bvirt = bx - bcx;
            bcxtail = bx - (bcx + bvirt) + (bvirt - cx);
            bvirt = ay - acy;
            acytail = ay - (acy + bvirt) + (bvirt - cy);
            bvirt = by - bcy;
            bcytail = by - (bcy + bvirt) + (bvirt - cy);

            if (acxtail == 0 && acytail == 0 && bcxtail == 0 && bcytail == 0) {
                return det;
            }

            errbound = ccwerrboundC * detsum + resulterrbound * Math.Abs(det);
            det += (acx * bcytail + bcy * acxtail) - (acy * bcxtail + bcx * acytail);
            if (det >= errbound || -det >= errbound) return det;

            s1 = acxtail * bcy;
            c = splitter * acxtail;
            ahi = c - (c - acxtail);
            alo = acxtail - ahi;
            c = splitter * bcy;
            bhi = c - (c - bcy);
            blo = bcy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = acytail * bcx;
            c = splitter * acytail;
            ahi = c - (c - acytail);
            alo = acytail - ahi;
            c = splitter * bcx;
            bhi = c - (c - bcx);
            blo = bcx - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            u[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            u[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            u[2] = _j - (u3 - bvirt) + (_i - bvirt);
            u[3] = u3;
            var C1len = Sum(4, B, 4, u, C1);

            s1 = acx * bcytail;
            c = splitter * acx;
            ahi = c - (c - acx);
            alo = acx - ahi;
            c = splitter * bcytail;
            bhi = c - (c - bcytail);
            blo = bcytail - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = acy * bcxtail;
            c = splitter * acy;
            ahi = c - (c - acy);
            alo = acy - ahi;
            c = splitter * bcxtail;
            bhi = c - (c - bcxtail);
            blo = bcxtail - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            u[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            u[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            u[2] = _j - (u3 - bvirt) + (_i - bvirt);
            u[3] = u3;
            var C2len = Sum(C1len, C1, 4, u, C2);

            s1 = acxtail * bcytail;
            c = splitter * acxtail;
            ahi = c - (c - acxtail);
            alo = acxtail - ahi;
            c = splitter * bcytail;
            bhi = c - (c - bcytail);
            blo = bcytail - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = acytail * bcxtail;
            c = splitter * acytail;
            ahi = c - (c - acytail);
            alo = acytail - ahi;
            c = splitter * bcxtail;
            bhi = c - (c - bcxtail);
            blo = bcxtail - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            u[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            u[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            u[2] = _j - (u3 - bvirt) + (_i - bvirt);
            u[3] = u3;
            var Dlen = Sum(C2len, C2, 4, u, D);

            return D[Dlen - 1];
        }
    }

    /// <summary>
    /// Robust 2D orientation test. Returns a positive value if the points a, b and c occur in counterclockwise order
    /// (c lies to the left of the directed line ab), a negative value if they occur in clockwise order (c lies to the
    /// right of ab), and zero if they are collinear. The result is also an approximation of twice the signed area of
    /// the triangle abc. Unlike Shewchuk's original code, the y axis is assumed to point downwards.
    /// </summary>
    public static double Orient2D(double ax, double ay, double bx, double by, double cx, double cy)
    {
        var detleft = (ay - cy) * (bx - cx);
        var detright = (ax - cx) * (by - cy);
        var det = detleft - detright;

        var detsum = Math.Abs(detleft + detright);
        if (Math.Abs(det) >= ccwerrboundA * detsum) return det;

        return -Orient2DState.Current.Orient2DAdapt(ax, ay, bx, by, cx, cy, detsum);
    }

    /// <summary>Simple, approximate, non-robust version of <see cref="Orient2D"/>. Use when robustness isn't needed.</summary>
    public static double Orient2DFast(double ax, double ay, double bx, double by, double cx, double cy)
    {
        return (ay - cy) * (bx - cx) - (ax - cx) * (by - cy);
    }
}
