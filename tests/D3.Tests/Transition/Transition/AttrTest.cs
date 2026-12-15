// Port of d3-transition/test/transition/attr-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionAttrTest : TransitionJsdomTest
{
    private const string Svg = "http://www.w3.org/2000/svg";

    // it("transition.attr(name, value) creates an tween to the specified value")
    [Fact]
    public void TransitionAttrNameValueCreatesAnTweenToTheSpecifiedValue() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Attr("fill", "red");
        s.Transition().Attr("fill", "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttribute("fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) creates a namespaced tween to the specified value")
    [Fact]
    public void TransitionAttrNameValueCreatesANamespacedTweenToTheSpecifiedValue() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Attr("svg:fill", "red");
        s.Transition().Attr("svg:fill", "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttributeNS(Svg, "fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) creates an tween to the value returned by the specified function")
    [Fact]
    public void TransitionAttrNameValueCreatesAnTweenToTheValueReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Attr("fill", "red");
        s.Transition().Attr("fill", d => "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttribute("fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) creates a namespaced tween to the value returned by the specified function")
    [Fact]
    public void TransitionAttrNameValueCreatesANamespacedTweenToTheValueReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root).Attr("svg:fill", "red");
        s.Transition().Attr("svg:fill", d => "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttributeNS(Svg, "fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, constant) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionAttrNameConstantIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("foo", 1);
        s.Transition().Attr("foo", 1);
        D3.Timeout(_ => root.SetAttribute("foo", Js.ToJsString(2)), 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("2", root.GetAttribute("foo"));
            resolve();
        }, 250));
    });

    // it("transition.attr(ns:name, constant) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionAttrNsNameConstantIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("svg:foo", 1);
        s.Transition().Attr("svg:foo", 1);
        D3.Timeout(_ => root.SetAttributeNS(Svg, "foo", Js.ToJsString(2)), 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("2", root.GetAttributeNS(Svg, "foo"));
            resolve();
        }, 250));
    });

    // it("transition.attr(name, function) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionAttrNameFunctionIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("foo", 1);
        s.Transition().Attr("foo", d => 1);
        D3.Timeout(_ => root.SetAttribute("foo", Js.ToJsString(2)), 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("2", root.GetAttribute("foo"));
            resolve();
        }, 250));
    });

    // it("transition.attr(ns:name, function) is a noop if the string-coerced value matches the current value on tween initialization")
    [Fact]
    public void TransitionAttrNsNameFunctionIsANoopIfTheStringCoercedValueMatchesTheCurrentValueOnTweenInitialization() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("svg:foo", 1);
        s.Transition().Attr("svg:foo", d => 1);
        D3.Timeout(_ => root.SetAttributeNS(Svg, "foo", Js.ToJsString(2)), 125);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("2", root.GetAttributeNS(Svg, "foo"));
            resolve();
        }, 250));
    });

    // it("transition.attr(name, constant) uses interpolateNumber if value is a number")
    [Fact]
    public void TransitionAttrNameConstantUsesInterpolateNumberIfValueIsANumber() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("foo", "15px");
        s.Transition().Attr("foo", 10);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("NaN", root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, function) uses interpolateNumber if value is a number")
    [Fact]
    public void TransitionAttrNameFunctionUsesInterpolateNumberIfValueIsANumber() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("foo", "15px");
        s.Transition().Attr("foo", d => 10);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal("NaN", root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) immediately evaluates the specified function with the expected context and arguments")
    [Fact]
    public void TransitionAttrNameValueImmediatelyEvaluatesTheSpecifiedFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one' fill='cyan'></h1><h1 id='two' fill='magenta'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate1 = D3.InterpolateRgb("cyan", "red");
        var interpolate2 = D3.InterpolateRgb("magenta", "green");
        var s = D3.SelectAll([one, two]).Data(["red", "green"]);
        var result = new List<Call>();
        s.Transition().Attr("fill", (node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return d; });
        AssertCalls([
            new Call("red", 0, [one, two], one),
            new Call("green", 1, [one, two], two),
        ], result);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate1(ease(elapsed / duration)), one.GetAttribute("fill"));
            Assert.Equal(interpolate2(ease(elapsed / duration)), two.GetAttribute("fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) constructs an interpolator using the current value on start")
    [Fact]
    public void TransitionAttrNameValueConstructsAnInterpolatorUsingTheCurrentValueOnStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("red", "blue");
        var s = D3.Select(root);
        s.Transition().On("start", () => { s.Attr("fill", "red"); }).Attr("fill", d => "blue");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttribute("fill"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, null) creates an tween which removes the specified attribute post-start")
    [Fact]
    public void TransitionAttrNameNullCreatesAnTweenWhichRemovesTheSpecifiedAttributePostStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("fill", "red");
        Action started = () => Assert.Equal("red", root.GetAttribute("fill"));
        s.Transition().Attr("fill", null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.False(root.HasAttribute("fill"));
            resolve();
        }));
    });

    // it("transition.attr(name, null) creates an tween which removes the specified namespaced attribute post-start")
    [Fact]
    public void TransitionAttrNameNullCreatesAnTweenWhichRemovesTheSpecifiedNamespacedAttributePostStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("svg:fill", "red");
        Action started = () => Assert.Equal("red", root.GetAttributeNS(Svg, "fill"));
        s.Transition().Attr("svg:fill", null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.False(root.HasAttributeNS(Svg, "fill"));
            resolve();
        }));
    });

    // it("transition.attr(name, value) creates an tween which removes the specified attribute post-start if the specified function returns null")
    [Fact]
    public void TransitionAttrNameValueCreatesAnTweenWhichRemovesTheSpecifiedAttributePostStartIfTheSpecifiedFunctionReturnsNull() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("fill", "red");
        Action started = () => Assert.Equal("red", root.GetAttribute("fill"));
        s.Transition().Attr("fill", d => null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.False(root.HasAttribute("fill"));
            resolve();
        }));
    });

    // it("transition.attr(name, value) creates an tween which removes the specified namespaced attribute post-start if the specified function returns null")
    [Fact]
    public void TransitionAttrNameValueCreatesAnTweenWhichRemovesTheSpecifiedNamespacedAttributePostStartIfTheSpecifiedFunctionReturnsNull() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("svg:fill", "red");
        Action started = () => Assert.Equal("red", root.GetAttributeNS(Svg, "fill"));
        s.Transition().Attr("svg:fill", d => null).On("start", started);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.False(root.HasAttributeNS(Svg, "fill"));
            resolve();
        }));
    });

    // it("transition.attr(name, value) interpolates numbers")
    [Fact]
    public void TransitionAttrNameValueInterpolatesNumbers() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateNumber(1, 2);
        var s = D3.Select(root).Attr("foo", 1);
        s.Transition().Attr("foo", 2);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(Js.NumberToString(interpolate(ease(elapsed / duration))), root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) interpolates strings")
    [Fact]
    public void TransitionAttrNameValueInterpolatesStrings() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateString("1px", "2px");
        var s = D3.Select(root).Attr("foo", "1px");
        s.Transition().Attr("foo", "2px");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) interpolates colors")
    [Fact]
    public void TransitionAttrNameValueInterpolatesColors() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var ease = D3.EaseCubic;
        double duration = 250;
        var interpolate = D3.InterpolateRgb("#f00", "#00f");
        var s = D3.Select(root).Attr("foo", "#f00");
        s.Transition().Attr("foo", "#00f");
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / duration)), root.GetAttribute("foo"));
            resolve();
        }, 125));
    });

    // it("transition.attr(name, value) creates an attrTween with the specified name")
    [Fact]
    public void TransitionAttrNameValueCreatesAnAttrTweenWithTheSpecifiedName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("fill", "red");
        var t = s.Transition().Attr("fill", "blue");
        var interpolator = (Func<double, object?>)CallFactory(t.AttrTween("fill"), root)!;
        Assert.Equal("rgb(128, 0, 128)", interpolator(0.5));
    });

    // it("transition.attr(name, value) creates a tween with the name \"attr.name\"")
    [Fact]
    public void TransitionAttrNameValueCreatesATweenWithTheNameAttrName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root).Attr("fill", "red");
        var t = s.Transition().Attr("fill", "blue");
        var tween = (Action<DomEventTarget, double>)CallFactory(t.Tween("attr.fill"), root)!;
        tween(root, 0.5);
        Assert.Equal("rgb(128, 0, 128)", root.GetAttribute("fill"));
    });
}
