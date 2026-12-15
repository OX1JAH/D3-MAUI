// Port of d3-force/src/manyBody.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new many-body force with the default parameters (strength −30, theta 0.9, distanceMin 1,
    /// distanceMax ∞), for <see cref="ForceNode"/> nodes.
    /// </summary>
    public static ForceManyBody<ForceNode> ForceManyBody() => new();

    /// <summary>Creates a new many-body force for nodes of type <typeparamref name="TNode"/>.</summary>
    public static ForceManyBody<TNode> ForceManyBody<TNode>() where TNode : class, IForceNode => new();
}

/// <summary>
/// The many-body (or n-body) force applies mutually amongst all nodes. It can be used to simulate gravity
/// (attraction) if the strength is positive, or electrostatic charge (repulsion) if the strength is negative. This
/// implementation uses quadtrees and the Barnes–Hut approximation to greatly improve performance; the accuracy can
/// be customized using the theta parameter.
/// </summary>
public sealed class ForceManyBody<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private IReadOnlyList<TNode>? nodes;
    private TNode node = null!;
    private Func<double> random = null!;
    private double alpha;
    private Func<TNode, int, IReadOnlyList<TNode>, double> strength = ForceConstant.Of<TNode>(-30);
    private double[] strengths = [];
    private double distanceMin2 = 1,
        distanceMax2 = double.PositiveInfinity,
        theta2 = 0.81;

    private readonly Action<QuadtreeNode<TNode>, double, double, double, double> accumulateCallback;
    private readonly Func<QuadtreeNode<TNode>, double, double, double, double, bool> applyCallback;

    internal ForceManyBody()
    {
        accumulateCallback = accumulate;
        applyCallback = apply;
    }

    /// <inheritdoc/>
    public void Invoke(double _)
    {
        int i, n = nodes!.Count;
        var tree = D3.Quadtree(nodes, ForceSimulationJs.X, ForceSimulationJs.Y).VisitAfter(accumulateCallback);
        for (alpha = _, i = 0; i < n; ++i) { node = nodes[i]; tree.Visit(applyCallback); }
    }

    private void initialize()
    {
        if (nodes == null) return;
        int i, n = nodes.Count;
        TNode node;
        strengths = new double[n];
        for (i = 0; i < n; ++i) { node = nodes[i]; strengths[node.Index] = +strength(node, i, nodes); }
    }

    private void accumulate(QuadtreeNode<TNode> quad, double x0, double y0, double x1, double y1)
    {
        double strength = 0, c, weight = 0, x, y;
        QuadtreeNode<TNode>? q;
        int i;

        // For internal nodes, accumulate forces from child quadrants.
        if (quad.Length != 0)
        {
            for (x = y = i = 0; i < 4; ++i)
            {
                if ((q = quad[i]) != null && (c = Math.Abs(q.Value)) != 0 && !double.IsNaN(c))
                {
                    strength += q.Value; weight += c; x += c * q.X; y += c * q.Y;
                }
            }
            quad.X = x / weight;
            quad.Y = y / weight;
        }

        // For leaf nodes, accumulate forces from coincident quadrants.
        else
        {
            q = quad;
            q.X = q.Data.X;
            q.Y = q.Data.Y;
            do strength += strengths[q.Data.Index];
            while ((q = q.Next) != null);
        }

        quad.Value = strength;
    }

    private bool apply(QuadtreeNode<TNode> quad, double x1, double _, double x2, double __)
    {
        if (quad.Value == 0 || double.IsNaN(quad.Value)) return true;

        double x = quad.X - node.X,
            y = quad.Y - node.Y,
            w = x2 - x1,
            l = x * x + y * y;

        // Apply the Barnes-Hut approximation if possible.
        // Limit forces for very close nodes; randomize direction if coincident.
        if (w * w / theta2 < l)
        {
            if (l < distanceMax2)
            {
                if (x == 0) { x = ForceJiggle.Jiggle(random); l += x * x; }
                if (y == 0) { y = ForceJiggle.Jiggle(random); l += y * y; }
                if (l < distanceMin2) l = Math.Sqrt(distanceMin2 * l);
                node.Vx += x * quad.Value * alpha / l;
                node.Vy += y * quad.Value * alpha / l;
            }
            return true;
        }

        // Otherwise, process points directly.
        else if (quad.Length != 0 || l >= distanceMax2) return false;

        // Limit forces for very close nodes; randomize direction if coincident.
        if (!ReferenceEquals(quad.Data, node) || quad.Next != null)
        {
            if (x == 0) { x = ForceJiggle.Jiggle(random); l += x * x; }
            if (y == 0) { y = ForceJiggle.Jiggle(random); l += y * y; }
            if (l < distanceMin2) l = Math.Sqrt(distanceMin2 * l);
        }

        QuadtreeNode<TNode>? q = quad;
        do if (!ReferenceEquals(q.Data, node))
        {
            w = strengths[q.Data.Index] * alpha / l;
            node.Vx += x * w;
            node.Vy += y * w;
        } while ((q = q.Next) != null);
        return false;
    }

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random)
    {
        this.nodes = nodes;
        this.random = random;
        initialize();
    }

    /// <summary>Returns the current strength accessor (default: the constant −30).</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> Strength() => strength;

    /// <summary>
    /// Sets the strength to a constant, re-evaluates it for each node, and returns this force. A positive value
    /// causes nodes to attract each other, similar to gravity, while a negative value causes nodes to repel each
    /// other, similar to electrostatic charge.
    /// </summary>
    public ForceManyBody<TNode> Strength(double value) => Strength(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the strength accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceManyBody<TNode> Strength(Func<TNode, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceManyBody<TNode> Strength(Func<TNode, int, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(node, i, nodes)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceManyBody<TNode> Strength(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        strength = ForceAccessor.Check(value);
        initialize();
        return this;
    }

    /// <summary>Returns the current minimum distance over which this force is considered (default 1).</summary>
    public double DistanceMin() => Math.Sqrt(distanceMin2);

    /// <summary>
    /// Sets the minimum distance between nodes over which this force is considered and returns this force. A
    /// minimum distance establishes an upper bound on the strength of the force between two nearby nodes, avoiding
    /// instability.
    /// </summary>
    public ForceManyBody<TNode> DistanceMin(double value)
    {
        distanceMin2 = value * value;
        return this;
    }

    /// <summary>Returns the current maximum distance over which this force is considered (default infinity).</summary>
    public double DistanceMax() => Math.Sqrt(distanceMax2);

    /// <summary>
    /// Sets the maximum distance between nodes over which this force is considered and returns this force.
    /// Specifying a finite maximum distance improves performance and produces a more localized layout.
    /// </summary>
    public ForceManyBody<TNode> DistanceMax(double value)
    {
        distanceMax2 = value * value;
        return this;
    }

    /// <summary>Returns the current value of the Barnes–Hut approximation criterion (default 0.9).</summary>
    public double Theta() => Math.Sqrt(theta2);

    /// <summary>
    /// Sets the Barnes–Hut approximation criterion to the specified number and returns this force. To accelerate
    /// computation, this force implements the Barnes–Hut approximation which takes O(n log n) per application where
    /// n is the number of nodes. For each application, a quadtree stores the current node positions; then for each
    /// node, the combined force of all other nodes on the given node is computed. For a cluster of nodes that is far
    /// away, the charge force can be approximated by treating the cluster as a single, larger node. The theta
    /// parameter determines the accuracy of the approximation: if the ratio w / l of the width w of the quadtree cell
    /// to the distance l from the node to the cell's center of mass is less than theta, all nodes in the given cell
    /// are treated as a single node rather than individually.
    /// </summary>
    public ForceManyBody<TNode> Theta(double value)
    {
        theta2 = value * value;
        return this;
    }
}
