// Port of d3-interpolate/src/date.js
namespace D3Net;

internal static class InterpolateDateHelpers
{
    // export default function(a, b) {
    //   var d = new Date;
    //   return a = +a, b = +b, function(t) { return d.setTime(a * (1 - t) + b * t), d; };
    // }
    public static Func<double, JsDate> Date(double a, double b)
    {
        var d = new JsDate();
        return t =>
        {
            d.SetTime(a * (1 - t) + b * t);
            return d;
        };
    }
}

public static partial class D3
{
    /// <summary>
    /// Returns an interpolator between the two dates a and b. As in JS, the interpolator returns the <b>same</b>
    /// <see cref="JsDate"/> instance on every call, with its time set to <c>a * (1 - t) + b * t</c> (epoch ms, time
    /// clipped; NaN = Invalid Date); copy it if you keep it. (JS <c>d3.interpolateDate(a, b)</c>.)
    /// </summary>
    public static Func<double, JsDate> InterpolateDate(JsDate a, JsDate b) => InterpolateDateHelpers.Date(a, b);

    /// <summary>
    /// JS <c>d3.interpolateDate(a, b)</c> with the ends given as epoch milliseconds (JS <c>+a</c>, <c>+b</c>); returns
    /// the same mutated <see cref="JsDate"/> on every call.
    /// </summary>
    public static Func<double, JsDate> InterpolateDate(double a, double b) => InterpolateDateHelpers.Date(a, b);

    /// <summary>
    /// JS <c>d3.interpolateDate(a, b)</c> for <see cref="DateTime"/> ends (any Kind, see the Time module's date
    /// convention). Returns a new <c>Kind == Utc</c> <see cref="DateTime"/> per call (DateTime is a value type, so the
    /// JS "same mutated Date" semantic does not apply); throws <see cref="ArgumentOutOfRangeException"/> when the
    /// result is an Invalid Date or outside the DateTime range (use the <see cref="JsDate"/> overload for those).
    /// </summary>
    public static Func<double, DateTime> InterpolateDate(DateTime a, DateTime b)
    {
        var i = InterpolateDateHelpers.Date(JsDate.TimeFromDateTime(a), JsDate.TimeFromDateTime(b));
        return t => i(t).ToDateTime();
    }

    /// <summary>
    /// JS <c>d3.interpolateDate(a, b)</c> with runtime-typed ends coerced like JS unary plus (dates to epoch ms; a C#
    /// null is undefined, i.e. NaN); returns the same mutated <see cref="JsDate"/> on every call.
    /// </summary>
    public static Func<double, JsDate> InterpolateDate(object? a, object? b) =>
        InterpolateDateHelpers.Date(InterpolateValue.ToNumber(a), InterpolateValue.ToNumber(b));
}
