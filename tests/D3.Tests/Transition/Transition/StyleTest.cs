// Port of d3-transition/test/transition/style-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionStyleTest : TransitionJsdomTest
{
    // it("transition.style(name, value) creates an tween to the specified value")
    [Fact]
    public void TransitionStyleNameValueCreatesAnTweenToTheSpecifiedValue() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Style("color", "red");
        s.Transition().Style("color", "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) creates an tween to the value returned by the specified function")
    [Fact]
    public void TransitionStyleNameValueCreatesAnTweenToTheValueReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Style("color", "red");
        s.Transition().Style("color", d => "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) immediately evaluates the specified function with the expected context and arguments")
    [Fact]
    public void TransitionStyleNameValueImmediatelyEvaluatesTheSpecifiedFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one' style='color:#0ff;'></h1><h1 id='two' style='color:#f0f;'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate1 = D3.InterpolateRgb("cyan", "red");
        var interpolate2 = D3.InterpolateRgb("magenta", "green");
        var t = D3.SelectAll([one, two]).Data(["red", "green"]);
        var result = new List<Call>();
        t.Transition().Style("color", (node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return d; });
        AssertCalls([
            new Call("red", 0, [one, two], one),
            new Call("green", 1, [one, two], two),
        ], result);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate1(ease(elapsed / duration)), one.Style.GetPropertyValue("color"));
            Assert.Equal(interpolate2(ease(elapsed / duration)), two.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) recycles tweens ")
    [Fact]
    public void TransitionStyleNameValueRecyclesTweens() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one' style='color:#f0f;'></h1><h1 id='two' style='color:#f0f;'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Style("color", "red");
        Assert.Same(Schedule(one, t._id).Tween, Schedule(two, t._id).Tween);
    });

    // it("transition.style(name, value) constructs an interpolator using the current value on start")
    [Fact]
    public void TransitionStyleNameValueConstructsAnInterpolatorUsingTheCurrentValueOnStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root);
        s.Transition().On("start", () => { s.Style("color", "red"); }).Style("color", d => "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, null) creates an tween which removes the specified style post-start")
    [Fact]
    public void TransitionStyleNameNullCreatesAnTweenWhichRemovesTheSpecifiedStylePostStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        Action started = () => Assert.Equal("red", root.Style.GetPropertyValue("color"));
        var s = D3.Select(root).Style("color", "red");
        s.Transition().Style("color", null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("", root.Style.GetPropertyValue("color"));
            resolve();
        }));
    });

    // it("transition.style(name, null) creates an tween which removes the specified style post-start")
    [Fact]
    public void TransitionStyleNameNullCreatesAnTweenWhichRemovesTheSpecifiedStylePostStart2() => Run(async () =>
    {
        var root = document.DocumentElement!;
        Action started = () => Assert.Equal("red", root.Style.GetPropertyValue("color"));
        var selection = D3.Select(root).Style("color", "red");
        selection.Transition().Style("color", d => null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("", root.Style.GetPropertyValue("color"));
            resolve();
        }));
    });

    // it("transition.style(name, value) creates an tween which removes the specified style post-start if the specified function returns null")
    [Fact]
    public void TransitionStyleNameValueCreatesAnTweenWhichRemovesTheSpecifiedStylePostStartIfTheSpecifiedFunctionReturnsNull() => Run(async () =>
    {
        var root = document.DocumentElement!;
        Action started = () => Assert.Equal("red", root.Style.GetPropertyValue("color"));
        var selection = D3.Select(root).Style("color", "red");
        selection.Transition().Style("color", (node, d, i, nodes) => null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("", root.Style.GetPropertyValue("color"));
            resolve();
        }));
    });

    // it("transition.style(name, constant) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionStyleNameConstantIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var selection = D3.Select(root).Style("opacity", 1);
        selection.Transition().Style("opacity", 1);
        D3.Timeout(_ => { root.Style.SetProperty("opacity", Js.ToJsString(0.5)); }, 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("0.5", root.Style.GetPropertyValue("opacity"));
            resolve();
        }, 250));
    });

    // it("transition.style(name, function) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionStyleNameFunctionIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var selection = D3.Select(root).Style("opacity", 1);
        selection.Transition().Style("opacity", d => 1);
        D3.Timeout(_ => { root.Style.SetProperty("opacity", Js.ToJsString(0.5)); }, 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("0.5", root.Style.GetPropertyValue("opacity"));
            resolve();
        }, 250));
    });

    // it("transition.style(name, value) interpolates numbers")
    [Fact]
    public void TransitionStyleNameValueInterpolatesNumbers() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateNumber(0, 1);
        var s = D3.Select(root).Style("opacity", 0);
        s.Transition().Style("opacity", 1);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(Js.NumberToString(interpolate(ease(elapsed / duration))), root.Style.GetPropertyValue("opacity"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, constant) uses interpolateNumber if value is a number")
    [Fact]
    public void TransitionStyleNameConstantUsesInterpolateNumberIfValueIsANumber() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Style("font-size", "15px");
        s.Transition().Style("font-size", 10);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("15px", root.Style.GetPropertyValue("font-size")); // ignores NaN
            resolve();
        }, 125));
    });

    // it("transition.style(name, function) uses interpolateNumber if value is a number")
    [Fact]
    public void TransitionStyleNameFunctionUsesInterpolateNumberIfValueIsANumber() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Style("font-size", "15px");
        s.Transition().Style("font-size", d => 10);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("15px", root.Style.GetPropertyValue("font-size")); // ignores NaN
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) interpolates strings")
    [Fact]
    public void TransitionStyleNameValueInterpolatesStrings() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateString("1px", "2px");
        var s = D3.Select(root).Style("font-size", "1px");
        s.Transition().Style("font-size", "2px");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.Style.GetPropertyValue("font-size"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) interpolates colors")
    [Fact]
    public void TransitionStyleNameValueInterpolatesColors() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("#f00", "#00f");
        var s = D3.Select(root).Style("color", "#f00");
        s.Transition().Style("color", "#00f");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.Style.GetPropertyValue("color"));
            resolve();
        }, 125));
    });

    // it("transition.style(name, value) creates an styleTween with the specified name")
    [Fact]
    public void TransitionStyleNameValueCreatesAnStyleTweenWithTheSpecifiedName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Style("color", "red");
        var t = s.Transition().Style("color", "blue");
        var interpolator = (Func<double, object?>)CallFactory(t.StyleTween("color"), root)!;
        Assert.Equal("rgb(128, 0, 128)", interpolator(0.5));
    });

    // it("transition.style(name, value) creates a tween with the name \"style.name\"")
    [Fact]
    public void TransitionStyleNameValueCreatesATweenWithTheNameStyleName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Style("color", "red");
        var t = s.Transition().Style("color", "blue");
        var tween = (Action<DomEventTarget, double>)CallFactory(t.Tween("style.color"), root)!;
        tween(root, 0.5);
        Assert.Equal("rgb(128, 0, 128)", root.Style.GetPropertyValue("color"));
    });
}
