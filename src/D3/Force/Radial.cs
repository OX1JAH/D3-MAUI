// Port of d3-force/src/radial.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new position force towards a circle of the specified <paramref name="radius"/> centered at ⟨x,y⟩.
    /// If x and y are not specified (null), they default to ⟨0,0⟩. An omitted (null) radius is JS
    /// <c>+undefined</c>, i.e. NaN, which disables the force for every node.
    /// </summary>
    public static ForceRadial<ForceNode> ForceRadial(double? radius = null, double? x = null, double? y = null) =>
        new(ForceConstant.Of<ForceNode>(radius ?? double.NaN), x, y);

    /// <summary>Creates a new radial force with the specified radius accessor <c>(node)</c>.</summary>
    public static ForceRadial<ForceNode> ForceRadial(Func<ForceNode, double> radius, double? x = null, double? y = null) =>
        new(ForceAccessor.From(radius), x, y);

    /// <summary>Creates a new radial force with the specified radius accessor <c>(node, i)</c>.</summary>
    public static ForceRadial<ForceNode> ForceRadial(Func<ForceNode, int, double> radius, double? x = null, double? y = null) =>
        new(ForceAccessor.From(radius), x, y);

    /// <summary>Creates a new radial force with the specified radius accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceRadial<ForceNode> ForceRadial(Func<ForceNode, int, IReadOnlyList<ForceNode>, double> radius, double? x = null, double? y = null) =>
        new(ForceAccessor.Check(radius), x, y);

    /// <summary>Creates a new radial force for nodes of type <typeparamref name="TNode"/> (null radius = NaN).</summary>
    public static ForceRadial<TNode> ForceRadial<TNode>(double? radius = null, double? x = null, double? y = null) where TNode : class, IForceNode =>
        new(ForceConstant.Of<TNode>(radius ?? double.NaN), x, y);

    /// <summary>Creates a new radial force for nodes of type <typeparamref name="TNode"/> with a radius accessor <c>(node)</c>.</summary>
    public static ForceRadial<TNode> ForceRadial<TNode>(Func<TNode, double> radius, double? x = null, double? y = null) where TNode : class, IForceNode =>
        new(ForceAccessor.From(radius), x, y);

    /// <summary>Creates a new radial force for nodes of type <typeparamref name="TNode"/> with a radius accessor <c>(node, i)</c>.</summary>
    public static ForceRadial<TNode> ForceRadial<TNode>(Func<TNode, int, double> radius, double? x = null, double? y = null) where TNode : class, IForceNode =>
        new(ForceAccessor.From(radius), x, y);

    /// <summary>Creates a new radial force for nodes of type <typeparamref name="TNode"/> with a radius accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceRadial<TNode> ForceRadial<TNode>(Func<TNode, int, IReadOnlyList<TNode>, double> radius, double? x = null, double? y = null) where TNode : class, IForceNode =>
        new(ForceAccessor.Check(radius), x, y);
}

/// <summary>
/// The radial positioning force pushes nodes towards the closest point on a given circle. The circle is of the
/// specified radius centered at ⟨x,y⟩. The strength of the force is proportional to the one-dimensional distance
/// between the node's position and the target position. While this force can be used to position individual nodes,
/// it is intended primarily for global forces that apply to all (or most) nodes.
/// </summary>
public sealed class ForceRadial<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private IReadOnlyList<TNode>? nodes;
    private Func<TNode, int, IReadOnlyList<TNode>, double> strength = ForceConstant.Of<TNode>(0.1);
    private double[] strengths = [];
    private double[] radiuses = [];
    private Func<TNode, int, IReadOnlyList<TNode>, double> radius;
    private double x;
    private double y;

    internal ForceRadial(Func<TNode, int, IReadOnlyList<TNode>, double> radius, double? x, double? y)
    {
        this.radius = radius;
        this.x = x ?? 0;
        this.y = y ?? 0;
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        for (int i = 0, n = nodes!.Count; i < n; ++i)
        {
            var node = nodes[i];
            double dx = node.X - x, dy, r, k;
            if (dx == 0 || double.IsNaN(dx)) dx = 1e-6;
            dy = node.Y - y;
            if (dy == 0 || double.IsNaN(dy)) dy = 1e-6;
            r = Math.Sqrt(dx * dx + dy * dy);
            k = (radiuses[i] - r) * strengths[i] * alpha / r;
            node.Vx += dx * k;
            node.Vy += dy * k;
        }
    }

    private void initialize()
    {
        if (nodes == null) return;
        int i, n = nodes.Count;
        strengths = new double[n];
        radiuses = new double[n];
        for (i = 0; i < n; ++i)
        {
            radiuses[i] = +radius(nodes[i], i, nodes);
            strengths[i] = double.IsNaN(radiuses[i]) ? 0 : +strength(nodes[i], i, nodes);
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
    /// determines how much to increment the node's x- and y-velocity.
    /// </summary>
    public ForceRadial<TNode> Strength(double value) => Strength(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the strength accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Strength(Func<TNode, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Strength(Func<TNode, int, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Strength(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        strength = ForceAccessor.Check(value);
        initialize();
        return this;
    }

    /// <summary>Returns the current radius accessor.</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> Radius() => radius;

    /// <summary>Sets the circle radius to a constant, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Radius(double value) => Radius(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the radius accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Radius(Func<TNode, double> value) => Radius(ForceAccessor.From(value));

    /// <summary>Sets the radius accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Radius(Func<TNode, int, double> value) => Radius(ForceAccessor.From(value));

    /// <summary>Sets the radius accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceRadial<TNode> Radius(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        radius = ForceAccessor.Check(value);
        initialize();
        return this;
    }

    /// <summary>Returns the x-coordinate of the circle center (default 0).</summary>
    public double X() => x;

    /// <summary>Sets the x-coordinate of the circle center and returns this force.</summary>
    public ForceRadial<TNode> X(double value)
    {
        x = value;
        return this;
    }

    /// <summary>Returns the y-coordinate of the circle center (default 0).</summary>
    public double Y() => y;

    /// <summary>Sets the y-coordinate of the circle center and returns this force.</summary>
    public ForceRadial<TNode> Y(double value)
    {
        y = value;
        return this;
    }
}
