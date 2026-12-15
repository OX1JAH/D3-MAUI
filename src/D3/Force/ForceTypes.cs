// No JS file: the C# shapes of the objects d3-force works on. In JS, the simulation mutates arbitrary user objects
// (adding index, x, y, vx, vy to nodes and index, source, target to links) and a force is any function
// force(alpha) with an optional force.initialize(nodes, random). Here those shapes are explicit interfaces.
namespace D3Net;

/// <summary>
/// A node of a force simulation: the properties d3-force reads and writes on each node object.
/// <list type="bullet">
/// <item><see cref="Index"/> — the node's zero-based index into the simulation's nodes (assigned by the simulation).</item>
/// <item><see cref="X"/>, <see cref="Y"/> — the node's current position. NaN means "unset" (JS undefined): the
/// simulation then gives the node a phyllotaxis position.</item>
/// <item><see cref="Vx"/>, <see cref="Vy"/> — the node's current velocity. NaN means "unset" (set to 0 on initialization).</item>
/// <item><see cref="Fx"/>, <see cref="Fy"/> — the node's fixed position, or null (JS null/undefined) when the node
/// is free. At the end of each tick a node with a non-null <c>Fx</c> has <c>X</c> reset to <c>Fx</c> and <c>Vx</c>
/// set to zero (likewise for y). Set them back to null to unfix the node.</item>
/// </list>
/// Implement this interface on your own data class, or derive from (or wrap your data in) <see cref="ForceNode"/>.
/// </summary>
public interface IForceNode
{
    /// <summary>The node's zero-based index into the simulation's nodes.</summary>
    int Index { get; set; }

    /// <summary>The node's current x-position (NaN = unset).</summary>
    double X { get; set; }

    /// <summary>The node's current y-position (NaN = unset).</summary>
    double Y { get; set; }

    /// <summary>The node's current x-velocity (NaN = unset).</summary>
    double Vx { get; set; }

    /// <summary>The node's current y-velocity (NaN = unset).</summary>
    double Vy { get; set; }

    /// <summary>The node's fixed x-position, or null if the node is free in x.</summary>
    double? Fx { get; set; }

    /// <summary>The node's fixed y-position, or null if the node is free in y.</summary>
    double? Fy { get; set; }
}

/// <summary>
/// A ready-made <see cref="IForceNode"/> (the JS empty object <c>{}</c>): position and velocity start as NaN
/// (unset), the fixed position as null. Derive from it to attach your own data, e.g.
/// <c>class Person : ForceNode { public string Name = ""; }</c>.
/// </summary>
public class ForceNode : IForceNode
{
    /// <inheritdoc/>
    public int Index { get; set; }

    /// <inheritdoc/>
    public double X { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double Y { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double Vx { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double Vy { get; set; } = double.NaN;

    /// <inheritdoc/>
    public double? Fx { get; set; }

    /// <inheritdoc/>
    public double? Fy { get; set; }
}

/// <summary>
/// A link of a <see cref="ForceLink{TNode, TLink}"/>: the properties d3-force reads and writes on each link object.
/// <see cref="Source"/> and <see cref="Target"/> start as either node objects or node identifiers (as returned by
/// the link force's id accessor, by default the node's index); when the link force is initialized, every endpoint
/// that is not already a node is replaced by the node with that identifier. <see cref="Index"/> is assigned by the
/// link force.
/// </summary>
public interface IForceLink
{
    /// <summary>The zero-based index of the link into the links array (assigned by the link force).</summary>
    int Index { get; set; }

    /// <summary>The link's source node, or its identifier before initialization.</summary>
    object? Source { get; set; }

    /// <summary>The link's target node, or its identifier before initialization.</summary>
    object? Target { get; set; }
}

/// <summary>
/// A ready-made <see cref="IForceLink"/> (the JS object <c>{source, target}</c>). Derive from it to attach your own
/// data (e.g. a weight used by a strength accessor).
/// </summary>
public class ForceLinkDatum : IForceLink
{
    /// <summary>Creates a link with null endpoints.</summary>
    public ForceLinkDatum() { }

    /// <summary>Creates a link between two nodes or node identifiers.</summary>
    public ForceLinkDatum(object? source, object? target)
    {
        Source = source;
        Target = target;
    }

    /// <inheritdoc/>
    public int Index { get; set; }

    /// <inheritdoc/>
    public object? Source { get; set; }

    /// <inheritdoc/>
    public object? Target { get; set; }
}

/// <summary>
/// A force: the C# shape of a JS force function <c>force(alpha)</c> with an optional
/// <c>force.initialize(nodes, random)</c>. Implement it for custom forces, or wrap plain delegates in a
/// <see cref="ForceFunction{TNode}"/>.
/// </summary>
public interface IForce<in TNode>
{
    /// <summary>
    /// Applies this force, optionally observing the specified <paramref name="alpha"/>. Typically, the force is
    /// applied to the array of nodes previously passed to <see cref="Initialize"/>, modifying the nodes' positions or
    /// velocities. (JS: calling the force function.)
    /// </summary>
    void Invoke(double alpha);

    /// <summary>
    /// Supplies the array of <paramref name="nodes"/> and the <paramref name="random"/> source to this force. Called
    /// when the force is bound to a simulation via <see cref="ForceSimulation{TNode}.Force(string, IForce{TNode})"/>
    /// and when the simulation's nodes or random source change. The default implementation does nothing (a JS force
    /// without an initialize method).
    /// </summary>
    void Initialize(IReadOnlyList<TNode> nodes, Func<double> random) { }
}

/// <summary>Adapter turning plain delegates into an <see cref="IForce{TNode}"/> (a JS force function).</summary>
public sealed class ForceFunction<TNode> : IForce<TNode>
{
    private readonly Action<double> force;
    private readonly Action<IReadOnlyList<TNode>, Func<double>>? initialize;

    /// <summary>Wraps <paramref name="force"/> (JS <c>force(alpha)</c>) and the optional <paramref name="initialize"/> (JS <c>force.initialize</c>).</summary>
    public ForceFunction(Action<double> force, Action<IReadOnlyList<TNode>, Func<double>>? initialize = null)
    {
        ArgumentNullException.ThrowIfNull(force);
        this.force = force;
        this.initialize = initialize;
    }

    /// <summary>The wrapped force function.</summary>
    public Action<double> Function => force;

    /// <inheritdoc/>
    public void Invoke(double alpha) => force(alpha);

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random) => initialize?.Invoke(nodes, random);
}

/// <summary>Accessor adapters: JS accessors are called as <c>f(d, i, data)</c> and may ignore trailing arguments.</summary>
internal static class ForceAccessor
{
    public static Func<T, int, IReadOnlyList<T>, double> From<T>(Func<T, double> f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return (d, i, data) => f(d);
    }

    public static Func<T, int, IReadOnlyList<T>, double> From<T>(Func<T, int, double> f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return (d, i, data) => f(d, i);
    }

    public static Func<T, int, IReadOnlyList<T>, TResult> Check<T, TResult>(Func<T, int, IReadOnlyList<T>, TResult> f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return f;
    }

    public static IReadOnlyList<T> AsList<T>(IEnumerable<T>? values) =>
        values == null ? [] : values as IReadOnlyList<T> ?? values.ToList();
}
