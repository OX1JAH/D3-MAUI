// Port of d3-force/test/center-test.js
using static D3Net.Tests.ForceAsserts;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceCenterTest
{
    // it("forceCenter repositions nodes")
    [Fact]
    public Task ForceCenterRepositionsNodes() => JsTestLoop.Sync(() =>
    {
        var center = D3.ForceCenter(0, 0);
        var f = D3.ForceSimulation().Force("center", center).Stop();
        ForceNode a = new() { X = 100, Y = 0 }, b = new() { X = 200, Y = 0 }, c = new() { X = 300, Y = 0 };
        f.Nodes([a, b, c]);
        f.Tick();
        AssertNodeEqual(a, new(Index: 0, X: -100, Y: 0, Vy: 0, Vx: 0));
        AssertNodeEqual(b, new(Index: 1, X: 0, Y: 0, Vy: 0, Vx: 0));
        AssertNodeEqual(c, new(Index: 2, X: 100, Y: 0, Vy: 0, Vx: 0));
    });

    // it("forceCenter respects fixed positions")
    [Fact]
    public Task ForceCenterRespectsFixedPositions() => JsTestLoop.Sync(() =>
    {
        var center = D3.ForceCenter();
        var f = D3.ForceSimulation().Force("center", center).Stop();
        ForceNode a = new() { Fx = 0, Fy = 0 }, b = new(), c = new();
        f.Nodes([a, b, c]);
        f.Tick();
        AssertNodeEqual(a, new(Fx: 0, Fy: 0, Index: 0, X: 0, Y: 0, Vy: 0, Vx: 0));
    });
}
