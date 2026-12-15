// Port of d3-geo/src/noop.js
namespace D3Net;

/// <summary><c>function noop() {}</c> as the delegate types used by d3-geo's streams.</summary>
internal static class GeoNoop
{
    internal static readonly Action Noop = () => { };
    internal static readonly GeoPointFunction NoopPoint = (_, _, _) => { };
}
