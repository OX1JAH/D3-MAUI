// JS-semantics helpers (no D3 source file): string/value -> Number conversions.
// Mirrors ECMAScript 2024 §7.1.4 ToNumber / §7.1.4.1.1 StringToNumber, §19.2.4 parseFloat, §19.2.5 parseInt,
// and V8's src/numbers/conversions.cc where the spec allows approximation (parseInt for radixes other than 2^k / 10).
using System.Collections;
using System.Globalization;
using System.Numerics;

namespace D3Net;

internal static partial class Js
{
    /// <summary>
    /// True for the characters JS treats as white space when trimming or converting strings (StrWhiteSpaceChar:
    /// TAB, LF, VT, FF, CR, SPACE, U+00A0, U+1680, U+2000–U+200A, U+2028, U+2029, U+202F, U+205F, U+3000, U+FEFF).
    /// Differs from <c>char.IsWhiteSpace</c>, which also accepts U+0085 and U+001C–U+001F but not U+FEFF.
    /// </summary>
    public static bool IsWhiteSpace(char c) => (int)c switch
    {
        0x09 or 0x0A or 0x0B or 0x0C or 0x0D or 0x20 or 0xA0 or 0x1680 or 0x2028 or 0x2029 or 0x202F or 0x205F
            or 0x3000 or 0xFEFF => true,
        >= 0x2000 and <= 0x200A => true,
        _ => false,
    };

    /// <summary>
    /// Exactly JS <c>Number(s)</c> / unary <c>+s</c> for a string: trims JS white space; "" (after trimming) → 0;
    /// <c>0x</c>/<c>0o</c>/<c>0b</c> prefixes (no sign allowed, any case); "Infinity" with optional sign (case-sensitive);
    /// a decimal literal with optional sign, fraction and exponent (no numeric separators); anything else → NaN.
    /// "-0" gives -0. Results are correctly rounded. A C# <c>null</c> is treated as JS <c>null</c> and gives 0
    /// (for JS <c>undefined</c> → NaN, use <c>double.NaN</c> directly).
    /// </summary>
    public static double ToNumber(string? s)
    {
        if (s is null) return 0;
        int start = 0, end = s.Length;
        while (start < end && IsWhiteSpace(s[start])) start++;
        while (end > start && IsWhiteSpace(s[end - 1])) end--;
        if (start == end) return 0;
        var t = s.AsSpan(start, end - start);

        if (t.Length > 2 && t[0] == '0')
        {
            int radix = (t[1] | 0x20) switch { 'x' => 16, 'o' => 8, 'b' => 2, _ => 0 };
            if (radix != 0)
            {
                BigInteger value = BigInteger.Zero;
                for (int i = 2; i < t.Length; i++)
                {
                    int d = DigitValue(t[i]);
                    if (d >= radix) return double.NaN;
                    value = value * radix + d;
                }
                return BigIntegerToDouble(value);
            }
        }

        int pos = 0;
        double result = ScanDecimal(t, ref pos);
        return pos == t.Length ? result : double.NaN;
    }

    /// <summary>
    /// JS <c>Number(value)</c> / unary <c>+value</c> for a runtime-typed value:
    /// <c>null</c> → 0 (JS null; JS undefined has no C# value — pass <c>double.NaN</c>); <c>bool</c> → 1/0;
    /// any .NET numeric primitive (incl. <c>decimal</c>, <c>BigInteger</c>, <c>Half</c>) → its value as double;
    /// <c>string</c> → <see cref="ToNumber(string?)"/>; <c>char</c> → as a one-character string (JS has no char);
    /// <c>JsDate</c> → its time value (JS <c>+date</c>; NaN for an Invalid Date);
    /// <c>DateTimeOffset</c> / <c>DateTime</c> → the time value of the same instant, exactly as
    /// <see cref="JsDate.TimeFromDateTimeOffset"/> / <see cref="JsDate.TimeFromDateTime"/> compute it (whole ms; a
    /// DateTime of Kind Utc is an instant, Unspecified is local wall-clock time in <see cref="JsDate.LocalTimeZone"/>,
    /// Local is converted by .NET when that zone is the system zone and read as wall-clock time otherwise);
    /// any other <see cref="IValueOf"/> → <c>Number(value.ValueOf())</c> (JS ToPrimitive with hint "number");
    /// <c>IEnumerable</c> (non-string, JS arrays) → <c>Number(String(array))</c>, i.e. [] → 0, [5] → 5, [1,2] → NaN;
    /// any other object → <c>Number(String(obj))</c> using <see cref="ToJsString(object?)"/> (usually NaN).
    /// </summary>
    public static double ToNumber(object? value) => value switch
    {
        null => 0,
        double d => d,
        float f => f,
        int i => i,
        long l => l,
        bool b => b ? 1 : 0,
        string s => ToNumber(s),
        char c => ToNumber(c.ToString()),
        short sh => sh,
        byte by => by,
        sbyte sb => sb,
        ushort us => us,
        uint ui => ui,
        ulong ul => ul,
        decimal m => (double)m,
        Half h => (double)h,
        BigInteger bi => (double)bi,
        JsDate date => date.GetTime(),
        DateTimeOffset dto => JsDate.TimeFromDateTimeOffset(dto),
        DateTime dt => JsDate.TimeFromDateTime(dt),
        IValueOf v => v.ValueOf() is var primitive && primitive is not IValueOf ? ToNumber(primitive) : ToNumber(ToJsString(value)),
        IEnumerable => ToNumber(ToJsString(value)),
        _ => ToNumber(ToJsString(value)),
    };

