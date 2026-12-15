// Port of d3-transition/test/transition/selection-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSelectionTest : TransitionJsdomTest
{
    // it("transition.selection() returns the transition’s selection")
    [Fact]
    public void TransitionSelectionReturnsTheTransitionSSelection() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'>one</h1><h1 id='two'>two</h1>";
        var s0 = D3.Select(document.Body).SelectAll("h1");
        var t = s0.Transition();
        var s1 = t.Selection();
        Assert.IsType<Selection>(s1);
        Assert.Same(s0._groups, s1._groups);
        Assert.Same(s0._parents, s1._parents);
    });
}
