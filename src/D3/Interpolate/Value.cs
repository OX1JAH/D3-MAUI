// Port of d3-interpolate/src/value.js
using System.Collections;
using System.Numerics;

namespace D3Net;

/// <summary>
/// d3-interpolate's generic dispatcher <c>interpolate(a, b)</c> (value.js) plus the JS-semantics coercions the
/// module needs (unary plus, string concatenation, "is this a typed array", array-likes and object views).
/// </summary>
internal static class InterpolateValue
{
    // value.js
    // export default function(a, b) {
    //   var t = typeof b, c;
    //   return b == null || t === "boolean" ? constant(b)
    //       : (t === "number" ? number
    //       : t === "string" ? ((c = color(b)) ? (b = c, rgb) : string)
    //       : b instanceof color ? rgb
    //       : b instanceof Date ? date
    //       : isNumberArray(b) ? numberArray
    //       : Array.isArray(b) ? genericArray
    //       : typeof b.valueOf !== "function" && typeof b.toString !== "function" || isNaN(b) ? object
    //       : number)(a, b);
    // }
    public static Func<double, object?> Value(object? a, object? b)
    {
        Color? c;
        if (b is null || b is bool) return InterpolateConstant.Constant(b);
        if (IsNumber(b)) return Box(InterpolateNumberHelpers.Number(ToNumber(a), ToNumber(b)));
        if (b is string || b is char)
        {
            var s = ToStr(b);
            return (c = D3.Color(s)) is not null
                ? Box(InterpolateRgbHelpers.Default(a, c))
                : Box(InterpolateStringHelpers.String(ToStr(a), s));
        }
        if (b is Color color) return Box(InterpolateRgbHelpers.Default(a, color));
        if (IsDate(b)) return Date(a, b);
        if (IsNumberArray(b)) return NumberArray(a, b);
        if (b is IList list) return Box(InterpolateArrayHelpers.GenericArray(ArrayLike(a, throwIfNotArrayLike: true), list));
        // typeof b.valueOf !== "function" && typeof b.toString !== "function" is never true for a C# object
        // (every object has ToString), so only isNaN(b) decides.
        return double.IsNaN(ToNumber(b))
            ? Box(InterpolateObjectHelpers.Object(a, b))
            : Box(InterpolateNumberHelpers.Number(ToNumber(a), ToNumber(b)));
    }

    /// <summary>Boxes a typed interpolator as an object-returning one (the same result instance is returned).</summary>
    public static Func<double, object?> Box<T>(Func<double, T> f) => t => f(t);

    // b instanceof Date: the result has b's date type (JsDate → the same mutated JsDate; DateTime → Utc DateTime;
    // DateTimeOffset → offset 0).
    private static Func<double, object?> Date(object? a, object b)
    {
        var i = InterpolateDateHelpers.Date(ToNumber(a), ToNumber(b));
        return b switch
        {
            DateTime => t => i(t).ToDateTime(),
            DateTimeOffset => t => new DateTimeOffset(i(t).ToDateTime()),
            _ => t => i(t),
        };
    }

    private static Func<double, object?> NumberArray(object? a, object b)
    {
        var la = ArrayLike(a, throwIfNotArrayLike: false);
        // Switch on the exact type: the CLR lets uint[] pass `is int[]` (and byte[]/sbyte[], ushort[]/short[]).
        var type = b.GetType();
        return type switch
        {
            _ when type == typeof(double[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (double[])b)),
            _ when type == typeof(float[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (float[])b)),
            _ when type == typeof(int[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (int[])b)),
            _ when type == typeof(uint[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (uint[])b)),
            _ when type == typeof(short[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (short[])b)),
            _ when type == typeof(ushort[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (ushort[])b)),
            _ when type == typeof(sbyte[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (sbyte[])b)),
            _ when type == typeof(byte[]) => Box(InterpolateNumberArrayHelpers.NumberArray(la, (byte[])b)),
            _ => throw new ArgumentException("not a number array", nameof(b)),
        };
    }

    /// <summary>
    /// JS <c>ArrayBuffer.isView(x) &amp;&amp; !(x instanceof DataView)</c>: the C# arrays that stand for typed arrays
    /// (Float64Array → double[], Float32Array → float[], Int32Array → int[], Uint32Array → uint[], Int16Array →
    /// short[], Uint16Array → ushort[], Int8Array → sbyte[], Uint8Array → byte[]).
    /// </summary>
    public static bool IsNumberArray(object? x) =>
        x is not null && (x.GetType() == typeof(double[]) || x.GetType() == typeof(float[]) || x.GetType() == typeof(int[])
            || x.GetType() == typeof(uint[]) || x.GetType() == typeof(short[]) || x.GetType() == typeof(ushort[])
            || x.GetType() == typeof(sbyte[]) || x.GetType() == typeof(byte[]));

