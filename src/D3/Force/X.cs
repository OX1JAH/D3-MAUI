// Port of d3-force/src/x.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new position force along the x-axis towards the given position x. If x is not specified (null),
    /// it defaults to 0. For <see cref="ForceNode"/> nodes.
    /// </summary>
    public static ForceX<ForceNode> ForceX(double? x = null) => new(ForceConstant.Of<ForceNode>(x ?? 0));

    /// <summary>Creates a new x-positioning force with the specified target accessor <c>(node)</c>.</summary>
    public static ForceX<ForceNode> ForceX(Func<ForceNode, double> x) => new(ForceAccessor.From(x));

    /// <summary>Creates a new x-positioning force with the specified target accessor <c>(node, i)</c>.</summary>
    public static ForceX<ForceNode> ForceX(Func<ForceNode, int, double> x) => new(ForceAccessor.From(x));

    /// <summary>Creates a new x-positioning force with the specified target accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceX<ForceNode> ForceX(Func<ForceNode, int, IReadOnlyList<ForceNode>, double> x) => new(ForceAccessor.Check(x));

    /// <summary>Creates a new x-positioning force for nodes of type <typeparamref name="TNode"/> (null = 0).</summary>
    public static ForceX<TNode> ForceX<TNode>(double? x = null) where TNode : class, IForceNode => new(ForceConstant.Of<TNode>(x ?? 0));

    /// <summary>Creates a new x-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node)</c>.</summary>
    public static ForceX<TNode> ForceX<TNode>(Func<TNode, double> x) where TNode : class, IForceNode => new(ForceAccessor.From(x));

    /// <summary>Creates a new x-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node, i)</c>.</summary>
    public static ForceX<TNode> ForceX<TNode>(Func<TNode, int, double> x) where TNode : class, IForceNode => new(ForceAccessor.From(x));

    /// <summary>Creates a new x-positioning force for nodes of type <typeparamref name="TNode"/> with a target accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceX<TNode> ForceX<TNode>(Func<TNode, int, IReadOnlyList<TNode>, double> x) where TNode : class, IForceNode => new(ForceAccessor.Check(x));
}

/// <summary>
/// The x-positioning force pushes nodes towards a desired position along the given dimension with a configurable
/// strength. The strength of the force is proportional to the one-dimensional distance between the node's position
/// and the target position. While this force can be used to position individual nodes, it is intended primarily for
/// global forces that apply to all (or most) nodes.
/// </summary>
public sealed class ForceX<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private Func<TNode, int, IReadOnlyList<TNode>, double> strength = ForceConstant.Of<TNode>(0.1);
    private IReadOnlyList<TNode>? nodes;
    private double[] strengths = [];
    private double[] xz = [];
    private Func<TNode, int, IReadOnlyList<TNode>, double> x;

    internal ForceX(Func<TNode, int, IReadOnlyList<TNode>, double> x)
    {
        this.x = x;
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        TNode node;
        for (int i = 0, n = nodes!.Count; i < n; ++i)
        {
            node = nodes[i]; node.Vx += (xz[i] - node.X) * strengths[i] * alpha;
        }
    }

    private void initialize()
    {
        if (nodes == null) return;
        int i, n = nodes.Count;
        strengths = new double[n];
        xz = new double[n];
        for (i = 0; i < n; ++i)
        {
            strengths[i] = double.IsNaN(xz[i] = +x(nodes[i], i, nodes)) ? 0 : +strength(nodes[i], i, nodes);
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
    /// determines how much to increment the node's x-velocity: (x - node.x) × strength. For example, a value of
    /// 0.1 indicates that the node should move a tenth of the way from its current x-position to the target
    /// x-position with each application. Values outside the range [0,1] are not recommended.
    /// </summary>
    public ForceX<TNode> Strength(double value) => Strength(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the strength accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> Strength(Func<TNode, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> Strength(Func<TNode, int, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> Strength(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        strength = ForceAccessor.Check(value);
        initialize();
        return this;
    }

    /// <summary>Returns the current x-target accessor (default: the constant 0).</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> X() => x;

    /// <summary>Sets the x-target to a constant, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> X(double value) => X(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the x-target accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> X(Func<TNode, double> value) => X(ForceAccessor.From(value));

    /// <summary>Sets the x-target accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> X(Func<TNode, int, double> value) => X(ForceAccessor.From(value));

    /// <summary>Sets the x-target accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceX<TNode> X(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        x = ForceAccessor.Check(value);
        initialize();
        return this;
    }
}
