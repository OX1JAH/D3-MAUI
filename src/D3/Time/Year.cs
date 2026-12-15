// Port of d3-time/src/year.js
namespace D3Net;

internal static class TimeYearIntervals
{
    internal static readonly CountableTimeInterval TimeYear = CreateTimeYear();
    internal static readonly CountableTimeInterval UtcYear = CreateUtcYear();

    private static CountableTimeInterval CreateTimeYear()
    {
        var timeYear = new CountableTimeInterval((date) =>
        {
            date.SetMonth(0, 1);
            date.SetHours(0, 0, 0, 0);
        }, (date, step) =>
        {
            date.SetFullYear(date.GetFullYear() + step);
        }, (start, end) =>
        {
            return end.GetFullYear() - start.GetFullYear();
        }, (date) =>
        {
            return date.GetFullYear();
        });

        // An optimized implementation for this simple case.
        timeYear.EveryOverride = (k) =>
        {
            return !double.IsFinite(k = Math.Floor(k)) || !(k > 0) ? null : new TimeInterval((date) =>
            {
                date.SetFullYear(Math.Floor(date.GetFullYear() / k) * k);
                date.SetMonth(0, 1);
                date.SetHours(0, 0, 0, 0);
            }, (date, step) =>
            {
                date.SetFullYear(date.GetFullYear() + step * k);
            });
        };

        return timeYear;
    }

    private static CountableTimeInterval CreateUtcYear()
    {
        var utcYear = new CountableTimeInterval((date) =>
        {
            date.SetUTCMonth(0, 1);
            date.SetUTCHours(0, 0, 0, 0);
        }, (date, step) =>
        {
            date.SetUTCFullYear(date.GetUTCFullYear() + step);
        }, (start, end) =>
        {
            return end.GetUTCFullYear() - start.GetUTCFullYear();
        }, (date) =>
        {
            return date.GetUTCFullYear();
        });

        // An optimized implementation for this simple case.
        utcYear.EveryOverride = (k) =>
        {
            return !double.IsFinite(k = Math.Floor(k)) || !(k > 0) ? null : new TimeInterval((date) =>
            {
                date.SetUTCFullYear(Math.Floor(date.GetUTCFullYear() / k) * k);
                date.SetUTCMonth(0, 1);
                date.SetUTCHours(0, 0, 0, 0);
            }, (date, step) =>
            {
                date.SetUTCFullYear(date.GetUTCFullYear() + step * k);
            });
        };

        return utcYear;
    }
}
