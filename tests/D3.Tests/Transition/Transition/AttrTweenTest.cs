// Port of d3-transition/test/transition/attrTween-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionAttrTweenTest : TransitionJsdomTest
{
    private const string Svg = "http://www.w3.org/2000/svg";

    // it("transition.attrTween(name, value) defines an attribute tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionAttrTweenNameValueDefinesAnAttributeTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        D3.Select(root).Transition().AttrTween("foo", () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(D3.EaseCubic(elapsed / 250)), root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attrTween(name, value) invokes the value function with the expected context and arguments")
    [Fact]
    public void TransitionAttrTweenNameValueInvokesTheValueFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var result = new List<Call>();
        D3.SelectAll([one, two]).Data(["one", "two"]).Transition().AttrTween("foo", (node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return null; });
        await Timeout();
        AssertCalls([
            new Call("one", 0, [one, two], one),
            new Call("two", 1, [one, two], two),
        ], result);
    });

    // it("transition.attrTween(name, value) passes the eased time to the interpolator")
    [Fact]
    public void TransitionAttrTweenNameValuePassesTheEasedTimeToTheInterpolator() => Run(async () =>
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
        var t = D3.Select(root).Transition().AttrTween("foo", () => interpolate);
        schedule = Schedule(root, t._id);
        await t.End();
    });

    // it("transition.attrTween(name, value) allows the specified function to return null for a noop")
    [Fact]
    public void TransitionAttrTweenNameValueAllowsTheSpecifiedFunctionToReturnNullForANoop() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("foo", "42").Attr("svg:bar", "43");
        s.Transition().AttrTween("foo", () => { }).AttrTween("svg:bar", () => { });
        await Timeout(125);
        Assert.Equal("42", root.GetAttribute("foo"));
        Assert.Equal("43", root.GetAttributeNS(Svg, "bar"));
    });

    // it("transition.attrTween(name, value) defines a namespaced attribute tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionAttrTweenNameValueDefinesANamespacedAttributeTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        D3.Select(root).Transition().AttrTween("svg:foo", () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(D3.EaseCubic(elapsed / 250)), root.GetAttributeNS(Svg, "foo"));
            resolve();
        }, 125));
    });

    // it("transition.attrTween(name, value) coerces the specified name to a string")
    [Fact]
    public void TransitionAttrTweenNameValueCoercesTheSpecifiedNameToAString() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        D3.Select(root).Transition().AttrTween(new TransitionToStringObject("foo"), () => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(D3.EaseCubic(elapsed / 250)), root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attrTween(name, value) throws an error if value is not null and not a function")
    [Fact]
    public void TransitionAttrTweenNameValueThrowsAnErrorIfValueIsNotNullAndNotAFunction() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        Assert.ThrowsAny<Exception>(() => { t.AttrTween("foo", 42); });
    });

    // it("transition.attrTween(name, null) removes the specified attribute tween")
    [Fact]
    public void TransitionAttrTweenNameNullRemovesTheSpecifiedAttributeTween() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var t = D3.Select(root).Transition().AttrTween("foo", () => interpolate).AttrTween("foo", null);
        Assert.Null(t.AttrTween("foo"));
        Assert.Null(t.Tween("attr.foo"));
        await Timeout(125);
        Assert.False(root.HasAttribute("foo"));
    });

    // it("transition.attrTween(name) returns the attribute tween with the specified name")
    [Fact]
    public void TransitionAttrTweenNameReturnsTheAttributeTweenWithTheSpecifiedName() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        Func<Func<double, object?>?> tween = () => interpolate;
        Transition t = null!;
        Action started = () => Assert.Same(tween, t.AttrTween("foo"));
        Action ended = () => Assert.Same(tween, t.AttrTween("foo"));
        t = D3.Select(root).Transition().AttrTween("foo", tween).On("start", started).On("end", ended);
        Assert.Same(tween, t.AttrTween("foo"));
        Assert.Null(t.AttrTween("bar"));
        await t.End();
    });

    // it("transition.attrTween(name) coerces the specified name to a string")
    [Fact]
    public void TransitionAttrTweenNameCoercesTheSpecifiedNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action tween = () => { };
        var t = D3.Select(root).Transition().AttrTween("color", tween);
        Assert.Same(tween, t.AttrTween(new TransitionToStringObject("color")));
    });
}
