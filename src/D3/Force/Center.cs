// Port of d3-force/src/center.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new centering force with the specified x- and y-coordinates. If x and y are not specified (null),
    /// they default to ⟨0,0⟩. For <see cref="ForceNode"/> nodes; usable with any node type deriving from it.
    /// </summary>
    public static ForceCenter<ForceNode> ForceCenter(double? x = null, double? y = null) => new(x, y);

    /// <summary>Creates a new centering force for nodes of type <typeparamref name="TNode"/> (see <see cref="ForceCenter(double?, double?)"/>).</summary>
    public static ForceCenter<TNode> ForceCenter<TNode>(double? x = null, double? y = null) where TNode : class, IForceNode => new(x, y);
}

/// <summary>
/// The centering force translates nodes uniformly so that the mean position of all nodes (the center of mass if all
/// nodes have equal weight) is at the given position ⟨x,y⟩. This force modifies the positions of nodes on each
/// application; it does not modify velocities, as doing so would typically cause the nodes to overshoot and
/// oscillate around the desired center.
/// </summary>
public sealed class ForceCenter<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private IReadOnlyList<TNode>? nodes;
    private double strength = 1;
    private double x;
    private double y;

    internal ForceCenter(double? x, double? y)
    {
        this.x = x ?? 0;
        this.y = y ?? 0;
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        int i,
            n = nodes!.Count;
        TNode node;
        double sx = 0,
            sy = 0;

        for (i = 0; i < n; ++i)
        {
            node = nodes[i]; sx += node.X; sy += node.Y;
        }

        for (sx = (sx / n - x) * strength, sy = (sy / n - y) * strength, i = 0; i < n; ++i)
        {
            node = nodes[i]; node.X -= sx; node.Y -= sy;
        }
    }

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random)
    {
        this.nodes = nodes;
    }

    /// <summary>Initializes the force with the nodes only (JS <c>force.initialize(nodes)</c>).</summary>
    public void Initialize(IReadOnlyList<TNode> nodes) => Initialize(nodes, null!);

    /// <summary>Returns the x-coordinate of the centering position (default 0).</summary>
    public double X() => x;

    /// <summary>Sets the x-coordinate of the centering position and returns this force.</summary>
    public ForceCenter<TNode> X(double value)
    {
        x = value;
        return this;
    }

    /// <summary>Returns the y-coordinate of the centering position (default 0).</summary>
    public double Y() => y;

    /// <summary>Sets the y-coordinate of the centering position and returns this force.</summary>
    public ForceCenter<TNode> Y(double value)
    {
        y = value;
        return this;
    }

    /// <summary>Returns the centering force's strength (default 1).</summary>
    public double Strength() => strength;

    /// <summary>
    /// Sets the centering force's strength and returns this force. A reduced strength of e.g. 0.05 softens the
    /// movements on interactive graphs in which new nodes enter or exit the graph.
    /// </summary>
    public ForceCenter<TNode> Strength(double value)
    {
        strength = value;
        return this;
    }
}
