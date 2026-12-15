// Not a port of a JS file: the JavaScript value semantics d3-array relies on (unary +, the relational operators
// < > >= on mixed values, Object.is), expressed for the C# stand-ins of JS values.
//
// Conventions (see docs/port/reports/Array.md §7):
//  - C# null stands for JS undefined (and JS null, which d3-array always treats the same way via `!= null`).
//  - Numbers are double; every other .NET numeric primitive is treated as a JS number.
//  - string is a JS string (compared by UTF-16 code units); char is a one-character JS string.
//  - JsDate, DateTime and DateTimeOffset are JS Dates: their primitive is the epoch-ms time value, computed by Core's
//    JsDate (JsDate.TimeFromDateTime: Utc = instant, Unspecified = wall-clock time in JsDate.LocalTimeZone, ...), so
//    the three types compare with each other and with numbers exactly like JS Dates.
//  - IValueOf objects (JsDate included) are coerced through ValueOf(), like JS objects with a valueOf method.
//  - Any other object: two objects of the same type implementing IComparable are ordered by CompareTo (an
//    extension: JS would compare their String() values); otherwise they are unordered (like NaN).
using System.Runtime.CompilerServices;

namespace D3Net;

internal static class ArrayJs
{
    /// <summary>JS ToPrimitive (hint "number"): returns null, a double, a string, or a non-primitive object.</summary>
    public static object? ToPrimitive(object? value)
    {
        if (value is IValueOf v) value = v.ValueOf();
        switch (value)
        {
            case null: return null;
            case double: return value;
            case string: return value;
            case char c: return c.ToString();
            case DateTime dt: return JsDate.TimeFromDateTime(dt);
            case DateTimeOffset dto: return JsDate.TimeFromDateTimeOffset(dto);
            case bool b: return b ? 1.0 : 0.0;
            case int or long or float or short or byte or sbyte or ushort or uint or ulong or decimal or Half:
                return Js.ToNumber(value);
            default: return value;
        }
    }

    /// <summary>JS unary <c>+value</c>, where C# null is JS undefined (→ NaN).</summary>
    public static double ToNumber(object? value)
    {
        return ToPrimitive(value) switch
        {
            null => double.NaN,
            double d => d,
            string s => Js.ToNumber(s),
            _ => double.NaN
        };
    }

    /// <summary>JS unary <c>+value</c> for a statically typed value (fast paths for numbers; null → NaN).</summary>
    public static double ToNumber<T>(T value)
    {
        if (typeof(T) == typeof(double)) return Unsafe.As<T, double>(ref value);
        if (typeof(T) == typeof(double?)) return Unsafe.As<T, double?>(ref value) ?? double.NaN;
        if (typeof(T) == typeof(int)) return Unsafe.As<T, int>(ref value);
        if (typeof(T) == typeof(float)) return Unsafe.As<T, float>(ref value);
        if (typeof(T) == typeof(long)) return Unsafe.As<T, long>(ref value);
        if (typeof(T) == typeof(string)) return Unsafe.As<T, string?>(ref value) is { } s ? Js.ToNumber(s) : double.NaN;
        return ToNumber((object?)value);
    }

    /// <summary>
    /// The outcome of the JS relational comparison of a and b: -1 if a &lt; b, 1 if a &gt; b, 0 if a &gt;= b and
    /// a &lt;= b, NaN if they are unordered (NaN, undefined, incomparable). This is d3.ascending without its null check.
    /// </summary>
    public static double Compare(object? a, object? b)
    {
        var pa = ToPrimitive(a);
        var pb = ToPrimitive(b);
        if (pa is string sa && pb is string sb) return Sign(string.CompareOrdinal(sa, sb));
        if (pa is not null and not double and not string && pb is not null && pa.GetType() == pb.GetType() && pa is IComparable comparable)
            return Sign(comparable.CompareTo(pb));
        return Compare(PrimitiveToNumber(pa), PrimitiveToNumber(pb));
    }

