// Port of d3-hierarchy/src/treemap/squarify.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The squarified treemap tiling (Bruls et al.) with the golden ratio φ as target aspect ratio; use
    /// <see cref="TreemapSquarifyTile.Ratio"/> for another ratio. Converts to a <see cref="TreemapTile"/>.
    /// Port of <c>d3.treemapSquarify</c>.
    /// </summary>
    public static TreemapSquarifyTile TreemapSquarify => TreemapSquarifyTile.Default;
}

/// <summary>
/// A treemap tiling function: lays out the children of <c>parent</c> within the rectangle x0, y0, x1, y1 by
/// assigning each child's X0, Y0, X1, Y1. JS <c>tile(node, x0, y0, x1, y1)</c>.
/// </summary>
public delegate void TreemapTile(HierarchyNode parent, double x0, double y0, double x1, double y1);

/// <summary>
/// A row of a squarified layout (JS <c>{value, dice, children}</c>): its children are a slice of the parent's
/// children; <see cref="HierarchyNode.Value"/> is their total.
/// </summary>
internal sealed class TreemapRow : HierarchyNode
{
    public TreemapRow(double value, bool dice, List<HierarchyNode> children)
    {
        Value = value;
        Dice = dice;
        RowChildren = children;
    }

    public bool Dice { get; }
    public List<HierarchyNode> RowChildren { get; }

    private protected override object? DataCore => null;
    private protected override HierarchyNode? ParentCore => null;
    private protected override IReadOnlyList<HierarchyNode>? ChildrenCore => RowChildren;
}

/// <summary>The rows computed by a squarified layout, with the ratio used (JS <c>rows</c> array with <c>rows.ratio</c>).</summary>
internal sealed class TreemapRows : List<TreemapRow>
{
    public double Ratio { get; set; }
}

internal static class TreemapSquarifyMath
{
    public static readonly double Phi = (1 + Math.Sqrt(5)) / 2;

    // export function squarifyRatio(ratio, parent, x0, y0, x1, y1)
    public static TreemapRows SquarifyRatio(double ratio, HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        var rows = new TreemapRows();
        var nodes = parent.Children!;
        TreemapRow row;
        double nodeValue;
        int i0 = 0, i1 = 0, n = nodes.Count;
        double dx, dy;
        double value = parent.Value ?? double.NaN;
        double sumValue, minValue, maxValue, newRatio, minRatio, alpha, beta;

        while (i0 < n)
        {
            dx = x1 - x0; dy = y1 - y0;

            // Find the next non-empty node.
            do sumValue = nodes[i1++].Value ?? double.NaN; while (!Js.Truthy(sumValue) && i1 < n);
            minValue = maxValue = sumValue;
            alpha = Js.Max(dy / dx, dx / dy) / (value * ratio);
            beta = sumValue * sumValue * alpha;
            minRatio = Js.Max(maxValue / beta, beta / minValue);

            // Keep adding nodes while the aspect ratio maintains or improves.
            for (; i1 < n; ++i1)
            {
                sumValue += nodeValue = nodes[i1].Value ?? double.NaN;
                if (nodeValue < minValue) minValue = nodeValue;
                if (nodeValue > maxValue) maxValue = nodeValue;
                beta = sumValue * sumValue * alpha;
                newRatio = Js.Max(maxValue / beta, beta / minValue);
                if (newRatio > minRatio) { sumValue -= nodeValue; break; }
                minRatio = newRatio;
            }

            // Position and record the row orientation.
            var slice = new List<HierarchyNode>(i1 - i0);
            for (var k = i0; k < i1; ++k) slice.Add(nodes[k]);
            rows.Add(row = new TreemapRow(sumValue, dx < dy, slice));
            if (row.Dice) D3.TreemapDice(row, x0, y0, x1, Js.Truthy(value) ? y0 += dy * sumValue / value : y1);
            else D3.TreemapSlice(row, x0, y0, Js.Truthy(value) ? x0 += dx * sumValue / value : x1, y1);
            value -= sumValue; i0 = i1;
        }

        return rows;
    }
}

/// <summary>
/// The squarified tiling function object (<see cref="D3.TreemapSquarify"/>): call <see cref="Invoke"/>, pass it to
/// <see cref="Treemap.Tile(TreemapTile)"/> (implicit conversion), or derive a new tiling with <see cref="Ratio"/>.
/// </summary>
public sealed class TreemapSquarifyTile
{
    internal static readonly TreemapSquarifyTile Default = new(TreemapSquarifyMath.Phi);

    private readonly double ratio;

    private TreemapSquarifyTile(double ratio) => this.ratio = ratio;

    /// <summary>Lays out the children of <paramref name="parent"/> in rows of the target aspect ratio.</summary>
    public void Invoke(HierarchyNode parent, double x0, double y0, double x1, double y1) =>
        TreemapSquarifyMath.SquarifyRatio(ratio, parent, x0, y0, x1, y1);

    /// <summary>
    /// Returns a new squarified tiling with the specified desired aspect ratio (values below 1 are treated as 1).
    /// Port of <c>treemapSquarify.ratio(ratio)</c>.
    /// </summary>
    public TreemapSquarifyTile Ratio(double ratio) => new(ratio > 1 ? ratio : 1);

    /// <summary>The tiling as a <see cref="TreemapTile"/> delegate (equal delegates for the same tiling object).</summary>
    public static implicit operator TreemapTile(TreemapSquarifyTile tile) => tile.Invoke;
}
