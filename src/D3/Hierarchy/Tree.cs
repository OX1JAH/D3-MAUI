// Port of d3-hierarchy/src/tree.js
namespace D3Net;

public static partial class D3
{
    /// <summary>Creates a new tidy tree layout (Reingold–Tilford, Buchheim et al.) with default settings. Port of <c>d3.tree()</c>.</summary>
    public static Tree Tree() => new();
}

/// <summary>The tidy tree layout returned by <see cref="D3.Tree"/>.</summary>
public sealed class Tree
{
    private Func<HierarchyNode, HierarchyNode, double> separation = DefaultSeparation;
    private double dx = 1, dy = 1;
    private bool nodeSize; // JS: null (falsy) until size/nodeSize is called

    internal Tree() { }

    private static double DefaultSeparation(HierarchyNode a, HierarchyNode b) => a.Parent == b.Parent ? 1 : 2;

    // function radialSeparation(a, b) {
    //   return (a.parent === b.parent ? 1 : 2) / a.depth;
    // }

    /// <summary>The shadow tree node of the Buchheim algorithm (JS <c>TreeNode</c>).</summary>
    private sealed class TreeNode
    {
        public HierarchyNode? _; // the real node
        public TreeNode? parent;
        public TreeNode[]? children;
        public TreeNode? A; // default ancestor
        public TreeNode a; // ancestor
        public double z; // prelim
        public double m; // mod
        public double c; // change
        public double s; // shift
        public TreeNode? t; // thread
        public int i; // number

        public TreeNode(HierarchyNode? node, int i)
        {
            _ = node;
            parent = null;
            children = null;
            A = null;
            a = this;
            z = 0;
            m = 0;
            c = 0;
            s = 0;
            t = null;
            this.i = i;
        }

        // TreeNode.prototype = Object.create(Node.prototype): eachAfter / eachBefore as in hierarchy/*.js
        public void EachAfter(Action<TreeNode> callback)
        {
            TreeNode? node = this;
            var nodes = new List<TreeNode> { node };
            var next = new List<TreeNode>();
            TreeNode[]? children;
            int i, n;
            while ((node = HierarchyBuilder.Pop(nodes)) != null)
            {
                next.Add(node);
                if ((children = node.children) != null)
                {
                    for (i = 0, n = children.Length; i < n; ++i)
                    {
                        nodes.Add(children[i]);
                    }
                }
            }
            while ((node = HierarchyBuilder.Pop(next)) != null)
            {
                callback(node);
            }
        }

        public void EachBefore(Action<TreeNode> callback)
        {
            TreeNode? node = this;
            var nodes = new List<TreeNode> { node };
            TreeNode[]? children;
            int i;
            while ((node = HierarchyBuilder.Pop(nodes)) != null)
            {
                callback(node);
                if ((children = node.children) != null)
                {
                    for (i = children.Length - 1; i >= 0; --i)
                    {
                        nodes.Add(children[i]);
                    }
                }
            }
        }
    }

    // This function is used to traverse the left contour of a subtree (or
    // subforest). It returns the successor of v on this contour. This successor is
    // either given by the leftmost child of v or by the thread of v. The function
    // returns null if and only if v is on the highest level of its subtree.
    private static TreeNode? NextLeft(TreeNode v)
    {
        var children = v.children;
        return children != null ? children[0] : v.t;
    }

    // This function works analogously to nextLeft.
    private static TreeNode? NextRight(TreeNode v)
    {
        var children = v.children;
        return children != null ? children[children.Length - 1] : v.t;
    }

    // Shifts the current subtree rooted at w+. This is done by increasing
    // prelim(w+) and mod(w+) by shift.
    private static void MoveSubtree(TreeNode wm, TreeNode wp, double shift)
    {
        var change = shift / (wp.i - wm.i);
        wp.c -= change;
        wp.s += shift;
        wm.c += change;
        wp.z += shift;
        wp.m += shift;
    }

    // All other shifts, applied to the smaller subtrees between w- and w+, are
    // performed by this function. To prepare the shifts, we have to adjust
    // change(w+), shift(w+), and change(w-).
    private static void ExecuteShifts(TreeNode v)
    {
        double shift = 0,
            change = 0;
        var children = v.children!;
        var i = children.Length;
        TreeNode w;
        while (--i >= 0)
        {
            w = children[i];
            w.z += shift;
            w.m += shift;
            shift += w.s + (change += w.c);
        }
    }

    // If vi-’s ancestor is a sibling of v, returns vi-’s ancestor. Otherwise,
    // returns the specified (default) ancestor.
    private static TreeNode NextAncestor(TreeNode vim, TreeNode v, TreeNode ancestor) =>
        vim.a.parent == v.parent ? vim.a : ancestor;

    private static TreeNode TreeRoot(HierarchyNode root)
    {
        TreeNode tree = new(root, 0);
        TreeNode? node;
        var nodes = new List<TreeNode> { tree };
        TreeNode child;
        IReadOnlyList<HierarchyNode>? children;
        int i, n;

        while ((node = HierarchyBuilder.Pop(nodes)) != null)
        {
            if ((children = node._!.Children) != null)
            {
                node.children = new TreeNode[n = children.Count];
                for (i = n - 1; i >= 0; --i)
                {
                    nodes.Add(child = node.children[i] = new TreeNode(children[i], i));
                    child.parent = node;
                }
            }
        }

        (tree.parent = new TreeNode(null, 0)).children = [tree];
        return tree;
    }

