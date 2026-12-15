// Port of robust-predicates/src/insphere.js (v3.0.3), translated from its compile.js macro expansion esm/insphere.js
// (identical to d3-main/node_modules/robust-predicates/esm/insphere.js). Statement order and floating-point operation
// order are preserved exactly; do not reformat the arithmetic.
using static D3Net.RobustPredicatesUtil;

namespace D3Net;

public static partial class RobustPredicates
{
    private static readonly double isperrboundA = (16 + 224 * epsilon) * epsilon;
    private static readonly double isperrboundB = (5 + 72 * epsilon) * epsilon;
    private static readonly double isperrboundC = (71 + 1408 * epsilon) * epsilon * epsilon;

    /// <summary>
    /// The module-level state of insphere.js (its preallocated expansion buffers and the internal functions that
    /// use them). JS has one copy per module; here there is one copy per thread so concurrent callers can't corrupt
    /// each other's buffers. The arithmetic is unaffected.
    /// </summary>
    private sealed class InSphereState
    {
        [ThreadStatic] private static InSphereState? current;

        internal static InSphereState Current => current ??= new InSphereState();

        internal double[] ab = Vec(4);
        internal double[] bc = Vec(4);
        internal double[] cd = Vec(4);
        internal double[] de = Vec(4);
        internal double[] ea = Vec(4);
        internal double[] ac = Vec(4);
        internal double[] bd = Vec(4);
        internal double[] ce = Vec(4);
        internal double[] da = Vec(4);
        internal double[] eb = Vec(4);

        internal double[] abc = Vec(24);
        internal double[] bcd = Vec(24);
        internal double[] cde = Vec(24);
        internal double[] dea = Vec(24);
        internal double[] eab = Vec(24);
        internal double[] abd = Vec(24);
        internal double[] bce = Vec(24);
        internal double[] cda = Vec(24);
        internal double[] deb = Vec(24);
        internal double[] eac = Vec(24);

        internal double[] adet = Vec(1152);
        internal double[] bdet = Vec(1152);
        internal double[] cdet = Vec(1152);
        internal double[] ddet = Vec(1152);
        internal double[] edet = Vec(1152);
        internal double[] abdet = Vec(2304);
        internal double[] cddet = Vec(2304);
        internal double[] cdedet = Vec(3456);
        internal double[] deter = Vec(5760);

        internal double[] _8 = Vec(8);
        internal double[] _8b = Vec(8);
        internal double[] _8c = Vec(8);
        internal double[] _16 = Vec(16);
        internal double[] _24 = Vec(24);
        internal double[] _48 = Vec(48);
        internal double[] _48b = Vec(48);
        internal double[] _96 = Vec(96);
        internal double[] _192 = Vec(192);
        internal double[] _384x = Vec(384);
        internal double[] _384y = Vec(384);
        internal double[] _384z = Vec(384);
        internal double[] _768 = Vec(768);

        internal int SumThreeScale(double[] a, double[] b, double[] c, double az, double bz, double cz, double[] @out)
        {
            return SumThree(
                Scale(4, a, az, _8), _8,
                Scale(4, b, bz, _8b), _8b,
                Scale(4, c, cz, _8c), _8c, _16, @out);
        }

        internal int LiftExact(int alen, double[] a, int blen, double[] b, int clen, double[] c, int dlen, double[] d, double x, double y, double z, double[] @out)
        {
            var len = Sum(
                Sum(alen, a, blen, b, _48), _48,
                Negate(Sum(clen, c, dlen, d, _48b), _48b), _48b, _96);

            return SumThree(
                Scale(Scale(len, _96, x, _192), _192, x, _384x), _384x,
                Scale(Scale(len, _96, y, _192), _192, y, _384y), _384y,
                Scale(Scale(len, _96, z, _192), _192, z, _384z), _384z, _768, @out);
        }

