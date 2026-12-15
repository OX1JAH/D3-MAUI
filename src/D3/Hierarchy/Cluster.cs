// Port of d3-hierarchy/src/cluster.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Creates a new cluster (dendrogram) layout with default settings. Port of <c>d3.cluster()</c>.</summary>
    public static Cluster Cluster() => new();
}

/// <summary>The cluster (dendrogram) layout returned by <see cref="D3.Cluster"/>: all leaves at the same depth.</summary>
public sealed class Cluster
{
    private Func<HierarchyNode, HierarchyNode, double> separation = DefaultSeparation;
    private double dx = 1, dy = 1;
    private bool nodeSize;

    internal Cluster() { }

    private static double DefaultSeparation(HierarchyNode a, HierarchyNode b) => a.Parent == b.Parent ? 1 : 2;

    private static double MeanX(IReadOnlyList<HierarchyNode> children)
    {
        double x = 0; // children.reduce(meanXReduce, 0)
        foreach (var c in children) x = x + c.X;
        return x / children.Count;
    }

    private static double MaxY(IReadOnlyList<HierarchyNode> children)
    {
        double y = 0; // children.reduce(maxYReduce, 0)
        foreach (var c in children) y = Js.Max(y, c.Y);
        return 1 + y;
    }

    private static HierarchyNode LeafLeft(HierarchyNode node)
    {
        IReadOnlyList<HierarchyNode>? children;
        while ((children = node.Children) != null) node = children[0];
        return node;
    }

    private static HierarchyNode LeafRight(HierarchyNode node)
    {
        IReadOnlyList<HierarchyNode>? children;
        while ((children = node.Children) != null) node = children[children.Count - 1];
        return node;
    }

    /// <summary>Lays out the specified root hierarchy, assigning X and Y on root and its descendants. Returns root.</summary>
    public HierarchyNode<T> Invoke<T>(HierarchyNode<T> root)
    {
        HierarchyNode? previousNode = null;
        double x = 0;

        // First walk, computing the initial x & y values.
        root.EachAfter(node =>
        {
            var children = node.Children;
            if (children != null)
            {
                node.X = MeanX(children);
                node.Y = MaxY(children);
            }
            else
            {
                node.X = previousNode != null ? x += separation(node, previousNode) : 0;
                node.Y = 0;
                previousNode = node;
            }
        });

        HierarchyNode left = LeafLeft(root),
            right = LeafRight(root);
        double x0 = left.X - separation(left, right) / 2,
            x1 = right.X + separation(right, left) / 2;

        // Second walk, normalizing x & y to the desired size.
        return root.EachAfter(nodeSize ? node =>
        {
            node.X = (node.X - root.X) * dx;
            node.Y = (root.Y - node.Y) * dy;
        } : node =>
        {
            node.X = (node.X - x0) / (x1 - x0) * dx;
            node.Y = (1 - (Js.Truthy(root.Y) ? node.Y / root.Y : 1)) * dy;
        });
    }

    /// <summary>Returns the separation accessor. Defaults to <c>(a, b) =&gt; a.parent == b.parent ? 1 : 2</c>.</summary>
    public Func<HierarchyNode, HierarchyNode, double> Separation() => separation;

    /// <summary>Sets the separation accessor, which computes the separation of neighboring leaves.</summary>
    public Cluster Separation(Func<HierarchyNode, HierarchyNode, double> value)
    {
        separation = value;
        return this;
    }

    /// <summary>Returns the layout size [width, height], or null if a node size is in use. Defaults to [1, 1].</summary>
    public double[]? Size() => nodeSize ? null : [dx, dy];

    /// <summary>Sets the layout size [width, height] (and clears the node size).</summary>
    public Cluster Size(IReadOnlyList<double> size)
    {
        nodeSize = false;
        dx = size[0];
        dy = size[1];
        return this;
    }

    /// <summary>Returns the node size [width, height], or null if a layout size is in use (the default).</summary>
    public double[]? NodeSize() => nodeSize ? [dx, dy] : null;

    /// <summary>Sets the node size [width, height] (and clears the layout size).</summary>
    public Cluster NodeSize(IReadOnlyList<double> size)
    {
        nodeSize = true;
        dx = size[0];
        dy = size[1];
        return this;
    }
}
