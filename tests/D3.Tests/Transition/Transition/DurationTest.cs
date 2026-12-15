// Port of d3-transition/test/transition/duration-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionDurationTest : TransitionJsdomTest
{
    // it("transition.duration() returns the duration for the first non-null node")
    [Fact]
    public void TransitionDurationReturnsTheDurationForTheFirstNonNullNode() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.Select(one).Transition();
        var t2 = D3.Select(two).Transition().Duration(50);
        Assert.Equal(250, Schedule(one, t1._id).Duration);
        Assert.Equal(50, Schedule(two, t2._id).Duration);
        Assert.Equal(250, t1.Duration());
        Assert.Equal(50, t2.Duration());
        Assert.Equal(250, D3.Select(one).Transition(t1).Duration());
        Assert.Equal(50, D3.Select(two).Transition(t2).Duration());
        Assert.Equal(250, D3.SelectAll([null, one]).Transition(t1).Duration());
        Assert.Equal(50, D3.SelectAll([null, two]).Transition(t2).Duration());
    });

    // it("transition.duration(number) sets the duration for each selected element to the specified number")
    [Fact]
    public void TransitionDurationNumberSetsTheDurationForEachSelectedElementToTheSpecifiedNumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Duration(50);
        Assert.Equal(50, Schedule(one, t._id).Duration);
        Assert.Equal(50, Schedule(two, t._id).Duration);
    });

    // it("transition.duration(value) coerces the specified value to a number")
    [Fact]
    public void TransitionDurationValueCoercesTheSpecifiedValueToANumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Duration("50");
        Assert.Equal(50, Schedule(one, t._id).Duration);
        Assert.Equal(50, Schedule(two, t._id).Duration);
    });

    // it("transition.duration(function) passes the expected arguments and context to the function")
    [Fact]
    public void TransitionDurationFunctionPassesTheExpectedArgumentsAndContextToTheFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var result = new List<Call>();
        var s = D3.SelectAll([one, two]).Data(["one", "two"]);
        var t = s.Transition().Duration((node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return null; });
        AssertCalls([
            new Call("one", 0, t._groups[0], one),
            new Call("two", 1, t._groups[0], two),
        ], result);
    });

    // it("transition.duration(function) sets the duration for each selected element to the number returned by the specified function")
    [Fact]
    public void TransitionDurationFunctionSetsTheDurationForEachSelectedElementToTheNumberReturnedByTheSpecifiedFunction() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Duration((d, i) => i * 20);
        Assert.Equal(0, Schedule(one, t._id).Duration);
        Assert.Equal(20, Schedule(two, t._id).Duration);
    });

    // it("transition.duration(function) coerces the value returned by the specified function to a number")
    [Fact]
    public void TransitionDurationFunctionCoercesTheValueReturnedByTheSpecifiedFunctionToANumber() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t = D3.SelectAll([one, two]).Transition().Duration((d, i) => Js.NumberToString(i * 20));
        Assert.Equal(0, Schedule(one, t._id).Duration);
        Assert.Equal(20, Schedule(two, t._id).Duration);
    });
}
