// JS-semantics helpers (no D3 source file): Number constants, predicates and Number -> string conversions.
// Mirrors ECMAScript 2024 §21.1 (Number objects) and V8's implementation where the spec leaves freedom
// (Number.prototype.toString(radix) for radix != 10).
using System.Globalization;
using System.Numerics;
using System.Text;

namespace D3Net;

/// <summary>
/// JavaScript-semantics helpers shared by every module of the port. Each member documents the exact JS behaviour it
/// mirrors. All conversions are culture-invariant. Never use <c>double.ToString()</c>, string interpolation of doubles,
/// <c>double.Parse</c>, <c>System.Math.Round</c> or <c>List.Sort</c> where JS semantics matter: use these instead.
/// </summary>
internal static partial class Js
{
    // ---------------------------------------------------------------------------------------------------------------
    // Constants (Number.*)
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>JS <c>Number.EPSILON</c> = 2^-52 ≈ 2.220446049250313e-16. NOTE: C# <c>double.Epsilon</c> is NOT this; it is JS <c>Number.MIN_VALUE</c>.</summary>
    public const double Epsilon = 2.220446049250313e-16;

    /// <summary>JS <c>Number.MAX_SAFE_INTEGER</c> = 2^53 - 1.</summary>
    public const double MaxSafeInteger = 9007199254740991.0;

    /// <summary>JS <c>Number.MIN_SAFE_INTEGER</c> = -(2^53 - 1).</summary>
    public const double MinSafeInteger = -9007199254740991.0;

    /// <summary>JS <c>Number.MAX_VALUE</c> ≈ 1.7976931348623157e+308 (same as <c>double.MaxValue</c>).</summary>
    public const double MaxValue = double.MaxValue;

    /// <summary>JS <c>Number.MIN_VALUE</c> = 5e-324, the smallest positive subnormal (same as C# <c>double.Epsilon</c>).</summary>
    public const double MinValue = double.Epsilon;

    // ---------------------------------------------------------------------------------------------------------------
    // Predicates
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>JS <c>Number.isNaN(x)</c> (and global <c>isNaN</c> for an argument that is already a number).</summary>
    public static bool IsNaN(double x) => double.IsNaN(x);

    /// <summary>JS <c>Number.isFinite(x)</c> / <c>isFinite(x)</c> for a number: false for NaN and ±Infinity.</summary>
    public static bool IsFinite(double x) => double.IsFinite(x);

    /// <summary>JS <c>Number.isInteger(x)</c>: finite and has no fractional part (true for -0).</summary>
    public static bool IsInteger(double x) => double.IsFinite(x) && System.Math.Truncate(x) == x;

    /// <summary>JS <c>Number.isSafeInteger(x)</c>: an integer with |x| ≤ 2^53 - 1.</summary>
    public static bool IsSafeInteger(double x) => IsInteger(x) && System.Math.Abs(x) <= MaxSafeInteger;

    /// <summary>True if <paramref name="x"/> is -0 (JS <c>Object.is(x, -0)</c>).</summary>
    public static bool IsNegativeZero(double x) => x == 0 && double.IsNegative(x);

    /// <summary>JS <c>Object.is(a, b)</c> (SameValue): like <c>===</c> but NaN equals NaN and +0 differs from -0.</summary>
    public static bool ObjectIs(double a, double b) =>
        double.IsNaN(a) ? double.IsNaN(b) : a == b && double.IsNegative(a) == double.IsNegative(b);

    /// <summary>JS SameValueZero (used by <c>Map</c>, <c>Set</c>, <c>includes</c>): like <c>===</c> but NaN equals NaN.</summary>
    public static bool SameValueZero(double a, double b) => double.IsNaN(a) ? double.IsNaN(b) : a == b;

    // ---------------------------------------------------------------------------------------------------------------
    // Number -> string
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Exactly JS <c>String(x)</c> / <c>`${x}`</c> / <c>x.toString()</c> (Number::toString, radix 10): the shortest digit
    /// string that round-trips; decimal notation when 1e-7 ≤ |x| &lt; 1e21, otherwise exponent form
    /// (<c>"1e+21"</c>, <c>"1.5e-7"</c>); <c>"NaN"</c>, <c>"Infinity"</c>, <c>"-Infinity"</c>; -0 gives <c>"0"</c>.
    /// </summary>
    public static string NumberToString(double x)
    {
        if (double.IsNaN(x)) return "NaN";
        if (x == 0) return "0";
        if (double.IsInfinity(x)) return x > 0 ? "Infinity" : "-Infinity";
        if (x < 0) return "-" + NumberToString(-x);
        if (x < 1e15 && System.Math.Floor(x) == x) return ((long)x).ToString(CultureInfo.InvariantCulture);

        ShortestDigits(x, out string s, out int n);
        int k = s.Length;
        if (k <= n && n <= 21) return s + new string('0', n - k);
        if (0 < n && n <= 21) return string.Concat(s.AsSpan(0, n), ".", s.AsSpan(n));
        if (-6 < n && n <= 0) return "0." + new string('0', -n) + s;
        int e = n - 1;
        string exp = (e < 0 ? "e-" : "e+") + System.Math.Abs(e).ToString(CultureInfo.InvariantCulture);
        return k == 1 ? s + exp : string.Concat(s.AsSpan(0, 1), ".", s.AsSpan(1), exp);
    }

