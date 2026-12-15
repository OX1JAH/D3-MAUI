// Port of d3-transition/test/transition/remove-test.js
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionRemoveTest : TransitionJsdomTest
{
    // it("transition.remove() creates an end listener to remove the element")
    [Fact]
    public void TransitionRemoveCreatesAnEndListenerToRemoveTheElement() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var body = document.Body!;
        var s = D3.Select(body);
        void started() => Assert.Same(root, body.ParentNode);
        void ended() => Assert.Null(body.ParentNode);
        var t = s.Transition().Remove().On("start", started).On("end", ended);
        var end = t.End();

        await Timeout();
        Assert.Same(root, body.ParentNode);
        await end;
    });

    // it("transition.remove() creates an end listener named end.remove")
    [Fact]
    public void TransitionRemoveCreatesAnEndListenerNamedEndRemove() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var body = document.Body!;
        var s = D3.Select(body);
        void started() => Assert.Same(root, body.ParentNode);
        void ended() => Assert.Same(root, body.ParentNode);
        var t = s.Transition().Remove().On("start", started).On("end", ended);
        var end = t.End();

        ((SelectionAction)t.On("end.remove")!)(body, null, 0, []);
        Assert.Null(body.ParentNode);
        t.On("end.remove", null);
        root.AppendChild(body);
        await end;
    });
}
