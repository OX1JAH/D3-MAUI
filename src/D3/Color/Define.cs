// Port of d3-color/src/define.js
namespace D3Net;

// define.js wires JS prototypes: define(constructor, factory, prototype) makes `x instanceof d3.rgb` work and
// extend(parent, definition) creates a prototype inheriting from Color's. In C# this is ordinary class inheritance:
// the abstract class Color (Color.cs) is the shared prototype, and Rgb, Hsl, Lab, Hcl and Cubehelix derive from
// it. `x instanceof d3.rgb` becomes `x is Rgb`, `x instanceof d3.color` becomes `x is Color`. No code is needed.
