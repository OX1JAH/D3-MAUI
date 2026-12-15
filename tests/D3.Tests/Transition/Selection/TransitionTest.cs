// Port of d3-transition/test/selection/transition-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSelectionTransitionTest : TransitionJsdomTest
{
    // it("selection.transition() returns an instanceof transition")
    [Fact]
    public void SelectionTransitionReturnsAnInstanceofTransition() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition();
        Assert.IsType<Transition>(t);
    });

    // it("selection.transition() uses the default timing parameters")
    [Fact]
    public void SelectionTransitionUsesTheDefaultTimingParameters() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition();
        var schedule = Schedule(root, t._id);
        Assert.Equal(D3.Now(), schedule.Time);
        Assert.Equal(0, schedule.Delay);
        Assert.Equal(250, schedule.Duration);
        Assert.Same(D3.EaseCubic, schedule.Ease);
    });

    // it("selection.transition() assigns a monotonically-increasing id")
    [Fact]
    public void SelectionTransitionAssignsAMonotonicallyIncreasingId() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition();
        var t2 = s.Transition();
        var t3 = s.Transition();
        Assert.True(t2._id > t1._id);
        Assert.True(t3._id > t2._id);
    });

    // it("selection.transition() uses a default name of null")
    [Fact]
    public void SelectionTransitionUsesADefaultNameOfNull() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition();
        var schedule = Schedule(root, t._id);
        Assert.Null(schedule.Name);
    });

    // it("selection.transition(null) uses a name of null")
    [Fact]
    public void SelectionTransitionNullUsesANameOfNull() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition(null);
        var schedule = Schedule(root, t._id);
        Assert.Null(schedule.Name);
    });

    // it("selection.transition(undefined) uses a name of null")
    [Fact]
    public void SelectionTransitionUndefinedUsesANameOfNull() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition((object?)null);
        var schedule = Schedule(root, t._id);
        Assert.Null(schedule.Name);
    });

    // it("selection.transition(name) uses the specified name")
    [Fact]
    public void SelectionTransitionNameUsesTheSpecifiedName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition("foo");
        var schedule = Schedule(root, t._id);
        Assert.Equal("foo", schedule.Name);
    });

    // it("selection.transition(name) coerces the name to a string")
    [Fact]
    public void SelectionTransitionNameCoercesTheNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition(new TransitionToStringObject("foo"));
        var schedule = Schedule(root, t._id);
        Assert.Equal("foo", schedule.Name);
    });

    // it("selection.transition(transition) inherits the id, name and timing from the corresponding parent in the specified transition")
    [Fact]
    public void SelectionTransitionTransitionInheritsTheIdNameAndTimingFromTheCorrespondingParentInTheSpecifiedTransition() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one'><child></h1><h1 id='two'><child></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]);
        var t = s.Transition().Delay((d, i) => i * 50).Duration(100).Ease(D3.EaseBounce);
        var schedule1 = Schedule(one, t._id);
        var schedule2 = Schedule(two, t._id);
        var t1b = D3.Select(one.FirstChild).Transition(t);
        var schedule1b = Schedule(one.FirstChild!, t._id);
        Assert.Equal(t._id, t1b._id);
        Assert.Equal(schedule1.Name, schedule1b.Name);
        Assert.Equal(schedule1.Delay, schedule1b.Delay);
        Assert.Equal(schedule1.Duration, schedule1b.Duration);
        Assert.Same(schedule1.Ease, schedule1b.Ease);
        Assert.Equal(schedule1.Time, schedule1b.Time);
        await Timeout(10);
        var t2b = D3.Select(two.FirstChild).Transition(t);
        var schedule2b = Schedule(two.FirstChild!, t._id);
        Assert.Equal(t._id, t2b._id);
        Assert.Equal(schedule2.Name, schedule2b.Name);
        Assert.Equal(schedule2.Delay, schedule2b.Delay);
        Assert.Equal(schedule2.Duration, schedule2b.Duration);
        Assert.Same(schedule2.Ease, schedule2b.Ease);
        Assert.Equal(schedule2.Time, schedule2b.Time);
    });

    // it("selection.transition(transition) reselects the existing transition with the specified transition’s id, if any")
    [Fact]
    public void SelectionTransitionTransitionReselectsTheExistingTransitionWithTheSpecifiedTransitionSIdIfAny() => Run(() =>
    {
        var root = document.DocumentElement!;
        Action foo = () => { };
        Action bar = () => { };
        var s = D3.Select(root);
        var t1 = s.Transition().Tween("tween", foo);
        var schedule1 = Schedule(root, t1._id);
        var t2 = s.Transition(t1).Tween("tween", bar);
        var schedule2 = Schedule(root, t2._id);
        Assert.Equal(t1._id, t2._id);
        Assert.Same(schedule1, schedule2);
        Assert.Same(bar, t1.Tween("tween"));
        Assert.Same(bar, t2.Tween("tween"));
    });

    // it("selection.transition(transition) throws an error if the specified transition is not found")
    [Fact]
    public void SelectionTransitionTransitionThrowsAnErrorIfTheSpecifiedTransitionIsNotFound() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var t1 = D3.Select(one).Transition();
        var t2 = D3.Select(two).Transition().Delay(50);
        Assert.Matches("transition .* not found", Assert.Throws<InvalidOperationException>(() => D3.Select(two).Transition(t1)).Message);
        Assert.Matches("transition .* not found", Assert.Throws<InvalidOperationException>(() => D3.Select(one).Transition(t2)).Message);
    });
}
