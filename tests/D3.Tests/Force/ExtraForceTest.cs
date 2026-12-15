// Extra tests for d3-force: defaults, getters/setters, standalone forces, errors, events, custom forces.
// expected values from node d3@7.9.2 (script: data/gen-misc.mjs)
namespace D3Net.Tests;

public class ExtraForceTest
{
    private static TimerScheduler NewScheduler() => new(new ManualTimerHost());

    private sealed class IdNode : ForceNode
    {
        public object? Id;
    }

    [Fact]
    public void SimulationDefaults()
    {
        var s = D3.ForceSimulation<ForceNode>(null, NewScheduler()).Stop();
        Assert.Equal(0.02276277904418933, s.AlphaDecay());
        Assert.Equal(0.4, s.VelocityDecay());
        Assert.Equal(0.001, s.AlphaMin());
        Assert.Equal(1, s.Alpha());
        Assert.Equal(0, s.AlphaTarget());
        Assert.Empty(s.Nodes());
        Assert.Null(s.Force("x"));
        Assert.Null(s.Find(0, 0));
        s.VelocityDecay(0.3);
        Assert.Equal(0.30000000000000004, s.VelocityDecay());
    }

    [Fact]
    public void DefaultRandomSourceIsTheLcg()
    {
        var r = D3.ForceSimulation<ForceNode>(null, NewScheduler()).Stop().RandomSource();
        Assert.Equal(0.23645552527159452, r());
        Assert.Equal(0.3692706737201661, r());
        Assert.Equal(0.5042420323006809, r());
    }

    [Fact]
    public void SimulationReaches300TicksBeforeAlphaMin()
    {
        var s = D3.ForceSimulation<ForceNode>(null, NewScheduler()).Stop();
        var n = 0;
        while (s.Alpha() >= s.AlphaMin()) { s.Tick(); ++n; }
        Assert.Equal(300, n);
        Assert.Equal(0.0009999999999999966, s.Alpha());
    }

    [Fact]
    public void TimerDispatchesTickThenEnd()
    {
        var host = new ManualTimerHost();
        var scheduler = new TimerScheduler(host);
        var s = D3.ForceSimulation<ForceNode>([new(), new()], scheduler);
        int ticks = 0, ends = 0, ticksAtEnd = -1;
        object? thatTick = null, thatEnd = null;
        s.On("tick", (that, args) => { ++ticks; thatTick = that; Assert.Empty(args); });
        s.On("end", (that, args) => { ++ends; thatEnd = that; ticksAtEnd = ticks; });
        host.Advance(17 * 400);
        Assert.Equal(300, ticks);
        Assert.Equal(1, ends);
        Assert.Equal(300, ticksAtEnd);
        Assert.Same(s, thatTick);
        Assert.Same(s, thatEnd);
        Assert.Equal(0.0009999999999999966, s.Alpha());

        // restart after reheating: 5 more ticks (node: alpha(0.0011) needs 5 ticks to drop below 0.001), then "end" again
        s.Alpha(0.0011).Restart();
        host.Advance(17 * 20);
        Assert.Equal(305, ticks);
        Assert.Equal(2, ends);
        Assert.Equal(305, ticksAtEnd);
    }

    [Fact]
    public void StopPreventsTicks()
    {
        var host = new ManualTimerHost();
        var s = D3.ForceSimulation<ForceNode>(null, new TimerScheduler(host)).Stop();
        var ticks = 0;
        s.On("tick", () => ++ticks);
        host.Advance(1000);
        Assert.Equal(0, ticks);
        Assert.NotNull(s.On("tick"));
        s.On("tick", null);
        Assert.Null(s.On("tick"));
    }

    [Fact]
    public void ManyBodyGettersSetters()
    {
        var m = D3.ForceManyBody();
        Assert.Equal(0.9, m.Theta());
        Assert.Equal(1, m.DistanceMin());
        Assert.Equal(double.PositiveInfinity, m.DistanceMax());
        Assert.Equal(-30, m.Strength()(new ForceNode(), 0, []));
        Assert.Same(m, m.Theta(0.5).DistanceMin(2).DistanceMax(100));
        Assert.Equal(0.5, m.Theta());
        Assert.Equal(2, m.DistanceMin());
        Assert.Equal(100, m.DistanceMax());
    }

    [Fact]
    public void OtherForceDefaults()
    {
        var l = D3.ForceLink();
        Assert.Equal(1, l.Iterations());
        Assert.Equal(30, l.Distance()(new ForceLinkDatum(), 0, []));
        Assert.Empty(l.Links());
        Assert.Equal(7, l.Id()(new ForceNode { Index = 7 }, 0, []));
        var c = D3.ForceCollide();
        Assert.Equal(1, c.Radius()(new ForceNode(), 0, []));
        Assert.Equal(1, c.Strength());
        Assert.Equal(1, c.Iterations());
        var ce = D3.ForceCenter();
        Assert.Equal(0, ce.X());
        Assert.Equal(0, ce.Y());
        Assert.Equal(1, ce.Strength());
        var x = D3.ForceX();
        Assert.Equal(0, x.X()(new ForceNode(), 0, []));
        Assert.Equal(0.1, x.Strength()(new ForceNode(), 0, []));
        var y = D3.ForceY();
        Assert.Equal(0, y.Y()(new ForceNode(), 0, []));
        Assert.Equal(0.1, y.Strength()(new ForceNode(), 0, []));
        var rad = D3.ForceRadial();
        Assert.True(double.IsNaN(rad.Radius()(new ForceNode(), 0, [])));
        Assert.Equal(0, rad.X());
        Assert.Equal(0, rad.Y());
        Assert.Equal(0.1, rad.Strength()(new ForceNode(), 0, []));
    }

