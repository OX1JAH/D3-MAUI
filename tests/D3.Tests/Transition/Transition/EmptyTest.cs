// Port of d3-transition/test/transition/empty-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionEmptyTest : TransitionJsdomTest
{
    // it("transition.empty is the same as selection.empty")
    // JS compares prototype methods by identity; here: transition.empty() agrees with selection.empty().
    [Fact]
    public void TransitionEmptyIsTheSameAsSelectionEmpty() => Run(() =>
    {
        var root = document.DocumentElement!;
        Assert.False(D3.Select(root).Transition().Empty());
        Assert.Equal(D3.Select(root).Empty(), D3.Select(root).Transition().Empty());
        Assert.True(D3.SelectAll([null, null]).Transition().Empty());
        Assert.Equal(D3.SelectAll([null, null]).Empty(), D3.SelectAll([null, null]).Transition().Empty());
    });
}
