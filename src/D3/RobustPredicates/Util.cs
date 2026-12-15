// Port of robust-predicates/src/util.js (v3.0.3), translated from its compile.js macro expansion esm/util.js
// (identical to d3-main/node_modules/robust-predicates/esm/util.js). Floating-point operation order is preserved.
namespace D3Net;

/// <summary>Expansion arithmetic helpers shared by the robust predicates (robust-predicates/src/util.js).</summary>
internal static class RobustPredicatesUtil
{
    internal static readonly double epsilon = 1.1102230246251565e-16;
    internal static readonly double splitter = 134217729;
    internal static readonly double resulterrbound = (3 + 8 * epsilon) * epsilon;

    // fast_expansion_sum_zeroelim routine from original code
    internal static int Sum(int elen, double[] e, int flen, double[] f, double[] h)
    {
        double Q, Qnew, hh, bvirt;
        var enow = e[0];
        var fnow = f[0];
        var eindex = 0;
        var findex = 0;
        if ((fnow > enow) == (fnow > -enow)) {
            Q = enow;
            enow = At(e, ++eindex);
        } else {
            Q = fnow;
            fnow = At(f, ++findex);
        }
        var hindex = 0;
        if (eindex < elen && findex < flen) {
            if ((fnow > enow) == (fnow > -enow)) {
                Qnew = enow + Q;
                hh = Q - (Qnew - enow);
                enow = At(e, ++eindex);
            } else {
                Qnew = fnow + Q;
                hh = Q - (Qnew - fnow);
                fnow = At(f, ++findex);
            }
            Q = Qnew;
            if (hh != 0) {
                h[hindex++] = hh;
            }
            while (eindex < elen && findex < flen) {
                if ((fnow > enow) == (fnow > -enow)) {
                    Qnew = Q + enow;
                    bvirt = Qnew - Q;
                    hh = Q - (Qnew - bvirt) + (enow - bvirt);
                    enow = At(e, ++eindex);
                } else {
                    Qnew = Q + fnow;
                    bvirt = Qnew - Q;
                    hh = Q - (Qnew - bvirt) + (fnow - bvirt);
                    fnow = At(f, ++findex);
                }
                Q = Qnew;
                if (hh != 0) {
                    h[hindex++] = hh;
                }
            }
        }
        while (eindex < elen) {
            Qnew = Q + enow;
            bvirt = Qnew - Q;
            hh = Q - (Qnew - bvirt) + (enow - bvirt);
            enow = At(e, ++eindex);
            Q = Qnew;
            if (hh != 0) {
                h[hindex++] = hh;
            }
        }
        while (findex < flen) {
            Qnew = Q + fnow;
            bvirt = Qnew - Q;
            hh = Q - (Qnew - bvirt) + (fnow - bvirt);
            fnow = At(f, ++findex);
            Q = Qnew;
            if (hh != 0) {
                h[hindex++] = hh;
            }
        }
        if (Q != 0 || hindex == 0) {
            h[hindex++] = Q;
        }
        return hindex;
    }

    internal static int SumThree(int alen, double[] a, int blen, double[] b, int clen, double[] c, double[] tmp, double[] @out)
    {
        return Sum(Sum(alen, a, blen, b, tmp), tmp, clen, c, @out);
    }

    // scale_expansion_zeroelim routine from oritinal code
    internal static int Scale(int elen, double[] e, double b, double[] h)
    {
        double Q, sum, hh, product1, product0;
        double bvirt, c, ahi, alo, bhi, blo;

        c = splitter * b;
        bhi = c - (c - b);
        blo = b - bhi;
        var enow = e[0];
        Q = enow * b;
        c = splitter * enow;
        ahi = c - (c - enow);
        alo = enow - ahi;
        hh = alo * blo - (Q - ahi * bhi - alo * bhi - ahi * blo);
        var hindex = 0;
        if (hh != 0) {
            h[hindex++] = hh;
        }
        for (var i = 1; i < elen; i++) {
            enow = e[i];
            product1 = enow * b;
            c = splitter * enow;
            ahi = c - (c - enow);
            alo = enow - ahi;
            product0 = alo * blo - (product1 - ahi * bhi - alo * bhi - ahi * blo);
            sum = Q + product0;
            bvirt = sum - Q;
            hh = Q - (sum - bvirt) + (product0 - bvirt);
            if (hh != 0) {
                h[hindex++] = hh;
            }
            Q = product1 + sum;
            hh = sum - (Q - product1);
            if (hh != 0) {
                h[hindex++] = hh;
            }
        }
        if (Q != 0 || hindex == 0) {
            h[hindex++] = Q;
        }
        return hindex;
    }

    internal static int Negate(int elen, double[] e)
    {
        for (var i = 0; i < elen; i++) e[i] = -e[i];
        return elen;
    }

    internal static double Estimate(int elen, double[] e)
    {
        var Q = e[0];
        for (var i = 1; i < elen; i++) Q += e[i];
        return Q;
    }

    internal static double[] Vec(int n)
    {
        return new double[n];
    }


    /// <summary>JS typed-array read: out-of-range indices yield undefined, which is NaN as a number.</summary>
    private static double At(double[] a, int i) => (uint)i < (uint)a.Length ? a[i] : double.NaN;
}