    /// <summary>A JS number value (typeof x === "number"): any C# numeric primitive.</summary>
    public static bool IsNumber(object? x) =>
        x is double or float or int or long or short or byte or sbyte or ushort or uint or ulong or decimal or Half
            or BigInteger;

    /// <summary>A JS Date (x instanceof Date).</summary>
    public static bool IsDate(object? x) => x is JsDate or DateTime or DateTimeOffset;

    /// <summary>
    /// JS unary plus <c>+x</c>. A C# null stands for JS undefined (NaN). Dates give epoch milliseconds,
    /// <see cref="IValueOf"/> objects their value, arrays their joined string, other objects their string form
    /// (see <see cref="ToStr"/>).
    /// </summary>
    public static double ToNumber(object? x)
    {
        switch (x)
        {
            case null: return double.NaN;
            case double d: return d;
            case string s: return Js.ToNumber(s);
            case bool b: return b ? 1 : 0;
            case JsDate date: return date.GetTime();
            case DateTime dt: return JsDate.TimeFromDateTime(dt);
            case DateTimeOffset dto: return JsDate.TimeFromDateTimeOffset(dto);
            case IValueOf v:
                {
                    var p = v.ValueOf();
                    return ReferenceEquals(p, x) ? Js.ToNumber(ToStr(x)) : ToNumber(p);
                }
        }
        if (IsNumber(x) || x is char) return Js.ToNumber(x);
        return Js.ToNumber(ToStr(x));
    }

    /// <summary>
    /// JS string concatenation <c>x + ""</c>. A C# null stands for JS undefined ("undefined"). Numbers use
    /// <see cref="Js.NumberToString"/>; arrays are joined with ","; <see cref="IValueOf"/> objects use their value;
    /// an object whose type does not override <see cref="object.ToString"/> (its ToString() is the type name) and a
    /// delegate give "[object Object]" (like a plain JS object; JS functions give their source text, which d3 never
    /// relies on); formattable values use the invariant culture; other objects use their <c>ToString()</c>.
    /// A <see cref="JsDate"/> gives its ISO string (JS would give <c>Date.prototype.toString</c>, which has no C#
    /// equivalent).
    /// </summary>
    public static string ToStr(object? x)
    {
        switch (x)
        {
            case null: return "undefined";
            case string s: return s;
            case double d: return Js.NumberToString(d);
            case bool b: return b ? "true" : "false";
            case char ch: return ch.ToString();
            case JsDate date: return date.ToString();
            case IValueOf v:
                {
                    var p = v.ValueOf();
                    if (!ReferenceEquals(p, x)) return ToStr(p);
                    break;
                }
            case IDictionary:
                break;
            case IEnumerable e:
                return Js.Join(e.Cast<object?>(), ",");
        }
        if (IsNumber(x)) return Js.ToJsString(x);
        if (x is Delegate) return "[object Object]";
        if (x is IFormattable f) return f.ToString(null, System.Globalization.CultureInfo.InvariantCulture);
        // object.ToString() returns the type name: such an object (no ToString override) is a plain JS object.
        var str = x.ToString();
        return str is null || str == x.GetType().ToString() ? "[object Object]" : str;
    }

    /// <summary>JS truthiness of a number (<c>if (x)</c>): false for 0, -0 and NaN.</summary>
    public static bool Truthy(double x) => x != 0 && !double.IsNaN(x);

    /// <summary>
    /// The array-like view of <c>a</c> used by numberArray.js and genericArray (<c>a ? a.length : …</c>): null for a
    /// falsy value; the list itself for an <see cref="IList"/>; the characters (as strings) of a string. Any other
    /// truthy value has an undefined length: genericArray then throws JS RangeError "Invalid array length"
    /// (<c>new Array(NaN)</c>), numberArray treats it as empty (its loop bound is NaN).
    /// </summary>
    public static IList? ArrayLike(object? a, bool throwIfNotArrayLike)
    {
        if (!Js.Truthy(a)) return null;
        switch (a)
        {
            case IList l: return l;
            case string s: return s.Select(ch => (object?)ch.ToString()).ToArray();
        }
        if (throwIfNotArrayLike) throw new ArgumentOutOfRangeException(null, "Invalid array length");
        return null;
    }

    /// <summary>Element i of a JS array-like, or null (undefined) when out of range.</summary>
    public static object? At(IList list, int i) => i >= 0 && i < list.Count ? list[i] : null;

