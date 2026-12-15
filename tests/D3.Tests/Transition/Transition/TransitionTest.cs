// Port of d3-transition/test/transition/transition-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionTransitionTest : TransitionJsdomTest
{
    // it("transition.transition() allows preceeding transitions with zero duration to end naturally")
    [Fact]
    public void TransitionTransitionAllowsPreceedingTransitionsWithZeroDurationToEndNaturally() => Run(async () =>
    {
        bool end0 = false;
        bool end1 = false;
        bool end2 = false;
        var s = D3.Select(document.DocumentElement);
        var t = s.Transition().Duration(0).On("end", () => { end0 = true; });
        s.Transition().Duration(0).On("end", () => { end1 = true; });
        t.Transition().Duration(0).On("end", () => { end2 = true; });
        await Promise(resolve => D3.Timeout(_ => resolve(), 50));
        Assert.True(end0);
        Assert.True(end1);
        Assert.True(end2);
    });
}
