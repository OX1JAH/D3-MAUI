// Port of d3-force/src/simulation.js
using System.Runtime.CompilerServices;

namespace D3Net;

internal static class ForceSimulationJs
{
    // export function x(d) { return d.x; }  /  export function y(d) { return d.y; }
    public static double X(IForceNode d) => d.X;

    public static double Y(IForceNode d) => d.Y;

    public const double initialRadius = 10;

    public static readonly double initialAngle = Math.PI * (3 - Math.Sqrt(5));
}

public static partial class D3
{
    /// <summary>
    /// Creates a new simulation with no nodes and no forces, using <see cref="ForceNode"/> nodes. The simulator
    /// starts automatically (on <see cref="TimerScheduler.Default"/>); use <see cref="ForceSimulation{TNode}.Stop"/>
    /// to stop it and run it manually with <see cref="ForceSimulation{TNode}.Tick"/>.
    /// </summary>
    public static ForceSimulation<ForceNode> ForceSimulation() => new(null, TimerScheduler.Default);

    /// <summary>
    /// Creates a new simulation with the specified array of <paramref name="nodes"/> and no forces. If nodes is
    /// null, it defaults to the empty array. The simulator starts automatically; use
    /// <see cref="ForceSimulation{TNode}.Stop"/> to stop it and <see cref="ForceSimulation{TNode}.Tick"/> to run it
    /// manually. The nodes are mutated in place (index, position and velocity are assigned).
    /// </summary>
    public static ForceSimulation<TNode> ForceSimulation<TNode>(IEnumerable<TNode>? nodes) where TNode : class, IForceNode =>
        new(nodes, TimerScheduler.Default);

    /// <summary>
    /// Like <see cref="ForceSimulation{TNode}(IEnumerable{TNode})"/>, but the simulation's internal timer runs on the
    /// given <paramref name="scheduler"/> instead of the global <see cref="TimerScheduler.Default"/> (C# addition, e.g.
    /// for a <see cref="ManualTimerHost"/>-driven scheduler).
    /// </summary>
    public static ForceSimulation<TNode> ForceSimulation<TNode>(IEnumerable<TNode>? nodes, TimerScheduler scheduler) where TNode : class, IForceNode =>
        new(nodes, scheduler);
}

/// <summary>
/// A force simulation implements a velocity Verlet numerical integrator for simulating physical forces on particles
/// (nodes). The simulation assumes a constant unit time step Δt = 1 for each step, and a constant unit mass m = 1 for
/// all particles. As a result, a force F acting on a particle is equivalent to a constant acceleration a over the
/// time interval Δt, and can be simulated simply by adding to the particle's velocity, which is then added to the
/// particle's position. Created by <see cref="D3.ForceSimulation{TNode}(IEnumerable{TNode})"/>.
/// Events ("tick", "end") are dispatched with the simulation as the <c>that</c> (JS <c>this</c>) argument.
/// </summary>
public sealed class ForceSimulation<TNode> where TNode : class, IForceNode
{
    private double alpha = 1,
        alphaMin = 0.001,
        alphaDecay = 1 - Js.Pow(0.001, 1.0 / 300),
        alphaTarget = 0,
        velocityDecay = 0.6;
    private readonly JsMap<string, IForce<TNode>> forces = new();
    private readonly Timer stepper;
    private readonly Dispatch @event = D3.Dispatch("tick", "end");
    private Func<double> random = ForceLcg.Create();
    private IReadOnlyList<TNode> nodes;

    internal ForceSimulation(IEnumerable<TNode>? nodes, TimerScheduler scheduler)
    {
        ArgumentNullException.ThrowIfNull(scheduler);
        stepper = scheduler.Timer(step);
        this.nodes = ForceAccessor.AsList(nodes);
        initializeNodes();
    }

    private void step(double elapsed)
    {
        Tick();
        @event.Call("tick", this);
        if (alpha < alphaMin)
        {
            stepper.Stop();
            @event.Call("end", this);
        }
    }

