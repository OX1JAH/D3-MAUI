// Port of d3-hierarchy/src/constant.js
namespace D3Net;

/// <summary>d3-hierarchy's <c>constant(x)</c> and <c>constantZero</c>.</summary>
internal static class HierarchyConstant
{
    // export function constantZero() { return 0; }
    public static double ConstantZero(HierarchyNode node) => 0;

    /// <summary>Shared delegate instance of <see cref="ConstantZero"/>.</summary>
    public static readonly Func<HierarchyNode, double> Zero = ConstantZero;

    // export default function(x) { return function() { return x; }; }
    public static Func<HierarchyNode, double> Of(double x) => _ => x;
}
