// Port of d3-hierarchy/src/treemap/round.js
namespace D3Net;

/// <summary>d3-hierarchy's <c>roundNode</c> (used by treemap and partition when rounding is enabled).</summary>
internal static class TreemapRound
{
    public static void RoundNode(HierarchyNode node)
    {
        node.X0 = Js.Round(node.X0);
        node.Y0 = Js.Round(node.Y0);
        node.X1 = Js.Round(node.X1);
        node.Y1 = Js.Round(node.Y1);
    }
}