    /// <summary>
    /// Manually steps the simulation by the specified number of <paramref name="iterations"/> (default 1), and
    /// returns the simulation. For each iteration, it increments the current alpha by (alphaTarget - alpha) ×
    /// alphaDecay; then invokes each registered force, passing the new alpha; then decrements each node's velocity
    /// by velocity × velocityDecay; lastly increments each node's position by velocity. This method does not
    /// dispatch events; events are only dispatched by the internal timer when the simulation is started
    /// automatically upon creation or by calling <see cref="Restart"/>.
    /// </summary>
    public ForceSimulation<TNode> Tick(double iterations = 1)
    {
        int i, n = nodes.Count;
        TNode node;

        for (var k = 0; k < iterations; ++k)
        {
            alpha += (alphaTarget - alpha) * alphaDecay;

            foreach (var force in forces.Values())
            {
                force.Invoke(alpha);
            }

            for (i = 0; i < n; ++i)
            {
                node = nodes[i];
                if (node.Fx == null) node.X += node.Vx *= velocityDecay;
                else { node.X = node.Fx.Value; node.Vx = 0; }
                if (node.Fy == null) node.Y += node.Vy *= velocityDecay;
                else { node.Y = node.Fy.Value; node.Vy = 0; }
            }
        }

        return this;
    }

    private void initializeNodes()
    {
        for (int i = 0, n = nodes.Count; i < n; ++i)
        {
            var node = nodes[i];
            node.Index = i;
            if (node.Fx != null) node.X = node.Fx.Value;
            if (node.Fy != null) node.Y = node.Fy.Value;
            if (double.IsNaN(node.X) || double.IsNaN(node.Y))
            {
                double radius = ForceSimulationJs.initialRadius * Math.Sqrt(0.5 + i), angle = i * ForceSimulationJs.initialAngle;
                node.X = radius * Js.Cos(angle);
                node.Y = radius * Js.Sin(angle);
            }
            if (double.IsNaN(node.Vx) || double.IsNaN(node.Vy))
            {
                node.Vx = node.Vy = 0;
            }
        }
    }

    private IForce<TNode> initializeForce(IForce<TNode> force)
    {
        force.Initialize(nodes, random);
        return force;
    }

    /// <summary>
    /// Restarts the simulation's internal timer and returns the simulation. In conjunction with
    /// <see cref="AlphaTarget(double)"/> or <see cref="Alpha(double)"/>, this method can be used to "reheat" the
    /// simulation during interaction, such as when dragging a node, or to resume the simulation after temporarily
    /// pausing it with <see cref="Stop"/>.
    /// </summary>
    public ForceSimulation<TNode> Restart()
    {
        stepper.Restart(step);
        return this;
    }

    /// <summary>
    /// Stops the simulation's internal timer, if it is running, and returns the simulation. If the timer is already
    /// stopped, this method does nothing. This method is useful for running the simulation manually; see
    /// <see cref="Tick"/>.
    /// </summary>
    public ForceSimulation<TNode> Stop()
    {
        stepper.Stop();
        return this;
    }

    /// <summary>Returns the simulation's array of nodes as specified to the constructor or setter.</summary>
    public IReadOnlyList<TNode> Nodes() => nodes;

    /// <summary>
    /// Sets the simulation's nodes to the specified array of objects, initializing their positions and velocities
    /// if necessary, and then re-initializes any bound forces; returns the simulation. (A list that is already an
    /// <see cref="IReadOnlyList{T}"/> is kept by reference, as JS keeps the array.)
    /// </summary>
    public ForceSimulation<TNode> Nodes(IEnumerable<TNode> nodes)
    {
        this.nodes = ForceAccessor.AsList(nodes);
        initializeNodes();
        foreach (var force in forces.Values()) initializeForce(force);
        return this;
    }

    /// <summary>Returns the current alpha value (default 1).</summary>
    public double Alpha() => alpha;

    /// <summary>Sets the current alpha to the specified number in the range [0,1] and returns this simulation.</summary>
    public ForceSimulation<TNode> Alpha(double value)
    {
        alpha = value;
        return this;
    }

    /// <summary>Returns the current minimum alpha value (default 0.001).</summary>
    public double AlphaMin() => alphaMin;

    /// <summary>
    /// Sets the minimum alpha to the specified number in the range [0,1] and returns this simulation. The
    /// simulation's internal timer stops when the current alpha is less than the minimum alpha.
    /// </summary>
    public ForceSimulation<TNode> AlphaMin(double value)
    {
        alphaMin = value;
        return this;
    }

    /// <summary>Returns the current alpha decay rate (default 1 - pow(0.001, 1 / 300) ≈ 0.0228).</summary>
    public double AlphaDecay() => +alphaDecay;

