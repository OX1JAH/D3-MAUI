// Port of d3-zoom/src/constant.js
namespace D3Net;

/// <summary>d3-zoom's constant.js: <c>x =&gt; () =&gt; x</c>, typed for each accessor shape (internal).</summary>
internal static class ZoomConstant
{
    public static ZoomEventFn<T> EventFn<T>(T x) => (that, e, d) => x;

    public static ZoomExtent Extent(double[][] x) => (that, d, i, nodes) => x;

    public static SelectionFn<bool> Touchable(bool x) => (node, d, i, nodes) => x;
}
