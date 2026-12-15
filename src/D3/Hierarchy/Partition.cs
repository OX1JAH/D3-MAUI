// Port of d3-hierarchy/src/partition.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Creates a new partition layout with the default settings (size [1, 1], padding 0, no rounding). Port of <c>d3.partition()</c>.</summary>
    public static Partition Partition() => new();
}

/// <summary>The partition (icicle / sunburst) layout returned by <see cref="D3.Partition"/>.</summary>
public sealed class Partition
{
    private double dx = 1, dy = 1, padding;
    private bool round;

    internal Partition() { }

    /// <summary>
    /// Lays out the specified root hierarchy, assigning X0, Y0, X1, Y1 on root and its descendants. You must call
    /// <c>root.Sum</c> (or <c>Count</c>) first. Returns root.
    /// </summary>
    public HierarchyNode<T> Invoke<T>(HierarchyNode<T> root)
    {
        var n = root.Height + 1;
        root.X0 =
        root.Y0 = padding;
        root.X1 = dx;
        root.Y1 = dy / n;
        root.EachBefore(PositionNode(dy, n));
        if (round) root.EachBefore(TreemapRound.RoundNode);
        return root;
    }

    private Action<HierarchyNode> PositionNode(double dy, double n) => node =>
    {
        if (node.Children != null)
        {
            D3.TreemapDice(node, node.X0, dy * (node.Depth + 1) / n, node.X1, dy * (node.Depth + 2) / n);
        }
        double x0 = node.X0,
            y0 = node.Y0,
            x1 = node.X1 - padding,
            y1 = node.Y1 - padding;
        if (x1 < x0) x0 = x1 = (x0 + x1) / 2;
        if (y1 < y0) y0 = y1 = (y0 + y1) / 2;
        node.X0 = x0;
        node.Y0 = y0;
        node.X1 = x1;
        node.Y1 = y1;
    };

    /// <summary>Returns whether rounding is enabled. Defaults to false.</summary>
    public bool Round() => round;

    /// <summary>Enables or disables rounding.</summary>
    public Partition Round(bool value)
    {
        round = value;
        return this;
    }

    /// <summary>Returns the current size [width, height] (a copy). Defaults to [1, 1].</summary>
    public double[] Size() => [dx, dy];

    /// <summary>Sets the layout size to the specified two-element array [width, height].</summary>
    public Partition Size(IReadOnlyList<double> size)
    {
        dx = size[0];
        dy = size[1];
        return this;
    }

    /// <summary>Returns the padding. Defaults to 0.</summary>
    public double Padding() => padding;

    /// <summary>Sets the padding (the separation between adjacent children).</summary>
    public Partition Padding(double value)
    {
        padding = value;
        return this;
    }
}
