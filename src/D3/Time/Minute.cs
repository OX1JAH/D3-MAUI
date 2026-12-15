// Port of d3-time/src/minute.js
using static D3Net.TimeDuration;

namespace D3Net;

internal static class TimeMinuteIntervals
{
    internal static readonly CountableTimeInterval TimeMinute = new((date) =>
    {
        date.SetTime(date - date.GetMilliseconds() - date.GetSeconds() * DurationSecond);
    }, (date, step) =>
    {
        date.SetTime(+date + step * DurationMinute);
    }, (start, end) =>
    {
        return (end - start) / DurationMinute;
    }, (date) =>
    {
        return date.GetMinutes();
    });

    internal static readonly CountableTimeInterval UtcMinute = new((date) =>
    {
        date.SetUTCSeconds(0, 0);
    }, (date, step) =>
    {
        date.SetTime(+date + step * DurationMinute);
    }, (start, end) =>
    {
        return (end - start) / DurationMinute;
    }, (date) =>
    {
        return date.GetUTCMinutes();
    });
}
