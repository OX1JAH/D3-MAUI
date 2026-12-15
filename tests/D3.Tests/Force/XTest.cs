// Port of d3-force/test/x-test.js
using static D3Net.Tests.ForceAsserts;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceXTest
{
    private sealed class Node0 : ForceNode
    {
        public double X0;
        public double Y0;
    }

    // it("forceX centers nodes")
    [Fact]
    public Task ForceXCentersNodes() => JsTestLoop.Sync(() =>
    {
        var x = D3.ForceX(200);
        var f = D3.ForceSimulation().Force("x", x).Stop();
        ForceNode a = new() { X = 100, Y = 0 }, b = new() { X = 200, Y = 0 }, c = new() { X = 300, Y = 0 };
        f.Nodes([a, b, c]);
        f.Tick(30);
        Assert.True(a.X > 190);
        Assert.True(a.Vx > 0);
        Assert.Equal(200, b.X);
        Assert.Equal(0, b.Vx);
        Assert.True(c.X < 210);
        Assert.True(c.Vx < 0);
    });

    // it("forceY centers nodes")
    [Fact]
    public Task ForceYCentersNodes() => JsTestLoop.Sync(() =>
    {
        var y = D3.ForceY(200);
        var f = D3.ForceSimulation().Force("y", y).Stop();
        ForceNode a = new() { Y = 100, X = 0 }, b = new() { Y = 200, X = 0 }, c = new() { Y = 300, X = 0 };
        f.Nodes([a, b, c]);
        f.Tick(30);
        Assert.True(a.Y > 190);
        Assert.True(a.Vy > 0);
        Assert.Equal(200, b.Y);
        Assert.Equal(0, b.Vy);
        Assert.True(c.Y < 210);
        Assert.True(c.Vy < 0);
    });

    // it("forceX respects fixed positions")
    [Fact]
    public Task ForceXRespectsFixedPositions() => JsTestLoop.Sync(() =>
    {
        var x = D3.ForceX(200);
        var f = D3.ForceSimulation().Force("x", x).Stop();
        ForceNode a = new() { Fx = 0, Fy = 0 }, b = new(), c = new();
        f.Nodes([a, b, c]);
        f.Tick();
        AssertNodeEqual(a, new(Fx: 0, Fy: 0, Index: 0, X: 0, Y: 0, Vy: 0, Vx: 0));
    });

    // it("forceY respects fixed positions")
    [Fact]
    public Task ForceYRespectsFixedPositions() => JsTestLoop.Sync(() =>
    {
        var y = D3.ForceX(200); // sic: the upstream test uses forceX here
        var f = D3.ForceSimulation().Force("y", y).Stop();
        ForceNode a = new() { Fx = 0, Fy = 0 }, b = new(), c = new();
        f.Nodes([a, b, c]);
        f.Tick();
        AssertNodeEqual(a, new(Fx: 0, Fy: 0, Index: 0, X: 0, Y: 0, Vy: 0, Vx: 0));
    });

    // it("forceX.x() accessor")
    [Fact]
    public Task ForceXXAccessor() => JsTestLoop.Sync(() =>
    {
        var x = D3.ForceX<Node0>().X(d => d.X0);
        var f = D3.ForceSimulation<Node0>(null).Force("x", x).Stop();
        Node0 a = new() { X = 100, Y = 0, X0 = 300 }, b = new() { X = 200, Y = 0, X0 = 200 }, c = new() { X = 300, Y = 0, X0 = 100 };
        f.Nodes([a, b, c]);
        f.Tick(30);
        Assert.True(a.X > 290);
        Assert.True(a.Vx > 0);
        Assert.Equal(200, b.X);
        Assert.Equal(0, b.Vx);
        Assert.True(c.X < 110);
        Assert.True(c.Vx < 0);
    });

    // it("forceY.y() accessor")
    [Fact]
    public Task ForceYYAccessor() => JsTestLoop.Sync(() =>
    {
        var y = D3.ForceY<Node0>().Y(d => d.Y0);
        var f = D3.ForceSimulation<Node0>(null).Force("y", y).Stop();
        Node0 a = new() { Y = 100, X = 0, Y0 = 300 }, b = new() { Y = 200, X = 0, Y0 = 200 }, c = new() { Y = 300, X = 0, Y0 = 100 };
        f.Nodes([a, b, c]);
        f.Tick(30);
        Assert.True(a.Y > 290);
        Assert.True(a.Vy > 0);
        Assert.Equal(200, b.Y);
        Assert.Equal(0, b.Vy);
        Assert.True(c.Y < 110);
        Assert.True(c.Vy < 0);
    });
}