        internal double InSphereExact(double ax, double ay, double az, double bx, double by, double bz, double cx, double cy, double cz, double dx, double dy, double dz, double ex, double ey, double ez)
        {
            double bvirt, c, ahi, alo, bhi, blo, _i, _j, _0, s1, s0, t1, t0, u3;

            s1 = ax * by;
            c = splitter * ax;
            ahi = c - (c - ax);
            alo = ax - ahi;
            c = splitter * by;
            bhi = c - (c - by);
            blo = by - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = bx * ay;
            c = splitter * bx;
            ahi = c - (c - bx);
            alo = bx - ahi;
            c = splitter * ay;
            bhi = c - (c - ay);
            blo = ay - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ab[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ab[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            ab[2] = _j - (u3 - bvirt) + (_i - bvirt);
            ab[3] = u3;
            s1 = bx * cy;
            c = splitter * bx;
            ahi = c - (c - bx);
            alo = bx - ahi;
            c = splitter * cy;
            bhi = c - (c - cy);
            blo = cy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = cx * by;
            c = splitter * cx;
            ahi = c - (c - cx);
            alo = cx - ahi;
            c = splitter * by;
            bhi = c - (c - by);
            blo = by - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            bc[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            bc[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            bc[2] = _j - (u3 - bvirt) + (_i - bvirt);
            bc[3] = u3;
            s1 = cx * dy;
            c = splitter * cx;
            ahi = c - (c - cx);
            alo = cx - ahi;
            c = splitter * dy;
            bhi = c - (c - dy);
            blo = dy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = dx * cy;
            c = splitter * dx;
            ahi = c - (c - dx);
            alo = dx - ahi;
            c = splitter * cy;
            bhi = c - (c - cy);
            blo = cy - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            cd[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            cd[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            cd[2] = _j - (u3 - bvirt) + (_i - bvirt);
            cd[3] = u3;
            s1 = dx * ey;
            c = splitter * dx;
            ahi = c - (c - dx);
            alo = dx - ahi;
            c = splitter * ey;
            bhi = c - (c - ey);
            blo = ey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = ex * dy;
            c = splitter * ex;
            ahi = c - (c - ex);
            alo = ex - ahi;
            c = splitter * dy;
            bhi = c - (c - dy);
            blo = dy - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            de[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            de[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            de[2] = _j - (u3 - bvirt) + (_i - bvirt);
            de[3] = u3;
            s1 = ex * ay;
            c = splitter * ex;
            ahi = c - (c - ex);
            alo = ex - ahi;
            c = splitter * ay;
            bhi = c - (c - ay);
            blo = ay - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = ax * ey;
            c = splitter * ax;
            ahi = c - (c - ax);
            alo = ax - ahi;
            c = splitter * ey;
            bhi = c - (c - ey);
            blo = ey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ea[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ea[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            ea[2] = _j - (u3 - bvirt) + (_i - bvirt);
            ea[3] = u3;
            s1 = ax * cy;
            c = splitter * ax;
            ahi = c - (c - ax);
            alo = ax - ahi;
            c = splitter * cy;
            bhi = c - (c - cy);
            blo = cy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = cx * ay;
            c = splitter * cx;
            ahi = c - (c - cx);
            alo = cx - ahi;
            c = splitter * ay;
            bhi = c - (c - ay);
            blo = ay - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ac[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ac[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            ac[2] = _j - (u3 - bvirt) + (_i - bvirt);
            ac[3] = u3;
            s1 = bx * dy;
            c = splitter * bx;
            ahi = c - (c - bx);
            alo = bx - ahi;
            c = splitter * dy;
            bhi = c - (c - dy);
            blo = dy - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = dx * by;
            c = splitter * dx;
            ahi = c - (c - dx);
            alo = dx - ahi;
            c = splitter * by;
            bhi = c - (c - by);
            blo = by - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            bd[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            bd[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            bd[2] = _j - (u3 - bvirt) + (_i - bvirt);
            bd[3] = u3;
            s1 = cx * ey;
            c = splitter * cx;
            ahi = c - (c - cx);
            alo = cx - ahi;
            c = splitter * ey;
            bhi = c - (c - ey);
            blo = ey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = ex * cy;
            c = splitter * ex;
            ahi = c - (c - ex);
            alo = ex - ahi;
            c = splitter * cy;
            bhi = c - (c - cy);
            blo = cy - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ce[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ce[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            ce[2] = _j - (u3 - bvirt) + (_i - bvirt);
            ce[3] = u3;
            s1 = dx * ay;
            c = splitter * dx;
            ahi = c - (c - dx);
            alo = dx - ahi;
            c = splitter * ay;
            bhi = c - (c - ay);
            blo = ay - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = ax * dy;
            c = splitter * ax;
            ahi = c - (c - ax);
            alo = ax - ahi;
            c = splitter * dy;
            bhi = c - (c - dy);
            blo = dy - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            da[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            da[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            da[2] = _j - (u3 - bvirt) + (_i - bvirt);
            da[3] = u3;
            s1 = ex * by;
            c = splitter * ex;
            ahi = c - (c - ex);
            alo = ex - ahi;
            c = splitter * by;
            bhi = c - (c - by);
            blo = by - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = bx * ey;
            c = splitter * bx;
            ahi = c - (c - bx);
            alo = bx - ahi;
            c = splitter * ey;
            bhi = c - (c - ey);
            blo = ey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            eb[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            eb[1] = _0 - (_i + bvirt) + (bvirt - t1);
            u3 = _j + _i;
            bvirt = u3 - _j;
            eb[2] = _j - (u3 - bvirt) + (_i - bvirt);
            eb[3] = u3;

            var abclen = SumThreeScale(ab, bc, ac, cz, az, -bz, abc);
            var bcdlen = SumThreeScale(bc, cd, bd, dz, bz, -cz, bcd);
            var cdelen = SumThreeScale(cd, de, ce, ez, cz, -dz, cde);
            var dealen = SumThreeScale(de, ea, da, az, dz, -ez, dea);
            var eablen = SumThreeScale(ea, ab, eb, bz, ez, -az, eab);
            var abdlen = SumThreeScale(ab, bd, da, dz, az, bz, abd);
            var bcelen = SumThreeScale(bc, ce, eb, ez, bz, cz, bce);
            var cdalen = SumThreeScale(cd, da, ac, az, cz, dz, cda);
            var deblen = SumThreeScale(de, eb, bd, bz, dz, ez, deb);
            var eaclen = SumThreeScale(ea, ac, ce, cz, ez, az, eac);

            var deterlen = SumThree(
                LiftExact(cdelen, cde, bcelen, bce, deblen, deb, bcdlen, bcd, ax, ay, az, adet), adet,
                LiftExact(dealen, dea, cdalen, cda, eaclen, eac, cdelen, cde, bx, by, bz, bdet), bdet,
                SumThree(
                    LiftExact(eablen, eab, deblen, deb, abdlen, abd, dealen, dea, cx, cy, cz, cdet), cdet,
                    LiftExact(abclen, abc, eaclen, eac, bcelen, bce, eablen, eab, dx, dy, dz, ddet), ddet,
                    LiftExact(bcdlen, bcd, abdlen, abd, cdalen, cda, abclen, abc, ex, ey, ez, edet), edet, cddet, cdedet), cdedet, abdet, deter);

            return deter[deterlen - 1];
        }

        internal double[] xdet = Vec(96);
        internal double[] ydet = Vec(96);
        internal double[] zdet = Vec(96);
        internal double[] fin = Vec(1152);

        internal int LiftAdapt(double[] a, double[] b, double[] c, double az, double bz, double cz, double x, double y, double z, double[] @out)
        {
            var len = SumThreeScale(a, b, c, az, bz, cz, _24);
            return SumThree(
                Scale(Scale(len, _24, x, _48), _48, x, xdet), xdet,
                Scale(Scale(len, _24, y, _48), _48, y, ydet), ydet,
                Scale(Scale(len, _24, z, _48), _48, z, zdet), zdet, _192, @out);
        }

        internal double InSphereAdapt(double ax, double ay, double az, double bx, double by, double bz, double cx, double cy, double cz, double dx, double dy, double dz, double ex, double ey, double ez, double permanent)
        {
            double ab3, bc3, cd3, da3, ac3, bd3;

            double aextail, bextail, cextail, dextail;
            double aeytail, beytail, ceytail, deytail;
            double aeztail, beztail, ceztail, deztail;

            double bvirt, c, ahi, alo, bhi, blo, _i, _j, _0, s1, s0, t1, t0;

            var aex = ax - ex;
            var bex = bx - ex;
            var cex = cx - ex;
            var dex = dx - ex;
            var aey = ay - ey;
            var bey = by - ey;
            var cey = cy - ey;
            var dey = dy - ey;
            var aez = az - ez;
            var bez = bz - ez;
            var cez = cz - ez;
            var dez = dz - ez;

            s1 = aex * bey;
            c = splitter * aex;
            ahi = c - (c - aex);
            alo = aex - ahi;
            c = splitter * bey;
            bhi = c - (c - bey);
            blo = bey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = bex * aey;
            c = splitter * bex;
            ahi = c - (c - bex);
            alo = bex - ahi;
            c = splitter * aey;
            bhi = c - (c - aey);
            blo = aey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ab[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ab[1] = _0 - (_i + bvirt) + (bvirt - t1);
            ab3 = _j + _i;
            bvirt = ab3 - _j;
            ab[2] = _j - (ab3 - bvirt) + (_i - bvirt);
            ab[3] = ab3;
            s1 = bex * cey;
            c = splitter * bex;
            ahi = c - (c - bex);
            alo = bex - ahi;
            c = splitter * cey;
            bhi = c - (c - cey);
            blo = cey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = cex * bey;
            c = splitter * cex;
            ahi = c - (c - cex);
            alo = cex - ahi;
            c = splitter * bey;
            bhi = c - (c - bey);
            blo = bey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            bc[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            bc[1] = _0 - (_i + bvirt) + (bvirt - t1);
            bc3 = _j + _i;
            bvirt = bc3 - _j;
            bc[2] = _j - (bc3 - bvirt) + (_i - bvirt);
            bc[3] = bc3;
            s1 = cex * dey;
            c = splitter * cex;
            ahi = c - (c - cex);
            alo = cex - ahi;
            c = splitter * dey;
            bhi = c - (c - dey);
            blo = dey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = dex * cey;
            c = splitter * dex;
            ahi = c - (c - dex);
            alo = dex - ahi;
            c = splitter * cey;
            bhi = c - (c - cey);
            blo = cey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            cd[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            cd[1] = _0 - (_i + bvirt) + (bvirt - t1);
            cd3 = _j + _i;
            bvirt = cd3 - _j;
            cd[2] = _j - (cd3 - bvirt) + (_i - bvirt);
            cd[3] = cd3;
            s1 = dex * aey;
            c = splitter * dex;
            ahi = c - (c - dex);
            alo = dex - ahi;
            c = splitter * aey;
            bhi = c - (c - aey);
            blo = aey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = aex * dey;
            c = splitter * aex;
            ahi = c - (c - aex);
            alo = aex - ahi;
            c = splitter * dey;
            bhi = c - (c - dey);
            blo = dey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            da[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            da[1] = _0 - (_i + bvirt) + (bvirt - t1);
            da3 = _j + _i;
            bvirt = da3 - _j;
            da[2] = _j - (da3 - bvirt) + (_i - bvirt);
            da[3] = da3;
            s1 = aex * cey;
            c = splitter * aex;
            ahi = c - (c - aex);
            alo = aex - ahi;
            c = splitter * cey;
            bhi = c - (c - cey);
            blo = cey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = cex * aey;
            c = splitter * cex;
            ahi = c - (c - cex);
            alo = cex - ahi;
            c = splitter * aey;
            bhi = c - (c - aey);
            blo = aey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            ac[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            ac[1] = _0 - (_i + bvirt) + (bvirt - t1);
            ac3 = _j + _i;
            bvirt = ac3 - _j;
            ac[2] = _j - (ac3 - bvirt) + (_i - bvirt);
            ac[3] = ac3;
            s1 = bex * dey;
            c = splitter * bex;
            ahi = c - (c - bex);
            alo = bex - ahi;
            c = splitter * dey;
            bhi = c - (c - dey);
            blo = dey - bhi;
            s0 = alo * blo - (s1 - ahi * bhi - alo * bhi - ahi * blo);
            t1 = dex * bey;
            c = splitter * dex;
            ahi = c - (c - dex);
            alo = dex - ahi;
            c = splitter * bey;
            bhi = c - (c - bey);
            blo = bey - bhi;
            t0 = alo * blo - (t1 - ahi * bhi - alo * bhi - ahi * blo);
            _i = s0 - t0;
            bvirt = s0 - _i;
            bd[0] = s0 - (_i + bvirt) + (bvirt - t0);
            _j = s1 + _i;
            bvirt = _j - s1;
            _0 = s1 - (_j - bvirt) + (_i - bvirt);
            _i = _0 - t1;
            bvirt = _0 - _i;
            bd[1] = _0 - (_i + bvirt) + (bvirt - t1);
            bd3 = _j + _i;
            bvirt = bd3 - _j;
            bd[2] = _j - (bd3 - bvirt) + (_i - bvirt);
            bd[3] = bd3;

            var finlen = Sum(
                Sum(
                    Negate(LiftAdapt(bc, cd, bd, dez, bez, -cez, aex, aey, aez, adet), adet), adet,
                    LiftAdapt(cd, da, ac, aez, cez, dez, bex, bey, bez, bdet), bdet, abdet), abdet,
                Sum(
                    Negate(LiftAdapt(da, ab, bd, bez, dez, aez, cex, cey, cez, cdet), cdet), cdet,
                    LiftAdapt(ab, bc, ac, cez, aez, -bez, dex, dey, dez, ddet), ddet, cddet), cddet, fin);

            var det = Estimate(finlen, fin);
            var errbound = isperrboundB * permanent;
            if (det >= errbound || -det >= errbound) {
                return det;
            }

            bvirt = ax - aex;
            aextail = ax - (aex + bvirt) + (bvirt - ex);
            bvirt = ay - aey;
            aeytail = ay - (aey + bvirt) + (bvirt - ey);
            bvirt = az - aez;
            aeztail = az - (aez + bvirt) + (bvirt - ez);
            bvirt = bx - bex;
            bextail = bx - (bex + bvirt) + (bvirt - ex);
            bvirt = by - bey;
            beytail = by - (bey + bvirt) + (bvirt - ey);
            bvirt = bz - bez;
            beztail = bz - (bez + bvirt) + (bvirt - ez);
            bvirt = cx - cex;
            cextail = cx - (cex + bvirt) + (bvirt - ex);
            bvirt = cy - cey;
            ceytail = cy - (cey + bvirt) + (bvirt - ey);
            bvirt = cz - cez;
            ceztail = cz - (cez + bvirt) + (bvirt - ez);
            bvirt = dx - dex;
            dextail = dx - (dex + bvirt) + (bvirt - ex);
            bvirt = dy - dey;
            deytail = dy - (dey + bvirt) + (bvirt - ey);
            bvirt = dz - dez;
            deztail = dz - (dez + bvirt) + (bvirt - ez);
            if (aextail == 0 && aeytail == 0 && aeztail == 0 &&
                bextail == 0 && beytail == 0 && beztail == 0 &&
                cextail == 0 && ceytail == 0 && ceztail == 0 &&
                dextail == 0 && deytail == 0 && deztail == 0) {
                return det;
            }

            errbound = isperrboundC * permanent + resulterrbound * Math.Abs(det);

            var abeps = (aex * beytail + bey * aextail) - (aey * bextail + bex * aeytail);
            var bceps = (bex * ceytail + cey * bextail) - (bey * cextail + cex * beytail);
            var cdeps = (cex * deytail + dey * cextail) - (cey * dextail + dex * ceytail);
            var daeps = (dex * aeytail + aey * dextail) - (dey * aextail + aex * deytail);
            var aceps = (aex * ceytail + cey * aextail) - (aey * cextail + cex * aeytail);
            var bdeps = (bex * deytail + dey * bextail) - (bey * dextail + dex * beytail);
            det +=
                (((bex * bex + bey * bey + bez * bez) * ((cez * daeps + dez * aceps + aez * cdeps) +
                (ceztail * da3 + deztail * ac3 + aeztail * cd3)) + (dex * dex + dey * dey + dez * dez) *
                ((aez * bceps - bez * aceps + cez * abeps) + (aeztail * bc3 - beztail * ac3 + ceztail * ab3))) -
                ((aex * aex + aey * aey + aez * aez) * ((bez * cdeps - cez * bdeps + dez * bceps) +
                (beztail * cd3 - ceztail * bd3 + deztail * bc3)) + (cex * cex + cey * cey + cez * cez) *
                ((dez * abeps + aez * bdeps + bez * daeps) + (deztail * ab3 + aeztail * bd3 + beztail * da3)))) +
                2 * (((bex * bextail + bey * beytail + bez * beztail) * (cez * da3 + dez * ac3 + aez * cd3) +
                (dex * dextail + dey * deytail + dez * deztail) * (aez * bc3 - bez * ac3 + cez * ab3)) -
                ((aex * aextail + aey * aeytail + aez * aeztail) * (bez * cd3 - cez * bd3 + dez * bc3) +
                (cex * cextail + cey * ceytail + cez * ceztail) * (dez * ab3 + aez * bd3 + bez * da3)));

            if (det >= errbound || -det >= errbound) {
                return det;
            }

            return InSphereExact(ax, ay, az, bx, by, bz, cx, cy, cz, dx, dy, dz, ex, ey, ez);
        }
    }

    /// <summary>
    /// Robust 3D in-sphere test. Returns a positive value if the point e lies outside the sphere passing through a, b,
    /// c and d, a negative value if it lies inside, and zero if the five points are cospherical. The points a, b, c and
    /// d must have a positive orientation (as defined by <see cref="Orient3D"/>), or the sign of the result will be
    /// reversed.
    /// </summary>
    public static double InSphere(double ax, double ay, double az, double bx, double by, double bz, double cx, double cy, double cz, double dx, double dy, double dz, double ex, double ey, double ez)
    {
        var aex = ax - ex;
        var bex = bx - ex;
        var cex = cx - ex;
        var dex = dx - ex;
        var aey = ay - ey;
        var bey = by - ey;
        var cey = cy - ey;
        var dey = dy - ey;
        var aez = az - ez;
        var bez = bz - ez;
        var cez = cz - ez;
        var dez = dz - ez;

        var aexbey = aex * bey;
        var bexaey = bex * aey;
        var ab = aexbey - bexaey;
        var bexcey = bex * cey;
        var cexbey = cex * bey;
        var bc = bexcey - cexbey;
        var cexdey = cex * dey;
        var dexcey = dex * cey;
        var cd = cexdey - dexcey;
        var dexaey = dex * aey;
        var aexdey = aex * dey;
        var da = dexaey - aexdey;
        var aexcey = aex * cey;
        var cexaey = cex * aey;
        var ac = aexcey - cexaey;
        var bexdey = bex * dey;
        var dexbey = dex * bey;
        var bd = bexdey - dexbey;

        var alift = aex * aex + aey * aey + aez * aez;
        var blift = bex * bex + bey * bey + bez * bez;
        var clift = cex * cex + cey * cey + cez * cez;
        var dlift = dex * dex + dey * dey + dez * dez;

        var det =
            (clift * (dez * ab + aez * bd + bez * da) - dlift * (aez * bc - bez * ac + cez * ab)) +
            (alift * (bez * cd - cez * bd + dez * bc) - blift * (cez * da + dez * ac + aez * cd));

        var aezplus = Math.Abs(aez);
        var bezplus = Math.Abs(bez);
        var cezplus = Math.Abs(cez);
        var dezplus = Math.Abs(dez);
        var aexbeyplus = Math.Abs(aexbey) + Math.Abs(bexaey);
        var bexceyplus = Math.Abs(bexcey) + Math.Abs(cexbey);
        var cexdeyplus = Math.Abs(cexdey) + Math.Abs(dexcey);
        var dexaeyplus = Math.Abs(dexaey) + Math.Abs(aexdey);
        var aexceyplus = Math.Abs(aexcey) + Math.Abs(cexaey);
        var bexdeyplus = Math.Abs(bexdey) + Math.Abs(dexbey);
        var permanent =
            (cexdeyplus * bezplus + bexdeyplus * cezplus + bexceyplus * dezplus) * alift +
            (dexaeyplus * cezplus + aexceyplus * dezplus + cexdeyplus * aezplus) * blift +
            (aexbeyplus * dezplus + bexdeyplus * aezplus + dexaeyplus * bezplus) * clift +
            (bexceyplus * aezplus + aexceyplus * bezplus + aexbeyplus * cezplus) * dlift;

        var errbound = isperrboundA * permanent;
        if (det > errbound || -det > errbound) {
            return det;
        }
        return -InSphereState.Current.InSphereAdapt(ax, ay, az, bx, by, bz, cx, cy, cz, dx, dy, dz, ex, ey, ez, permanent);
    }

    /// <summary>Simple, approximate, non-robust version of <see cref="InSphere"/>. Use when robustness isn't needed.</summary>
    public static double InSphereFast(double ax, double ay, double az, double bx, double by, double bz, double cx, double cy, double cz, double dx, double dy, double dz, double ex, double ey, double ez)
    {
        var aex = ax - ex;
        var bex = bx - ex;
        var cex = cx - ex;
        var dex = dx - ex;
        var aey = ay - ey;
        var bey = by - ey;
        var cey = cy - ey;
        var dey = dy - ey;
        var aez = az - ez;
        var bez = bz - ez;
        var cez = cz - ez;
        var dez = dz - ez;

        var ab = aex * bey - bex * aey;
        var bc = bex * cey - cex * bey;
        var cd = cex * dey - dex * cey;
        var da = dex * aey - aex * dey;
        var ac = aex * cey - cex * aey;
        var bd = bex * dey - dex * bey;

        var abc = aez * bc - bez * ac + cez * ab;
        var bcd = bez * cd - cez * bd + dez * bc;
        var cda = cez * da + dez * ac + aez * cd;
        var dab = dez * ab + aez * bd + bez * da;

        var alift = aex * aex + aey * aey + aez * aez;
        var blift = bex * bex + bey * bey + bez * bez;
        var clift = cex * cex + cey * cey + cez * cez;
        var dlift = dex * dex + dey * dey + dez * dez;

        return (clift * dab - dlift * abc) + (alift * bcd - blift * cda);
    }
}
