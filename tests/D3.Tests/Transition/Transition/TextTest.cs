// Port of d3-transition/test/transition/text-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionTextTest : TransitionJsdomTest
{
    // it("transition.text(value) creates a tween to set the text content to the specified value post-start")
    [Fact]
    public void TransitionTextValueCreatesATweenToSetTheTextContentToTheSpecifiedValuePostStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition().Text("hello");

        await Promise(resolve => t.On("start", () =>
        {
            Assert.Equal("", root.TextContent);
            resolve();
        }));

        Assert.Equal("hello", root.TextContent);
    });

    // it("transition.text(value) creates a tween to set the text content to the value returned by the specified function post-start")
    [Fact]
    public void TransitionTextValueCreatesATweenToSetTheTextContentToTheValueReturnedByTheSpecifiedFunctionPostStart() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition().Text(d => "hello");

        await Promise(resolve => t.On("start", () =>
        {
            Assert.Equal("", root.TextContent);
            resolve();
        }));

        Assert.Equal("hello", root.TextContent);
    });

    // it("transition.text(value) immediately evaluates the specified function with the expected context and arguments")
    [Fact]
    public void TransitionTextValueImmediatelyEvaluatesTheSpecifiedFunctionWithTheExpectedContextAndArguments() => Run(async () =>
    {
        document.Body!.InnerHTML = "<h1 id='one'></h1><h1 id='two'></h1>";
        var one = document.QuerySelector("#one")!;
        var two = document.QuerySelector("#two")!;
        var s = D3.SelectAll([one, two]).Data(["red", "green"]);
        var result = new List<Call>();
        var t = s.Transition().Text((node, d, i, nodes) => { result.Add(new Call(d, i, nodes, node)); return d; });

        AssertCalls([
            new Call("red", 0, [one, two], one),
            new Call("green", 1, [one, two], two),
        ], result);

        await Promise(resolve => t.On("start", resolve));
        Assert.Equal("red", one.TextContent);
        Assert.Equal("green", two.TextContent);
    });

    // it("transition.text(value) creates a tween with the name \"text\"")
    [Fact]
    public void TransitionTextValueCreatesATweenWithTheNameText() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition().Text("hello");
        Assert.Null(CallFactory(t.Tween("text"), root));
        Assert.Equal("hello", root.TextContent);
    });
}
