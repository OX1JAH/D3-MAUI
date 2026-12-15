// Port of d3-force/test/link-test.js (from upstream main; the 3.0.1 source it tests is identical)
namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceLinkTest
{
    // it("forceLink jiggles coincident linked nodes")
    [Fact]
    public Task ForceLinkJigglesCoincidentLinkedNodes() => JsTestLoop.Sync(() =>
    {
        ForceNode a = new() { X = 0, Y = 0 }, b = new() { X = 0, Y = 0 };
        var f = D3.ForceSimulation([a, b]).Force("link", D3.ForceLink([new ForceLinkDatum(0, 1)])).Stop();
        f.Tick();
        foreach (var node in new[] { a, b })
        {
            Assert.True(double.IsFinite(node.X) && double.IsFinite(node.Y), "position should be finite");
            Assert.True(double.IsFinite(node.Vx) && double.IsFinite(node.Vy), "velocity should be finite");
        }
        Assert.True(a.X != b.X);
        Assert.True(a.Y != b.Y);
        Assert.Equal(-b.Vx, a.Vx);
        Assert.Equal(-b.Vy, a.Vy);
    });

    // it("forceLink jiggles coincident linked nodes in a reproducible way")
    [Fact]
    public Task ForceLinkJigglesCoincidentLinkedNodesInAReproducibleWay() => JsTestLoop.Sync(() =>
    {
        static ForceNode[] run()
        {
            ForceNode[] nodes = [new() { X = 0, Y = 0 }, new() { X = 0, Y = 0 }];
            D3.ForceSimulation(nodes).Force("link", D3.ForceLink([new ForceLinkDatum(0, 1)])).Stop().Tick(10);
            return nodes;
        }
        ForceNode[] r1 = run(), r2 = run();
        Assert.Equal(r1.Length, r2.Length);
        for (var i = 0; i < r1.Length; ++i)
        {
            // deepStrictEqual on plain objects: same own properties with Object.is-equal values.
            Assert.Equal(r1[i].Index, r2[i].Index);
            Assert.Equal(BitConverter.DoubleToInt64Bits(r1[i].X), BitConverter.DoubleToInt64Bits(r2[i].X));
            Assert.Equal(BitConverter.DoubleToInt64Bits(r1[i].Y), BitConverter.DoubleToInt64Bits(r2[i].Y));
            Assert.Equal(BitConverter.DoubleToInt64Bits(r1[i].Vx), BitConverter.DoubleToInt64Bits(r2[i].Vx));
            Assert.Equal(BitConverter.DoubleToInt64Bits(r1[i].Vy), BitConverter.DoubleToInt64Bits(r2[i].Vy));
            Assert.Equal(r1[i].Fx, r2[i].Fx);
            Assert.Equal(r1[i].Fy, r2[i].Fy);
        }
    });
}
