// Port of d3-time/src/ticks.js
using static D3Net.TimeDuration;

namespace D3Net;

/// <summary>
/// The JS <c>ticker(year, month, week, day, hour, minute)</c> closure: <see cref="Ticks(double, double, double)"/> and
/// <see cref="TickInterval"/> for one family of intervals (UTC or local).
/// </summary>
internal sealed class TimeTicker
{
    private readonly CountableTimeInterval year;
    private readonly (CountableTimeInterval Interval, double Step, double Duration)[] tickIntervals;

    private static readonly Bisector<(CountableTimeInterval Interval, double Step, double Duration), double> StepBisector
        = D3.Bisector(((CountableTimeInterval Interval, double Step, double Duration) t) => t.Duration);

    internal TimeTicker(CountableTimeInterval year, CountableTimeInterval month, CountableTimeInterval week,
        CountableTimeInterval day, CountableTimeInterval hour, CountableTimeInterval minute)
    {
        this.year = year;
        var second = TimeSecondInterval.Second;
        tickIntervals =
        [
            (second,  1,      DurationSecond),
            (second,  5,  5 * DurationSecond),
            (second, 15, 15 * DurationSecond),
            (second, 30, 30 * DurationSecond),
            (minute,  1,      DurationMinute),
            (minute,  5,  5 * DurationMinute),
            (minute, 15, 15 * DurationMinute),
            (minute, 30, 30 * DurationMinute),
            (  hour,  1,      DurationHour  ),
            (  hour,  3,  3 * DurationHour  ),
            (  hour,  6,  6 * DurationHour  ),
            (  hour, 12, 12 * DurationHour  ),
            (   day,  1,      DurationDay   ),
            (   day,  2,  2 * DurationDay   ),
            (  week,  1,      DurationWeek  ),
            ( month,  1,      DurationMonth ),
            ( month,  3,  3 * DurationMonth ),
            (  year,  1,      DurationYear  ),
        ];
    }

    // ticks(start, stop, count) with a numeric count.
    internal List<JsDate> Ticks(double start, double stop, double count) => Ticks(start, stop, null, count);

    // ticks(start, stop, interval) where count is an interval (count && typeof count.range === "function").
    internal List<JsDate> Ticks(double start, double stop, TimeInterval interval) => Ticks(start, stop, interval, double.NaN);

    private List<JsDate> Ticks(double start, double stop, TimeInterval? countInterval, double count)
    {
        var reverse = stop < start;
        if (reverse) (start, stop) = (stop, start);
        var interval = countInterval ?? TickInterval(start, stop, count);
        var ticks = interval != null ? interval.Range(start, +stop + 1) : []; // inclusive stop
        if (reverse) ticks.Reverse();
        return ticks;
    }

    internal TimeInterval? TickInterval(double start, double stop, double count)
    {
        var target = Math.Abs(stop - start) / count;
        var i = StepBisector.Right(tickIntervals, target);
        if (i == tickIntervals.Length) return year.Every(D3.TickStep(start / DurationYear, stop / DurationYear, count));
        if (i == 0) return TimeMillisecondInterval.Millisecond.Every(Js.Max(D3.TickStep(start, stop, count), 1));
        var (t, step, _) = tickIntervals[target / tickIntervals[i - 1].Duration < tickIntervals[i].Duration / target ? i - 1 : i];
        return t.Every(step);
    }
}

internal static class TimeTickers
{
    internal static readonly TimeTicker Utc = new(TimeYearIntervals.UtcYear, TimeMonthIntervals.UtcMonth,
        TimeWeekIntervals.UtcSunday, TimeDayIntervals.UnixDay, TimeHourIntervals.UtcHour, TimeMinuteIntervals.UtcMinute);

    internal static readonly TimeTicker Time = new(TimeYearIntervals.TimeYear, TimeMonthIntervals.TimeMonth,
        TimeWeekIntervals.TimeSunday, TimeDayIntervals.TimeDay, TimeHourIntervals.TimeHour, TimeMinuteIntervals.TimeMinute);
}