    /// <summary>
    /// Exactly JS <c>x.toFixed(fractionDigits)</c>: picks the integer n for which n / 10^f - x is closest to zero (the
    /// larger n on an exact tie, computed exactly on the binary value — so <c>(1.005).toFixed(2)</c> is "1.00" and
    /// <c>(2.5).toFixed(0)</c> is "3"); |x| ≥ 1e21 falls back to <see cref="NumberToString"/>; keeps the sign of values
    /// that round to zero (<c>(-0.0001).toFixed(2)</c> is "-0.00") but not of -0 (gives "0.00").
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">"toFixed() digits argument must be between 0 and 100" (JS RangeError).</exception>
    public static string ToFixed(double x, int fractionDigits = 0)
    {
        int f = fractionDigits;
        if (f < 0 || f > 100) throw new ArgumentOutOfRangeException(null, "toFixed() digits argument must be between 0 and 100");
        if (!double.IsFinite(x)) return NumberToString(x);
        string s = "";
        if (x < 0) { s = "-"; x = -x; }
        if (x >= 1e21) return s + NumberToString(x);

        string m;
        if (x == 0)
        {
            m = "0";
        }
        else
        {
            ToRational(x, out BigInteger p, out BigInteger q);
            m = RoundHalfUpDiv(p * BigInteger.Pow(10, f), q).ToString(CultureInfo.InvariantCulture);
        }
        if (f != 0)
        {
            int k = m.Length;
            if (k <= f)
            {
                m = new string('0', f + 1 - k) + m;
                k = f + 1;
            }
            m = string.Concat(m.AsSpan(0, k - f), ".", m.AsSpan(k - f));
        }
        return s + m;
    }

