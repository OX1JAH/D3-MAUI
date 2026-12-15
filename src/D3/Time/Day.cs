// Port of d3-time/src/day.js
using static D3Net.TimeDuration;

namespace D3Net;

internal static class TimeDayIntervals
{
    internal static readonly CountableTimeInterval TimeDay = new(
        date => date.SetHours(0, 0, 0, 0),
        (date, step) => date.SetDate(date.GetDate() + step),
        (start, end) => (end - start - (end.GetTimezoneOffset() - start.GetTimezoneOffset()) * DurationMinute) / DurationDay,
        date => date.GetDate() - 1
    );

    internal static readonly CountableTimeInterval UtcDay = new((date) =>
    {
        date.SetUTCHours(0, 0, 0, 0);
    }, (date, step) =>
    {
        date.SetUTCDate(date.GetUTCDate() + step);
    }, (start, end) =>
    {
        return (end - start) / DurationDay;
    }, (date) =>
    {
        return date.GetUTCDate() - 1;
    });

    internal static readonly CountableTimeInterval UnixDay = new((date) =>
    {
        date.SetUTCHours(0, 0, 0, 0);
    }, (date, step) =>
    {
        date.SetUTCDate(date.GetUTCDate() + step);
    }, (start, end) =>
    {
        return (end - start) / DurationDay;
    }, (date) =>
    {
        return Math.Floor(date / DurationDay);
    });
}
