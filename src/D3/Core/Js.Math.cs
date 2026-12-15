// JS-semantics helpers (no D3 source file): Math.* functions and the ToInt32/ToUint32 conversions used by JS
// bitwise operators. Mirrors ECMAScript 2024 §21.3 (Math) and §7.1.6–7.1.7 (ToInt32/ToUint32).
using System.Numerics;

namespace D3Net;

internal static partial class Js
{
    // ---------------------------------------------------------------------------------------------------------------
    // Rounding and sign
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Exactly JS <c>Math.round(x)</c>: rounds half toward +Infinity (<c>Math.round(2.5)</c> = 3, <c>Math.round(-2.5)</c>
    /// = -2); NaN, ±Infinity and ±0 are returned unchanged; values in [-0.5, 0) give -0; values in (0, 0.5) give +0;
    /// exact for every double (no x + 0.5 precision loss). NOT <c>System.Math.Round</c> (banker's rounding).
    /// </summary>
    public static double Round(double x)
    {
        if (!double.IsFinite(x) || x == 0) return x;
        double v = System.Math.Ceiling(x); // V8: Float64RoundUp(x), then step back if it went more than 0.5 up
        if (v - 0.5 > x) v -= 1.0;
        return v;
    }

    /// <summary>JS <c>Math.sign(x)</c>: NaN → NaN, ±0 → ±0 (sign preserved), otherwise ±1. (C# <c>Math.Sign</c> returns int and throws on NaN.)</summary>
    public static double Sign(double x) => double.IsNaN(x) || x == 0 ? x : x > 0 ? 1.0 : -1.0;

    /// <summary>JS <c>Math.trunc(x)</c>: integral part, toward zero; keeps -0 (<c>Math.trunc(-0.5)</c> = -0).</summary>
    public static double Trunc(double x) => System.Math.Truncate(x);

    /// <summary>
    /// JS ToIntegerOrInfinity (spec operation used for indexes/counts of built-ins): NaN and ±0 → +0; ±Infinity
    /// unchanged; otherwise truncated toward zero (never returns -0).
    /// </summary>
    public static double ToIntegerOrInfinity(double x) => double.IsNaN(x) || x == 0 ? 0 : System.Math.Truncate(x) + 0.0;

    /// <summary>JS <c>Math.floor(x)</c> (same as <c>System.Math.Floor</c>; keeps -0).</summary>
    public static double Floor(double x) => System.Math.Floor(x);

    /// <summary>JS <c>Math.ceil(x)</c> (same as <c>System.Math.Ceiling</c>; <c>Math.ceil(-0.5)</c> = -0).</summary>
    public static double Ceil(double x) => System.Math.Ceiling(x);

    /// <summary>JS <c>Math.abs(x)</c>.</summary>
    public static double Abs(double x) => System.Math.Abs(x);

    /// <summary>JS <c>Math.fround(x)</c>: rounds to the nearest float32 (ties to even) and back to double.</summary>
    public static double Fround(double x) => (float)x;

    /// <summary>JS <c>Math.clz32(x)</c>: number of leading zero bits of ToUint32(x) (32 for 0, NaN, ±Infinity).</summary>
    public static int Clz32(double x) => BitOperations.LeadingZeroCount(ToUint32(x));

    /// <summary>JS <c>Math.imul(a, b)</c>: 32-bit wrapping multiplication of ToInt32(a) and ToInt32(b).</summary>
    public static int Imul(double a, double b) => unchecked(ToInt32(a) * ToInt32(b));

    // ---------------------------------------------------------------------------------------------------------------
    // Max / Min / Hypot
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>JS <c>Math.max(a, b)</c>: NaN if either is NaN; +0 is greater than -0.</summary>
    public static double Max(double a, double b)
    {
        if (double.IsNaN(a) || double.IsNaN(b)) return double.NaN;
        if (a == b) return a == 0 && double.IsNegative(a) ? b : a;
        return a > b ? a : b;
    }

    /// <summary>JS <c>Math.min(a, b)</c>: NaN if either is NaN; -0 is less than +0.</summary>
    public static double Min(double a, double b)
    {
        if (double.IsNaN(a) || double.IsNaN(b)) return double.NaN;
        if (a == b) return a == 0 && double.IsNegative(a) ? a : b;
        return a < b ? a : b;
    }

    /// <summary>JS <c>Math.max(...values)</c>: -Infinity for no arguments; NaN if any is NaN; +0 &gt; -0.</summary>
    public static double Max(params ReadOnlySpan<double> values)
    {
        double result = double.NegativeInfinity;
        foreach (double v in values) result = Max(result, v);
        return result;
    }

    /// <summary>JS <c>Math.min(...values)</c>: +Infinity for no arguments; NaN if any is NaN; -0 &lt; +0.</summary>
    public static double Min(params ReadOnlySpan<double> values)
    {
        double result = double.PositiveInfinity;
        foreach (double v in values) result = Min(result, v);
        return result;
    }

    /// <summary>
    /// Exactly JS <c>Math.hypot(...values)</c> as implemented by V8 (bit-identical): +Infinity if any argument is
    /// ±Infinity (even with a NaN present); otherwise NaN if any is NaN; +0 if all are zero or there are none;
    /// otherwise values are scaled by the largest magnitude and squared-summed with Kahan compensation.
    /// </summary>
    public static double Hypot(params ReadOnlySpan<double> values)
    {
        int length = values.Length;
        if (length == 0) return 0;
        bool oneArgIsNaN = false;
        double max = 0;
        for (int i = 0; i < length; i++)
        {
            double value = values[i];
            if (double.IsNaN(value))
            {
                oneArgIsNaN = true;
            }
            else
            {
                double absValue = System.Math.Abs(value);
                if (absValue > max) max = absValue;
            }
        }
        if (max == double.PositiveInfinity) return double.PositiveInfinity;
        if (oneArgIsNaN) return double.NaN;
        if (max == 0) return 0;

        // Kahan summation to avoid rounding errors.
        // Normalize the numbers to the largest one to avoid overflow.
        double sum = 0;
        double compensation = 0;
        for (int i = 0; i < length; i++)
        {
            double n = System.Math.Abs(values[i]) / max;
            double summand = n * n - compensation;
            double preliminary = sum + summand;
            compensation = (preliminary - sum) - summand;
            sum = preliminary;
        }
        return System.Math.Sqrt(sum) * max;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Power
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// JS <c>Math.pow(x, y)</c> / <c>x ** y</c>, as V8 computes it: the JS special cases first — y NaN → NaN (C#:
    /// <c>Pow(1, NaN)</c> = 1); y = ±0 → 1 even for NaN x; |x| = 1 with y = ±Infinity → NaN (C#: 1) — then
    /// y = 2 → <c>x * x</c> and y = 0.5 with x ≥ +0 → <c>Math.Sqrt(x)</c> (V8 shortcuts; the platform <c>pow</c> is off
    /// by one ulp for ~0.1 % of those), otherwise the platform <c>pow</c> via <c>System.Math.Pow</c>, which is what V8
    /// calls. Verified bit-identical to node on macOS/arm64 over 460,000 cases; on other OSes the platform pow may
    /// differ from V8's in the last bit.
    /// </summary>
    public static double Pow(double x, double y)
    {
        if (double.IsNaN(y)) return double.NaN;
        if (y == 0) return 1;
        if (double.IsInfinity(y) && System.Math.Abs(x) == 1) return double.NaN;
        if (y == 2) return x * x;
        if (y == 0.5 && !double.IsNegative(x) && !double.IsNaN(x)) return System.Math.Sqrt(x);
        return System.Math.Pow(x, y);
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Transcendental functions: bit-exact with V8 (fdlibm ports). System.Math differs in the last bit for 1-35 % of
    // arguments, so ALWAYS use these where JS calls Math.exp/log/sin/cos/... .
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Selects which V8 build the transcendental functions reproduce bit for bit. V8 compiles its fdlibm port with
    /// clang, whose default <c>-ffp-contract=on</c> fuses <c>a*b+c</c> into FMA instructions on arm64 but not on x64,
    /// so <c>Math.sin</c> etc. differ in the last bit for ~0.5 % of arguments between the two. Default <c>true</c>:
    /// arm64 V8 (Apple Silicon — the node used to produce this port's expected values). Set <c>false</c> to match V8
    /// on x64. Process-wide; does not affect anything except the fdlibm-based functions below.
    /// </summary>
    public static bool FmaContraction
    {
        get => Fdlibm.FmaContraction;
        set => Fdlibm.FmaContraction = value;
    }

    /// <summary>JS <c>Math.exp(x)</c>: e^x; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Exp(double x) => Fdlibm.Exp(x);

    /// <summary>JS <c>Math.expm1(x)</c>: e^x - 1, accurate near 0 (-0 → -0); bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Expm1(double x) => Fdlibm.Expm1(x);

    /// <summary>JS <c>Math.log(x)</c>: natural logarithm (0 → -Infinity, x &lt; 0 → NaN); bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Log(double x) => Fdlibm.Log(x);

    /// <summary>JS <c>Math.log1p(x)</c>: ln(1 + x), accurate near 0 (-1 → -Infinity, x &lt; -1 → NaN); bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Log1p(double x) => Fdlibm.Log1p(x);

    /// <summary>JS <c>Math.log2(x)</c>: base-2 logarithm; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Log2(double x) => Fdlibm.Log2(x);

    /// <summary>JS <c>Math.log10(x)</c>: base-10 logarithm; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Log10(double x) => Fdlibm.Log10(x);

    /// <summary>JS <c>Math.sin(x)</c>: sine (±Infinity → NaN); bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Sin(double x) => Fdlibm.Sin(x);

    /// <summary>JS <c>Math.cos(x)</c>: cosine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Cos(double x) => Fdlibm.Cos(x);

    /// <summary>JS <c>Math.tan(x)</c>: tangent; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Tan(double x) => Fdlibm.Tan(x);

    /// <summary>JS <c>Math.asin(x)</c>: arcsine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Asin(double x) => Fdlibm.Asin(x);

    /// <summary>JS <c>Math.acos(x)</c>: arccosine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Acos(double x) => Fdlibm.Acos(x);

    /// <summary>JS <c>Math.atan(x)</c>: arctangent; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Atan(double x) => Fdlibm.Atan(x);

    /// <summary>JS <c>Math.sinh(x)</c>: hyperbolic sine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Sinh(double x) => Fdlibm.Sinh(x);

    /// <summary>JS <c>Math.cosh(x)</c>: hyperbolic cosine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Cosh(double x) => Fdlibm.Cosh(x);

    /// <summary>JS <c>Math.tanh(x)</c>: hyperbolic tangent; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Tanh(double x) => Fdlibm.Tanh(x);

    /// <summary>JS <c>Math.asinh(x)</c>: inverse hyperbolic sine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Asinh(double x) => Fdlibm.Asinh(x);

    /// <summary>JS <c>Math.acosh(x)</c>: inverse hyperbolic cosine; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Acosh(double x) => Fdlibm.Acosh(x);

    /// <summary>JS <c>Math.atanh(x)</c>: inverse hyperbolic tangent; bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Atanh(double x) => Fdlibm.Atanh(x);

    /// <summary>JS <c>Math.cbrt(x)</c>: cube root (keeps sign, -0 → -0); bit-identical to V8 (fdlibm port, see <see cref="Fdlibm"/>).</summary>
    public static double Cbrt(double x) => Fdlibm.Cbrt(x);

    /// <summary>JS <c>Math.atan2(y, x)</c>: bit-identical to V8 (fdlibm port), including all ±0/±Infinity special cases.</summary>
    public static double Atan2(double y, double x) => Fdlibm.Atan2(y, x);

    /// <summary>JS <c>Math.sqrt(x)</c> (IEEE correctly rounded; identical to <c>System.Math.Sqrt</c>).</summary>
    public static double Sqrt(double x) => System.Math.Sqrt(x);

    // ---------------------------------------------------------------------------------------------------------------
    // ToInt32 / ToUint32 and bitwise operators
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// JS ToInt32 (what <c>x | 0</c>, <c>~~x</c> and every bitwise operator apply): NaN and ±Infinity → 0; otherwise
    /// truncate toward zero and wrap modulo 2^32 into [-2^31, 2^31). NOT a C# <c>(int)</c> cast (undefined for out-of-range).
    /// </summary>
    public static int ToInt32(double x)
    {
        if (x > -2147483649.0 && x < 2147483648.0) return (int)x; // NaN fails both comparisons
        if (!double.IsFinite(x)) return 0;
        double t = System.Math.Truncate(x) % 4294967296.0;
        if (t < 0) t += 4294967296.0;
        return unchecked((int)(uint)t);
    }

    /// <summary>JS ToUint32 (what <c>x &gt;&gt;&gt; 0</c> applies): like <see cref="ToInt32"/> but wrapped into [0, 2^32).</summary>
    public static uint ToUint32(double x) => unchecked((uint)ToInt32(x));

    /// <summary>JS ToUint16 (used by <c>String.fromCharCode</c>): ToInt32 wrapped into [0, 2^16).</summary>
    public static ushort ToUint16(double x) => unchecked((ushort)ToInt32(x));

    /// <summary>JS <c>x | 0</c> as a number (ToInt32 widened back to double).</summary>
    public static double Or0(double x) => ToInt32(x);

    /// <summary>JS <c>x &gt;&gt;&gt; 0</c> as a number (ToUint32 widened back to double).</summary>
    public static double Ushr0(double x) => ToUint32(x);

    /// <summary>JS <c>a &lt;&lt; b</c>: ToInt32(a) shifted left by ToUint32(b) &amp; 31, wrapping.</summary>
    public static int ShiftLeft(double a, double b) => ToInt32(a) << (int)(ToUint32(b) & 31);

    /// <summary>JS <c>a &gt;&gt; b</c>: arithmetic (sign-propagating) right shift of ToInt32(a) by ToUint32(b) &amp; 31.</summary>
    public static int ShiftRight(double a, double b) => ToInt32(a) >> (int)(ToUint32(b) & 31);

    /// <summary>JS <c>a &gt;&gt;&gt; b</c>: logical right shift of ToUint32(a) by ToUint32(b) &amp; 31 (result is unsigned).</summary>
    public static uint ShiftRightUnsigned(double a, double b) => ToUint32(a) >> (int)(ToUint32(b) & 31);
}
