// Port of d3-transition/test/transition/nodes-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionNodesTest : TransitionJsdomTest
{
    // it("transition.nodes is the same as selection.nodes")
    // JS compares prototype methods by identity; here: transition.nodes() agrees with selection.nodes().
    [Fact]
    public void TransitionNodesIsTheSameAsSelectionNodes() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([null, one, two]);
        TransitionAsserts.AssertNodes(s.Nodes(), s.Transition().Nodes());
        TransitionAsserts.AssertNodes([one, two], s.Transition().Nodes());
    });
}
