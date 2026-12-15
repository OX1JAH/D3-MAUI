// Port of d3-geo/src/identity.js
namespace D3Net;

/// <summary><c>x => x</c>, used as the identity stream transform (projection postclip and the null projection of geoPath).</summary>
internal static class GeoIdentityFunction
{
    internal static IGeoStream Identity(IGeoStream x) => x;

    internal static readonly Func<IGeoStream, IGeoStream> IdentityStream = Identity;
}
