// Port of d3-transition/test/transition/textTween-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionTextTweenTest : TransitionJsdomTest
{
    // it("transition.textTween(value) defines a text tween using the interpolator returned by the specified function")
    [Fact]
    public void TransitionTextTweenValueDefinesATextTweenUsingTheInterpolatorReturnedByTheSpecifiedFunction() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var interpolate = D3.InterpolateHcl("red", "blue");
        var ease = D3.EaseCubic;
        D3.Select(root).Transition().TextTween(() => interpolate);
        await Promise(resolve => D3.Timeout(elapsed =>
        {
            Assert.Equal(interpolate(ease(elapsed / 250)), root.TextContent);
            resolve();
        }, 125));
    });

    // it("transition.textTween() returns the existing text tween")
    [Fact]
    public void TransitionTextTweenReturnsTheExistingTextTween() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action factory = () => { };
        var t = D3.Select(root).Transition().TextTween(factory);
        Assert.Same(factory, t.TextTween());
    });

    // it("transition.textTween(null) removes an existing text tween")
    [Fact]
    public void TransitionTextTweenNullRemovesAnExistingTextTween() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action factory = () => { };
        var t = D3.Select(root).Transition().TextTween(factory);
        t.TextTween((object?)null);
        Assert.Null(t.TextTween());
    });
}
