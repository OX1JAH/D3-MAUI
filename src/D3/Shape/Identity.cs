// Port of d3-shape/src/identity.js
namespace D3Net;

/// <summary>Internal helpers of d3-shape/src/identity.js.</summary>
internal static class ShapeIdentity
{
    // export default function(d) { return d; }
    // Used by pie.js as the default value accessor, where the result is then coerced with unary +; in C# the
    // identity-then-coerce is ShapeNumber.Coerce (see Pie.cs).
    internal static T Identity<T>(T d) => d;
}
