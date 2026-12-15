// Port of d3-transition/test/transition/select-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSelectTest : TransitionJsdomTest
{
    // it("transition.select(selector) selects the descendants matching the specified selector, then derives a transition")
    [Fact]
    public void TransitionSelectSelectorSelectsTheDescendantsMatchingTheSpecifiedSelectorThenDerivesATransition() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'><child/></h1><h1 id='two'><child/></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.Select("child");
        Assert.IsType<Transition>(t2);
        Assert.Single(t2._groups);
        AssertNodes([one.FirstChild, two.FirstChild], t2._groups[0]);
        Assert.Same(t1._parents, t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
        Assert.Equal(1, one.FirstChild!.Datum);
        Assert.Equal(2, two.FirstChild!.Datum);
        Assert.Equal(10, Schedule(one.FirstChild, t1._id).Delay);
        Assert.Equal(20, Schedule(two.FirstChild, t1._id).Delay);
    });

    // it("transition.select(function) selects the descendants returned by the specified function, then derives a transition")
    [Fact]
    public void TransitionSelectFunctionSelectsTheDescendantsReturnedByTheSpecifiedFunctionThenDerivesATransition() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'><child/></h1><h1 id='two'><child/></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.Select((node, d, i, nodes) => ((DomNode)node).FirstChild);
        Assert.IsType<Transition>(t2);
        Assert.Single(t2._groups);
        AssertNodes([one.FirstChild, two.FirstChild], t2._groups[0]);
        Assert.Same(t1._parents, t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
        Assert.Equal(1, one.FirstChild!.Datum);
        Assert.Equal(2, two.FirstChild!.Datum);
        Assert.Equal(10, Schedule(one.FirstChild, t1._id).Delay);
        Assert.Equal(20, Schedule(two.FirstChild, t1._id).Delay);
    });
}
