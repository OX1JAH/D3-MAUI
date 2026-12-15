// Port of d3-transition/test/transition/each-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionEachTest : TransitionJsdomTest
{
    // it("transition.each is the same as selection.each")
    // JS compares prototype methods by identity; here: same calls (node, datum, index, group) as selection.each.
    [Fact]
    public void TransitionEachIsTheSameAsSelectionEach() => Run(() =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var s = D3.Select(document.Body).SelectAll("h1").Data(["a", "b"]);
        var expected = new List<(DomEventTarget, object?, int, IReadOnlyList<DomEventTarget?>)>();
        var actual = new List<(DomEventTarget, object?, int, IReadOnlyList<DomEventTarget?>)>();
        s.Each((node, d, i, nodes) => expected.Add((node, d, i, nodes)));
        var t = s.Transition();
        Assert.Same(t, t.Each((node, d, i, nodes) => actual.Add((node, d, i, nodes))));
        Assert.Equal(expected.Count, actual.Count);
        for (int k = 0; k < expected.Count; k++)
        {
            Assert.Same(expected[k].Item1, actual[k].Item1);
            Assert.Equal(expected[k].Item2, actual[k].Item2);
            Assert.Equal(expected[k].Item3, actual[k].Item3);
            TransitionAsserts.AssertNodes(expected[k].Item4, actual[k].Item4);
        }
    });

    // it("transition.each() runs as expected")
    [Fact]
    public void TransitionEachRunsAsExpected() => Run(() =>
    {
        var root = document.DocumentElement!;
        int a = 0;
        D3.Select(root).Transition().Each(() => { ++a; });
        Assert.Equal(1, a);
        a = 0;
        D3.SelectAll([null, root]).Transition().Each(() => { ++a; });
        Assert.Equal(1, a);
    });
}
