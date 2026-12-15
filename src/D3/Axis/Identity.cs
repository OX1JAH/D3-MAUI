// Port of d3-axis/src/identity.js
namespace D3Net;

/// <summary>The identity tick format of d3-axis (internal; <c>export default function(x) { return x; }</c>).</summary>
internal static class AxisIdentity
{
    // export default function(x) {
    //   return x;
    // }
    public static object? Identity(object? x) => x;
}
