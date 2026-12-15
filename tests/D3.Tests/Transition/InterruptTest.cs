// Port of d3-transition/test/interrupt-test.js
using static D3Net.Tests.TransitionAsserts;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionInterruptTest : TransitionJsdomTest
{
    // it("interrupt(node) cancels any pending transitions on the specified node")
    [Fact]
    public void InterruptNodeCancelsAnyPendingTransitionsOnTheSpecifiedNode() => TransitionTestLoop.Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition();
        var t2 = t1.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        D3.Interrupt(root);
        Assert.Null(Schedules(root));
    });

    // it("selection.interrupt(name) only cancels pending transitions with the specified name")
    [Fact]
    public void SelectionInterruptNameOnlyCancelsPendingTransitionsWithTheSpecifiedName() => TransitionTestLoop.Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        D3.Interrupt(root, "foo");
        Assert.False(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
    });
}
