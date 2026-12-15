// JS-semantics helpers (no D3 source file): bit-exact ports of the math routines V8 uses for Math.*
// (V8 src/base/ieee754.cc, itself adapted from fdlibm 5.3 / FreeBSD msun). Copyright of the original algorithms:
// Copyright (C) 1993-2004 by Sun Microsystems, Inc. All rights reserved. Developed at SunPro, a Sun Microsystems,
// Inc. business. Permission to use, copy, modify, and distribute this software is freely granted, provided that
// this notice is preserved.
//
// .NET's System.Math delegates to the platform C library, whose results differ from V8's in the last bit for
// roughly 1–35 % of arguments (measured on macOS: exp 7 %, sin 4 %, tan 37 %, cbrt 11 %...). JS results computed by
// D3 must be reproducible bit for bit, so every module uses Js.Exp/Js.Sin/... which call these ports.
namespace D3Net;

/// <summary>Bit-exact ports of V8's fdlibm-derived math functions. Use through the <see cref="Js"/> wrappers.</summary>
internal static class Fdlibm
{
    // ---------------------------------------------------------------------------------------------------------------
    // Word access (fdlibm __HI / __LO / INSERT_WORDS)
    // ---------------------------------------------------------------------------------------------------------------

    private static int Hi(double x) => (int)(BitConverter.DoubleToInt64Bits(x) >> 32);

    private static uint Lo(double x) => (uint)BitConverter.DoubleToInt64Bits(x);

    private static double FromWords(int hi, uint lo) => BitConverter.Int64BitsToDouble(((long)hi << 32) | lo);

    private static double WithHi(double x, int hi) => FromWords(hi, Lo(x));

    private static double WithLo(double x, uint lo) => FromWords(Hi(x), lo);

    /// <summary>
    /// When true (default), reproduces V8 as compiled for arm64 (Apple Silicon, ARM Linux/Windows — the node used to
    /// verify this port): clang's default <c>-ffp-contract=on</c> fuses <c>a*b+c</c> inside one C expression into a
    /// single fused multiply-add, which changes the last bit of ~0.5 % of results. When false, reproduces V8 on x64
    /// (no contraction). Every candidate site uses <see cref="Mad"/>, placed exactly where clang contracts (the left
    /// operand's multiplication first, then the right one's; compound <c>+=</c> included).
    /// </summary>
    internal static bool FmaContraction = true;

    /// <summary>a*b + c, fused (one rounding) when <see cref="FmaContraction"/> is on, else two roundings.</summary>
    internal static double Mad(double a, double b, double c) =>
        FmaContraction ? System.Math.FusedMultiplyAdd(a, b, c) : a * b + c;

    private const double One = 1.0, Half = 0.5, Zero = 0.0, Huge = 1.0e300, Tiny = 1.0e-300;
    private const double Two54 = 1.80143985094819840000e+16;
    private const double Ln2Hi = 6.93147180369123816490e-01; // 0x3fe62e42, 0xfee00000
    private const double Ln2Lo = 1.90821492927058770002e-10; // 0x3dea39ef, 0x35793c76
    private const double InvLn2 = 1.44269504088896338700e+00; // 0x3ff71547, 0x652b82fe

    // ---------------------------------------------------------------------------------------------------------------
    // exp
    // ---------------------------------------------------------------------------------------------------------------

    private const double OThreshold = 7.09782712893383973096e+02; // 0x40862E42, 0xFEFA39EF
    private const double UThreshold = -7.45133219101941108420e+02; // 0xc0874910, 0xD52D3051
    private const double Twom1000 = 9.33263618503218878990e-302; // 2**-1000
    private const double P1 = 1.66666666666666019037e-01; // 0x3FC55555, 0x5555553E
    private const double P2 = -2.77777777770155933842e-03; // 0xBF66C16C, 0x16BEBD93
    private const double P3 = 6.61375632143793436117e-05; // 0x3F11566A, 0xAF25DE2C
    private const double P4 = -1.65339022054652515390e-06; // 0xBEBBBD41, 0xC5D26BF1
    private const double P5 = 4.13813679705723846039e-08; // 0x3E663769, 0x72BEA4D0

