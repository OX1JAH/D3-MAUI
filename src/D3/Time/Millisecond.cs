// Port of d3-time/src/millisecond.js
namespace D3Net;

/// <summary>The millisecond interval (exported as both <c>timeMillisecond</c> and <c>utcMillisecond</c>).</summary>
internal static class TimeMillisecondInterval
{
    internal static readonly CountableTimeInterval Millisecond = Create();

    private static CountableTimeInterval Create()
    {
        var millisecond = new CountableTimeInterval(_ =>
        {
            // noop
        }, (date, step) =>
        {
            date.SetTime(+date + step);
        }, (start, end) =>
        {
            return end - start;
        }, null);

        // An optimized implementation for this simple case.
        millisecond.EveryOverride = k =>
        {
            k = Math.Floor(k);
            if (!double.IsFinite(k) || !(k > 0)) return null;
            if (!(k > 1)) return millisecond;
            return new CountableTimeInterval((date) =>
            {
                date.SetTime(Math.Floor(date / k) * k);
            }, (date, step) =>
            {
                date.SetTime(+date + step * k);
            }, (start, end) =>
            {
                return (end - start) / k;
            }, null);
        };

        return millisecond;
    }
}
