// Port of d3-force/src/link.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Creates a new link force with the specified <paramref name="links"/> and default parameters. If links is not
    /// specified (null), it defaults to the empty array. For <see cref="ForceNode"/> nodes and
    /// <see cref="ForceLinkDatum"/> links.
    /// </summary>
    public static D3Net.ForceLink<ForceNode, ForceLinkDatum> ForceLink(IEnumerable<ForceLinkDatum>? links = null) => new(links);

    /// <summary>Creates a new link force for nodes of type <typeparamref name="TNode"/> and <see cref="ForceLinkDatum"/> links.</summary>
    public static D3Net.ForceLink<TNode, ForceLinkDatum> ForceLink<TNode>(IEnumerable<ForceLinkDatum>? links = null) where TNode : class, IForceNode => new(links);

    /// <summary>Creates a new link force for nodes of type <typeparamref name="TNode"/> and links of type <typeparamref name="TLink"/>.</summary>
    public static D3Net.ForceLink<TNode, TLink> ForceLink<TNode, TLink>(IEnumerable<TLink>? links = null) where TNode : class, IForceNode where TLink : class, IForceLink => new(links);
}

/// <summary>
/// The link force pushes linked nodes together or apart according to the desired link distance. The strength of the
/// force is proportional to the difference between the linked nodes' distance and the target distance, similar to a
/// spring force. Link endpoints (<see cref="IForceLink.Source"/>, <see cref="IForceLink.Target"/>) that are not
/// <typeparamref name="TNode"/> objects are treated as node identifiers (see <see cref="Id()"/>) and replaced by the
/// corresponding nodes when the force is initialized.
/// </summary>
public sealed class ForceLink<TNode, TLink> : IForce<TNode> where TNode : class, IForceNode where TLink : class, IForceLink
{
    private static object? index(TNode d, int i, IReadOnlyList<TNode> nodes) => d.Index;

    private static readonly object nullKey = new();

    // JS Map keys use SameValueZero: all numeric identifiers are compared as doubles (-0 == +0, NaN == NaN).
    private static object normalizeKey(object? key) => key switch
    {
        null => nullKey,
        double d => d == 0 ? 0.0 : d,
        float or int or long or short or byte or sbyte or ushort or uint or ulong or decimal => normalizeKey(Js.ToNumber(key)),
        _ => key,
    };

    private static TNode find(Dictionary<object, TNode> nodeById, object? nodeId)
    {
        if (!nodeById.TryGetValue(normalizeKey(nodeId), out var node) || node == null)
            throw new InvalidOperationException("node not found: " + Js.ToJsString(nodeId));
        return node;
    }

    private Func<TNode, int, IReadOnlyList<TNode>, object?> id = index;
    private Func<TLink, int, IReadOnlyList<TLink>, double> strength;
    private double[] strengths = [];
    private Func<TLink, int, IReadOnlyList<TLink>, double> distance = ForceConstant.Of<TLink>(30);
    private double[] distances = [];
    private IReadOnlyList<TNode>? nodes;
    private double[] count = [];
    private double[] bias = [];
    private Func<double> random = null!;
    private double iterations = 1;
    private IReadOnlyList<TLink> links;

    internal ForceLink(IEnumerable<TLink>? links)
    {
        this.links = ForceAccessor.AsList(links);
        strength = defaultStrength;
    }

    private double defaultStrength(TLink link, int i, IReadOnlyList<TLink> links)
    {
        return 1 / Js.Min(count[((TNode)link.Source!).Index], count[((TNode)link.Target!).Index]);
    }

    /// <inheritdoc/>
    public void Invoke(double alpha)
    {
        for (int k = 0, n = links.Count; k < iterations; ++k)
        {
            TLink link;
            TNode source, target;
            double x, y, l, b;
            for (var i = 0; i < n; ++i)
            {
                link = links[i]; source = (TNode)link.Source!; target = (TNode)link.Target!;
                x = target.X + target.Vx - source.X - source.Vx; if (x == 0 || double.IsNaN(x)) x = ForceJiggle.Jiggle(random);
                y = target.Y + target.Vy - source.Y - source.Vy; if (y == 0 || double.IsNaN(y)) y = ForceJiggle.Jiggle(random);
                l = Math.Sqrt(x * x + y * y);
                l = (l - distances[i]) / l * alpha * strengths[i];
                x *= l; y *= l;
                target.Vx -= x * (b = bias[i]);
                target.Vy -= y * b;
                source.Vx += x * (b = 1 - b);
                source.Vy += y * b;
            }
        }
    }