    /// <summary>fdlibm/FreeBSD e_exp.c (V8 <c>ieee754::exp</c>).</summary>
    public static double Exp(double x)
    {
        double y, hi = 0, lo = 0, c, t, twopk;
        int k = 0;
        int hx = Hi(x);
        int xsb = (hx >> 31) & 1; // sign bit of x
        hx &= 0x7fffffff; // high word of |x|

        // filter out non-finite argument
        if (hx >= 0x40862E42)
        {
            // if |x|>=709.78...
            if (hx >= 0x7ff00000)
            {
                if (((hx & 0xfffff) | (int)Lo(x)) != 0) return x + x; // NaN
                return xsb == 0 ? x : 0.0; // exp(+-inf)={inf,0}
            }
            if (x > OThreshold) return double.PositiveInfinity; // overflow
            if (x < UThreshold) return 0; // underflow
        }

        // argument reduction
        if (hx > 0x3fd62e42)
        {
            // if  |x| > 0.5 ln2
            if (hx < 0x3FF0A2B2)
            {
                // and |x| < 1.5 ln2
                // V8: "We special case exp(1) here to return the correct value of E, as the computation below would
                // get the last bit wrong."
                if (x == 1.0) return 2.718281828459045; // E
                hi = x - (xsb == 0 ? Ln2Hi : -Ln2Hi);
                lo = xsb == 0 ? Ln2Lo : -Ln2Lo;
                k = 1 - xsb - xsb;
            }
            else
            {
                k = (int)Mad(InvLn2, x, xsb == 0 ? 0.5 : -0.5);
                t = k;
                hi = Mad(-t, Ln2Hi, x); // t*ln2HI is exact here
                lo = t * Ln2Lo;
            }
            x = hi - lo;
        }
        else if (hx < 0x3e300000)
        {
            // when |x|<2**-28
            if (Huge + x > One) return One + x; // trigger inexact
        }
        else
        {
            k = 0;
        }

        // x is now in primary range
        t = x * x;
        if (k >= -1021) twopk = FromWords(0x3ff00000 + (k << 20), 0);
        else twopk = FromWords(0x3ff00000 + ((k + 1000) << 20), 0);
        c = Mad(-t, Mad(t, Mad(t, Mad(t, Mad(t, P5, P4), P3), P2), P1), x);
        if (k == 0) return One - ((x * c) / (c - 2.0) - x);
        y = One - ((lo - (x * c) / (2.0 - c)) - hi);
        if (k >= -1021)
        {
            if (k == 1024) return y * 2.0 * 8.98846567431158e307; // 0x1p1023
            return y * twopk;
        }
        return y * twopk * Twom1000;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // log, log2, log10, log1p
    // ---------------------------------------------------------------------------------------------------------------

    private const double Lg1 = 6.666666666666735130e-01; // 3FE55555 55555593
    private const double Lg2 = 3.999999999940941908e-01; // 3FD99999 9997FA04
    private const double Lg3 = 2.857142874366239149e-01; // 3FD24924 94229359
    private const double Lg4 = 2.222219843214978396e-01; // 3FCC71C5 1D8E78AF
    private const double Lg5 = 1.818357216161805012e-01; // 3FC74664 96CB03DE
    private const double Lg6 = 1.531383769920937332e-01; // 3FC39A09 D078C69F
    private const double Lg7 = 1.479819860511658591e-01; // 3FC2F112 DF3E5244

    /// <summary>fdlibm e_log.c (V8 <c>ieee754::log</c>).</summary>
    public static double Log(double x)
    {
        double hfsq, f, s, z, r, w, t1, t2, dk;
        int k, hx, i, j;
        uint lx;

        hx = Hi(x);
        lx = Lo(x);

        k = 0;
        if (hx < 0x00100000)
        {
            // x < 2**-1022
            if (((hx & 0x7fffffff) | (int)lx) == 0) return double.NegativeInfinity; // log(+-0)=-inf
            if (hx < 0) return double.NaN; // log(-#) = NaN
            k -= 54;
            x *= Two54; // subnormal number, scale up x
            hx = Hi(x);
        }
        if (hx >= 0x7ff00000) return x + x;
        k += (hx >> 20) - 1023;
        hx &= 0x000fffff;
        i = (hx + 0x95f64) & 0x100000;
        x = WithHi(x, hx | (i ^ 0x3ff00000)); // normalize x or x/2
        k += i >> 20;
        f = x - 1.0;
        if ((0x000fffff & (2 + hx)) < 3)
        {
            // -2**-20 <= f < 2**-20
            if (f == Zero)
            {
                if (k == 0) return Zero;
                dk = k;
                return Mad(dk, Ln2Hi, dk * Ln2Lo);
            }
            r = f * f * Mad(-0.33333333333333333, f, 0.5);
            if (k == 0) return f - r;
            dk = k;
            return Mad(dk, Ln2Hi, -(Mad(-dk, Ln2Lo, r) - f));
        }
        s = f / (2.0 + f);
        dk = k;
        z = s * s;
        i = hx - 0x6147a;
        w = z * z;
        j = 0x6b851 - hx;
        t1 = w * Mad(w, Mad(w, Lg6, Lg4), Lg2);
        t2 = z * Mad(w, Mad(w, Mad(w, Lg7, Lg5), Lg3), Lg1);
        i |= j;
        r = t2 + t1;
        if (i > 0)
        {
            hfsq = 0.5 * f * f;
            if (k == 0) return f - Mad(-s, hfsq + r, hfsq);
            return Mad(dk, Ln2Hi, -((hfsq - Mad(s, hfsq + r, dk * Ln2Lo)) - f));
        }
        if (k == 0) return Mad(-s, f - r, f);
        return Mad(dk, Ln2Hi, -(Mad(s, f - r, -(dk * Ln2Lo)) - f));
    }

    /// <summary>FreeBSD k_log.h k_log1p: log(1+f) - f + f*f/2 for f in [sqrt(2)/2-1, sqrt(2)-1].</summary>
    private static double KLog1p(double f)
    {
        double s = f / (2.0 + f);
        double z = s * s;
        double w = z * z;
        double t1 = w * Mad(w, Mad(w, Lg6, Lg4), Lg2);
        double t2 = z * Mad(w, Mad(w, Mad(w, Lg7, Lg5), Lg3), Lg1);
        double r = t2 + t1;
        double hfsq = 0.5 * f * f;
        return s * (hfsq + r);
    }

    private const double Ivln2Hi = 1.44269504072144627571e+00; // 0x3ff71547, 0x65200000
    private const double Ivln2Lo = 1.67517131648865118353e-10; // 0x3de705fc, 0x2eefa200

    /// <summary>FreeBSD e_log2.c (V8 <c>ieee754::log2</c>).</summary>
    public static double Log2(double x)
    {
        double f, hfsq, hi, lo, r, valHi, valLo, w, y;
        int i, k, hx;
        uint lx;

        hx = Hi(x);
        lx = Lo(x);

        k = 0;
        if (hx < 0x00100000)
        {
            // x < 2**-1022
            if (((hx & 0x7fffffff) | (int)lx) == 0) return double.NegativeInfinity; // log(+-0)=-inf
            if (hx < 0) return double.NaN; // log(-#) = NaN
            k -= 54;
            x *= Two54; // subnormal number, scale up x
            hx = Hi(x);
        }
        if (hx >= 0x7ff00000) return x + x;
        if (hx == 0x3ff00000 && lx == 0) return Zero; // log(1) = +0
        k += (hx >> 20) - 1023;
        hx &= 0x000fffff;
        i = (hx + 0x95f64) & 0x100000;
        x = WithHi(x, hx | (i ^ 0x3ff00000)); // normalize x or x/2
        k += i >> 20;
        y = k;
        f = x - 1.0;
        hfsq = 0.5 * f * f;
        r = KLog1p(f);

        hi = f - hfsq;
        hi = WithLo(hi, 0);
        lo = (f - hi) - hfsq + r;
        valHi = hi * Ivln2Hi;
        valLo = Mad(lo + hi, Ivln2Lo, lo * Ivln2Hi);

        // spadd(val_hi, val_lo, y), except for not using double_t:
        w = y + valHi;
        valLo += (y - w) + valHi;
        valHi = w;

        return valLo + valHi;
    }

    private const double Ivln10 = 4.34294481903251816668e-01; // 0x3FDBCB7B, 0x1526E50E
    private const double Log10_2Hi = 3.01029995663611771306e-01; // 0x3FD34413, 0x509F6000
    private const double Log10_2Lo = 3.69423907715893078616e-13; // 0x3D59FEF3, 0x11F12B36

    /// <summary>fdlibm e_log10.c (V8 <c>ieee754::log10</c>).</summary>
    public static double Log10(double x)
    {
        int k, hx, i;
        uint lx;
        double y, z;

        hx = Hi(x);
        lx = Lo(x);

        k = 0;
        if (hx < 0x00100000)
        {
            // x < 2**-1022
            if (((hx & 0x7fffffff) | (int)lx) == 0) return double.NegativeInfinity; // log(+-0)=-inf
            if (hx < 0) return double.NaN; // log(-#) = NaN
            k -= 54;
            x *= Two54; // subnormal number, scale up x
            hx = Hi(x);
            lx = Lo(x);
        }
        if (hx >= 0x7ff00000) return x + x;
        if (hx == 0x3ff00000 && lx == 0) return Zero; // log(1) = +0

        k += (hx >> 20) - 1023;
        i = (int)(((uint)k & 0x80000000) >> 31);
        hx = (hx & 0x000fffff) | ((0x3ff - i) << 20);
        y = k + i;
        x = FromWords(hx, lx);
        z = Mad(y, Log10_2Lo, Ivln10 * Log(x));
        return Mad(y, Log10_2Hi, z);
    }

    /// <summary>fdlibm s_log1p.c (V8 <c>ieee754::log1p</c>).</summary>
    public static double Log1p(double x)
    {
        double hfsq, f = 0, c = 0, s, z, r, u;
        int k, hx, hu = 0, ax;

        hx = Hi(x);
        ax = hx & 0x7fffffff;

        k = 1;
        if (hx < 0x3FDA827A)
        {
            // 1+x < sqrt(2)+
            if (ax >= 0x3ff00000)
            {
                // x <= -1.0
                if (x == -1.0) return double.NegativeInfinity; // log1p(-1)=-inf
                return double.NaN; // log1p(x<-1)=NaN
            }
            if (ax < 0x3e200000)
            {
                // |x| < 2**-29
                if (Two54 + x > Zero && ax < 0x3c900000) return x; // |x| < 2**-54
                return Mad(-(x * x), 0.5, x);
            }
            if (hx > 0 || hx <= unchecked((int)0xbfd2bec4))
            {
                // sqrt(2)/2- <= 1+x < sqrt(2)+
                k = 0;
                f = x;
                hu = 1;
            }
        }
        if (hx >= 0x7ff00000) return x + x;
        if (k != 0)
        {
            if (hx < 0x43400000)
            {
                u = 1.0 + x;
                hu = Hi(u);
                k = (hu >> 20) - 1023;
                c = k > 0 ? 1.0 - (u - x) : x - (u - 1.0); // correction term
                c /= u;
            }
            else
            {
                u = x;
                hu = Hi(u);
                k = (hu >> 20) - 1023;
                c = 0;
            }
            hu &= 0x000fffff;
            // The approximation to sqrt(2) used in thresholds is not critical. However, the ones used above must
            // give less strict bounds than the one here so that the k==0 case is never reached from here, since
            // here we have committed to using the correction term but don't use it if k==0.
            if (hu < 0x6a09e)
            {
                // u ~< sqrt(2)
                u = WithHi(u, hu | 0x3ff00000); // normalize u
            }
            else
            {
                k += 1;
                u = WithHi(u, hu | 0x3fe00000); // normalize u/2
                hu = (0x00100000 - hu) >> 2;
            }
            f = u - 1.0;
        }
        hfsq = 0.5 * f * f;
        if (hu == 0)
        {
            // |f| < 2**-20
            if (f == Zero)
            {
                if (k == 0) return Zero;
                c = Mad(k, Ln2Lo, c);
                return Mad(k, Ln2Hi, c);
            }
            r = hfsq * Mad(-0.66666666666666666, f, 1.0);
            if (k == 0) return f - r;
            return Mad(k, Ln2Hi, -((r - Mad(k, Ln2Lo, c)) - f));
        }
        s = f / (2.0 + f);
        z = s * s;
        r = z * Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, Lg7, Lg6), Lg5), Lg4), Lg3), Lg2), Lg1);
        if (k == 0) return f - Mad(-s, hfsq + r, hfsq);
        return Mad(k, Ln2Hi, -((hfsq - Mad(s, hfsq + r, Mad(k, Ln2Lo, c))) - f));
    }

    // ---------------------------------------------------------------------------------------------------------------
    // expm1
    // ---------------------------------------------------------------------------------------------------------------

    private const double Q1 = -3.33333333333331316428e-02; // BFA11111 111110F4
    private const double Q2 = 1.58730158725481460165e-03; // 3F5A01A0 19FE5585
    private const double Q3 = -7.93650757867487942473e-05; // BF14CE19 9EAADBB7
    private const double Q4 = 4.00821782732936239552e-06; // 3ED0CFCA 86E65239
    private const double Q5 = -2.01099218183624371326e-07; // BE8AFDB7 6E09C32D

    /// <summary>fdlibm/FreeBSD s_expm1.c (V8 <c>ieee754::expm1</c>).</summary>
    public static double Expm1(double x)
    {
        double y, hi, lo, c = 0, t, e, hxs, hfx, r1, twopk;
        int k, xsb;
        uint hx;

        hx = (uint)Hi(x);
        xsb = (int)(hx & 0x80000000); // sign bit of x
        hx &= 0x7fffffff; // high word of |x|

        // filter out huge and non-finite argument
        if (hx >= 0x4043687A)
        {
            // if |x|>=56*ln2
            if (hx >= 0x40862E42)
            {
                // if |x|>=709.78...
                if (hx >= 0x7ff00000)
                {
                    if (((hx & 0xfffff) | Lo(x)) != 0) return x + x; // NaN
                    return xsb == 0 ? x : -1.0; // exp(+-inf)={inf,-1}
                }
                if (x > OThreshold) return double.PositiveInfinity; // overflow
            }
            if (xsb != 0)
            {
                // x < -56*ln2, return -1.0 with inexact
                if (x + Tiny < 0.0) return Tiny - One; // return -1
            }
        }

        // argument reduction
        if (hx > 0x3fd62e42)
        {
            // if  |x| > 0.5 ln2
            if (hx < 0x3FF0A2B2)
            {
                // and |x| < 1.5 ln2
                if (xsb == 0)
                {
                    hi = x - Ln2Hi;
                    lo = Ln2Lo;
                    k = 1;
                }
                else
                {
                    hi = x + Ln2Hi;
                    lo = -Ln2Lo;
                    k = -1;
                }
            }
            else
            {
                k = (int)Mad(InvLn2, x, xsb == 0 ? 0.5 : -0.5);
                t = k;
                hi = Mad(-t, Ln2Hi, x); // t*ln2_hi is exact here
                lo = t * Ln2Lo;
            }
            x = hi - lo;
            c = (hi - x) - lo;
        }
        else if (hx < 0x3c900000)
        {
            // when |x|<2**-54, return x
            t = Huge + x; // return x with inexact flags when x!=0
            return x - (t - (Huge + x));
        }
        else
        {
            k = 0;
        }

        // x is now in primary range
        hfx = 0.5 * x;
        hxs = x * hfx;
        r1 = Mad(hxs, Mad(hxs, Mad(hxs, Mad(hxs, Mad(hxs, Q5, Q4), Q3), Q2), Q1), One);
        t = Mad(-r1, hfx, 3.0);
        e = hxs * ((r1 - t) / Mad(-x, t, 6.0));
        if (k == 0) return x - Mad(x, e, -hxs); // c is 0
        twopk = FromWords(0x3ff00000 + (k << 20), 0); // 2^k
        e = Mad(x, e - c, -c);
        e -= hxs;
        if (k == -1) return Mad(0.5, x - e, -0.5);
        if (k == 1)
        {
            if (x < -0.25) return -2.0 * (e - (x + 0.5));
            return Mad(2.0, x - e, One);
        }
        if (k <= -2 || k > 56)
        {
            // suffice to return exp(x)-1
            y = One - (e - x);
            if (k == 1024) y = y * 2.0 * 8.98846567431158e307; // 0x1p1023
            else y = y * twopk;
            return y - One;
        }
        if (k < 20)
        {
            t = FromWords(0x3ff00000 - (0x200000 >> k), 0); // t=1-2^-k
            y = t - (e - x);
            y = y * twopk;
        }
        else
        {
            t = FromWords((0x3ff - k) << 20, 0); // 2^-k
            y = x - (e + t);
            y += One;
            y = y * twopk;
        }
        return y;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Trigonometric kernels and argument reduction
    // ---------------------------------------------------------------------------------------------------------------

    private const double S1 = -1.66666666666666324348e-01; // 0xBFC55555, 0x55555549
    private const double S2 = 8.33333333332248946124e-03; // 0x3F811111, 0x1110F8A6
    private const double S3 = -1.98412698298579493134e-04; // 0xBF2A01A0, 0x19C161D5
    private const double S4 = 2.75573137070700676789e-06; // 0x3EC71DE3, 0x57B1FE7D
    private const double S5 = -2.50507602534068634195e-08; // 0xBE5AE5E6, 0x8A2B9CEB
    private const double S6 = 1.58969099521155010221e-10; // 0x3DE5D93A, 0x5ACFD57C

    /// <summary>fdlibm k_sin.c: sin on [-pi/4, pi/4], x+y the reduced argument, iy = 0 if y is zero.</summary>
    private static double KernelSin(double x, double y, int iy)
    {
        double z, r, v;
        int ix = Hi(x) & 0x7fffffff; // high word of x
        if (ix < 0x3e400000)
        {
            // |x| < 2**-27
            if ((int)x == 0) return x; // generate inexact
        }
        z = x * x;
        v = z * x;
        r = Mad(z, Mad(z, Mad(z, Mad(z, S6, S5), S4), S3), S2);
        if (iy == 0) return Mad(v, Mad(z, r, S1), x);
        return x - Mad(-v, S1, Mad(z, Mad(Half, y, -(v * r)), -y));
    }

    private const double C1 = 4.16666666666666019037e-02; // 0x3FA55555, 0x5555554C
    private const double C2 = -1.38888888888741095749e-03; // 0xBF56C16C, 0x16C15177
    private const double C3 = 2.48015872894767294178e-05; // 0x3EFA01A0, 0x19CB1590
    private const double C4 = -2.75573143513906633035e-07; // 0xBE927E4F, 0x809C52AD
    private const double C5 = 2.08757232129817482790e-09; // 0x3E21EE9E, 0xBDB4B1C4
    private const double C6 = -1.13596475577881948265e-11; // 0xBDA8FAE9, 0xBE8838D4

    /// <summary>fdlibm k_cos.c: cos on [-pi/4, pi/4], x+y the reduced argument.</summary>
    private static double KernelCos(double x, double y)
    {
        double a, hz, z, r, qx;
        int ix = Hi(x) & 0x7fffffff; // ix = |x|'s high word
        if (ix < 0x3e400000)
        {
            // if x < 2**27
            if ((int)x == 0) return One; // generate inexact
        }
        z = x * x;
        r = z * Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, C6, C5), C4), C3), C2), C1);
        if (ix < 0x3FD33333) return One - Mad(0.5, z, -Mad(z, r, -(x * y))); // if |x| < 0.3
        if (ix > 0x3fe90000) qx = 0.28125; // x > 0.78125
        else qx = FromWords(ix - 0x00200000, 0); // x/4
        hz = Mad(0.5, z, -qx);
        a = One - qx;
        return a - (hz - Mad(z, r, -(x * y)));
    }

    private static readonly double[] T =
    [
        3.33333333333334091986e-01, // 3FD55555, 55555563
        1.33333333333201242699e-01, // 3FC11111, 1110FE7A
        5.39682539762260521377e-02, // 3FABA1BA, 1BB341FE
        2.18694882948595424599e-02, // 3F9664F4, 8406D637
        8.86323982359930005737e-03, // 3F8226E3, E96E8493
        3.59207910759131235356e-03, // 3F6D6D22, C9560328
        1.45620945432529025516e-03, // 3F57DBC8, FEE08315
        5.88041240820264096874e-04, // 3F4344D8, F2F26501
        2.46463134818469906812e-04, // 3F3026F7, 1A8D1068
        7.81794442939557092300e-05, // 3F147E88, A03792A6
        7.14072491382608190305e-05, // 3F12B80F, 32F0A7E9
        -1.85586374855275456654e-05, // BEF375CB, DB605373
        2.59073051863633712884e-05, // 3EFB2A70, 74BF7AD4
    ];

    private const double Pio4 = 7.85398163397448278999e-01; // 3FE921FB, 54442D18
    private const double Pio4Lo = 3.06161699786838301793e-17; // 3C81A626, 33145C07

    /// <summary>fdlibm k_tan.c (5.3, with the |x| ~ pi/4 fix): tan (iy = 1) or -1/tan (iy = -1) on [-pi/4, pi/4].</summary>
    private static double KernelTan(double x, double y, int iy)
    {
        double z, r, v, w, s;
        int ix, hx;

        hx = Hi(x); // high word of x
        ix = hx & 0x7fffffff; // high word of |x|
        if (ix < 0x3e300000)
        {
            // x < 2**-28
            if ((int)x == 0)
            {
                // generate inexact
                if (((ix | (int)Lo(x)) | (iy + 1)) == 0)
                {
                    return One / System.Math.Abs(x);
                }
                if (iy == 1) return x;
                // compute -1 / (x+y) carefully
                double a, t;
                z = w = x + y;
                z = WithLo(z, 0);
                v = y - (z - x);
                t = a = -One / w;
                t = WithLo(t, 0);
                s = Mad(t, z, One);
                return Mad(a, Mad(t, v, s), t);
            }
        }
        if (ix >= 0x3FE59428)
        {
            // |x| >= 0.6744
            if (hx < 0)
            {
                x = -x;
                y = -y;
            }
            z = Pio4 - x;
            w = Pio4Lo - y;
            x = z + w;
            y = 0.0;
        }
        z = x * x;
        w = z * z;
        // Break x^5*(T[1]+x^2*T[2]+...) into
        // x^5(T[1]+x^4*T[3]+...+x^20*T[11]) +
        // x^5(x^2*(T[2]+x^4*T[4]+...+x^22*[T12]))
        r = Mad(w, Mad(w, Mad(w, Mad(w, Mad(w, T[11], T[9]), T[7]), T[5]), T[3]), T[1]);
        v = z * Mad(w, Mad(w, Mad(w, Mad(w, Mad(w, T[12], T[10]), T[8]), T[6]), T[4]), T[2]);
        s = z * x;
        r = Mad(z, Mad(s, r + v, y), y);
        r = Mad(T[0], s, r);
        w = x + r;
        if (ix >= 0x3FE59428)
        {
            v = iy;
            return (1 - ((hx >> 30) & 2)) * Mad(-2.0, x - (w * w / (w + v) - r), v);
        }
        if (iy == 1) return w;
        {
            // if allow error up to 2 ulp, simply return -1.0 / (x+r) here
            // compute -1.0 / (x+r) accurately
            double a, t;
            z = w;
            z = WithLo(z, 0);
            v = r - (z - x); // z+v = r+x
            t = a = -1.0 / w; // a = -1.0/w
            t = WithLo(t, 0);
            s = Mad(t, z, 1.0);
            return Mad(a, Mad(t, v, s), t);
        }
    }

    // Table of constants for 2/pi, 396 Hex digits (476 decimal) of 2/pi
    private static readonly int[] TwoOverPi =
    [
        0xA2F983, 0x6E4E44, 0x1529FC, 0x2757D1, 0xF534DD, 0xC0DB62, 0x95993C, 0x439041, 0xFE5163, 0xABDEBB, 0xC561B7,
        0x246E3A, 0x424DD2, 0xE00649, 0x2EEA09, 0xD1921C, 0xFE1DEB, 0x1CB129, 0xA73EE8, 0x8235F5, 0x2EBB44, 0x84E99C,
        0x7026B4, 0x5F7E41, 0x3991D6, 0x398353, 0x39F49C, 0x845F8B, 0xBDF928, 0x3B1FF8, 0x97FFDE, 0x05980F, 0xEF2F11,
        0x8B5A0A, 0x6D1F6D, 0x367ECF, 0x27CB09, 0xB74F46, 0x3F669E, 0x5FEA2D, 0x7527BA, 0xC7EBE5, 0xF17B3D, 0x0739F7,
        0x8A5292, 0xEA6BFB, 0x5FB11F, 0x8D5D08, 0x560330, 0x46FC7B, 0x6BABF0, 0xCFBC20, 0x9AF436, 0x1DA9E3, 0x91615E,
        0xE61B08, 0x659985, 0x5F14A0, 0x68408D, 0xFFD880, 0x4D7327, 0x310606, 0x1556CA, 0x73A8C9, 0x60E27B, 0xC08C6B,
    ];

    private static readonly int[] Npio2Hw =
    [
        0x3FF921FB, 0x400921FB, 0x4012D97C, 0x401921FB, 0x401F6A7A, 0x4022D97C, 0x4025FDBB, 0x402921FB, 0x402C463A,
        0x402F6A7A, 0x4031475C, 0x4032D97C, 0x40346B9C, 0x4035FDBB, 0x40378FDB, 0x403921FB, 0x403AB41B, 0x403C463A,
        0x403DD85A, 0x403F6A7A, 0x40407E4C, 0x4041475C, 0x4042106C, 0x4042D97C, 0x4043A28C, 0x40446B9C, 0x404534AC,
        0x4045FDBB, 0x4046C6CB, 0x40478FDB, 0x404858EB, 0x404921FB,
    ];

    private const double Two24 = 1.67772160000000000000e+07; // 0x41700000, 0x00000000
    private const double Twon24 = 5.96046447753906250000e-08; // 0x3E700000, 0x00000000
    private const double InvPio2 = 6.36619772367581382433e-01; // 0x3FE45F30, 0x6DC9C883
    private const double Pio2_1 = 1.57079632673412561417e+00; // 0x3FF921FB, 0x54400000
    private const double Pio2_1t = 6.07710050650619224932e-11; // 0x3DD0B461, 0x1A626331
    private const double Pio2_2 = 6.07710050630396597660e-11; // 0x3DD0B461, 0x1A600000
    private const double Pio2_2t = 2.02226624879595063154e-21; // 0x3BA3198A, 0x2E037073
    private const double Pio2_3 = 2.02226624871116645580e-21; // 0x3BA3198A, 0x2E000000
    private const double Pio2_3t = 8.47842766036889956997e-32; // 0x397B839A, 0x252049C1

    /// <summary>fdlibm e_rem_pio2.c: returns n and y[0]+y[1] = x - n*pi/2.</summary>
    private static int RemPio2(double x, out double y0, out double y1)
    {
        double z = 0, w, t, r, fn;
        double[] tx;
        int e0, i, j, nx, n, ix, hx;

        hx = Hi(x); // high word of x
        ix = hx & 0x7fffffff;
        if (ix <= 0x3fe921fb)
        {
            // |x| ~<= pi/4 , no need for reduction
            y0 = x;
            y1 = 0;
            return 0;
        }
        if (ix < 0x4002d97c)
        {
            // |x| < 3pi/4, special case with n=+-1
            if (hx > 0)
            {
                z = x - Pio2_1;
                if (ix != 0x3ff921fb)
                {
                    // 33+53 bit pi is good enough
                    y0 = z - Pio2_1t;
                    y1 = (z - y0) - Pio2_1t;
                }
                else
                {
                    // near pi/2, use 33+33+53 bit pi
                    z -= Pio2_2;
                    y0 = z - Pio2_2t;
                    y1 = (z - y0) - Pio2_2t;
                }
                return 1;
            }
            else
            {
                // negative x
                z = x + Pio2_1;
                if (ix != 0x3ff921fb)
                {
                    // 33+53 bit pi is good enough
                    y0 = z + Pio2_1t;
                    y1 = (z - y0) + Pio2_1t;
                }
                else
                {
                    // near pi/2, use 33+33+53 bit pi
                    z += Pio2_2;
                    y0 = z + Pio2_2t;
                    y1 = (z - y0) + Pio2_2t;
                }
                return -1;
            }
        }
        if (ix <= 0x413921fb)
        {
            // |x| ~<= 2^19*(pi/2), medium size
            t = System.Math.Abs(x);
            n = (int)Mad(t, InvPio2, Half);
            fn = n;
            r = Mad(-fn, Pio2_1, t);
            w = fn * Pio2_1t; // 1st round good to 85 bit
            if (n < 32 && ix != Npio2Hw[n - 1])
            {
                y0 = r - w; // quick check no cancellation
            }
            else
            {
                j = ix >> 20;
                y0 = r - w;
                i = j - ((Hi(y0) >> 20) & 0x7ff);
                if (i > 16)
                {
                    // 2nd iteration needed, good to 118
                    t = r;
                    w = fn * Pio2_2;
                    r = t - w;
                    w = Mad(fn, Pio2_2t, -((t - r) - w));
                    y0 = r - w;
                    i = j - ((Hi(y0) >> 20) & 0x7ff);
                    if (i > 49)
                    {
                        // 3rd iteration need, 151 bits acc
                        t = r; // will cover all possible cases
                        w = fn * Pio2_3;
                        r = t - w;
                        w = Mad(fn, Pio2_3t, -((t - r) - w));
                        y0 = r - w;
                    }
                }
            }
            y1 = (r - y0) - w;
            if (hx < 0)
            {
                y0 = -y0;
                y1 = -y1;
                return -n;
            }
            return n;
        }
        // all other (large) arguments
        if (ix >= 0x7ff00000)
        {
            // x is inf or NaN
            y0 = y1 = x - x;
            return 0;
        }
        // set z = scalbn(|x|,ilogb(x)-23)
        z = WithLo(z, Lo(x));
        e0 = (ix >> 20) - 1046; // e0 = ilogb(z)-23;
        z = WithHi(z, ix - (e0 << 20));
        tx = new double[3];
        for (i = 0; i < 2; i++)
        {
            tx[i] = (int)z;
            z = (z - tx[i]) * Two24;
        }
        tx[2] = z;
        nx = 3;
        while (tx[nx - 1] == Zero) nx--; // skip zero term
        double[] y = new double[2];
        n = KernelRemPio2(tx, y, e0, nx, 2);
        y0 = y[0];
        y1 = y[1];
        if (hx < 0)
        {
            y0 = -y0;
            y1 = -y1;
            return -n;
        }
        return n;
    }

    private static readonly int[] InitJk = [2, 3, 4, 6]; // initial value for jk

    private static readonly double[] PIo2 =
    [
        1.57079625129699707031e+00, // 0x3FF921FB, 0x40000000
        7.54978941586159635335e-08, // 0x3E74442D, 0x00000000
        5.39030252995776476554e-15, // 0x3CF84698, 0x80000000
        3.28200341580791294123e-22, // 0x3B78CC51, 0x60000000
        1.27065575308067607349e-29, // 0x39F01B83, 0x80000000
        1.22933308981111328932e-36, // 0x387A2520, 0x40000000
        2.73370053816464559624e-44, // 0x36E38222, 0x80000000
        2.16741683877804819444e-51, // 0x3569F31D, 0x00000000
    ];

    /// <summary>fdlibm k_rem_pio2.c (prec = 2, double precision).</summary>
    private static int KernelRemPio2(double[] x, double[] y, int e0, int nx, int prec)
    {
        int jz, jx, jv, jp, jk, carry, n, i, j, k, m, q0, ih;
        int[] iq = new int[20];
        double z, fw;
        double[] f = new double[20], fq = new double[20], q = new double[20];

        // initialize jk
        jk = InitJk[prec];
        jp = jk;

        // determine jx,jv,q0, note that 3>q0
        jx = nx - 1;
        jv = (e0 - 3) / 24;
        if (jv < 0) jv = 0;
        q0 = e0 - 24 * (jv + 1);

        // set up f[0] to f[jx+jk] where f[jx+jk] = ipio2[jv+jk]
        j = jv - jx;
        m = jx + jk;
        for (i = 0; i <= m; i++, j++) f[i] = j < 0 ? Zero : TwoOverPi[j];

        // compute q[0],q[1],...q[jk]
        for (i = 0; i <= jk; i++)
        {
            for (j = 0, fw = 0.0; j <= jx; j++) fw = Mad(x[j], f[jx + i - j], fw);
            q[i] = fw;
        }

        jz = jk;
        while (true) // recompute:
        {
            // distill q[] into iq[] reversingly
            for (i = 0, j = jz, z = q[jz]; j > 0; i++, j--)
            {
                fw = (int)(Twon24 * z);
                iq[i] = (int)Mad(-Two24, fw, z);
                z = q[j - 1] + fw;
            }

            // compute n
            z = System.Math.ScaleB(z, q0); // actual value of z
            z = Mad(-8.0, System.Math.Floor(z * 0.125), z); // trim off integer >= 8
            n = (int)z;
            z -= n;
            ih = 0;
            if (q0 > 0)
            {
                // need iq[jz-1] to determine n
                i = iq[jz - 1] >> (24 - q0);
                n += i;
                iq[jz - 1] -= i << (24 - q0);
                ih = iq[jz - 1] >> (23 - q0);
            }
            else if (q0 == 0)
            {
                ih = iq[jz - 1] >> 23;
            }
            else if (z >= 0.5)
            {
                ih = 2;
            }

            if (ih > 0)
            {
                // q > 0.5
                n += 1;
                carry = 0;
                for (i = 0; i < jz; i++)
                {
                    // compute 1-q
                    j = iq[i];
                    if (carry == 0)
                    {
                        if (j != 0)
                        {
                            carry = 1;
                            iq[i] = 0x1000000 - j;
                        }
                    }
                    else
                    {
                        iq[i] = 0xffffff - j;
                    }
                }
                if (q0 > 0)
                {
                    // rare case: chance is 1 in 12
                    switch (q0)
                    {
                        case 1:
                            iq[jz - 1] &= 0x7fffff;
                            break;
                        case 2:
                            iq[jz - 1] &= 0x3fffff;
                            break;
                    }
                }
                if (ih == 2)
                {
                    z = One - z;
                    if (carry != 0) z -= System.Math.ScaleB(One, q0);
                }
            }

            // check if recomputation is needed
            if (z == Zero)
            {
                j = 0;
                for (i = jz - 1; i >= jk; i--) j |= iq[i];
                if (j == 0)
                {
                    // need recomputation
                    for (k = 1; iq[jk - k] == 0; k++)
                    {
                        // k = no. of terms needed
                    }
                    for (i = jz + 1; i <= jz + k; i++)
                    {
                        // add q[jz+1] to q[jz+k]
                        f[jx + i] = TwoOverPi[jv + i];
                        for (j = 0, fw = 0.0; j <= jx; j++) fw = Mad(x[j], f[jx + i - j], fw);
                        q[i] = fw;
                    }
                    jz += k;
                    continue;
                }
            }
            break;
        }

        // chop off zero terms
        if (z == 0.0)
        {
            jz -= 1;
            q0 -= 24;
            while (iq[jz] == 0)
            {
                jz--;
                q0 -= 24;
            }
        }
        else
        {
            // break z into 24-bit if necessary
            z = System.Math.ScaleB(z, -q0);
            if (z >= Two24)
            {
                fw = (int)(Twon24 * z);
                iq[jz] = (int)Mad(-Two24, fw, z);
                jz += 1;
                q0 += 24;
                iq[jz] = (int)fw;
            }
            else
            {
                iq[jz] = (int)z;
            }
        }

        // convert integer "bit" chunk to floating-point value
        fw = System.Math.ScaleB(One, q0);
        for (i = jz; i >= 0; i--)
        {
            q[i] = fw * iq[i];
            fw *= Twon24;
        }

        // compute PIo2[0,...,jp]*q[jz,...,0]
        for (i = jz; i >= 0; i--)
        {
            for (fw = 0.0, k = 0; k <= jp && k <= jz - i; k++) fw = Mad(PIo2[k], q[i + k], fw);
            fq[jz - i] = fw;
        }

        // compress fq[] into y[] (prec 1 or 2)
        fw = 0.0;
        for (i = jz; i >= 0; i--) fw += fq[i];
        y[0] = ih == 0 ? fw : -fw;
        fw = fq[0] - fw;
        for (i = 1; i <= jz; i++) fw += fq[i];
        y[1] = ih == 0 ? fw : -fw;
        return n & 7;
    }

    /// <summary>fdlibm s_sin.c (V8 <c>ieee754::sin</c>).</summary>
    public static double Sin(double x)
    {
        int ix = Hi(x) & 0x7fffffff;
        if (ix <= 0x3fe921fb) return KernelSin(x, 0.0, 0); // |x| ~< pi/4
        if (ix >= 0x7ff00000) return double.NaN; // sin(Inf or NaN) is NaN
        int n = RemPio2(x, out double y0, out double y1);
        return (n & 3) switch
        {
            0 => KernelSin(y0, y1, 1),
            1 => KernelCos(y0, y1),
            2 => -KernelSin(y0, y1, 1),
            _ => -KernelCos(y0, y1),
        };
    }

    /// <summary>fdlibm s_cos.c (V8 <c>ieee754::cos</c>).</summary>
    public static double Cos(double x)
    {
        int ix = Hi(x) & 0x7fffffff;
        if (ix <= 0x3fe921fb) return KernelCos(x, 0.0); // |x| ~< pi/4
        if (ix >= 0x7ff00000) return double.NaN; // cos(Inf or NaN) is NaN
        int n = RemPio2(x, out double y0, out double y1);
        return (n & 3) switch
        {
            0 => KernelCos(y0, y1),
            1 => -KernelSin(y0, y1, 1),
            2 => -KernelCos(y0, y1),
            _ => KernelSin(y0, y1, 1),
        };
    }

    /// <summary>fdlibm s_tan.c (V8 <c>ieee754::tan</c>).</summary>
    public static double Tan(double x)
    {
        int ix = Hi(x) & 0x7fffffff;
        if (ix <= 0x3fe921fb) return KernelTan(x, 0.0, 1); // |x| ~< pi/4
        if (ix >= 0x7ff00000) return double.NaN; // tan(Inf or NaN) is NaN
        int n = RemPio2(x, out double y0, out double y1);
        return KernelTan(y0, y1, 1 - ((n & 1) << 1)); // 1 -- n even, -1 -- n odd
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Inverse trigonometric functions
    // ---------------------------------------------------------------------------------------------------------------

    private static readonly double[] AtanHi =
    [
        4.63647609000806093515e-01, // atan(0.5)hi 0x3FDDAC67, 0x0561BB4F
        7.85398163397448278999e-01, // atan(1.0)hi 0x3FE921FB, 0x54442D18
        9.82793723247329054082e-01, // atan(1.5)hi 0x3FEF730B, 0xD281F69B
        1.57079632679489655800e+00, // atan(inf)hi 0x3FF921FB, 0x54442D18
    ];

    private static readonly double[] AtanLo =
    [
        2.26987774529616870924e-17, // atan(0.5)lo 0x3C7A2B7F, 0x222F65E2
        3.06161699786838301793e-17, // atan(1.0)lo 0x3C81A626, 0x33145C07
        1.39033110312309984516e-17, // atan(1.5)lo 0x3C700788, 0x7AF0CBBD
        6.12323399573676603587e-17, // atan(inf)lo 0x3C91A626, 0x33145C07
    ];

    private static readonly double[] AT =
    [
        3.33333333333329318027e-01, // 0x3FD55555, 0x5555550D
        -1.99999999998764832476e-01, // 0xBFC99999, 0x9998EBC4
        1.42857142725034663711e-01, // 0x3FC24924, 0x920083FF
        -1.11111104054623557880e-01, // 0xBFBC71C6, 0xFE231671
        9.09088713343650656196e-02, // 0x3FB745CD, 0xC54C206E
        -7.69187620504482999495e-02, // 0xBFB3B0F2, 0xAF749A6D
        6.66107313738753120669e-02, // 0x3FB10D66, 0xA0D03D51
        -5.83357013379057348645e-02, // 0xBFADDE2D, 0x52DEFD9A
        4.97687799461593236017e-02, // 0x3FA97B4B, 0x24760DEB
        -3.65315727442169155270e-02, // 0xBFA2B444, 0x2C6A6C2F
        1.62858201153657823623e-02, // 0x3F90AD3A, 0xE322DA11
    ];

    /// <summary>fdlibm s_atan.c (V8 <c>ieee754::atan</c>).</summary>
    public static double Atan(double x)
    {
        double w, s1, s2, z;
        int ix, hx, id;

        hx = Hi(x);
        ix = hx & 0x7fffffff;
        if (ix >= 0x44100000)
        {
            // if |x| >= 2^66
            if (ix > 0x7ff00000 || (ix == 0x7ff00000 && Lo(x) != 0)) return x + x; // NaN
            if (hx > 0) return AtanHi[3] + AtanLo[3];
            return -AtanHi[3] - AtanLo[3];
        }
        if (ix < 0x3fdc0000)
        {
            // |x| < 0.4375
            if (ix < 0x3e400000)
            {
                // |x| < 2^-27
                if (Huge + x > One) return x; // raise inexact
            }
            id = -1;
        }
        else
        {
            x = System.Math.Abs(x);
            if (ix < 0x3ff30000)
            {
                // |x| < 1.1875
                if (ix < 0x3fe60000)
                {
                    // 7/16 <=|x|<11/16
                    id = 0;
                    x = Mad(2.0, x, -One) / (2.0 + x);
                }
                else
                {
                    // 11/16<=|x|< 19/16
                    id = 1;
                    x = (x - One) / (x + One);
                }
            }
            else
            {
                if (ix < 0x40038000)
                {
                    // |x| < 2.4375
                    id = 2;
                    x = (x - 1.5) / Mad(1.5, x, One);
                }
                else
                {
                    // 2.4375 <= |x| < 2^66
                    id = 3;
                    x = -1.0 / x;
                }
            }
        }
        // end of argument reduction
        z = x * x;
        w = z * z;
        // break sum from i=0 to 10 aT[i]z**(i+1) into odd and even poly
        s1 = z * Mad(w, Mad(w, Mad(w, Mad(w, Mad(w, AT[10], AT[8]), AT[6]), AT[4]), AT[2]), AT[0]);
        s2 = w * Mad(w, Mad(w, Mad(w, Mad(w, AT[9], AT[7]), AT[5]), AT[3]), AT[1]);
        if (id < 0) return Mad(-x, s1 + s2, x);
        z = AtanHi[id] - (Mad(x, s1 + s2, -AtanLo[id]) - x);
        return hx < 0 ? -z : z;
    }

    private const double PiO4 = 7.8539816339744827900E-01; // 0x3FE921FB, 0x54442D18
    private const double PiO2 = 1.5707963267948965580E+00; // 0x3FF921FB, 0x54442D18
    private const double Pi = 3.1415926535897931160E+00; // 0x400921FB, 0x54442D18
    private const double PiLo = 1.2246467991473531772E-16; // 0x3CA1A626, 0x33145C07

    /// <summary>fdlibm/FreeBSD e_atan2.c (V8 <c>ieee754::atan2</c>).</summary>
    public static double Atan2(double y, double x)
    {
        double z;
        int k, m, hx, hy, ix, iy;
        uint lx, ly;

        hx = Hi(x);
        ix = hx & 0x7fffffff;
        lx = Lo(x);
        hy = Hi(y);
        iy = hy & 0x7fffffff;
        ly = Lo(y);
        if (double.IsNaN(x) || double.IsNaN(y)) return x + y; // x or y is NaN
        if (((hx - 0x3ff00000) | (int)lx) == 0) return Atan(y); // x=1.0
        m = ((hy >> 31) & 1) | ((hx >> 30) & 2); // 2*sign(x)+sign(y)

        // when y = 0
        if ((iy | (int)ly) == 0)
        {
            switch (m)
            {
                case 0:
                case 1:
                    return y; // atan(+-0,+anything)=+-0
                case 2:
                    return Pi + Tiny; // atan(+0,-anything) = pi
                case 3:
                    return -Pi - Tiny; // atan(-0,-anything) =-pi
            }
        }
        // when x = 0
        if ((ix | (int)lx) == 0) return hy < 0 ? -PiO2 - Tiny : PiO2 + Tiny;

        // when x is INF
        if (ix == 0x7ff00000)
        {
            if (iy == 0x7ff00000)
            {
                switch (m)
                {
                    case 0:
                        return PiO4 + Tiny; // atan(+INF,+INF)
                    case 1:
                        return -PiO4 - Tiny; // atan(-INF,+INF)
                    case 2:
                        return 3.0 * PiO4 + Tiny; // atan(+INF,-INF)
                    case 3:
                        return -3.0 * PiO4 - Tiny; // atan(-INF,-INF)
                }
            }
            else
            {
                switch (m)
                {
                    case 0:
                        return Zero; // atan(+...,+INF)
                    case 1:
                        return -Zero; // atan(-...,+INF)
                    case 2:
                        return Pi + Tiny; // atan(+...,-INF)
                    case 3:
                        return -Pi - Tiny; // atan(-...,-INF)
                }
            }
        }
        // when y is INF
        if (iy == 0x7ff00000) return hy < 0 ? -PiO2 - Tiny : PiO2 + Tiny;

        // compute y/x
        k = (iy - ix) >> 20;
        if (k > 60)
        {
            // |y/x| >  2**60
            z = PiO2 + 0.5 * PiLo;
            m &= 1;
        }
        else if (hx < 0 && k < -60)
        {
            z = 0.0; // 0 > |y|/x > -2**-60
        }
        else
        {
            z = Atan(System.Math.Abs(y / x)); // safe to do y/x
        }
        switch (m)
        {
            case 0:
                return z; // atan(+,+)
            case 1:
                return -z; // atan(-,+)
            case 2:
                return Pi - (z - PiLo); // atan(+,-)
            default: // case 3
                return (z - PiLo) - Pi; // atan(-,-)
        }
    }

    private const double Pio2Hi = 1.57079632679489655800e+00; // 0x3FF921FB, 0x54442D18
    private const double Pio2Lo = 6.12323399573676603587e-17; // 0x3C91A626, 0x33145C07
    private const double Pio4Hi = 7.85398163397448278999e-01; // 0x3FE921FB, 0x54442D18
    private const double PS0 = 1.66666666666666657415e-01; // 0x3FC55555, 0x55555555
    private const double PS1 = -3.25565818622400915405e-01; // 0xBFD4D612, 0x03EB6F7D
    private const double PS2 = 2.01212532134862925881e-01; // 0x3FC9C155, 0x0E884455
    private const double PS3 = -4.00555345006794114027e-02; // 0xBFA48228, 0xB5688F3B
    private const double PS4 = 7.91534994289814532176e-04; // 0x3F49EFE0, 0x7501B288
    private const double PS5 = 3.47933107596021167570e-05; // 0x3F023DE1, 0x0DFDF709
    private const double QS1 = -2.40339491173441421878e+00; // 0xC0033A27, 0x1C8A2D4B
    private const double QS2 = 2.02094576023350569471e+00; // 0x40002AE5, 0x9C598AC8
    private const double QS3 = -6.88283971605453293030e-01; // 0xBFE6066C, 0x1B8D0159
    private const double QS4 = 7.70381505559019352791e-02; // 0x3FB3B8C5, 0xB12E9282

    /// <summary>fdlibm e_asin.c (V8 <c>ieee754::asin</c>).</summary>
    public static double Asin(double x)
    {
        double t, w, p, q, c, r, s;
        int hx, ix;
        hx = Hi(x);
        ix = hx & 0x7fffffff;
        if (ix >= 0x3ff00000)
        {
            // |x|>= 1
            if (((ix - 0x3ff00000) | (int)Lo(x)) == 0) return Mad(x, Pio2Hi, x * Pio2Lo); // asin(1)=+-pi/2 with inexact
            return double.NaN; // asin(|x|>1) is NaN
        }
        else if (ix < 0x3fe00000)
        {
            // |x|<0.5
            if (ix < 0x3e400000)
            {
                // if |x| < 2**-27
                if (Huge + x > One) return x; // return x with inexact if x!=0
            }
            t = x * x;
            p = t * Mad(t, Mad(t, Mad(t, Mad(t, Mad(t, PS5, PS4), PS3), PS2), PS1), PS0);
            q = Mad(t, Mad(t, Mad(t, Mad(t, QS4, QS3), QS2), QS1), One);
            w = p / q;
            return Mad(x, w, x);
        }
        // 1> |x|>= 0.5
        w = One - System.Math.Abs(x);
        t = w * 0.5;
        p = t * Mad(t, Mad(t, Mad(t, Mad(t, Mad(t, PS5, PS4), PS3), PS2), PS1), PS0);
        q = Mad(t, Mad(t, Mad(t, Mad(t, QS4, QS3), QS2), QS1), One);
        s = System.Math.Sqrt(t);
        if (ix >= 0x3FEF3333)
        {
            // if |x| > 0.975
            w = p / q;
            t = Pio2Hi - Mad(2.0, Mad(s, w, s), -Pio2Lo);
        }
        else
        {
            w = s;
            w = WithLo(w, 0);
            c = Mad(-w, w, t) / (s + w);
            r = p / q;
            p = Mad(2.0 * s, r, -Mad(-2.0, c, Pio2Lo));
            q = Mad(-2.0, w, Pio4Hi);
            t = Pio4Hi - (p - q);
        }
        return hx > 0 ? t : -t;
    }

    /// <summary>fdlibm e_acos.c (V8 <c>ieee754::acos</c>).</summary>
    public static double Acos(double x)
    {
        double z, p, q, r, w, s, c, df;
        int hx, ix;
        hx = Hi(x);
        ix = hx & 0x7fffffff;
        if (ix >= 0x3ff00000)
        {
            // |x| >= 1
            if (((ix - 0x3ff00000) | (int)Lo(x)) == 0)
            {
                // |x|==1
                if (hx > 0) return 0.0; // acos(1) = 0
                return Pi + 2.0 * Pio2Lo; // acos(-1)= pi
            }
            return double.NaN; // acos(|x|>1) is NaN
        }
        if (ix < 0x3fe00000)
        {
            // |x| < 0.5
            if (ix <= 0x3c600000) return Pio2Hi + Pio2Lo; // if|x|<2**-57
            z = x * x;
            p = z * Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, PS5, PS4), PS3), PS2), PS1), PS0);
            q = Mad(z, Mad(z, Mad(z, Mad(z, QS4, QS3), QS2), QS1), One);
            r = p / q;
            return Pio2Hi - (x - Mad(-x, r, Pio2Lo));
        }
        else if (hx < 0)
        {
            // x < -0.5
            z = (One + x) * 0.5;
            p = z * Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, PS5, PS4), PS3), PS2), PS1), PS0);
            q = Mad(z, Mad(z, Mad(z, Mad(z, QS4, QS3), QS2), QS1), One);
            s = System.Math.Sqrt(z);
            r = p / q;
            w = Mad(r, s, -Pio2Lo);
            return Mad(-2.0, s + w, Pi);
        }
        else
        {
            // x > 0.5
            z = (One - x) * 0.5;
            s = System.Math.Sqrt(z);
            df = s;
            df = WithLo(df, 0);
            c = Mad(-df, df, z) / (s + df);
            p = z * Mad(z, Mad(z, Mad(z, Mad(z, Mad(z, PS5, PS4), PS3), PS2), PS1), PS0);
            q = Mad(z, Mad(z, Mad(z, Mad(z, QS4, QS3), QS2), QS1), One);
            r = p / q;
            w = Mad(r, s, c);
            return 2.0 * (df + w);
        }
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Hyperbolic functions
    // ---------------------------------------------------------------------------------------------------------------

    private const double Ln2 = 6.93147180559945286227e-01; // 0x3FE62E42, 0xFEFA39EF

    /// <summary>fdlibm s_asinh.c (V8 <c>ieee754::asinh</c>).</summary>
    public static double Asinh(double x)
    {
        double t, w;
        int hx = Hi(x);
        int ix = hx & 0x7fffffff;
        if (ix >= 0x7ff00000) return x + x; // x is inf or NaN
        if (ix < 0x3e300000)
        {
            // |x|<2**-28
            if (Huge + x > One) return x; // return x inexact except 0
        }
        if (ix > 0x41b00000)
        {
            // |x| > 2**28
            w = Log(System.Math.Abs(x)) + Ln2;
        }
        else if (ix > 0x40000000)
        {
            // 2**28 > |x| > 2.0
            t = System.Math.Abs(x);
            w = Log(Mad(2.0, t, One / (System.Math.Sqrt(Mad(x, x, One)) + t)));
        }
        else
        {
            // 2.0 > |x| > 2**-28
            t = x * x;
            w = Log1p(System.Math.Abs(x) + t / (One + System.Math.Sqrt(One + t)));
        }
        return hx > 0 ? w : -w;
    }

    /// <summary>fdlibm e_acosh.c (V8 <c>ieee754::acosh</c>).</summary>
    public static double Acosh(double x)
    {
        double t;
        int hx = Hi(x);
        if (hx < 0x3ff00000)
        {
            // x < 1
            return double.NaN;
        }
        else if (hx >= 0x41b00000)
        {
            // x > 2**28
            if (hx >= 0x7ff00000) return x + x; // x is inf of NaN
            return Log(x) + Ln2; // acosh(huge)=log(2x)
        }
        else if (((hx - 0x3ff00000) | (int)Lo(x)) == 0)
        {
            return 0.0; // acosh(1) = 0
        }
        else if (hx > 0x40000000)
        {
            // 2**28 > x > 2
            t = x * x;
            return Log(Mad(2.0, x, -(One / (x + System.Math.Sqrt(t - One)))));
        }
        else
        {
            // 1<x<2
            t = x - One;
            return Log1p(t + System.Math.Sqrt(Mad(2.0, t, t * t)));
        }
    }

    /// <summary>fdlibm e_atanh.c (V8 <c>ieee754::atanh</c>).</summary>
    public static double Atanh(double x)
    {
        double t;
        int hx = Hi(x);
        uint lx = Lo(x);
        int ix = hx & 0x7fffffff;
        if ((ix | (int)((lx | (uint)(-(int)lx)) >> 31)) > 0x3ff00000) return double.NaN; // |x|>1
        if (ix == 0x3ff00000) return x > 0 ? double.PositiveInfinity : double.NegativeInfinity;
        if (ix < 0x3e300000 && (Huge + x) > Zero) return x; // x<2**-28
        x = WithHi(x, ix); // x <- |x|
        if (ix < 0x3fe00000)
        {
            // x < 0.5
            t = x + x;
            t = 0.5 * Log1p(t + t * x / (One - x));
        }
        else
        {
            t = 0.5 * Log1p((x + x) / (One - x));
        }
        return hx >= 0 ? t : -t;
    }

    /// <summary>V8 <c>ieee754::sinh</c> (fdlibm e_sinh.c algorithm with V8's thresholds).</summary>
    public static double Sinh(double x)
    {
        const double KSinhOverflow = 710.4758600739439;
        const double TwoM28 = 3.725290298461914e-9; // 2^-28, empty lower half
        const double LogMaxD = 709.7822265625; // 0x40862E42 00000000, empty lower half
        const double Shuge = 1.0e307;

        double h = x < 0 ? -0.5 : 0.5;
        // |x| in [0, 22]. return sign(x)*0.5*(E+E/(E+1))
        double ax = System.Math.Abs(x);
        if (ax < 22)
        {
            // For |x| < 2^-28, sinh(x) = x
            if (ax < TwoM28) return x;
            double t = Expm1(ax);
            if (ax < 1) return h * Mad(2.0, t, -(t * t / (t + 1.0)));
            return h * (t + t / (t + 1.0));
        }
        // |x| in [22, log(maxdouble)], return 0.5 * exp(|x|)
        if (ax < LogMaxD) return h * Exp(ax);
        // |x| in [log(maxdouble), overflowthreshold]
        // overflowthreshold = 710.4758600739426
        if (ax <= KSinhOverflow)
        {
            double w = Exp(0.5 * ax);
            double t = h * w;
            return t * w;
        }
        // |x| > overflowthreshold or x = NaN, sinh(x) overflow
        return x * Shuge;
    }

    /// <summary>V8 <c>ieee754::cosh</c> (fdlibm e_cosh.c algorithm with V8's thresholds).</summary>
    public static double Cosh(double x)
    {
        const double KCoshOverflow = 710.4758600739439;
        int ix = Hi(x) & 0x7fffffff;

        // |x| in [0,0.5*log2], return 1+expm1(|x|)^2/(2*exp(|x|))
        if (ix < 0x3fd62e43)
        {
            double t = Expm1(System.Math.Abs(x));
            double w = One + t;
            // For |x| < 2^-55, cosh(x) = 1
            if (ix < 0x3c800000) return w;
            return One + (t * t) / (w + w);
        }

        // |x| in [0.5*log2, 22], return (exp(|x|)+1/exp(|x|)/2
        if (ix < 0x40360000)
        {
            double t = Exp(System.Math.Abs(x));
            return Mad(Half, t, Half / t);
        }

        // |x| in [22, log(maxdouble)], return half*exp(|x|)
        if (ix < 0x40862e42) return Half * Exp(System.Math.Abs(x));

        // |x| in [log(maxdouble), overflowthreshold]
        if (System.Math.Abs(x) <= KCoshOverflow)
        {
            double w = Exp(Half * System.Math.Abs(x));
            double t = Half * w;
            return t * w;
        }

        // x is INF or NaN
        if (ix >= 0x7ff00000) return x * x;

        // |x| > overflowthreshold.
        return double.PositiveInfinity;
    }

    /// <summary>V8 <c>ieee754::tanh</c> (FreeBSD s_tanh.c).</summary>
    public static double Tanh(double x)
    {
        double t, z;
        int jx = Hi(x);
        int ix = jx & 0x7fffffff;

        // x is INF or NaN
        if (ix >= 0x7ff00000)
        {
            if (jx >= 0) return One / x + One; // tanh(+-inf)=+-1
            return One / x - One; // tanh(NaN) = NaN
        }

        // |x| < 22
        if (ix < 0x40360000)
        {
            // |x|<22
            if (ix < 0x3e300000)
            {
                // |x|<2**-28
                if (Huge + x > One) return x; // tanh(tiny) = tiny with inexact
            }
            if (ix >= 0x3ff00000)
            {
                // |x|>=1
                t = Expm1(2.0 * System.Math.Abs(x));
                z = One - 2.0 / (t + 2.0);
            }
            else
            {
                t = Expm1(-2.0 * System.Math.Abs(x));
                z = -t / (t + 2.0);
            }
        }
        else
        {
            // |x| >= 22, return +-1
            z = One - Tiny; // raise inexact flag
        }
        return jx >= 0 ? z : -z;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // cbrt
    // ---------------------------------------------------------------------------------------------------------------

    private const uint B1 = 715094163; // B1 = (1023-1023/3-0.03306235651)*2**20
    private const uint B2 = 696219795; // B2 = (1023-1023/3-54/3-0.03306235651)*2**20
    private const double CbrtP0 = 1.87595182427177009643; // 0x3ffe03e6, 0x0f61e692
    private const double CbrtP1 = -1.88497979543377169875; // 0xbffe28e0, 0x92f02420
    private const double CbrtP2 = 1.621429720105354466140; // 0x3ff9f160, 0x4a49d6c2
    private const double CbrtP3 = -0.758397934778766047437; // 0xbfe844cb, 0xbee751d9
    private const double CbrtP4 = 0.145996192886612446982; // 0x3fc2b000, 0xd4e4edd7

    /// <summary>FreeBSD s_cbrt.c (V8 <c>ieee754::cbrt</c>).</summary>
    public static double Cbrt(double x)
    {
        double r, s, t = 0.0, w;
        uint sign, high, low;

        uint hx = (uint)Hi(x);
        low = Lo(x);
        sign = hx & 0x80000000; // sign= sign(x)
        hx ^= sign;
        if (hx >= 0x7ff00000) return x + x; // cbrt(NaN,INF) is itself

        // Rough cbrt to 5 bits:
        if (hx < 0x00100000)
        {
            // zero or subnormal?
            if ((hx | low) == 0) return x; // cbrt(0) is itself
            t = FromWords(0x43500000, 0); // set t= 2**54
            t *= x;
            high = (uint)Hi(t);
            t = FromWords((int)(sign | ((high & 0x7fffffff) / 3 + B2)), 0);
        }
        else
        {
            t = FromWords((int)(sign | (hx / 3 + B1)), 0);
        }

        // New cbrt to 23 bits:
        //    cbrt(x) = t*cbrt(x/t**3) ~= t*P(t**3/x)
        r = (t * t) * (t / x);
        t = t * Mad((r * r) * r, Mad(r, CbrtP4, CbrtP3), Mad(r, Mad(r, CbrtP2, CbrtP1), CbrtP0));

        // Round t away from zero to 23 bits.
        ulong bits = (ulong)BitConverter.DoubleToInt64Bits(t);
        bits = (bits + 0x80000000UL) & 0xffffffffc0000000UL;
        t = BitConverter.Int64BitsToDouble((long)bits);

        // one step Newton iteration to 53 bits with error < 0.667 ulps
        s = t * t; // t*t is exact
        r = x / s; // error <= 0.5 ulps; |r| < |t|
        w = t + t; // t+t is exact
        r = (r - t) / (w + r); // r-t is exact; w+r ~= 3*t
        t = Mad(t, r, t); // error <= 0.5 + 0.5/3 + epsilon
        return t;
    }
}
