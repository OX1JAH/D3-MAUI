// Port of d3-transition/test/transition/filter-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionFilterTest : TransitionJsdomTest
{
    // it("transition.filter(selector) retains the elements matching the specified selector")
    [Fact]
    public void TransitionFilterSelectorRetainsTheElementsMatchingTheSpecifiedSelector() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.Filter("#two");
        Assert.IsType<Transition>(t2);
        Assert.Single(t2._groups);
        AssertNodes([two], t2._groups[0]);
        Assert.Same(t1._parents, t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
    });

    // it("transition.filter(function) retains the elements for which the specified function returns true")
    [Fact]
    public void TransitionFilterFunctionRetainsTheElementsForWhichTheSpecifiedFunctionReturnsTrue() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.SelectAll([one, two]).Data([1, 2]).Transition().Delay<int>(d => d * 10);
        var t2 = t1.Filter((node, d, i, nodes) => node == two);
        Assert.IsType<Transition>(t2);
        Assert.Single(t2._groups);
        AssertNodes([two], t2._groups[0]);
        Assert.Same(t1._parents, t2._parents);
        Assert.Equal(t1._name, t2._name);
        Assert.Equal(t1._id, t2._id);
    });
}