    [Fact]
    public void LinkThrowsNodeNotFound()
    {
        var e1 = Assert.Throws<InvalidOperationException>(() =>
            D3.ForceSimulation<ForceNode>([new(), new()], NewScheduler()).Force("link", D3.ForceLink([new ForceLinkDatum(0, 5)])));
        Assert.Equal("node not found: 5", e1.Message);
        var e2 = Assert.Throws<InvalidOperationException>(() =>
            D3.ForceSimulation<IdNode>([new() { Id = "a" }], NewScheduler()).Force("link", D3.ForceLink<IdNode>([new ForceLinkDatum("a", "zz")]).Id(d => d.Id)));
        Assert.Equal("node not found: zz", e2.Message);
    }

    [Fact]
    public void LinkResolvesIdsWhenNodesAreSet()
    {
        IdNode a = new() { Id = 1 }, b = new() { Id = 2.0 };
        var lk = new ForceLinkDatum(1.0, 2); // numeric ids compare as JS numbers (int 1 == double 1.0)
        D3.ForceSimulation<IdNode>([a, b], NewScheduler()).Force("l", D3.ForceLink<IdNode>([lk]).Id(d => d.Id)).Stop();
        Assert.Same(a, lk.Source);
        Assert.Same(b, lk.Target);
        Assert.Equal(0, lk.Index);
    }

    [Fact]
    public void StandaloneForces()
    {
        ForceNode[] nodes = [new() { Index = 0, X = 1, Y = 2, Vx = 0, Vy = 0 }, new() { Index = 1, X = 5, Y = -3, Vx = 1, Vy = 0 }];
        var fx = D3.ForceX(10); fx.Initialize(nodes); fx.Invoke(0.5);
        Assert.Equal([0.45, 0, 1.25, 0], nodes.SelectMany(d => new[] { d.Vx, d.Vy }));
        var fr = D3.ForceRadial(3, 1, 1); fr.Initialize(nodes); fr.Invoke(0.5);
        Assert.Equal([0.4500001, 0.099999999999925, 1.1560660171779822, 0.09393398282201788], nodes.SelectMany(d => new[] { d.Vx, d.Vy }));
        var fc = D3.ForceCenter(1, 1); fc.Initialize(nodes); fc.Invoke(double.NaN);
        Assert.Equal([-1, 3.5, 3, -1.5], nodes.SelectMany(d => new[] { d.X, d.Y }));
    }

    [Fact]
    public void CustomForceFunctionAndTickIterations()
    {
        var s = D3.ForceSimulation<ForceNode>([new(), new(), new()], NewScheduler()).Stop();
        var calls = new List<double>();
        s.Force("custom", a => calls.Add(a));
        s.Tick(2.5);
        Assert.Equal([0.9772372209558107, 0.9549925860214359, 0.933254300796991], calls);
        s.Tick(double.NaN); s.Tick(0); s.Tick(-1);
        Assert.Equal(3, calls.Count);
        Assert.IsType<ForceFunction<ForceNode>>(s.Force("custom"));
    }

    [Fact]
    public void ForceReplacementKeepsMapOrder()
    {
        var order = new System.Text.StringBuilder();
        var s = D3.ForceSimulation<ForceNode>(null, NewScheduler()).Stop();
        s.Force("a", _ => order.Append('a')).Force("b", _ => order.Append('b')).Force("a", _ => order.Append('A'))
            .Force("c", _ => order.Append('c')).Force("b", null).Force("b", _ => order.Append('B'));
        s.Tick();
        Assert.Equal("AcB", order.ToString());
    }

    [Fact]
    public void CustomForceInitializeReceivesNodesAndRandom()
    {
        var s = D3.ForceSimulation<ForceNode>([new()], NewScheduler()).Stop();
        IReadOnlyList<ForceNode>? seen = null;
        Func<double>? rnd = null;
        var inits = 0;
        s.Force("f", new ForceFunction<ForceNode>(_ => { }, (n, r) => { seen = n; rnd = r; ++inits; }));
        Assert.Same(s.Nodes(), seen);
        Assert.Same(s.RandomSource(), rnd);
        Func<double> mine = () => 0.5;
        s.RandomSource(mine);
        Assert.Same(mine, rnd);
        var list = new List<ForceNode> { new(), new() };
        s.Nodes(list);
        Assert.Same(list, seen);
        Assert.Same(list, s.Nodes());
        Assert.Equal(3, inits);
    }

    [Fact]
    public void FixedNaNPosition()
    {
        var n = new ForceNode { Fx = double.NaN, Y = 3 };
        D3.ForceSimulation<ForceNode>([n], NewScheduler()).Stop().Tick();
        Assert.True(double.IsNaN(n.X));
        Assert.Equal(0, n.Vx);
        Assert.Equal(0, n.Y);
    }

    [Fact]
    public void ForceNodeForcesWorkWithDerivedNodeTypes()
    {
        // IForce<in TNode> is contravariant: a ForceManyBody<ForceNode> is an IForce<IdNode>.
        IdNode[] typed = [new(), new(), new()];
        ForceNode[] plain = [new(), new(), new()];
        D3.ForceSimulation(typed, NewScheduler()).Stop().Force("charge", D3.ForceManyBody()).Force("center", D3.ForceCenter(5, 5)).Tick(20);
        D3.ForceSimulation(plain, NewScheduler()).Stop().Force("charge", D3.ForceManyBody()).Force("center", D3.ForceCenter(5, 5)).Tick(20);
        for (var i = 0; i < 3; ++i)
        {
            Assert.Equal(plain[i].X, typed[i].X);
            Assert.Equal(plain[i].Vy, typed[i].Vy);
        }
    }
}
