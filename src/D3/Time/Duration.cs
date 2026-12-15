// Port of d3-time/src/duration.js
namespace D3Net;

/// <summary>
/// The approximate durations of the calendar units, in milliseconds (internal in d3-time too: not exported by
/// <c>index.js</c>; used by the intervals and by the tick-interval selection).
/// </summary>
internal static class TimeDuration
{
    internal const double DurationSecond = 1000;
    internal const double DurationMinute = DurationSecond * 60;
    internal const double DurationHour = DurationMinute * 60;
    internal const double DurationDay = DurationHour * 24;
    internal const double DurationWeek = DurationDay * 7;
    internal const double DurationMonth = DurationDay * 30;
    internal const double DurationYear = DurationDay * 365;
}
