// Port of d3-timer/test/timerFlush-test.js
using static D3Net.Tests.JsTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class TimerFlushTest
{
    // it("timerFlush() immediately invokes any eligible timers")
    [Fact]
    public Task TimerFlush_ImmediatelyInvokesAnyEligibleTimers() => Sync(() =>
    {
        int count = 0;
        Timer t = null!;
        t = D3.Timer(_ => { ++count; t.Stop(); });
        D3.TimerFlush();
        D3.TimerFlush();
        Assert.Equal(1, count);
    });

    // it("timerFlush() within timerFlush() still executes all eligible timers")
    [Fact]
    public Task TimerFlush_WithinTimerFlushStillExecutesAllEligibleTimers() => Sync(() =>
    {
        int count = 0;
        Timer t = null!;
        t = D3.Timer(_ => { if (++count >= 3) t.Stop(); D3.TimerFlush(); });
        D3.TimerFlush();
        Assert.Equal(3, count);
    });

    // it("timerFlush() observes the current time")
    [Fact]
    public Task TimerFlush_ObservesTheCurrentTime() => Sync(() =>
    {
        double start = D3.Now();
        int foos = 0, bars = 0, bazs = 0;
        Timer foo = null!, bar = null!, baz = null!;
        foo = D3.Timer(_ => { ++foos; foo.Stop(); }, 0, start + 1);
        bar = D3.Timer(_ => { ++bars; bar.Stop(); }, 0, start);
        baz = D3.Timer(_ => { ++bazs; baz.Stop(); }, 0, start - 1);
        D3.TimerFlush();
        Assert.Equal(0, foos);
        Assert.Equal(1, bars);
        Assert.Equal(1, bazs);
    });
}