    /// <summary>
    /// Exactly JS <c>parseFloat(s)</c>: skips leading JS white space, then parses the longest prefix that is a decimal
    /// literal (optional sign, digits, optional fraction, optional exponent — an incomplete exponent like "1e" or
    /// "1e+" is ignored) or "Infinity" with optional sign; NaN when there is no such prefix. No hex. "-0" gives -0.
    /// A C# <c>null</c> is JS <c>String(null)</c> = "null" → NaN.
    /// </summary>
    public static double ParseFloat(string? s)
    {
        if (s is null) return double.NaN;
        int start = 0;
        while (start < s.Length && IsWhiteSpace(s[start])) start++;
        int pos = 0;
        return ScanDecimal(s.AsSpan(start), ref pos);
    }

    /// <summary>
    /// Exactly JS <c>parseInt(s, radix)</c> as implemented by V8: skips leading JS white space, optional sign; radix 0
    /// (JS <c>undefined</c>/0) means 10, or 16 when the string starts with "0x"/"0X"; radix 16 also accepts that prefix;
    /// radix outside 2..36 → NaN; parses the longest run of valid digits (NaN if none); "-0" gives -0.
    /// Radix 10 and powers of two are correctly rounded; other radixes use V8's 32-bit chunked accumulation (the spec
    /// permits an approximation there), reproduced exactly. A C# <c>null</c> is "null" (NaN unless radix ≥ 24, as in JS).
    /// </summary>
    public static double ParseInt(string? s, int radix = 0)
    {
        s ??= "null";
        int current = 0, end = s.Length;
        while (current < end && IsWhiteSpace(s[current])) current++;
        if (current == end) return double.NaN;
        bool negative = false;
        if (s[current] == '-')
        {
            negative = true;
            current++;
            if (current == end) return double.NaN;
        }
        else if (s[current] == '+')
        {
            current++;
            if (current == end) return double.NaN;
        }

        bool leadingZero = false;
        if (radix == 0)
        {
            radix = 10;
            if (s[current] == '0')
            {
                current++;
                if (current == end) return negative ? -0.0 : 0.0;
                if (s[current] == 'x' || s[current] == 'X')
                {
                    radix = 16;
                    current++;
                    if (current == end) return double.NaN;
                }
                else
                {
                    leadingZero = true;
                }
            }
        }
        else if (radix == 16)
        {
            if (s[current] == '0')
            {
                current++;
                if (current == end) return negative ? -0.0 : 0.0;
                if (s[current] == 'x' || s[current] == 'X')
                {
                    current++;
                    if (current == end) return double.NaN;
                }
                else
                {
                    leadingZero = true;
                }
            }
        }

        if (radix < 2 || radix > 36) return double.NaN;

        // Skip leading zeros.
        while (s[current] == '0')
        {
            leadingZero = true;
            current++;
            if (current == end) return negative ? -0.0 : 0.0;
        }

        if (!leadingZero && DigitValue(s[current]) >= radix) return double.NaN;

        double result;
        if ((radix & (radix - 1)) == 0 || radix == 10)
        {
            // Powers of two (V8 InternalStringToIntDouble, round-half-even with sticky bits) and radix 10 (V8 Strtod):
            // both are the correctly rounded value of the digit run.
            int digitsEnd = current;
            while (digitsEnd < end && DigitValue(s[digitsEnd]) < radix) digitsEnd++;
            if (radix == 10)
            {
                result = DecimalDigitsToDouble(s.AsSpan(current, digitsEnd - current), digitsEnd - current);
            }
            else
            {
                BigInteger value = BigInteger.Zero;
                for (int i = current; i < digitsEnd; i++) value = value * radix + DigitValue(s[i]);
                result = BigIntegerToDouble(value);
            }
        }
        else
        {
            // V8 NumberParseIntHelper::HandleGenericCase: accumulate 32-bit parts, then fold them into a double.
            const uint kMaximumMultiplier = 0xFFFFFFFFU / 36;
            result = 0;
            bool done = false;
            do
            {
                uint part = 0, multiplier = 1;
                while (true)
                {
                    int d = current < end ? DigitValue(s[current]) : 99;
                    if (d >= radix)
                    {
                        done = true;
                        break;
                    }
                    uint m = multiplier * (uint)radix;
                    if (m > kMaximumMultiplier) break;
                    part = part * (uint)radix + (uint)d;
                    multiplier = m;
                    current++;
                    if (current == end)
                    {
                        done = true;
                        break;
                    }
                }
                // V8 C++: result_ = result_ * dmultiplier + part; (clang contracts this to an FMA on arm64)
                result = Fdlibm.Mad(result, multiplier, part);
            } while (!done);
        }
        return negative ? -result : result;
    }

