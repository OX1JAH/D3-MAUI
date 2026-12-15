// Port of d3-force/test/simulation-test.js
using System.Reflection;
using static D3Net.Tests.ForceAsserts;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public class ForceSimulationTest
{
    // it("forceSimulation() returns a simulation")
    [Fact]
    public Task ForceSimulationReturnsASimulation() => JsTestLoop.Sync(() =>
    {
        var f = D3.ForceSimulation().Stop();
        // JS: Object.keys(f).sort() — the simulation's own methods; C#: its public declared methods (PascalCase).
        var keys = f.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name).Distinct().Order(StringComparer.Ordinal).ToArray();
        Assert.Equal(["Alpha", "AlphaDecay", "AlphaMin", "AlphaTarget", "Find", "Force", "Nodes", "On", "RandomSource", "Restart", "Stop", "Tick", "VelocityDecay"], keys);
    });

    // it("simulation.nodes(nodes) initializes a simulation with indices & phyllotaxis positions, 0 speed")
    [Fact]
    public Task SimulationNodesInitializesASimulationWithIndicesAndPhyllotaxisPositions0Speed() => JsTestLoop.Sync(() =>
    {
        var f = D3.ForceSimulation().Stop();
        ForceNode a = new(), b = new(), c = new();
        f.Nodes([a, b, c]);
        AssertNodeEqual(a, new(Index: 0, X: 7.0710678118654755, Y: 0, Vy: 0, Vx: 0));
        AssertNodeEqual(b, new(Index: 1, X: -9.03088751750192, Y: 8.27303273571596, Vy: 0, Vx: 0));
        AssertNodeEqual(c, new(Index: 2, X: 1.3823220809823638, Y: -15.750847141167634, Vy: 0, Vx: 0));
    });
}