    /// <summary>
    /// Sets the alpha decay rate to the specified number in the range [0,1] and returns this simulation. The alpha
    /// decay rate determines how quickly the current alpha interpolates towards the desired target alpha.
    /// </summary>
    public ForceSimulation<TNode> AlphaDecay(double value)
    {
        alphaDecay = value;
        return this;
    }

    /// <summary>Returns the current target alpha value (default 0).</summary>
    public double AlphaTarget() => alphaTarget;

    /// <summary>Sets the current target alpha to the specified number in the range [0,1] and returns this simulation.</summary>
    public ForceSimulation<TNode> AlphaTarget(double value)
    {
        alphaTarget = value;
        return this;
    }

    /// <summary>Returns the current velocity decay factor (default 0.4).</summary>
    public double VelocityDecay() => 1 - velocityDecay;

    /// <summary>
    /// Sets the velocity decay factor to the specified number in the range [0,1] and returns this simulation. At
    /// each tick, after forces are applied, each node's velocity is multiplied by 1 - decay.
    /// </summary>
    public ForceSimulation<TNode> VelocityDecay(double value)
    {
        velocityDecay = 1 - value;
        return this;
    }

    /// <summary>Returns this simulation's current random source (by default a fixed-seed linear congruential generator).</summary>
    public Func<double> RandomSource() => random;

    /// <summary>
    /// Sets the function used to generate random numbers (returning a number in [0, 1)) and re-initializes the
    /// bound forces; returns this simulation.
    /// </summary>
    public ForceSimulation<TNode> RandomSource(Func<double> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        random = value;
        foreach (var force in forces.Values()) initializeForce(force);
        return this;
    }

    /// <summary>Returns the force with the specified name, or null if there is no such force.</summary>
    public IForce<TNode>? Force(string name) => forces.Get(name);

    /// <summary>Returns the force with the specified name as <typeparamref name="TForce"/>, or null if there is no such force (or it has another type).</summary>
    public TForce? Force<TForce>(string name) where TForce : class => forces.Get(name) as TForce;

    /// <summary>
    /// Assigns the force for the specified name and returns this simulation; the force is initialized with the
    /// simulation's nodes and random source. If <paramref name="force"/> is null, removes the force with the
    /// specified name.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ForceSimulation<TNode> Force(string name, IForce<TNode>? force)
    {
        if (force == null) forces.Delete(name);
        else forces.Set(name, initializeForce(force));
        return this;
    }

    /// <summary>Assigns a plain force function (no initialize method; JS <c>simulation.force(name, alpha =&gt; …)</c>).</summary>
    public ForceSimulation<TNode> Force(string name, Action<double> force) =>
        Force(name, new ForceFunction<TNode>(force));

    /// <summary>
    /// Returns the node closest to the position ⟨x,y⟩ with the given search <paramref name="radius"/>. If radius is
    /// not specified (null), it defaults to infinity. If there is no node within the search area, returns null.
    /// </summary>
    public TNode? Find(double x, double y, double? radius = null)
    {
        int i = 0, n = nodes.Count;
        double dx, dy, d2, r;
        TNode node;
        TNode? closest = null;

        if (radius == null) r = double.PositiveInfinity;
        else r = radius.Value * radius.Value;

        for (i = 0; i < n; ++i)
        {
            node = nodes[i];
            dx = x - node.X;
            dy = y - node.Y;
            d2 = dx * dx + dy * dy;
            if (d2 < r) { closest = node; r = d2; }
        }

        return closest;
    }

    /// <summary>
    /// Returns the currently-assigned listener for the specified event typenames (e.g. "tick", "end.foo"), if any.
    /// </summary>
    public DispatchCallback? On(string typenames) => @event.On(typenames);

    /// <summary>
    /// Sets the event listener for the specified typenames and returns this simulation; null removes it. Listeners
    /// are invoked with the simulation as <c>that</c> and no arguments. "tick" is dispatched after each tick of the
    /// internal timer; "end" when the timer stops because alpha &lt; alphaMin.
    /// </summary>
    [OverloadResolutionPriority(1)]
    public ForceSimulation<TNode> On(string typenames, DispatchCallback? listener)
    {
        @event.On(typenames, listener);
        return this;
    }

    /// <summary>Sets a parameterless event listener (see <see cref="On(string, DispatchCallback)"/>).</summary>
    public ForceSimulation<TNode> On(string typenames, Action listener)
    {
        @event.On(typenames, listener);
        return this;
    }
}
