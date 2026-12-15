// Port of d3-transition/test/transition/call-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionCallTest : TransitionJsdomTest
{
    // it("transition.call is the same as selection.call")
    // JS compares prototype methods by identity; C# has separate methods, so this checks the shared behaviour:
    // the callback is invoked once with this transition (and any extra arguments) and the transition is returned.
    [Fact]
    public void TransitionCallIsTheSameAsSelectionCall() => Run(() =>
    {
        var root = document.DocumentElement!;
        var t = D3.Select(root).Transition();
        var calls = new List<(Transition, object?[])>();
        Assert.Same(t, t.Call(x => calls.Add((x, []))));
        Assert.Same(t, t.Call((x, args) => calls.Add((x, args)), "a", 2));
        Assert.Equal(2, calls.Count);
        Assert.Same(t, calls[0].Item1);
        Assert.Same(t, calls[1].Item1);
        Assert.Equal(["a", 2], calls[1].Item2);
    });
}
