// Port of d3-force/src/y.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new position force along the y-axis towards the given position y. If y is not specified (null),
    /// it defaults to 0. For <see cref="ForceNode"/> nodes.
    /// </summary>
    public static ForceY<ForceNode> ForceY(double? y = null) => new(ForceConstant.Of<ForceNode>(y ?? 0));

    /// <summary>Creates a new y-positioning force with the specified target accessor <c>(node)</c>.</summary>
    public static ForceY<ForceNode> ForceY(Func<ForceNode, double> y) => new(ForceAccessor.From(y));

    /// <summary>Creates a new y-positioning force with the specified target accessor <c>(node, i)</c>.</summary>
    public static ForceY<ForceNode> ForceY(Func<ForceNode, int, double> y) => new(ForceAccessor.From(y));

    /// <summary>Creates a new y-positioning force with the specified target accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceY<ForceNode> ForceY(Func<ForceNode, int, IReadOnlyList<ForceNode>, double> y) => new(ForceAccessor.Check(y));

    /// <summary>Creates a new y-positioning force for nodes of type <typeparamref name="TNode"/> (null = 0).</summary>
    public static ForceY<TNode> ForceY<TNode>(double? y = null) where TNode : class, IForceNode => new(ForceConstant.Of<TNode>(y ?? 0));

    /// <summary>Creates a new y-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node)</c>.</summary>
    public static ForceY<TNode> ForceY<TNode>(Func<TNode, double> y) where TNode : class, IForceNode => new(ForceAccessor.From(y));

    /// <summary>Creates a new y-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node, i)</c>.</summary>
    public static ForceY<TNode> ForceY<TNode>(Func<TNode, int, double> y) where TNode : class, IForceNode => new(ForceAccessor.From(y));

    /// <summary>Creates a new y-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceY<TNode> ForceY<TNode>(Func<TNode, int, IReadOnlyList<TNode>, double> y) where TNode : class, IForceNode => new(ForceAccessor.Check(y));
}

/// <summary>
/// The y-positioning force pushes nodes towards a desired position along the given dimension with a configurable
/// strength. The strength of the force is proportional to the one-dimensional distance between the node's position
/// and the target position. While this force can be used to position individual nodes, it is intended primarily for
/// global forces that apply to all (or most) nodes.
/// </summary>
public sealed class ForceY<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private Func<TNode, int, IReadOnlyList<TNode>, double> strength = ForceConstant.Of<TNode>(0.1);
    private IReadOnlyList<TNode>? nodes;
    private double[] strengths = [];
    private double[] yz = [];
    private Func<TNode, int, IReadOnlyList<TNode>, double> y;

    internal ForceY(Func<TNode, int, IReadOnlyList<TNode>, double> y)
    {
        this.y = y;
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        TNode node;
        for (int i = 0, n = nodes!.Count; i < n; ++i)
        {
            node = nodes[i]; node.Vy += (yz[i] - node.Y) * strengths[i] * alpha;
        }
    }

    private void initialize()
    {
        if (nodes == null) return;
        int i, n = nodes.Count;
        strengths = new double[n];
        yz = new double[n];
        for (i = 0; i < n; ++i)
        {
            strengths[i] = double.IsNaN(yz[i] = +y(nodes[i], i, nodes)) ? 0 : +strength(nodes[i], i, nodes);
        }
    }

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random)
    {
        this.nodes = nodes;
        initialize();
    }

    /// <summary>Initializes the force with the nodes only (JS <c>force.initialize(nodes)</c>).</summary>
    public void Initialize(IReadOnlyList<TNode> nodes) => Initialize(nodes, null!);

    /// <summary>Returns the current strength accessor (default: the constant 0.1).</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> Strength() => strength;

    /// <summary>
    /// Sets the strength to a constant, re-evaluates it for each node, and returns this force. The strength
    /// determines how much to increment the node's y-velocity: (y - node.y) × strength. For example, a value of
    /// 0.1 indicates that the node should move a tenth of the way from its current y-position to the target
    /// y-position with each application. Values outside the range [0,1] are not recommended.
    /// </summary>
    public ForceY<TNode> Strength(double value) => Strength(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the strength accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Strength(Func<TNode, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Strength(Func<TNode, int, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Strength(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        strength = ForceAccessor.Check(value);
        initialize();
        return this;
    }

    /// <summary>Returns the current y-target accessor (default: the constant 0).</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> Y() => y;

    /// <summary>Sets the y-target to a constant, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Y(double value) => Y(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the y-target accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Y(Func<TNode, double> value) => Y(ForceAccessor.From(value));

    /// <summary>Sets the y-target accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Y(Func<TNode, int, double> value) => Y(ForceAccessor.From(value));

    /// <summary>Sets the y-target accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceY<TNode> Y(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        y = ForceAccessor.Check(value);
        initialize();
        return this;
    }
}
