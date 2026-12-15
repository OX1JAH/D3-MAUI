// Port of d3-transition/test/transition/ease-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionEaseTest : TransitionJsdomTest
{
    // it("transition.ease() returns the easing function for the first non-null node")
    [Fact]
    public void TransitionEaseReturnsTheEasingFunctionForTheFirstNonNullNode() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.Select(one).Transition();
        var t2 = D3.Select(two).Transition().Ease(D3.EaseBounce);
        Assert.Same(D3.EaseCubic, Schedule(one, t1._id).Ease);
        Assert.Same(D3.EaseBounce, Schedule(two, t2._id).Ease);
        Assert.Same(D3.EaseCubic, t1.Ease());
        Assert.Same(D3.EaseBounce, t2.Ease());
        Assert.Same(D3.EaseCubic, D3.Select(one).Transition(t1).Ease());
        Assert.Same(D3.EaseBounce, D3.Select(two).Transition(t2).Ease());
        Assert.Same(D3.EaseCubic, D3.SelectAll([null, one]).Transition(t1).Ease());
        Assert.Same(D3.EaseBounce, D3.SelectAll([null, two]).Transition(t2).Ease());
    });

    // it("transition.ease(ease) throws an error if ease is not a function")
    [Fact]
    public void TransitionEaseEaseThrowsAnErrorIfEaseIsNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.Ease(42); });
        Assert.ThrowsAny<Exception>(() => { t.Ease(null); });
    });

    // it("transition.ease(ease) sets the easing function for each selected element to the specified function")
    [Fact]
    public void TransitionEaseEaseSetsTheEasingFunctionForEachSelectedElementToTheSpecifiedFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Ease(D3.EaseBounce);
        Assert.Same(D3.EaseBounce, Schedule(one, t._id).Ease);
        Assert.Same(D3.EaseBounce, Schedule(two, t._id).Ease);
    });

    // it("transition.ease(ease) passes the easing function the normalized time in [0, 1]")
    [Fact]
    public void TransitionEaseEasePassesTheEasingFunctionTheNormalizedTimeIn01() => Run(async () =>
    {
        double actual = double.NaN;
        var root = document.DocumentElement!;
        Func<double, double> ease = t => { actual = t; return t; };

        D3.Select(root).Transition().Ease(ease);

        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(elapsed / 250, actual);
            resolve();
        }, 100));
    });

    // it("transition.ease(ease) does not invoke the easing function on the last frame")
    [Fact]
    public void TransitionEaseEaseDoesNotInvokeTheEasingFunctionOnTheLastFrame() => Run(async () =>
    {
        var root = document.DocumentElement!;
        TransitionSchedule schedule = null!;
        Func<double, double> ease = t => { Assert.Equal(TransitionState.Running, schedule.State); return t; };
        var t = D3.Select(root).Transition().Ease(ease);
        schedule = Schedule(root, t._id);
        await t.End();
    });

    // it("transition.ease(ease) observes the eased time returned by the easing function")
    // Math.random() is replaced by a seeded generator (any value in [-0.5, 1.5) exercises the same path).
    [Fact]
    public void TransitionEaseEaseObservesTheEasedTimeReturnedByTheEasingFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var random = new Random(42);
        double expected = double.NaN;
        TransitionSchedule schedule = null!;
        Func<double, double> ease = _ => expected = random.NextDouble() * 2 - 0.5;
        Func<Action<double>> tween = () => t => { Assert.Equal(schedule.State == TransitionState.Ending ? 1 : expected, t); };
        var t = D3.Select(root).Transition().Ease(ease).Tween("tween", tween);
        schedule = Schedule(root, t._id);
        await t.End();
    });
}