    private void initialize()
    {
        if (nodes == null) return;

        int i,
            n = nodes.Count,
            m = links.Count;
        var nodeById = new Dictionary<object, TNode>();
        for (var j = 0; j < n; ++j) nodeById[normalizeKey(id(nodes[j], j, nodes))] = nodes[j];
        TLink link;

        for (i = 0, count = new double[n]; i < m; ++i)
        {
            link = links[i]; link.Index = i;
            if (link.Source is not TNode && link.Source is not null) link.Source = find(nodeById, link.Source);
            if (link.Target is not TNode && link.Target is not null) link.Target = find(nodeById, link.Target);
            count[((TNode)link.Source!).Index] += 1;
            count[((TNode)link.Target!).Index] += 1;
        }

        for (i = 0, bias = new double[m]; i < m; ++i)
        {
            link = links[i]; bias[i] = count[((TNode)link.Source!).Index] / (count[((TNode)link.Source!).Index] + count[((TNode)link.Target!).Index]);
        }

        strengths = new double[m]; initializeStrength();
        distances = new double[m]; initializeDistance();
    }

    private void initializeStrength()
    {
        if (nodes == null) return;

        for (int i = 0, n = links.Count; i < n; ++i)
        {
            strengths[i] = +strength(links[i], i, links);
        }
    }

    private void initializeDistance()
    {
        if (nodes == null) return;

        for (int i = 0, n = links.Count; i < n; ++i)
        {
            distances[i] = +distance(links[i], i, links);
        }
    }

    /// <inheritdoc/>
    public void Initialize(IReadOnlyList<TNode> nodes, Func<double> random)
    {
        this.nodes = nodes;
        this.random = random;
        initialize();
    }

    /// <summary>Returns the current links array (default empty).</summary>
    public IReadOnlyList<TLink> Links() => links;

    /// <summary>
    /// Sets the array of links associated with this force, recomputes the distance and strength parameters for each
    /// link, and returns this force. (A list that is already an <see cref="IReadOnlyList{T}"/> is kept by reference.)
    /// </summary>
    public ForceLink<TNode, TLink> Links(IEnumerable<TLink> value)
    {
        links = ForceAccessor.AsList(value);
        initialize();
        return this;
    }

    /// <summary>Returns the current node id accessor, which defaults to the numeric node index.</summary>
    public Func<TNode, int, IReadOnlyList<TNode>, object?> Id() => id;

    /// <summary>
    /// Sets the node id accessor <c>(node, i, nodes)</c> and returns this force. The id accessor is invoked for
    /// each node whenever the force is initialized, as when the nodes or links change. Numeric ids are compared as
    /// JS numbers (an <c>int</c> 1 in a link matches a <c>double</c> 1.0 id), other ids with
    /// <see cref="object.Equals(object)"/>.
    /// </summary>
    public ForceLink<TNode, TLink> Id(Func<TNode, int, IReadOnlyList<TNode>, object?> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        id = value;
        return this;
    }

    /// <summary>Sets the node id accessor <c>(node)</c> and returns this force.</summary>
    public ForceLink<TNode, TLink> Id(Func<TNode, object?> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Id((d, i, nodes) => value(d));
    }

    /// <summary>Sets the node id accessor <c>(node, i)</c> and returns this force.</summary>
    public ForceLink<TNode, TLink> Id(Func<TNode, int, object?> value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return Id((d, i, nodes) => value(d, i));
    }

    /// <summary>Returns the current iteration count (default 1).</summary>
    public double Iterations() => iterations;

    /// <summary>
    /// Sets the number of iterations per application and returns this force. Increasing the number of iterations
    /// greatly increases the rigidity of the constraint and is useful for complex structures such as lattices.
    /// </summary>
    public ForceLink<TNode, TLink> Iterations(double value)
    {
        iterations = value;
        return this;
    }

    /// <summary>
    /// Returns the current strength accessor, which defaults to
    /// <c>1 / Math.min(count(link.source), count(link.target))</c> where count is the number of links connected to a node.
    /// </summary>
    public Func<TLink, int, IReadOnlyList<TLink>, double> Strength() => strength;

    /// <summary>Sets the strength to a constant, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Strength(double value) => Strength(ForceConstant.Of<TLink>(value));

    /// <summary>Sets the strength accessor <c>(link)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Strength(Func<TLink, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(link, i)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Strength(Func<TLink, int, double> value) => Strength(ForceAccessor.From(value));

    /// <summary>Sets the strength accessor <c>(link, i, links)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Strength(Func<TLink, int, IReadOnlyList<TLink>, double> value)
    {
        strength = ForceAccessor.Check(value);
        initializeStrength();
        return this;
    }

    /// <summary>Returns the current distance accessor (default: the constant 30).</summary>
    public Func<TLink, int, IReadOnlyList<TLink>, double> Distance() => distance;

    /// <summary>Sets the distance to a constant, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Distance(double value) => Distance(ForceConstant.Of<TLink>(value));

    /// <summary>Sets the distance accessor <c>(link)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Distance(Func<TLink, double> value) => Distance(ForceAccessor.From(value));

    /// <summary>Sets the distance accessor <c>(link, i)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Distance(Func<TLink, int, double> value) => Distance(ForceAccessor.From(value));

    /// <summary>Sets the distance accessor <c>(link, i, links)</c>, re-evaluates it for each link, and returns this force.</summary>
    public ForceLink<TNode, TLink> Distance(Func<TLink, int, IReadOnlyList<TLink>, double> value)
    {
        distance = ForceAccessor.Check(value);
        initializeDistance();
        return this;
    }
}
