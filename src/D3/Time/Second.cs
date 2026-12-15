// Port of d3-time/src/second.js
using static D3Net.TimeDuration;

namespace D3Net;

/// <summary>The second interval (exported as both <c>timeSecond</c> and <c>utcSecond</c>).</summary>
internal static class TimeSecondInterval
{
    internal static readonly CountableTimeInterval Second = new((date) =>
    {
        date.SetTime(date - date.GetMilliseconds());
    }, (date, step) =>
    {
        date.SetTime(+date + step * DurationSecond);
    }, (start, end) =>
    {
        return (end - start) / DurationSecond;
    }, (date) =>
    {
        return date.GetUTCSeconds();
    });
}