    /// <summary>Same as <see cref="Compare(object?, object?)"/> for statically typed values.</summary>
    public static double Compare<T>(T a, T b)
    {
        if (typeof(T) == typeof(double)) return Compare(Unsafe.As<T, double>(ref a), Unsafe.As<T, double>(ref b));
        if (typeof(T) == typeof(double?))
            return Compare(Unsafe.As<T, double?>(ref a) ?? double.NaN, Unsafe.As<T, double?>(ref b) ?? double.NaN);
        if (typeof(T) == typeof(int)) return Sign(Unsafe.As<T, int>(ref a).CompareTo(Unsafe.As<T, int>(ref b)));
        if (typeof(T) == typeof(string))
        {
            var sa = Unsafe.As<T, string?>(ref a);
            var sb = Unsafe.As<T, string?>(ref b);
            return sa is null || sb is null ? double.NaN : Sign(string.CompareOrdinal(sa, sb));
        }
        return Compare((object?)a, (object?)b);
    }

    /// <summary>The JS relational comparison of two numbers (-1, 0, 1 or NaN).</summary>
    public static double Compare(double a, double b) => a < b ? -1 : a > b ? 1 : a >= b ? 0 : double.NaN;

    /// <summary>JS <c>a &lt; b</c>.</summary>
    public static bool Lt<T>(T a, T b) => Compare(a, b) < 0;

    /// <summary>JS <c>a &gt; b</c>.</summary>
    public static bool Gt<T>(T a, T b) => Compare(a, b) > 0;

    /// <summary>JS <c>a &gt;= b</c>.</summary>
    public static bool Ge<T>(T a, T b) => Compare(a, b) >= 0;

    /// <summary>JS <c>a &lt;= b</c>.</summary>
    public static bool Le<T>(T a, T b) => Compare(a, b) <= 0;

    /// <summary>JS <c>value &gt;= value</c>: true unless the value is undefined, NaN or otherwise unorderable.</summary>
    public static bool IsOrderable<T>(T value) => value is not null && Compare(value, value) == 0;

    /// <summary>JS <c>a - b</c> (both coerced to numbers).</summary>
    public static double Subtract<T>(T a, T b) => ToNumber(a) - ToNumber(b);

    /// <summary>JS <c>Object.is(a, b)</c>: SameValue (NaN is NaN; +0 is not -0); other values by Equals.</summary>
    public static bool ObjectIs<T>(T a, T b)
    {
        if (a is double x && b is double y)
            return BitConverter.DoubleToInt64Bits(x) == BitConverter.DoubleToInt64Bits(y) || (double.IsNaN(x) && double.IsNaN(y));
        return EqualityComparer<T>.Default.Equals(a, b);
    }

    /// <summary>JS truthiness of a number (<c>!!x</c>): false for 0, -0 and NaN.</summary>
    public static bool Truthy(double x) => x != 0 && !double.IsNaN(x);

    /// <summary>Materializes an iterable as a list (returns it unchanged if it already is one).</summary>
    public static IReadOnlyList<T> AsList<T>(IEnumerable<T> values) => values as IReadOnlyList<T> ?? values.ToList();

    /// <summary>Promotes a JS accessor taking (d) to the (d, i, values) form.</summary>
    public static Func<T, int, IEnumerable<T>, TValue> A<T, TValue>(Func<T, TValue> f) => (d, _, _) => f(d);

    /// <summary>Promotes a JS accessor taking (d, i) to the (d, i, values) form.</summary>
    public static Func<T, int, IEnumerable<T>, TValue> A<T, TValue>(Func<T, int, TValue> f) => (d, i, _) => f(d, i);

    private static double PrimitiveToNumber(object? p) => p switch
    {
        null => double.NaN,
        double d => d,
        string s => Js.ToNumber(s),
        _ => double.NaN
    };

    private static double Sign(int c) => c < 0 ? -1 : c > 0 ? 1 : 0;
}
