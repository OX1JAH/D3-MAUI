// Port of d3-transition/test/transition/delay-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionDelayTest : TransitionJsdomTest
{
    // it("transition.delay() returns the delay for the first non-null node")
    [Fact]
    public void TransitionDelayReturnsTheDelayForTheFirstNonNullNode() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.Select(one).Transition();
        var t2 = D3.Select(two).Transition().Delay(50);
        Assert.Equal(0, Schedule(one, t1._id).Delay);
        Assert.Equal(50, Schedule(two, t2._id).Delay);
        Assert.Equal(0, t1.Delay());
        Assert.Equal(50, t2.Delay());
        Assert.Equal(0, D3.Select(one).Transition(t1).Delay());
        Assert.Equal(50, D3.Select(two).Transition(t2).Delay());
        Assert.Equal(0, D3.SelectAll([null, one]).Transition(t1).Delay());
        Assert.Equal(50, D3.SelectAll([null, two]).Transition(t2).Delay());
    });

    // it("transition.delay(number) sets the delay for each selected element to the specified number")
    [Fact]
    public void TransitionDelayNumberSetsTheDelayForEachSelectedElementToTheSpecifiedNumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Delay(50);
        Assert.Equal(50, Schedule(one, t._id).Delay);
        Assert.Equal(50, Schedule(two, t._id).Delay);
    });

    // it("transition.delay(value) coerces the specified value to a number")
    [Fact]
    public void TransitionDelayValueCoercesTheSpecifiedValueToANumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Delay("50");
        Assert.Equal(50, Schedule(one, t._id).Delay);
        Assert.Equal(50, Schedule(two, t._id).Delay);
    });

    // it("transition.delay(function) passes the expected arguments and context to the function")
    [Fact]
    public void TransitionDelayFunctionPassesTheExpectedArgumentsAndContextToTheFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var result = new List<Call>();
        var s = D3.SelectAll([one, two]).Data(["one", "two"]);
        var t = s.Transition().Delay((node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return null; });
        AssertCalls([
            new Call("one", 0, t._groups[0], one),
            new Call("two", 1, t._groups[0], two),
        ], result);
    });

    // it("transition.delay(function) sets the delay for each selected element to the number returned by the specified function")
    [Fact]
    public void TransitionDelayFunctionSetsTheDelayForEachSelectedElementToTheNumberReturnedByTheSpecifiedFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Delay((d, i) => i * 20);
        Assert.Equal(0, Schedule(one, t._id).Delay);
        Assert.Equal(20, Schedule(two, t._id).Delay);
    });

    // it("transition.delay(function) coerces the value returned by the specified function to a number")
    [Fact]
    public void TransitionDelayFunctionCoercesTheValueReturnedByTheSpecifiedFunctionToANumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Delay((d, i) => Js.NumberToString(i * 20));
        Assert.Equal(0, Schedule(one, t._id).Delay);
        Assert.Equal(20, Schedule(two, t._id).Delay);
    });
}
