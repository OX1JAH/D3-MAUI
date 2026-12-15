// Port of d3-force/src/collide.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new circle collision force with the specified constant <paramref name="radius"/>. If radius is
    /// not specified (null), it defaults to the constant one for all nodes.
    /// </summary>
    public static ForceCollide<ForceNode> ForceCollide(double? radius = null) => new(ForceConstant.Of<ForceNode>(radius ?? 1));

    /// <summary>Creates a new circle collision force with the specified radius accessor.</summary>
    public static ForceCollide<ForceNode> ForceCollide(Func<ForceNode, double> radius) => new(ForceAccessor.From(radius));

    /// <summary>Creates a new circle collision force with the specified radius accessor <c>(node, i)</c>.</summary>
    public static ForceCollide<ForceNode> ForceCollide(Func<ForceNode, int, double> radius) => new(ForceAccessor.From(radius));

    /// <summary>Creates a new circle collision force with the specified radius accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceCollide<ForceNode> ForceCollide(Func<ForceNode, int, IReadOnlyList<ForceNode>, double> radius) => new(ForceAccessor.Check(radius));

    /// <summary>Creates a new circle collision force for nodes of type <typeparamref name="TNode"/> with a constant radius (null = 1).</summary>
    public static ForceCollide<TNode> ForceCollide<TNode>(double? radius = null) where TNode : class, IForceNode => new(ForceConstant.Of<TNode>(radius ?? 1));

    /// <summary>Creates a new circle collision force for nodes of type <typeparamref name="TNode"/> with a radius accessor.</summary>
    public static ForceCollide<TNode> ForceCollide<TNode>(Func<TNode, double> radius) where TNode : class, IForceNode => new(ForceAccessor.From(radius));

    /// <summary>Creates a new circle collision force for nodes of type <typeparamref name="TNode"/> with a radius accessor <c>(node, i)</c>.</summary>
    public static ForceCollide<TNode> ForceCollide<TNode>(Func<TNode, int, double> radius) where TNode : class, IForceNode => new(ForceAccessor.From(radius));

    /// <summary>Creates a new circle collision force for nodes of type <typeparamref name="TNode"/> with a radius accessor <c>(node, i, nodes)</c>.</summary>
    public static ForceCollide<TNode> ForceCollide<TNode>(Func<TNode, int, IReadOnlyList<TNode>, double> radius) where TNode : class, IForceNode => new(ForceAccessor.Check(radius));
}

/// <summary>
/// The collision force treats nodes as circles with a given radius, rather than points, and prevents nodes from
/// overlapping. More formally, two nodes a and b are separated so that the distance between a and b is at least
/// radius(a) + radius(b). To reduce jitter, this is by default a "soft" constraint with a configurable strength and
/// iteration count.
/// </summary>
public sealed class ForceCollide<TNode> : IForce<TNode> where TNode : class, IForceNode
{
    private static double x(TNode d) => d.X + d.Vx;

    private static double y(TNode d) => d.Y + d.Vy;

    private IReadOnlyList<TNode>? nodes;
    private double[] radii = [];
    private Func<double> random = null!;
    private double strength = 1;
    private double iterations = 1;
    private Func<TNode, int, IReadOnlyList<TNode>, double> radius;

    // State shared between Invoke and the visit callback (JS closure variables).
    private TNode node = null!;
    private double xi, yi, ri, ri2;
    private readonly Func<QuadtreeNode<TNode>, double, double, double, double, bool> applyCallback;
    private readonly Action<QuadtreeNode<TNode>, double, double, double, double> prepareCallback;

    internal ForceCollide(Func<TNode, int, IReadOnlyList<TNode>, double> radius)
    {
        this.radius = radius;
        applyCallback = apply;
        prepareCallback = prepare;
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        int i, n = nodes!.Count;
        Quadtree<TNode> tree;

        for (var k = 0; k < iterations; ++k)
        {
            tree = D3.Quadtree(nodes, x, y).VisitAfter(prepareCallback);
            for (i = 0; i < n; ++i)
            {
                node = nodes[i];
                ri = radii[node.Index]; ri2 = ri * ri;
                xi = node.X + node.Vx;
                yi = node.Y + node.Vy;
                tree.Visit(applyCallback);
            }
        }
    }

