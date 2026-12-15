// Port of d3-transition/test/transition/easeVarying-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionEaseVaryingTest : TransitionJsdomTest
{
    private sealed record Exp(double exponent);

    // it("transition.easeVarying(factory) accepts an easing function factory")
    [Fact]
    public void TransitionEaseVaryingFactoryAcceptsAnEasingFunctionFactory() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var t = D3.Select(document).SelectAll("h1").Data([new Exp(3), new Exp(4)]).Transition();
        t.EaseVarying<Exp>(d => D3.EasePolyIn.Exponent(d.exponent));
        Assert.Equal(D3.EasePolyIn.Exponent(3).Invoke(0.5), t.Ease()(0.5));
    });

    // it("transition.easeVarying(factory) passes factory datum, index, group with the node as this")
    [Fact]
    public void TransitionEaseVaryingFactoryPassesFactoryDatumIndexGroupWithTheNodeAsThis() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var t = D3.Select(document).SelectAll("h1").Data([new Exp(3), new Exp(4)]).Transition();
        var results = new List<Call>();
        t.EaseVarying((node, d, i, e) => { results.Add(new Call(d, i, e, node)); return x => x; });
        AssertCalls([
            new Call(new Exp(3), 0, [.. t], document.QuerySelector("#one")!),
            new Call(new Exp(4), 1, [.. t], document.QuerySelector("#two")!),
        ], results);
    });

    // it("transition.easeVarying() throws an error if the argument is not a function")
    [Fact]
    public void TransitionEaseVaryingThrowsAnErrorIfTheArgumentIsNotAFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var t = D3.Select(document).SelectAll("h1").Data([new Exp(3), new Exp(4)]).Transition();
        Assert.ThrowsAny<Exception>(() => { t.EaseVarying((object?)null); });
        Assert.ThrowsAny<Exception>(() => { t.EaseVarying("a"); });
    });
}
