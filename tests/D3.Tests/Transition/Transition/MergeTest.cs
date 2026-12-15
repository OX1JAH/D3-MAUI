// Port of d3-transition/test/transition/merge-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionMergeTest : TransitionJsdomTest
{
    // it("transition.merge(other) merges elements from the specified other transition for null elements in this transition")
    [Fact]
    public void TransitionMergeOtherMergesElementsFromTheSpecifiedOtherTransitionForNullElementsInThisTransition() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t0 = D3.Select(document.DocumentElement).Transition();
        var t1 = D3.SelectAll([null, two]).Transition(t0);
        var t2 = D3.SelectAll([one, null]).Transition(t0);
        var t3 = t1.Merge(t2);
        Assert.IsType<Transition>(t3);
        Assert.Single(t3._groups);
        AssertNodes([one, two], t3._groups[0]);
        Assert.Same(t1._parents, t3._parents);
        Assert.Equal(t1._name, t3._name);
        Assert.Equal(t1._id, t3._id);
    });

    // it("transition.merge(other) throws an error if the other transition has a different id")
    [Fact]
    public void TransitionMergeOtherThrowsAnErrorIfTheOtherTransitionHasADifferentId() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([null, two]).Transition();
        var t2 = D3.SelectAll([one, null]).Transition();
        Assert.ThrowsAny<Exception>(() => { t1.Merge(t2); });
    });
}