    /// <summary>JS <c>parseInt(s, radix)</c> with a JS-number radix: the radix goes through ToInt32 first (NaN → 0 = auto).</summary>
    public static double ParseInt(string? s, double radix) => ParseInt(s, ToInt32(radix));

    /// <summary>Value of an ASCII digit or letter (case-insensitive) in radix 36; 99 for anything else.</summary>
    private static int DigitValue(char c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'a' && c <= 'z') return c - 'a' + 10;
        if (c >= 'A' && c <= 'Z') return c - 'A' + 10;
        return 99;
    }

    /// <summary>
    /// Scans the longest StrDecimalLiteral prefix of <paramref name="t"/> starting at <paramref name="pos"/>
    /// (sign, "Infinity", digits, '.', digits, exponent with ≥1 digit). Returns its correctly rounded value and
    /// advances <paramref name="pos"/> past it; returns NaN and leaves <paramref name="pos"/> unchanged when none.
    /// </summary>
    private static double ScanDecimal(ReadOnlySpan<char> t, ref int pos)
    {
        int i = pos;
        bool negative = false;
        if (i < t.Length && (t[i] == '+' || t[i] == '-'))
        {
            negative = t[i] == '-';
            i++;
        }
        if (t[i..].StartsWith("Infinity", StringComparison.Ordinal))
        {
            pos = i + 8;
            return negative ? double.NegativeInfinity : double.PositiveInfinity;
        }

        int intStart = i;
        while (i < t.Length && (uint)(t[i] - '0') <= 9) i++;
        int intEnd = i;
        int fracStart = i, fracEnd = i;
        if (i < t.Length && t[i] == '.')
        {
            fracStart = i + 1;
            int j = fracStart;
            while (j < t.Length && (uint)(t[j] - '0') <= 9) j++;
            fracEnd = j;
            if (intEnd > intStart || fracEnd > fracStart) i = j;
        }
        if (intEnd == intStart && fracEnd == fracStart) return double.NaN;

        long exponent = 0;
        if (i < t.Length && (t[i] == 'e' || t[i] == 'E'))
        {
            int j = i + 1;
            bool expNegative = false;
            if (j < t.Length && (t[j] == '+' || t[j] == '-'))
            {
                expNegative = t[j] == '-';
                j++;
            }
            int expStart = j;
            while (j < t.Length && (uint)(t[j] - '0') <= 9)
            {
                if (exponent < 100_000_000) exponent = exponent * 10 + (t[j] - '0');
                j++;
            }
            if (j > expStart)
            {
                if (expNegative) exponent = -exponent;
                i = j;
            }
            else
            {
                exponent = 0;
            }
        }
        pos = i;

        // Gather significant digits (integer + fraction) and compute the decimal point position.
        int total = (intEnd - intStart) + (fracEnd - fracStart);
        Span<char> digits = total <= 1024 ? stackalloc char[total] : new char[total];
        t[intStart..intEnd].CopyTo(digits);
        t[fracStart..fracEnd].CopyTo(digits[(intEnd - intStart)..]);
        long point = (intEnd - intStart) + exponent;
        double value = DecimalDigitsToDouble(digits, point);
        return negative ? -value : value;
    }

    /// <summary>
    /// Correctly rounded value of 0.<paramref name="digits"/> × 10^<paramref name="point"/> (digits are ASCII '0'..'9',
    /// possibly with leading/trailing zeros). Like V8, keeps 772 significant digits plus a sticky '1' when non-zero
    /// digits are dropped, and lets .NET's IEEE-correct parser do the rounding.
    /// </summary>
    private static double DecimalDigitsToDouble(ReadOnlySpan<char> digits, long point)
    {
        int lead = 0;
        while (lead < digits.Length && digits[lead] == '0') lead++;
        if (lead == digits.Length) return 0;
        digits = digits[lead..];
        point -= lead;
        int len = digits.Length;
        while (len > 0 && digits[len - 1] == '0') len--;
        digits = digits[..len];
        if (point > 400) return double.PositiveInfinity;
        if (point < -400) return 0;

        const int kMaxSignificantDigits = 772;
        var buffer = new System.Text.StringBuilder(kMaxSignificantDigits + 16);
        buffer.Append("0.");
        if (digits.Length > kMaxSignificantDigits)
        {
            buffer.Append(digits[..kMaxSignificantDigits]);
            buffer.Append('1'); // every dropped digit was not all zeros (trailing zeros were trimmed)
        }
        else
        {
            buffer.Append(digits);
        }
        buffer.Append('E').Append(point.ToString(CultureInfo.InvariantCulture));
        return double.Parse(buffer.ToString(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture);
    }
}
