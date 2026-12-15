// Port of d3-hierarchy/src/pack/index.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Creates a new circle-packing layout with the default settings. Port of <c>d3.pack()</c>.</summary>
    public static Pack Pack() => new();
}

/// <summary>The circle-packing layout returned by <see cref="D3.Pack"/>.</summary>
public sealed class Pack
{
    private Func<HierarchyNode, double>? radius;
    private double dx = 1, dy = 1;
    private Func<HierarchyNode, double> padding = HierarchyConstant.Zero;

    internal Pack() { }

    private static double DefaultRadius(HierarchyNode d) => Math.Sqrt(d.Value ?? double.NaN);

    /// <summary>
    /// Lays out the specified root hierarchy, assigning X, Y and R on root and its descendants. You must call
    /// <c>root.Sum</c> (or <c>Count</c>) first unless a radius accessor is set. Deterministic (bit-identical to JS):
    /// a fresh LCG is used for every call. Returns root.
    /// </summary>
    public HierarchyNode<T> Invoke<T>(HierarchyNode<T> root)
    {
        var random = HierarchyLcg.Create();
        root.X = dx / 2; root.Y = dy / 2;
        if (radius != null)
        {
            root.EachBefore(RadiusLeaf(radius))
                .EachAfter(PackChildrenRandom(padding, 0.5, random))
                .EachBefore(TranslateChild(1));
        }
        else
        {
            root.EachBefore(RadiusLeaf(DefaultRadius))
                .EachAfter(PackChildrenRandom(HierarchyConstant.Zero, 1, random))
                .EachAfter(PackChildrenRandom(padding, root.R / Js.Min(dx, dy), random))
                .EachBefore(TranslateChild(Js.Min(dx, dy) / (2 * root.R)));
        }
        return root;
    }

    /// <summary>Returns the radius accessor, or null (the default: radius = √value).</summary>
    public Func<HierarchyNode, double>? Radius() => radius;

    /// <summary>Sets the radius accessor for leaf nodes; null restores the default (√value, scaled to fit the size).</summary>
    public Pack Radius(Func<HierarchyNode, double>? value)
    {
        radius = HierarchyAccessors.Optional(value);
        return this;
    }

    /// <summary>Returns the current size [width, height] (a copy). Defaults to [1, 1].</summary>
    public double[] Size() => [dx, dy];

    /// <summary>Sets the layout size [width, height].</summary>
    public Pack Size(IReadOnlyList<double> size)
    {
        dx = size[0];
        dy = size[1];
        return this;
    }

    /// <summary>Returns the padding accessor. Defaults to the constant 0.</summary>
    public Func<HierarchyNode, double> Padding() => padding;

    /// <summary>Sets the padding (approximate separation between sibling circles) to a constant.</summary>
    public Pack Padding(double value) => Padding(HierarchyConstant.Of(value));

    /// <summary>Sets the padding accessor, called with each internal node.</summary>
    public Pack Padding(Func<HierarchyNode, double> value)
    {
        padding = value;
        return this;
    }

    private static Action<HierarchyNode> RadiusLeaf(Func<HierarchyNode, double> radius) => node =>
    {
        if (node.Children == null)
        {
            var r = radius(node);
            node.R = Js.Max(0, Js.Truthy(r) ? r : 0); // Math.max(0, +radius(node) || 0)
        }
    };

    private static Action<HierarchyNode> PackChildrenRandom(Func<HierarchyNode, double> padding, double k, Func<double> random) => node =>
    {
        IReadOnlyList<HierarchyNode>? children;
        if ((children = node.Children) != null)
        {
            int i, n = children.Count;
            var pk = padding(node) * k;
            double r = Js.Truthy(pk) ? pk : 0, e; // padding(node) * k || 0

            if (Js.Truthy(r)) for (i = 0; i < n; ++i) children[i].R += r;
            e = PackSiblingsMath.PackSiblingsRandom(children, random);
            if (Js.Truthy(r)) for (i = 0; i < n; ++i) children[i].R -= r;
            node.R = e + r;
        }
    };

    private static Action<HierarchyNode> TranslateChild(double k) => node =>
    {
        var parent = node.Parent;
        node.R *= k;
        if (parent != null)
        {
            node.X = parent.X + k * node.X;
            node.Y = parent.Y + k * node.Y;
        }
    };
}
