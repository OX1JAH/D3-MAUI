// Port of d3-brush/src/constant.js
namespace D3Net;

/// <summary>d3-brush's <c>constant(x)</c>: <c>x =&gt; () =&gt; x</c>, as the accessor shapes the brush uses (internal).</summary>
internal static class BrushConstant
{
    public static SelectionFn<double[][]> Extent(double[][] x) => (node, d, i, nodes) => x;

    public static BrushFilter Filter(bool x) => (that, evt, d) => x;

    public static SelectionFn<bool> Touchable(bool x) => (node, d, i, nodes) => x;
}
