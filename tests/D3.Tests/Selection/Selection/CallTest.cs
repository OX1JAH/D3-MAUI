// Port of d3-selection/test/selection/call-test.js
namespace D3Net.Tests;

public class SelectionCallTest : SelectionJsdomTest
{
    // it("selection.call(function) calls the specified function, passing the selection")
    [Fact]
    public void SelectionCallFunctionCallsTheSpecifiedFunctionPassingTheSelection()
    {
        Selection? result = null;
        var s = D3.Select(document);
        Assert.Same(s, s.Call(s => { result = s; }));
        Assert.Same(s, result);
    }

    // it("selection.call(function, arguments…) calls the specified function, passing the additional arguments")
    [Fact]
    public void SelectionCallFunctionArgumentsCallsTheSpecifiedFunctionPassingTheAdditionalArguments()
    {
        var result = new List<object?>();
        var foo = new object();
        var bar = new object();
        var s = D3.Select(document);
        Assert.Same(s, s.Call((s, a, b) => { result.AddRange([s, a, b]); }, foo, bar));
        Assert.Equal([s, foo, bar], result);
    }
}
