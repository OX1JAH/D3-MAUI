// Port of d3-transition/test/transition/node-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionNodeTest : TransitionJsdomTest
{
    // it("transition.node is the same as selection.node")
    // JS compares prototype methods by identity; here: transition.node() agrees with selection.node().
    [Fact]
    public void TransitionNodeIsTheSameAsSelectionNode() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([null, one, two]);
        Assert.Same(s.Node(), s.Transition().Node());
        Assert.Same(one, s.Transition().Node());
        Assert.Null(D3.SelectAll([null]).Transition().Node());
    });
}
