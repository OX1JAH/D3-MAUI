// Port of d3-time/src/month.js
namespace D3Net;

internal static class TimeMonthIntervals
{
    internal static readonly CountableTimeInterval TimeMonth = new((date) =>
    {
        date.SetDate(1);
        date.SetHours(0, 0, 0, 0);
    }, (date, step) =>
    {
        date.SetMonth(date.GetMonth() + step);
    }, (start, end) =>
    {
        return end.GetMonth() - start.GetMonth() + (end.GetFullYear() - start.GetFullYear()) * 12;
    }, (date) =>
    {
        return date.GetMonth();
    });

    internal static readonly CountableTimeInterval UtcMonth = new((date) =>
    {
        date.SetUTCDate(1);
        date.SetUTCHours(0, 0, 0, 0);
    }, (date, step) =>
    {
        date.SetUTCMonth(date.GetUTCMonth() + step);
    }, (start, end) =>
    {
        return end.GetUTCMonth() - start.GetUTCMonth() + (end.GetUTCFullYear() - start.GetUTCFullYear()) * 12;
    }, (date) =>
    {
        return date.GetUTCMonth();
    });
}
