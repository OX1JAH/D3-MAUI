// Port of d3-color/src/index.js
namespace D3Net;

// index.js re-exports the public API; in C# every export is a method on the partial class D3:
//   color, rgb, hsl     -> D3.Color, D3.Rgb, D3.Hsl                 (Color.cs)
//   lab, hcl, lch, gray -> D3.Lab, D3.Hcl, D3.Lch, D3.Gray          (Lab.cs)
//   cubehelix           -> D3.Cubehelix                             (Cubehelix.cs)
// The returned types are the public classes Color, Rgb, Hsl, Lab, Hcl and Cubehelix.

/// <summary>
/// The d3-color exports: <see cref="Color(string?)"/>, <c>Rgb</c>, <c>Hsl</c>, <c>Lab</c>, <c>Hcl</c>, <c>Lch</c>,
/// <c>Gray</c> and <c>Cubehelix</c>. Each color factory accepts a CSS specifier string, another color, or channel
/// values (typed <c>double</c>, or runtime-typed <c>object?</c> coerced like JS unary plus).
/// </summary>
public static partial class D3
{
}
