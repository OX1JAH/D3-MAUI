// Port of d3-drag/src/constant.js
namespace D3Net;

/// <summary>d3-drag's <c>constant(x)</c>: the accessor that always returns <c>x</c> (internal).</summary>
internal static class DragConstant
{
    public static DragAccessor<T> Accessor<T>(T x) => (that, evt, d) => x;

    public static DragSubjectAccessor Subject(object? x) => (that, evt, d) => x;

    public static SelectionFn<bool> Touchable(bool x) => (node, d, i, nodes) => x;
}
