// Port of d3-time/src/week.js
using static D3Net.TimeDuration;

namespace D3Net;

internal static class TimeWeekIntervals
{
    private static CountableTimeInterval TimeWeekday(int i)
    {
        return new CountableTimeInterval((date) =>
        {
            date.SetDate(date.GetDate() - (date.GetDay() + 7 - i) % 7);
            date.SetHours(0, 0, 0, 0);
        }, (date, step) =>
        {
            date.SetDate(date.GetDate() + step * 7);
        }, (start, end) =>
        {
            return (end - start - (end.GetTimezoneOffset() - start.GetTimezoneOffset()) * DurationMinute) / DurationWeek;
        }, null);
    }

    internal static readonly CountableTimeInterval TimeSunday = TimeWeekday(0);
    internal static readonly CountableTimeInterval TimeMonday = TimeWeekday(1);
    internal static readonly CountableTimeInterval TimeTuesday = TimeWeekday(2);
    internal static readonly CountableTimeInterval TimeWednesday = TimeWeekday(3);
    internal static readonly CountableTimeInterval TimeThursday = TimeWeekday(4);
    internal static readonly CountableTimeInterval TimeFriday = TimeWeekday(5);
    internal static readonly CountableTimeInterval TimeSaturday = TimeWeekday(6);

    private static CountableTimeInterval UtcWeekday(int i)
    {
        return new CountableTimeInterval((date) =>
        {
            date.SetUTCDate(date.GetUTCDate() - (date.GetUTCDay() + 7 - i) % 7);
            date.SetUTCHours(0, 0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCDate(date.GetUTCDate() + step * 7);
        }, (start, end) =>
        {
            return (end - start) / DurationWeek;
        }, null);
    }

    internal static readonly CountableTimeInterval UtcSunday = UtcWeekday(0);
    internal static readonly CountableTimeInterval UtcMonday = UtcWeekday(1);
    internal static readonly CountableTimeInterval UtcTuesday = UtcWeekday(2);
    internal static readonly CountableTimeInterval UtcWednesday = UtcWeekday(3);
    internal static readonly CountableTimeInterval UtcThursday = UtcWeekday(4);
    internal static readonly CountableTimeInterval UtcFriday = UtcWeekday(5);
    internal static readonly CountableTimeInterval UtcSaturday = UtcWeekday(6);
}
