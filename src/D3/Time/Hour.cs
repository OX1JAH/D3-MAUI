// Port of d3-time/src/hour.js
using static D3Net.TimeDuration;

namespace D3Net;

internal static class TimeHourIntervals
{
    internal static readonly CountableTimeInterval TimeHour = new((date) =>
    {
        date.SetTime(date - date.GetMilliseconds() - date.GetSeconds() * DurationSecond - date.GetMinutes() * DurationMinute);
    }, (date, step) =>
    {
        date.SetTime(+date + step * DurationHour);
    }, (start, end) =>
    {
        return (end - start) / DurationHour;
    }, (date) =>
    {
        return date.GetHours();
    });

    internal static readonly CountableTimeInterval UtcHour = new((date) =>
    {
        date.SetUTCMinutes(0, 0, 0);
    }, (date, step) =>
    {
        date.SetTime(+date + step * DurationHour);
    }, (start, end) =>
    {
        return (end - start) / DurationHour;
    }, (date) =>
    {
        return date.GetUTCHours();
    });
}