    /// <summary>Lays out the specified root hierarchy, assigning X and Y on root and its descendants. Returns root.</summary>
    public HierarchyNode<T> Invoke<T>(HierarchyNode<T> root)
    {
        var t = TreeRoot(root);

        // Compute the layout using Buchheim et al.’s algorithm.
        t.EachAfter(FirstWalk); t.parent!.m = -t.z;
        t.EachBefore(SecondWalk);

        // If a fixed node size is specified, scale x and y.
        if (nodeSize) root.EachBefore(SizeNode);

        // If a fixed tree size is specified, scale x and y based on the extent.
        // Compute the left-most, right-most, and depth-most nodes for extents.
        else
        {
            HierarchyNode left = root,
                right = root,
                bottom = root;
            root.EachBefore(node =>
            {
                if (node.X < left.X) left = node;
                if (node.X > right.X) right = node;
                if (node.Depth > bottom.Depth) bottom = node;
            });
            double s = left == right ? 1 : separation(left, right) / 2,
                tx = s - left.X,
                kx = dx / (right.X + s + tx),
                ky = dy / (bottom.Depth != 0 ? bottom.Depth : 1);
            root.EachBefore(node =>
            {
                node.X = (node.X + tx) * kx;
                node.Y = node.Depth * ky;
            });
        }

        return root;
    }

    // Computes a preliminary x-coordinate for v. Before that, FIRST WALK is
    // applied recursively to the children of v, as well as the function
    // APPORTION. After spacing out the children by calling EXECUTE SHIFTS, the
    // node v is placed to the midpoint of its outermost children.
    private void FirstWalk(TreeNode v)
    {
        var children = v.children;
        var siblings = v.parent!.children!;
        var w = v.i != 0 ? siblings[v.i - 1] : null;
        if (children != null)
        {
            ExecuteShifts(v);
            var midpoint = (children[0].z + children[children.Length - 1].z) / 2;
            if (w != null)
            {
                v.z = w.z + separation(v._!, w._!);
                v.m = v.z - midpoint;
            }
            else
            {
                v.z = midpoint;
            }
        }
        else if (w != null)
        {
            v.z = w.z + separation(v._!, w._!);
        }
        v.parent.A = Apportion(v, w, v.parent.A ?? siblings[0]);
    }

    // Computes all real x-coordinates by summing up the modifiers recursively.
    private static void SecondWalk(TreeNode v)
    {
        v._!.X = v.z + v.parent!.m;
        v.m += v.parent.m;
    }

    // The core of the algorithm. Here, a new subtree is combined with the
    // previous subtrees. Threads are used to traverse the inside and outside
    // contours of the left and right subtree up to the highest common level. The
    // vertices used for the traversals are vi+, vi-, vo-, and vo+, where the
    // superscript o means outside and i means inside, the subscript - means left
    // subtree and + means right subtree. For summing up the modifiers along the
    // contour, we use respective variables si+, si-, so-, and so+. Whenever two
    // nodes of the inside contours conflict, we compute the left one of the
    // greatest uncommon ancestors using the function ANCESTOR and call MOVE
    // SUBTREE to shift the subtree and prepare the shifts of smaller subtrees.
    // Finally, we add a new thread (if necessary).
    private TreeNode Apportion(TreeNode v, TreeNode? w, TreeNode ancestor)
    {
        if (w != null)
        {
            TreeNode? vip = v,
                vop = v,
                vim = w,
                vom = vip.parent!.children![0];
            double sip = vip.m,
                sop = vop.m,
                sim = vim.m,
                som = vom.m,
                shift;
            // while (vim = nextRight(vim), vip = nextLeft(vip), vim && vip)
            while (true)
            {
                vim = NextRight(vim!);
                vip = NextLeft(vip!);
                if (vim == null || vip == null) break;
                vom = NextLeft(vom!)!;
                vop = NextRight(vop!)!;
                vop.a = v;
                shift = vim.z + sim - vip.z - sip + separation(vim._!, vip._!);
                if (shift > 0)
                {
                    MoveSubtree(NextAncestor(vim, v, ancestor), v, shift);
                    sip += shift;
                    sop += shift;
                }
                sim += vim.m;
                sip += vip.m;
                som += vom.m;
                sop += vop.m;
            }
            if (vim != null && NextRight(vop!) == null)
            {
                vop!.t = vim;
                vop.m += sim - sop;
            }
            if (vip != null && NextLeft(vom!) == null)
            {
                vom!.t = vip;
                vom.m += sip - som;
                ancestor = v;
            }
        }
        return ancestor;
    }

    private void SizeNode(HierarchyNode node)
    {
        node.X *= dx;
        node.Y = node.Depth * dy;
    }

    /// <summary>Returns the separation accessor. Defaults to <c>(a, b) =&gt; a.parent == b.parent ? 1 : 2</c>.</summary>
    public Func<HierarchyNode, HierarchyNode, double> Separation() => separation;

    /// <summary>Sets the separation accessor, which computes the separation of neighboring nodes.</summary>
    public Tree Separation(Func<HierarchyNode, HierarchyNode, double> value)
    {
        separation = value;
        return this;
    }

    /// <summary>Returns the layout size [width, height], or null if a node size is in use. Defaults to [1, 1].</summary>
    public double[]? Size() => nodeSize ? null : [dx, dy];

    /// <summary>Sets the layout size [width, height] (and clears the node size).</summary>
    public Tree Size(IReadOnlyList<double> size)
    {
        nodeSize = false;
        dx = size[0];
        dy = size[1];
        return this;
    }

    /// <summary>Returns the node size [width, height], or null if a layout size is in use (the default).</summary>
    public double[]? NodeSize() => nodeSize ? [dx, dy] : null;

    /// <summary>Sets the node size [width, height] (and clears the layout size).</summary>
    public Tree NodeSize(IReadOnlyList<double> size)
    {
        nodeSize = true;
        dx = size[0];
        dy = size[1];
        return this;
    }
}
