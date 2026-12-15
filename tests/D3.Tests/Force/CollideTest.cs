// Port of d3-force/test/collide-test.js
using static D3Net.Tests.ForceAsserts;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceCollideTest
{
    // it("forceCollide collides nodes")
    [Fact]
    public Task ForceCollideCollidesNodes() => JsTestLoop.Sync(() =>
    {
        var collide = D3.ForceCollide(1);
        var f = D3.ForceSimulation().Force("collide", collide).Stop();
        ForceNode a = new(), b = new(), c = new();
        f.Nodes([a, b, c]);
        f.Tick(10);
        AssertNodeEqual(a, new(Index: 0, X: 7.0710678118654755, Y: 0, Vy: 0, Vx: 0));
        AssertNodeEqual(b, new(Index: 1, X: -9.03088751750192, Y: 8.27303273571596, Vy: 0, Vx: 0));
        AssertNodeEqual(c, new(Index: 2, X: 1.3823220809823638, Y: -15.750847141167634, Vy: 0, Vx: 0));
        collide.Radius(100);
        f.Tick(10);
        AssertNodeEqual(a, new(Index: 0, X: 174.08616723117228, Y: 66.51743051995625, Vy: 0.26976816231064354, Vx: 0.677346615710878));
        AssertNodeEqual(b, new(Index: 1, X: -139.73606544743998, Y: 95.69860503079263, Vy: 0.3545632444404687, Vx: -0.5300880593105067));
        AssertNodeEqual(c, new(Index: 2, X: -34.9275994083864, Y: -169.69384995620052, Vy: -0.6243314067511122, Vx: -0.1472585564003713));
    });

    // it("forceCollide respects fixed positions")
    [Fact]
    public Task ForceCollideRespectsFixedPositions() => JsTestLoop.Sync(() =>
    {
        var collide = D3.ForceCollide(1);
        var f = D3.ForceSimulation().Force("collide", collide).Stop();
        ForceNode a = new() { Fx = 0, Fy = 0 }, b = new(), c = new();
        f.Nodes([a, b, c]);
        f.Tick(10);
        AssertNodeEqual(a, new(Fx: 0, Fy: 0, Index: 0, X: 0, Y: 0, Vy: 0, Vx: 0));
        collide.Radius(100);
        f.Tick(10);
        AssertNodeEqual(a, new(Fx: 0, Fy: 0, Index: 0, X: 0, Y: 0, Vy: 0, Vx: 0));
    });

    // it("forceCollide jiggles equal positions")
    [Fact]
    public Task ForceCollideJigglesEqualPositions() => JsTestLoop.Sync(() =>
    {
        var collide = D3.ForceCollide(1);
        var f = D3.ForceSimulation().Force("collide", collide).Stop();
        ForceNode a = new() { X = 0, Y = 0 }, b = new() { X = 0, Y = 0 };
        f.Nodes([a, b]);
        f.Tick();
        Assert.True(a.X != b.X);
        Assert.True(a.Y != b.Y);
        Assert.Equal(-b.Vx, a.Vx);
        Assert.Equal(-b.Vy, a.Vy);
    });

    // it("forceCollide jiggles in a reproducible way")
    [Fact]
    public Task ForceCollideJigglesInAReproducibleWay() => JsTestLoop.Sync(() =>
    {
        var nodes = Enumerable.Range(0, 10).Select(_ => new ForceNode { X = 0, Y = 0 }).ToArray();
        D3.ForceSimulation(nodes).Force("collide", D3.ForceCollide()).Stop().Tick(50);
        AssertNodeEqual(nodes[0], new(X: -5.371433857229194, Y: -2.6644608278592576, Index: 0, Vy: 0, Vx: 0));
    });
}
