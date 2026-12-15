// Port of d3-hierarchy/src/treemap/resquarify.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Like <see cref="TreemapSquarify"/>, except preserves the topology (node adjacencies) of the previous layout
    /// computed by this tiling for the same parent, if there is one and it used the same ratio. Converts to a
    /// <see cref="TreemapTile"/>. Port of <c>d3.treemapResquarify</c>.
    /// </summary>
    public static TreemapResquarifyTile TreemapResquarify => TreemapResquarifyTile.Default;
}

/// <summary>
/// The resquarify tiling function object (<see cref="D3.TreemapResquarify"/>); see <see cref="TreemapSquarifyTile"/>.
/// </summary>
public sealed class TreemapResquarifyTile
{
    internal static readonly TreemapResquarifyTile Default = new(TreemapSquarifyMath.Phi);

    private readonly double ratio;

    private TreemapResquarifyTile(double ratio) => this.ratio = ratio;

    /// <summary>Lays out the children of <paramref name="parent"/>, reusing its previous rows when possible.</summary>
    public void Invoke(HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        TreemapRows? rows;
        if ((rows = parent.Squarify) != null && (rows.Ratio == ratio))
        {
            TreemapRow row;
            List<HierarchyNode> nodes;
            int i, j = -1, n, m = rows.Count;
            double value = parent.Value ?? double.NaN;

            while (++j < m)
            {
                row = rows[j]; nodes = row.RowChildren;
                for (i = 0, row.Value = 0, n = nodes.Count; i < n; ++i) row.Value += nodes[i].Value ?? double.NaN;
                var rowValue = row.Value ?? double.NaN;
                if (row.Dice) D3.TreemapDice(row, x0, y0, x1, Js.Truthy(value) ? y0 += (y1 - y0) * rowValue / value : y1);
                else D3.TreemapSlice(row, x0, y0, Js.Truthy(value) ? x0 += (x1 - x0) * rowValue / value : x1, y1);
                value -= rowValue;
            }
        }
        else
        {
            parent.Squarify = rows = TreemapSquarifyMath.SquarifyRatio(ratio, parent, x0, y0, x1, y1);
            rows.Ratio = ratio;
        }
    }

    /// <summary>
    /// Returns a new resquarify tiling with the specified desired aspect ratio (values below 1 are treated as 1).
    /// Port of <c>treemapResquarify.ratio(ratio)</c>.
    /// </summary>
    public TreemapResquarifyTile Ratio(double ratio) => new(ratio > 1 ? ratio : 1);

    /// <summary>The tiling as a <see cref="TreemapTile"/> delegate (equal delegates for the same tiling object).</summary>
    public static implicit operator TreemapTile(TreemapResquarifyTile tile) => tile.Invoke;
}
