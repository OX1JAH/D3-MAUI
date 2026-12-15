// Port of d3-transition/test/transition/index-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

/// <summary>Stands in for <c>transition.prototype.test = …</c>: C# extends a class with an extension method.</summary>
internal static class TransitionIndexTestExtensions
{
    [ThreadStatic] internal static int Pass;

    internal static int Test(this Transition transition) => ++Pass;
}

[Collection(D3TimerCollection.Name)]
public sealed class TransitionIndexTest : TransitionJsdomTest
{
    // it("transition() returns a transition on the document element with the null name")
    [Fact]
    public void TransitionReturnsATransitionOnTheDocumentElementWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Transition();
        var schedule = Schedule(root, t._id);
        Assert.Same(root, t.Node());
        Assert.Null(schedule.Name);
    });

    // it("transition(null) returns a transition on the document element with the null name")
    [Fact]
    public void TransitionNullReturnsATransitionOnTheDocumentElementWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Transition(null);
        var schedule = Schedule(root, t._id);
        Assert.Same(root, t.Node());
        Assert.Null(schedule.Name);
    });

    // it("transition(undefined) returns a transition on the document element with the null name")
    [Fact]
    public void TransitionUndefinedReturnsATransitionOnTheDocumentElementWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Transition((object?)null);
        var schedule = Schedule(root, t._id);
        Assert.Same(root, t.Node());
        Assert.Null(schedule.Name);
    });

    // it("transition(name) returns a transition on the document element with the specified name")
    [Fact]
    public void TransitionNameReturnsATransitionOnTheDocumentElementWithTheSpecifiedName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Transition("foo");
        var schedule = Schedule(root, t._id);
        Assert.Same(root, t.Node());
        Assert.Equal("foo", schedule.Name);
    });

    // it("transition.prototype can be extended")
    [Fact]
    public void TransitionPrototypeCanBeExtended() => Run(() =>
    {
        try
        {
            TransitionIndexTestExtensions.Pass = 0;
            Assert.Equal(1, D3.Transition().Test());
            Assert.Equal(1, TransitionIndexTestExtensions.Pass);
        }
        finally
        {
            TransitionIndexTestExtensions.Pass = 0;
        }
    });

    // it("transitions are instanceof transition")
    [Fact]
    public void TransitionsAreInstanceofTransition() => Run(() =>
    {
        Assert.IsType<Transition>(D3.Transition());
    });
}