    private bool apply(QuadtreeNode<TNode> quad, double x0, double y0, double x1, double y1)
    {
        double rj = quad.R, r = ri + rj;
        if (quad.Length == 0) // if (data)
        {
            var data = quad.Data;
            if (data.Index > node.Index)
            {
                double x = xi - data.X - data.Vx,
                    y = yi - data.Y - data.Vy,
                    l = x * x + y * y;
                if (l < r * r)
                {
                    if (x == 0) { x = ForceJiggle.Jiggle(random); l += x * x; }
                    if (y == 0) { y = ForceJiggle.Jiggle(random); l += y * y; }
                    l = (r - (l = Math.Sqrt(l))) / l * strength;
                    node.Vx += (x *= l) * (r = (rj *= rj) / (ri2 + rj));
                    node.Vy += (y *= l) * r;
                    data.Vx -= x * (r = 1 - r);
                    data.Vy -= y * r;
                }
            }
            return false;
        }
        return x0 > xi + r || x1 < xi - r || y0 > yi + r || y1 < yi - r;
    }

    private void prepare(QuadtreeNode<TNode> quad, double x0, double y0, double x1, double y1)
    {
        if (quad.Length == 0) { quad.R = radii[quad.Data.Index]; return; }
        quad.R = 0;
        for (int i = 0; i < 4; ++i)
        {
            var child = quad[i];
            if (child != null && child.R > quad.R)
            {
                quad.R = child.R;
            }
        }
    }

    private void initialize()
    {
        if (nodes == null) return;
        int i, n = nodes.Count;
        TNode node;
        radii = new double[n];
        for (i = 0; i < n; ++i) { node = nodes[i]; radii[node.Index] = +radius(node, i, nodes); }
    }

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random)
    {
        this.nodes = nodes;
        this.random = random;
        initialize();
    }

    /// <summary>Returns the current iteration count (default 1).</summary>
    public double Iterations() => iterations;

    /// <summary>
    /// Sets the number of iterations per application and returns this force. Increasing the number of iterations
    /// greatly increases the rigidity of the constraint and avoids partial overlap of nodes, but also increases the
    /// runtime cost to evaluate the force.
    /// </summary>
    public ForceCollide<TNode> Iterations(double value)
    {
        iterations = value;
        return this;
    }

    /// <summary>Returns the current strength (default 1).</summary>
    public double Strength() => strength;

    /// <summary>Sets the force strength to the specified number in the range [0,1] and returns this force.</summary>
    public ForceCollide<TNode> Strength(double value)
    {
        strength = value;
        return this;
    }

    /// <summary>Returns the current radius accessor (default: the constant 1).</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, double> Radius() => radius;

    /// <summary>Sets the radius to a constant, re-evaluates it for each node, and returns this force.</summary>
    public ForceCollide<TNode> Radius(double value) => Radius(ForceConstant.Of<TNode>(value));

    /// <summary>Sets the radius accessor <c>(node)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceCollide<TNode> Radius(Func<TNode, double> value) => Radius(ForceAccessor.From(value));

    /// <summary>Sets the radius accessor <c>(node, i)</c>, re-evaluates it for each node, and returns this force.</summary>
    public ForceCollide<TNode> Radius(Func<TNode, int, double> value) => Radius(ForceAccessor.From(value));

    /// <summary>
    /// Sets the radius accessor <c>(node, i, nodes)</c>, re-evaluates it for each node (only when the force is
    /// initialized, i.e. bound to a simulation or the nodes change), and returns this force.
    /// </summary>
    public ForceCollide<TNode> Radius(Func<TNode, int, IReadOnlyList<TNode>, double> value)
    {
        radius = ForceAccessor.Check(value);
        initialize();
        return this;
    }
}
