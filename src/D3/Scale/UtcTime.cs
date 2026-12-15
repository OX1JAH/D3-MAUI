// Port of d3-scale/src/utcTime.js
namespace D3Net;

public static partial class D3
{
    // export default function utcTime() {
    //   return initRange.apply(calendar(utcTicks, utcTickInterval, utcYear, utcMonth, utcWeek, utcDay, utcHour, utcMinute, utcSecond, utcFormat).domain([Date.UTC(2000, 0, 1), Date.UTC(2000, 0, 2)]), arguments);
    // }
    private static ScaleTime<TRange, TOutput> NewScaleUtc<TRange, TOutput>() =>
        new D3Net.ScaleTime<TRange, TOutput>(ScaleCalendar.Utc()).Domain([JsDate.UTC(2000, 0, 1), JsDate.UTC(2000, 0, 2)]);

    /// <summary>
    /// Constructs a new UTC time scale with the domain [2000-01-01, 2000-01-02] (UTC), the unit range [0, 1], the
    /// default interpolator and clamping disabled (JS <c>d3.scaleUtc()</c>). Ticks, nicing and the default tick
    /// format use UTC.
    /// </summary>
    public static ScaleTime<double, double> ScaleUtc() => NewScaleUtc<double, double>();

    /// <summary>Constructs a UTC time scale whose range values and outputs are of type T.</summary>
    public static ScaleTime<T, T> ScaleUtc<T>() => NewScaleUtc<T, T>();

    /// <summary>Constructs a UTC time scale with range values of type TRange interpolated to TOutput.</summary>
    public static ScaleTime<TRange, TOutput> ScaleUtc<TRange, TOutput>() => NewScaleUtc<TRange, TOutput>();

    /// <summary>JS <c>d3.scaleUtc(range)</c>.</summary>
    public static ScaleTime<double, double> ScaleUtc(IEnumerable<double> range) => NewScaleUtc<double, double>().Range(range);

    /// <summary>JS <c>d3.scaleUtc(range)</c> with a range of strings.</summary>
    public static ScaleTime<string, string> ScaleUtc(IEnumerable<string> range) => NewScaleUtc<string, string>().Range(range);

    /// <summary>JS <c>d3.scaleUtc(domain, range)</c>.</summary>
    public static ScaleTime<double, double> ScaleUtc(IEnumerable<DateTime> domain, IEnumerable<double> range) =>
        NewScaleUtc<double, double>().Range(range).Domain(domain);

    /// <summary>JS <c>d3.scaleUtc(domain, range)</c> with a range of strings.</summary>
    public static ScaleTime<string, string> ScaleUtc(IEnumerable<DateTime> domain, IEnumerable<string> range) =>
        NewScaleUtc<string, string>().Range(range).Domain(domain);
}
