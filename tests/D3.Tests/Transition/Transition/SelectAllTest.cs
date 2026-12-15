// Port of d3-transition/test/transition/selectAll-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSelectAllTest : TransitionJsdomTest
{
    // it("transition.selectAll(selector) selects the descendants matching the specified selector, then derives a transition")
    [Fact]
    public void TransitionSelectAllSelectorSelectsTheDescendantsMatchingTheSpecifiedSelectorThenDerivesATransition() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'><child/></h1><h1 id='two'><child/></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.SelectAll("child");
        Assert.IsType<Transition>(t2);
        Assert.Equal(2, t2._groups.Length);
        AssertNodes([one.FirstChild], t2._groups[0]);
        AssertNodes([two.FirstChild], t2._groups[1]);
        AssertNodes([one, two], t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
        Assert.False(one.FirstChild!.HasDatum);
        Assert.False(two.FirstChild!.HasDatum);
        Assert.Equal(10, Schedule(one.FirstChild, t1._id).Delay);
        Assert.Equal(20, Schedule(two.FirstChild, t1._id).Delay);
    });

    // it("transition.selectAll(function) selects the descendants returned by the specified function, then derives a transition")
    [Fact]
    public void TransitionSelectAllFunctionSelectsTheDescendantsReturnedByTheSpecifiedFunctionThenDerivesATransition() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'><child/></h1><h1 id='two'><child/></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.SelectAll((node, d, i, nodes) => new DomEventTarget?[] { ((DomNode)node).FirstChild });
        Assert.IsType<Transition>(t2);
        Assert.Equal(2, t2._groups.Length);
        AssertNodes([one.FirstChild], t2._groups[0]);
        AssertNodes([two.FirstChild], t2._groups[1]);
        AssertNodes([one, two], t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
        Assert.False(one.FirstChild!.HasDatum);
        Assert.False(two.FirstChild!.HasDatum);
        Assert.Equal(10, Schedule(one.FirstChild, t1._id).Delay);
        Assert.Equal(20, Schedule(two.FirstChild, t1._id).Delay);
    });
}
