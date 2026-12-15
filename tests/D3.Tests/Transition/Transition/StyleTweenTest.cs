// Port of d3-transition/test/transition/styleTween-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionStyleTweenTest : TransitionJsdomTest
{
    // it("transition.styleTween(name, value) defines a style tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionStyleTweenNameValueDefinesAStyleTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var ease = D3.EaseCubic;
        D3.Select(root).Transition().StyleTween("color", () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / 250)), root.Style.GetPropertyValue("color"));
            Assert.Equal("", root.Style.GetPropertyPriority("color"));
            resolve();
        }, 125));
    });

    // it("transition.styleTween(name, value, priority) defines a style tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionStyleTweenNameValuePriorityDefinesAStyleTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var ease = D3.EaseCubic;
        D3.Select(root).Transition().StyleTween("color", () => interpolate, "important");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / 250)), root.Style.GetPropertyValue("color"));
            Assert.Equal("important", root.Style.GetPropertyPriority("color"));
            resolve();
        }, 125));
    });

    // it("transition.styleTween(name, value) invokes the value function with the expected context and arguments")
    [Fact]
    public void TransitionStyleTweenNameValueInvokesTheValueFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var result = new List<Call>();
        D3.SelectAll([one, two]).Data(["one", "two"]).Transition().StyleTween("color", (node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return null; });
        await Timeout();
        AssertCalls([
            new Call("one", 0, [one, two], one),
            new Call("two", 1, [one, two], two),
        ], result);
    });

    // it("transition.styleTween(name, value) passes the eased time to the interpolator")
    [Fact]
    public void TransitionStyleTweenNameValuePassesTheEasedTimeToTheInterpolator() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var then = D3.Now();
        double duration = 250;
        var ease = D3.EaseCubic;
        TransitionSchedule schedule = null!;
        Func<DomEventTarget, double, object?> interpolate = (that, t) =>
        {
            Assert.Same(root, that);
            Assert.Equal(schedule.State == TransitionState.Ending ? 1 : ease((D3.Now() - then) / duration), t);
            return null;
        };
        var t = D3.Select(root).Transition().StyleTween("color", () => interpolate);
        schedule = Schedule(root, t._id);
        await t.End();
    });

    // it("transition.styleTween(name, value) allows the specified function to return null for a noop")
    [Fact]
    public void TransitionStyleTweenNameValueAllowsTheSpecifiedFunctionToReturnNullForANoop() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Style("color", "red");
        s.Transition().StyleTween("color", () => { });
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("red", root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.styleTween(name, value) coerces the specified name to a string")
    [Fact]
    public void TransitionStyleTweenNameValueCoercesTheSpecifiedNameToAString() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var ease = D3.EaseCubic;
        D3.Select(root).Transition().StyleTween(new TransitionToStringObject("color"), () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / 250)), root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.styleTween(name, value) throws an error if value is not null and not a function")
    [Fact]
    public void TransitionStyleTweenNameValueThrowsAnErrorIfValueIsNotNullAndNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.StyleTween("color", 42); });
    });

    // it("transition.styleTween(name, null) removes the specified style tween")
    [Fact]
    public void TransitionStyleTweenNameNullRemovesTheSpecifiedStyleTween() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var t = D3.Select(root).Transition().StyleTween("color", () => interpolate).StyleTween("color", null);
        Assert.Null(t.StyleTween("color"));
        Assert.Null(t.Tween("style.color"));
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("", root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.styleTween(name) returns the style tween with the specified name")
    [Fact]
    public void TransitionStyleTweenNameReturnsTheStyleTweenWithTheSpecifiedName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        Func<Func<double, object?>?> tween = () => interpolate;
        Transition t = null!;
        Action started = () => { Assert.Same(tween, t.StyleTween("color")); };
        Action ended = () => { Assert.Same(tween, t.StyleTween("color")); };
        t = D3.Select(root).Transition().StyleTween("color", tween).On("start", started).On("end", ended);
        Assert.Same(tween, t.StyleTween("color"));
        Assert.Null(t.StyleTween("bar"));
        await t.End();
    });

    // it("transition.styleTween(name) coerces the specified name to a string")
    [Fact]
    public void TransitionStyleTweenNameCoercesTheSpecifiedNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action tween = () => { };
        var t = D3.Select(root).Transition().StyleTween("color", tween);
        Assert.Same(tween, t.StyleTween(new TransitionToStringObject("color")));
    });
}