    /// <summary>Element i of a numeric list, or NaN (an undefined element used in arithmetic) when i is not an index.</summary>
    public static double At(IReadOnlyList<double> list, double i) =>
        i >= 0 && i < list.Count && i == Math.Floor(i) ? list[(int)i] : double.NaN;
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two arbitrary values a and b, choosing the implementation from the runtime
    /// type of the end value b exactly like JS <c>d3.interpolate(a, b)</c>:
    /// <list type="number">
    /// <item>null or bool → a constant b;</item>
    /// <item>a number (any C# numeric type) → <see cref="InterpolateNumber(double, double)"/> (result boxed double);</item>
    /// <item>a string → <see cref="InterpolateRgb"/> if it parses as a color (result string), otherwise
    /// <see cref="InterpolateString(string?, string?)"/>;</item>
    /// <item>a <see cref="D3Net.Color"/> → <see cref="InterpolateRgb"/>;</item>
    /// <item>a date (<see cref="JsDate"/>, <see cref="DateTime"/>, <see cref="DateTimeOffset"/>) →
    /// <see cref="InterpolateDate(double, double)"/>; the result has b's type (a JsDate result is the same instance
    /// each call, as in JS);</item>
    /// <item>a typed array (double[], float[], int[], uint[], short[], ushort[], sbyte[], byte[]) →
    /// <see cref="InterpolateNumberArray{T}(IList?, T[])"/>;</item>
    /// <item>any other <see cref="IList"/> → the generic array interpolator (result <c>object?[]</c>);</item>
    /// <item>anything else → a number interpolator if <c>+b</c> is not NaN (e.g. <see cref="IValueOf"/>), otherwise
    /// <see cref="InterpolateObject(object?, object?)"/> (result <c>Dictionary&lt;string, object?&gt;</c>).</item>
    /// </list>
    /// A C# null stands for both JS null and undefined.
    /// </summary>
    public static Func<double, object?> Interpolate(object? a, object? b) => InterpolateValue.Value(a, b);

    /// <summary>Typed <c>d3.interpolate(a, b)</c> for numbers: same as <see cref="InterpolateNumber(double, double)"/>.</summary>
    public static Func<double, double> Interpolate(double a, double b) => InterpolateNumberHelpers.Number(a, b);

    /// <summary>
    /// Typed <c>d3.interpolate(a, b)</c> for a string b: an RGB color interpolator (<see cref="InterpolateRgb"/>) if b
    /// is a valid CSS color, otherwise a number-embedded string interpolator
    /// (<see cref="InterpolateString(object?, object?)"/>). A null b gives a constant null, as in JS.
    /// </summary>
    public static Func<double, string?> Interpolate(object? a, string? b)
    {
        D3Net.Color? c;
        if (b is null) return _ => null;
        return (c = Color(b)) is not null
            ? InterpolateRgbHelpers.Default(a, c)
            : InterpolateStringHelpers.String(InterpolateValue.ToStr(a), b);
    }

    /// <summary>Typed <c>d3.interpolate(a, b)</c> for a color b: same as <see cref="InterpolateRgb"/>.</summary>
    public static Func<double, string> Interpolate(object? a, D3Net.Color b) => InterpolateRgbHelpers.Default(a, b);

    /// <summary>
    /// Typed <c>d3.interpolate(a, b)</c> for dates: same as <see cref="InterpolateDate(JsDate, JsDate)"/> (returns the
    /// same mutated <see cref="JsDate"/> instance on every call, as JS does).
    /// </summary>
    public static Func<double, JsDate> Interpolate(JsDate a, JsDate b) => InterpolateDateHelpers.Date(a, b);

    /// <summary>Typed <c>d3.interpolate(a, b)</c> for dates: same as <see cref="InterpolateDate(DateTime, DateTime)"/>.</summary>
    public static Func<double, DateTime> Interpolate(DateTime a, DateTime b) => InterpolateDate(a, b);

    /// <summary>
    /// Typed <c>d3.interpolate(a, b)</c> for a typed array b: same as
    /// <see cref="InterpolateNumberArray{T}(IList?, T[])"/>.
    /// </summary>
    public static Func<double, T[]> Interpolate<T>(IList? a, T[] b) where T : unmanaged, INumberBase<T> =>
        InterpolateNumberArrayHelpers.NumberArray(a, b);

    /// <summary>
    /// Typed <c>d3.interpolate(a, b)</c> for a plain (object) array b: the generic array interpolator; each element
    /// is interpolated with <see cref="Interpolate(object?, object?)"/>. The same result array is returned on every
    /// call.
    /// </summary>
    public static Func<double, object?[]> Interpolate(IList? a, object?[] b) =>
        InterpolateArrayHelpers.GenericArray(a, b);
}
