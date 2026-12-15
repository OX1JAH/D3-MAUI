// Port of d3-timer/test/now-test.js
using static D3Net.Tests.TimerAsserts;
using static D3Net.Tests.JsTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class NowTest
{
    // it("now() returns the same time when called repeatedly")
    [Fact]
    public Task Now_ReturnsTheSameTimeWhenCalledRepeatedly() => Sync(() =>
    {
        double then = D3.Now();
        Assert.True(then > 0);
        Assert.Equal(then, D3.Now());
    });

    // it("now() returns a different time when called after a timeout")
    [Fact]
    public Task Now_ReturnsADifferentTimeWhenCalledAfterATimeout() => Async(end =>
    {
        double then = D3.Now();
        Assert.True(then > 0);
        SetTimeout0(() =>
        {
            AssertInRange(D3.Now() - then, 50 - 10, 50 + 10);
            end();
        }, 50);
    });
}