    /// <summary>
    /// Exactly JS <c>x.toExponential(fractionDigits)</c>. With <paramref name="fractionDigits"/> null (JS
    /// <c>undefined</c>) uses as many digits as needed to uniquely represent x (the shortest round-trip digits);
    /// otherwise rounds the exact binary value to f+1 significant digits, ties toward the larger magnitude.
    /// Non-finite values return <see cref="NumberToString"/> before the range check, as in JS.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">"toExponential() argument must be between 0 and 100" (JS RangeError).</exception>
    public static string ToExponential(double x, int? fractionDigits = null)
    {
        if (!double.IsFinite(x)) return NumberToString(x);
        if (fractionDigits is int fd && (fd < 0 || fd > 100))
            throw new ArgumentOutOfRangeException(null, "toExponential() argument must be between 0 and 100");
        string s = "";
        if (x < 0) { s = "-"; x = -x; }
        string m;
        int e;
        if (x == 0)
        {
            m = new string('0', (fractionDigits ?? 0) + 1);
            e = 0;
        }
        else if (fractionDigits is int f)
        {
            ExactDigits(x, f + 1, out m, out e);
        }
        else
        {
            ShortestDigits(x, out m, out int n);
            e = n - 1;
        }
        if (m.Length > 1) m = string.Concat(m.AsSpan(0, 1), ".", m.AsSpan(1));
        return s + m + (e < 0 ? "e-" : "e+") + System.Math.Abs(e).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Exactly JS <c>x.toPrecision(precision)</c>: rounds the exact binary value to p significant digits (ties toward
    /// the larger magnitude) and uses exponent notation when the exponent e &lt; -6 or e ≥ p. A null precision (JS
    /// <c>undefined</c>) returns <see cref="NumberToString"/>. Non-finite values return <see cref="NumberToString"/>
    /// before the range check, as in JS.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">"toPrecision() argument must be between 1 and 100" (JS RangeError).</exception>
    public static string ToPrecision(double x, int? precision)
    {
        if (precision is not int p || !double.IsFinite(x)) return NumberToString(x);
        if (p < 1 || p > 100) throw new ArgumentOutOfRangeException(null, "toPrecision() argument must be between 1 and 100");
        string s = "";
        if (x < 0) { s = "-"; x = -x; }
        string m;
        int e;
        if (x == 0)
        {
            m = new string('0', p);
            e = 0;
        }
        else
        {
            ExactDigits(x, p, out m, out e);
            if (e < -6 || e >= p)
            {
                if (p != 1) m = string.Concat(m.AsSpan(0, 1), ".", m.AsSpan(1));
                return s + m + (e < 0 ? "e-" : "e+") + System.Math.Abs(e).ToString(CultureInfo.InvariantCulture);
            }
        }
        if (e == p - 1) return s + m;
        if (e >= 0) return s + string.Concat(m.AsSpan(0, e + 1), ".", m.AsSpan(e + 1));
        return s + "0." + new string('0', -(e + 1)) + m;
    }

    /// <summary>JS <c>x.toPrecision(precision)</c> with a non-null precision.</summary>
    public static string ToPrecision(double x, int precision) => ToPrecision(x, (int?)precision);

    private const string RadixChars = "0123456789abcdefghijklmnopqrstuvwxyz";

    /// <summary>
    /// Exactly JS <c>x.toString(radix)</c> as implemented by V8 (<c>DoubleToRadixCString</c>; the spec leaves non-10
    /// radixes implementation-defined): fraction digits are generated only up to the precision of the input, rounding
    /// half to even; integer digits beyond 2^53 are filled with zeros. Radix 10 is <see cref="NumberToString"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">"toString() radix argument must be between 2 and 36" (JS RangeError).</exception>
    public static string ToStringRadix(double x, int radix)
    {
        if (radix < 2 || radix > 36) throw new ArgumentOutOfRangeException(null, "toString() radix argument must be between 2 and 36");
        if (radix == 10 || !double.IsFinite(x)) return NumberToString(x);
        if (x == 0) return "0";

        // Port of V8 src/numbers/conversions.cc DoubleToRadixCString.
        const int kBufferSize = 2200;
        char[] buffer = new char[kBufferSize];
        int integerCursor = kBufferSize / 2;
        int fractionCursor = integerCursor;
        bool negative = x < 0;
        double value = negative ? -x : x;

        double integer = System.Math.Floor(value);
        double fraction = value - integer;
        // We only compute fractional digits up to the input double's precision.
        double delta = 0.5 * (System.Math.BitIncrement(value) - value);
        delta = System.Math.Max(System.Math.BitIncrement(0.0), delta);
        if (fraction >= delta)
        {
            // Insert decimal point.
            buffer[fractionCursor++] = '.';
            do
            {
                // Shift up by one digit.
                fraction *= radix;
                delta *= radix;
                // Write digit.
                int digit = (int)fraction;
                buffer[fractionCursor++] = RadixChars[digit];
                // Calculate remainder.
                fraction -= digit;
                // Round to even.
                if (fraction > 0.5 || (fraction == 0.5 && (digit & 1) != 0))
                {
                    if (fraction + delta > 1)
                    {
                        // We need to back trace already written digits in case of carry-over.
                        while (true)
                        {
                            fractionCursor--;
                            if (fractionCursor == kBufferSize / 2)
                            {
                                // Carry over to the integer part.
                                integer += 1;
                                break;
                            }
                            char c = buffer[fractionCursor];
                            // Reconstruct digit.
                            int d = c > '9' ? (c - 'a' + 10) : (c - '0');
                            if (d + 1 < radix)
                            {
                                buffer[fractionCursor++] = RadixChars[d + 1];
                                break;
                            }
                        }
                        break;
                    }
                }
            } while (fraction >= delta);
        }

        // Compute integer digits. Fill unrepresented digits with zero.
        while (V8Exponent(integer / radix) > 0)
        {
            integer /= radix;
            buffer[--integerCursor] = '0';
        }
        do
        {
            double remainder = integer % radix; // C fmod
            buffer[--integerCursor] = RadixChars[(int)remainder];
            integer = (integer - remainder) / radix;
        } while (integer > 0);

        // Add sign.
        if (negative) buffer[--integerCursor] = '-';
        return new string(buffer, integerCursor, fractionCursor - integerCursor);
    }

    /// <summary>V8 <c>Double::Exponent()</c>: unbiased exponent of the 53-bit integer significand (-1074 for subnormals/zero).</summary>
    private static int V8Exponent(double d)
    {
        long bits = BitConverter.DoubleToInt64Bits(d);
        int biased = (int)((bits >> 52) & 0x7FF);
        return biased == 0 ? -1074 : biased - 1075;
    }

    // ---------------------------------------------------------------------------------------------------------------
    // Exact decimal digit generation
    // ---------------------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shortest round-trip decimal digits of a finite positive double: <paramref name="digits"/> (no leading or trailing
    /// zeros) and n such that the value is 0.digits × 10^n (ECMAScript Number::toString's k digits s and n).
    /// Uses .NET's shortest round-trippable formatting ("R", IEEE-correct since .NET Core 3.0), whose digits are the
    /// shortest and closest, as the spec requires.
    /// </summary>
    internal static void ShortestDigits(double v, out string digits, out int n)
    {
        string r = v.ToString("R", CultureInfo.InvariantCulture);
        int ePos = r.IndexOf('E');
        int exp10 = 0;
        ReadOnlySpan<char> mant = r;
        if (ePos >= 0)
        {
            exp10 = int.Parse(r.AsSpan(ePos + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
            mant = r.AsSpan(0, ePos);
        }
        int dot = mant.IndexOf('.');
        var sb = new StringBuilder(mant.Length);
        int intLen;
        if (dot < 0)
        {
            sb.Append(mant);
            intLen = mant.Length;
        }
        else
        {
            sb.Append(mant[..dot]).Append(mant[(dot + 1)..]);
            intLen = dot;
        }
        string all = sb.ToString();
        int point = intLen + exp10;
        int lead = 0;
        while (lead < all.Length - 1 && all[lead] == '0') lead++;
        all = all[lead..].TrimEnd('0');
        digits = all;
        n = point - lead;
    }

    /// <summary>
    /// Exactly rounds finite positive <paramref name="v"/> to <paramref name="precision"/> significant decimal digits
    /// (ties toward the larger digit string, as ECMAScript's toExponential/toPrecision specify): returns the digit
    /// string (exactly <paramref name="precision"/> long) and the decimal exponent e of its first digit.
    /// </summary>
    internal static void ExactDigits(double v, int precision, out string digits, out int e)
    {
        ToRational(v, out BigInteger p, out BigInteger q);
        e = (int)System.Math.Floor(System.Math.Log10(v));
        while (ComparePow10(p, q, e) < 0) e--;
        while (ComparePow10(p, q, e + 1) >= 0) e++;
        int shift = e - (precision - 1);
        BigInteger n = shift >= 0
            ? RoundHalfUpDiv(p, q * BigInteger.Pow(10, shift))
            : RoundHalfUpDiv(p * BigInteger.Pow(10, -shift), q);
        if (n == BigInteger.Pow(10, precision))
        {
            n = BigInteger.Pow(10, precision - 1);
            e++;
        }
        digits = n.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>Compares p/q with 10^k.</summary>
    private static int ComparePow10(BigInteger p, BigInteger q, int k) =>
        k >= 0 ? p.CompareTo(q * BigInteger.Pow(10, k)) : (p * BigInteger.Pow(10, -k)).CompareTo(q);

    /// <summary>Exact value of a finite non-negative double as the fraction p/q (q a power of two).</summary>
    private static void ToRational(double v, out BigInteger p, out BigInteger q)
    {
        long bits = BitConverter.DoubleToInt64Bits(v) & long.MaxValue;
        int biased = (int)(bits >> 52);
        long mant = bits & 0xFFFFFFFFFFFFFL;
        int e2;
        if (biased == 0) e2 = -1074;
        else { mant |= 1L << 52; e2 = biased - 1075; }
        if (e2 >= 0) { p = new BigInteger(mant) << e2; q = BigInteger.One; }
        else { p = new BigInteger(mant); q = BigInteger.One << -e2; }
    }

    /// <summary>round(num/den) with exact ties rounded up (num, den ≥ 0).</summary>
    private static BigInteger RoundHalfUpDiv(BigInteger num, BigInteger den) => (2 * num + den) / (2 * den);

    /// <summary>Correctly rounded (round-half-even) conversion of a non-negative integer to double (Infinity on overflow).</summary>
    internal static double BigIntegerToDouble(BigInteger n)
    {
        if (n.Sign == 0) return 0;
        long bitLength = (long)n.GetBitLength();
        if (bitLength <= 53) return (double)(long)n;
        if (bitLength > 1100) return double.PositiveInfinity;
        int shift = (int)(bitLength - 53);
        BigInteger top = n >> shift;
        BigInteger rem = n - (top << shift);
        BigInteger half = BigInteger.One << (shift - 1);
        int c = rem.CompareTo(half);
        if (c > 0 || (c == 0 && !top.IsEven)) top += 1;
        return System.Math.ScaleB((double)(long)top, shift);
    }
}
