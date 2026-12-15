// Port of d3-force/test/find-test.js
namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceFindTest
{
    // it("simulation.find finds a node")
    [Fact]
    public Task SimulationFindFindsANode() => JsTestLoop.Sync(() =>
    {
        var f = D3.ForceSimulation().Stop();
        ForceNode a = new() { X = 5, Y = 0 }, b = new() { X = 10, Y = 16 }, c = new() { X = -10, Y = -4 };
        f.Nodes([a, b, c]);
        Assert.Same(a, f.Find(0, 0));
        Assert.Same(b, f.Find(0, 20));
    });

    // it("simulation.find(x, y, radius) finds a node within radius")
    [Fact]
    public Task SimulationFindXYRadiusFindsANodeWithinRadius() => JsTestLoop.Sync(() =>
    {
        var f = D3.ForceSimulation().Stop();
        ForceNode a = new() { X = 5, Y = 0 }, b = new() { X = 10, Y = 16 }, c = new() { X = -10, Y = -4 };
        f.Nodes([a, b, c]);
        Assert.Same(a, f.Find(0, 0));
        Assert.Null(f.Find(0, 0, 1));
        Assert.Same(b, f.Find(0, 20));
    });
}
