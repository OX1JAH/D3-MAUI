// Port of d3-hierarchy/src/treemap/binary.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Recursively partitions the specified nodes into an approximately-balanced binary tree, choosing horizontal
    /// partitioning for wide rectangles and vertical partitioning for tall rectangles. Port of <c>d3.treemapBinary</c>.
    /// </summary>
    public static void TreemapBinary(HierarchyNode parent, double x0, double y0, double x1, double y1)
    {
        var nodes = parent.Children!;
        int i, n = nodes.Count;
        double sum;
        var sums = new double[n + 1];

        for (sums[0] = sum = i = 0; i < n; ++i)
        {
            sums[i + 1] = sum += nodes[i].Value ?? double.NaN;
        }

        Partition(0, n, parent.Value ?? double.NaN, x0, y0, x1, y1);

        void Partition(int i, int j, double value, double x0, double y0, double x1, double y1)
        {
            if (i >= j - 1)
            {
                var node = nodes[i];
                node.X0 = x0; node.Y0 = y0;
                node.X1 = x1; node.Y1 = y1;
                return;
            }

            double valueOffset = sums[i],
                valueTarget = (value / 2) + valueOffset;
            int k = i + 1,
                hi = j - 1;

            while (k < hi)
            {
                var mid = (int)((uint)(k + hi) >> 1);
                if (sums[mid] < valueTarget) k = mid + 1;
                else hi = mid;
            }

            if ((valueTarget - sums[k - 1]) < (sums[k] - valueTarget) && i + 1 < k) --k;

            double valueLeft = sums[k] - valueOffset,
                valueRight = value - valueLeft;

            if ((x1 - x0) > (y1 - y0))
            {
                var xk = Js.Truthy(value) ? (x0 * valueRight + x1 * valueLeft) / value : x1;
                Partition(i, k, valueLeft, x0, y0, xk, y1);
                Partition(k, j, valueRight, xk, y0, x1, y1);
            }
            else
            {
                var yk = Js.Truthy(value) ? (y0 * valueRight + y1 * valueLeft) / value : y1;
                Partition(i, k, valueLeft, x0, y0, x1, yk);
                Partition(k, j, valueRight, x0, yk, x1, y1);
            }
        }
    }
}
