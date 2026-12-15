// Port of d3-transition/test/error-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

// describe("with an uncaught error"): the JS beforeEach swallows the uncaught exception; here allowUncaught: true.
[Collection(D3TimerCollection.Name)]
public sealed class TransitionErrorTest : TransitionJsdomTest
{
    // it("transition.on(\"start\", error) terminates the transition")
    [Fact]
    public void TransitionOnStartErrorTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().On("start", () => throw new Exception());
        await Timeout();
        Assert.Null(Schedules(root));
    }, allowUncaught: true);

    // it("transition.on(\"start\", error) with delay terminates the transition")
    [Fact]
    public void TransitionOnStartErrorWithDelayTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Delay(50).On("start", () => throw new Exception());
        await Timeout(50);
        Assert.Null(Schedules(root));
    }, allowUncaught: true);

    // it("transition.tween(\"foo\", error) terminates the transition")
    [Fact]
    public void TransitionTweenFooErrorTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Tween("foo", () => throw new Exception());
        await Timeout();
        Assert.Null(Schedules(root));
    }, allowUncaught: true);

    // it("transition.tween(\"foo\", error) with delay terminates the transition")
    [Fact]
    public void TransitionTweenFooErrorWithDelayTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Delay(50).Tween("foo", () => throw new Exception());
        await Timeout(50);
        Assert.Null(Schedules(root));
    }, allowUncaught: true);

    // it("transition.tween(\"foo\", deferredError) terminates the transition")
    [Fact]
    public void TransitionTweenFooDeferredErrorTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Duration(50).Tween("foo", () => t => { if (t == 1) throw new Exception(); });
        await Timeout(50);
        Assert.Null(Schedules(root));
    }, allowUncaught: true);

    // it("transition.on(\"end\", error) terminates the transition")
    [Fact]
    public void TransitionOnEndErrorTerminatesTheTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        s.Transition().Delay(50).Duration(50).On("end", () => throw new Exception());
        await Timeout(100);
        Assert.Null(Schedules(root));
    }, allowUncaught: true);
}
