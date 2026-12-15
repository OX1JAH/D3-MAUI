// Port of d3-transition/test/transition/size-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSizeTest : TransitionJsdomTest
{
    // it("transition.size is the same as selection.size")
    // JS compares prototype methods by identity; here: transition.size() agrees with selection.size().
    [Fact]
    public void TransitionSizeIsTheSameAsSelectionSize() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1></h1><h1></h1><h1></h1>";
        var s = D3.Select(document.Body).SelectAll("h1");
        Assert.Equal(s.Size(), s.Transition().Size());
        Assert.Equal(3, s.Transition().Size());
        var empty = D3.SelectAll([null, null]);
        Assert.Equal(empty.Size(), empty.Transition().Size());
    });

    // it("transition.size() returns the expected value")
    [Fact]
    public void TransitionSizeReturnsTheExpectedValue() => Run(() =>
    {
        var root = document.DocumentElement!;
        Assert.Equal(1, D3.Select(root).Transition().Size());
        Assert.Equal(1, D3.SelectAll([null, root]).Transition().Size());
    });
}
