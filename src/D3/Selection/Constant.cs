// Port of d3-selection/src/constant.js
namespace D3Net;

/// <summary>d3-selection's <c>constant(x)</c> (internal).</summary>
internal static class SelectionConstant
{
    public static SelectionDataFn Data(System.Collections.IEnumerable? x) => (_, _, _, _) => x;
}
