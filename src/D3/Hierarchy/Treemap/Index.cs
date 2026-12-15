// Port of d3-hierarchy/src/treemap/index.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Creates a new treemap layout with default settings (size [1, 1], squarify tiling, no padding, no rounding). Port of <c>d3.treemap()</c>.</summary>
    public static Treemap Treemap() => new();
}

/// <summary>The treemap layout returned by <see cref="D3.Treemap"/>.</summary>
public sealed class Treemap
{
    private TreemapTile tile = D3.TreemapSquarify;
    private bool round;
    private double dx = 1, dy = 1;
    private List<double> paddingStack = [0];
    private Func<HierarchyNode, double> paddingInner = HierarchyConstant.Zero,
        paddingTop = HierarchyConstant.Zero,
        paddingRight = HierarchyConstant.Zero,
        paddingBottom = HierarchyConstant.Zero,
        paddingLeft = HierarchyConstant.Zero;

    internal Treemap() { }

    /// <summary>
    /// Lays out the specified root hierarchy, assigning X0, Y0, X1, Y1 on root and its descendants. You must call
    /// <c>root.Sum</c> (or <c>Count</c>) before passing the hierarchy to the treemap layout. Returns root.
    /// </summary>
    public HierarchyNode<T> Invoke<T>(HierarchyNode<T> root)
    {
        root.X0 =
        root.Y0 = 0;
        root.X1 = dx;
        root.Y1 = dy;
        root.EachBefore(PositionNode);
        paddingStack = [0];
        if (round) root.EachBefore(TreemapRound.RoundNode);
        return root;
    }

    private void PositionNode(HierarchyNode node)
    {
        var p = paddingStack[node.Depth];
        double x0 = node.X0 + p,
            y0 = node.Y0 + p,
            x1 = node.X1 - p,
            y1 = node.Y1 - p;
        if (x1 < x0) x0 = x1 = (x0 + x1) / 2;
        if (y1 < y0) y0 = y1 = (y0 + y1) / 2;
        node.X0 = x0;
        node.Y0 = y0;
        node.X1 = x1;
        node.Y1 = y1;
        if (node.Children != null)
        {
            p = paddingInner(node) / 2;
            // paddingStack[node.depth + 1] = p (a JS array grows on assignment)
            while (paddingStack.Count <= node.Depth + 1) paddingStack.Add(double.NaN);
            paddingStack[node.Depth + 1] = p;
            x0 += paddingLeft(node) - p;
            y0 += paddingTop(node) - p;
            x1 -= paddingRight(node) - p;
            y1 -= paddingBottom(node) - p;
            if (x1 < x0) x0 = x1 = (x0 + x1) / 2;
            if (y1 < y0) y0 = y1 = (y0 + y1) / 2;
            tile(node, x0, y0, x1, y1);
        }
    }

    /// <summary>Returns whether rounding is enabled. Defaults to false.</summary>
    public bool Round() => round;

    /// <summary>Enables or disables rounding of the output coordinates (JS <c>!!x</c>).</summary>
    public Treemap Round(bool value)
    {
        round = value;
        return this;
    }

    /// <summary>Returns the current size, a two-element array [width, height]; a defensive copy. Defaults to [1, 1].</summary>
    public double[] Size() => [dx, dy];

    /// <summary>Sets this treemap layout's size to the specified two-element array [width, height] (copied).</summary>
    public Treemap Size(IReadOnlyList<double> size)
    {
        dx = size[0];
        dy = size[1];
        return this;
    }

    /// <summary>Returns the tiling method. Defaults to <see cref="D3.TreemapSquarify"/>.</summary>
    public TreemapTile Tile() => tile;

    /// <summary>
    /// Sets the tiling method (e.g. <c>D3.TreemapBinary</c>, <c>D3.TreemapSquarify.Ratio(1)</c> or a custom function).
    /// Throws for null, as JS <c>required</c>.
    /// </summary>
    public Treemap Tile(TreemapTile value)
    {
        tile = HierarchyAccessors.Required(value);
        return this;
    }

    /// <summary>Returns the inner padding accessor (<see cref="PaddingInner()"/>).</summary>
    public Func<HierarchyNode, double> Padding() => PaddingInner();

    /// <summary>Sets the inner and outer padding to the specified number.</summary>
    public Treemap Padding(double value) => PaddingInner(value).PaddingOuter(value);

    /// <summary>Sets the inner and outer padding to the specified function of the node.</summary>
    public Treemap Padding(Func<HierarchyNode, double> value) => PaddingInner(value).PaddingOuter(value);

    /// <summary>Returns the inner padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> PaddingInner() => paddingInner;

    /// <summary>Sets the inner padding (between siblings) to a constant.</summary>
    public Treemap PaddingInner(double value) => PaddingInner(HierarchyConstant.Of(value));

    /// <summary>Sets the inner padding accessor, called with each internal node.</summary>
    public Treemap PaddingInner(Func<HierarchyNode, double> value)
    {
        paddingInner = value;
        return this;
    }

    /// <summary>Returns the top padding accessor (<see cref="PaddingTop()"/>).</summary>
    public Func<HierarchyNode, double> PaddingOuter() => PaddingTop();

    /// <summary>Sets the top, right, bottom and left padding to the specified number.</summary>
    public Treemap PaddingOuter(double value) => PaddingTop(value).PaddingRight(value).PaddingBottom(value).PaddingLeft(value);

    /// <summary>Sets the top, right, bottom and left padding to the specified function.</summary>
    public Treemap PaddingOuter(Func<HierarchyNode, double> value) => PaddingTop(value).PaddingRight(value).PaddingBottom(value).PaddingLeft(value);

    /// <summary>Returns the top padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> PaddingTop() => paddingTop;

    /// <summary>Sets the top padding to a constant.</summary>
    public Treemap PaddingTop(double value) => PaddingTop(HierarchyConstant.Of(value));

    /// <summary>Sets the top padding accessor.</summary>
    public Treemap PaddingTop(Func<HierarchyNode, double> value)
    {
        paddingTop = value;
        return this;
    }

    /// <summary>Returns the right padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> PaddingRight() => paddingRight;

    /// <summary>Sets the right padding to a constant.</summary>
    public Treemap PaddingRight(double value) => PaddingRight(HierarchyConstant.Of(value));

    /// <summary>Sets the right padding accessor.</summary>
    public Treemap PaddingRight(Func<HierarchyNode, double> value)
    {
        paddingRight = value;
        return this;
    }

    /// <summary>Returns the bottom padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> PaddingBottom() => paddingBottom;

    /// <summary>Sets the bottom padding to a constant.</summary>
    public Treemap PaddingBottom(double value) => PaddingBottom(HierarchyConstant.Of(value));

    /// <summary>Sets the bottom padding accessor.</summary>
    public Treemap PaddingBottom(Func<HierarchyNode, double> value)
    {
        paddingBottom = value;
        return this;
    }

    /// <summary>Returns the left padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> PaddingLeft() => paddingLeft;

    /// <summary>Sets the left padding to a constant.</summary>
    public Treemap PaddingLeft(double value) => PaddingLeft(HierarchyConstant.Of(value));

    /// <summary>Sets the left padding accessor.</summary>
    public Treemap PaddingLeft(Func<HierarchyNode, double> value)
    {
        paddingLeft = value;
        return this;
    }
}
