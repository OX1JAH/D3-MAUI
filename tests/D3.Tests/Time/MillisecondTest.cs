// Port of d3-time/test/millisecond-test.js
using static D3Net.Tests.TimeTestDate;

namespace D3Net.Tests;

public class TimeMillisecondTest
{
    // it("timeMillisecond.every(step) returns every stepth millisecond, starting with the first millisecond of the second")
    [Fact]
    public void TimeMillisecondEveryStepReturnsEveryStepthMillisecondStartingWithTheFirstMillisecondOfTheSecond()
    {
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 12, 36, 0, 950),
            Local(2008, 11, 30, 12, 36, 1, 0),
            Local(2008, 11, 30, 12, 36, 1, 50),
            Local(2008, 11, 30, 12, 36, 1, 100),
            Local(2008, 11, 30, 12, 36, 1, 150)
        }, D3.TimeMillisecond.Every(50)!.Range(Local(2008, 11, 30, 12, 36, 0, 947), Local(2008, 11, 30, 12, 36, 1, 157)));
        Assert.Equal(new DateTime[]
        {
            Local(2008, 11, 30, 12, 36, 1, 0),
            Local(2008, 11, 30, 12, 36, 1, 100)
        }, D3.TimeMillisecond.Every(100)!.Range(Local(2008, 11, 30, 12, 36, 0, 947), Local(2008, 11, 30, 12, 36, 1, 157)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 12, 36, 0, 950),
            Utc(2008, 11, 30, 12, 36, 1, 0),
            Utc(2008, 11, 30, 12, 36, 1, 50),
            Utc(2008, 11, 30, 12, 36, 1, 100),
            Utc(2008, 11, 30, 12, 36, 1, 150)
        }, D3.TimeMillisecond.Every(50)!.Range(Utc(2008, 11, 30, 12, 36, 0, 947), Utc(2008, 11, 30, 12, 36, 1, 157)));
        Assert.Equal(new DateTime[]
        {
            Utc(2008, 11, 30, 12, 36, 1, 0),
            Utc(2008, 11, 30, 12, 36, 1, 100)
        }, D3.TimeMillisecond.Every(100)!.Range(Utc(2008, 11, 30, 12, 36, 0, 947), Utc(2008, 11, 30, 12, 36, 1, 157)));
    }
}
