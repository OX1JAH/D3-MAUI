// Port of d3-transition/test/transition/tween-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionTweenTest : TransitionJsdomTest
{
    // assert.deepStrictEqual(schedule.tween, [{name, value}, …]): names by value, tween factories by identity.
    private static void AssertTweens((string Name, Delegate Value)[] expected, TransitionTween[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (int k = 0; k < expected.Length; k++)
        {
            Assert.Equal(expected[k].Name, actual[k].Name);
            Assert.Same(expected[k].Value, actual[k].Value);
        }
    }

    // it("transition.tween(name, value) defines an tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionTweenNameValueDefinesAnTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        double value = double.NaN;
        Action<double> interpolate = t => { value = t; };
        D3.Select(root).Transition().Tween("foo", () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(D3.EaseCubic(elapsed / 250), value);
            resolve();
        }, 125));
    });

    // it("transition.tween(name, value) invokes the value function with the expected context and arguments")
    [Fact]
    public void TransitionTweenNameValueInvokesTheValueFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var result = new List<Call>();
        D3.SelectAll([one, two]).Data(["one", "two"]).Transition().Tween("foo", (node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return null; });
        await Timeout();
        AssertCalls([
            new Call("one", 0, [one, two], one),
            new Call("two", 1, [one, two], two),
        ], result);
    });

    // it("transition.tween(name, value) passes the eased time to the interpolator")
    [Fact]
    public void TransitionTweenNameValuePassesTheEasedTimeToTheInterpolator() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var then = D3.Now();
        double duration = 250;
        var ease = D3.EaseCubic;
        TransitionSchedule schedule = null!;
        Action<DomEventTarget, double> interpolate = (that, t) =>
        {
            Assert.Same(root, that);
            Assert.Equal(schedule.State == TransitionState.Ending ? 1 : ease((D3.Now() - then) / duration), t);
        };
        var t = D3.Select(root).Transition().Tween("foo", (node, d, i, nodes) => interpolate);
        schedule = Schedule(root, t._id);
        await t.End();
    });

    // it("transition.tween(name, value) allows the specified function to return null for a noop")
    [Fact]
    public void TransitionTweenNameValueAllowsTheSpecifiedFunctionToReturnNullForANoop() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Tween("foo", () => { });
    });

    // it("transition.tween(name, value) uses copy-on-write to apply changes")
    [Fact]
    public void TransitionTweenNameValueUsesCopyOnWriteToApplyChanges() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Action foo = () => { };
        Action bar = () => { };
        var t = D3.SelectAll([one, two]).Transition();
        var schedule1 = Schedule(one, t._id);
        var schedule2 = Schedule(two, t._id);
        t.Tween("foo", foo);
        AssertTweens([("foo", foo)], schedule1.Tween);
        Assert.Same(schedule1.Tween, schedule2.Tween);
        t.Tween("foo", bar);
        AssertTweens([("foo", bar)], schedule1.Tween);
        Assert.Same(schedule1.Tween, schedule2.Tween);
        D3.Select(two).Transition(t).Tween("foo", foo);
        AssertTweens([("foo", bar)], schedule1.Tween);
        AssertTweens([("foo", foo)], schedule2.Tween);
    });

    // it("transition.tween(name, value) uses copy-on-write to apply removals")
    [Fact]
    public void TransitionTweenNameValueUsesCopyOnWriteToApplyRemovals() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        Action foo = () => { };
        var t = D3.SelectAll([one, two]).Transition();
        var schedule1 = Schedule(one, t._id);
        var schedule2 = Schedule(two, t._id);
        t.Tween("foo", foo);
        AssertTweens([("foo", foo)], schedule1.Tween);
        Assert.Same(schedule1.Tween, schedule2.Tween);
        t.Tween("bar", null);
        AssertTweens([("foo", foo)], schedule1.Tween);
        Assert.Same(schedule1.Tween, schedule2.Tween);
        t.Tween("foo", null);
        AssertTweens([], schedule1.Tween);
        Assert.Same(schedule1.Tween, schedule2.Tween);
        D3.Select(two).Transition(t).Tween("foo", foo);
        AssertTweens([], schedule1.Tween);
        AssertTweens([("foo", foo)], schedule2.Tween);
    });

    // it("transition.tween(name, value) coerces the specified name to a string")
    [Fact]
    public void TransitionTweenNameValueCoercesTheSpecifiedNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action tween = () => { };
        var t = D3.Select(root).Transition().Tween(new TransitionToStringObject("foo"), tween);
        Assert.Same(tween, t.Tween("foo"));
    });

    // it("transition.tween(name) coerces the specified name to a string")
    [Fact]
    public void TransitionTweenNameCoercesTheSpecifiedNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action tween = () => { };
        var t = D3.Select(root).Transition().Tween("foo", tween);
        Assert.Same(tween, t.Tween(new TransitionToStringObject("foo")));
    });

    // it("transition.tween(name, value) throws an error if value is not null and not a function")
    [Fact]
    public void TransitionTweenNameValueThrowsAnErrorIfValueIsNotNullAndNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.Tween("foo", 42); });
    });

    // it("transition.tween(name, null) removes the specified tween")
    [Fact]
    public void TransitionTweenNameNullRemovesTheSpecifiedTween() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int frames = 0;
        Action<double> interpolate = _ => { ++frames; };
        var t = D3.Select(root).Transition().Tween("foo", () => interpolate).Tween("foo", null);
        Assert.Null(t.Tween("foo"));
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal(0, frames);
            resolve();
        }, 125));
    });

    // it("transition.tween(name) returns the tween with the specified name")
    [Fact]
    public void TransitionTweenNameReturnsTheTweenWithTheSpecifiedName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        Action tween = () => { };
        Transition t = null!;
        Action started = () => { Assert.Same(tween, t.Tween("foo")); };
        Action ended = () => { Assert.Same(tween, t.Tween("foo")); };
        t = D3.Select(root).Transition().Tween("foo", tween).On("start", started).On("end", ended);
        Assert.Same(tween, t.Tween("foo"));
        Assert.Null(t.Tween("bar"));
        await t.End();
    });
}
