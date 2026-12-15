// Port of d3-delaunay/src/index.js
// export {default as Delaunay} from "./delaunay.js";
// export {default as Voronoi} from "./voronoi.js";
//
// The JS module exports the classes themselves (d3.Delaunay, d3.Voronoi); in C# they are the public classes
// D3Net.Delaunay (Delaunay.cs) and D3Net.Voronoi (Voronoi.cs). The render* methods draw into the port-wide drawing
// context D3Net.IPathContext (src/D3/Core/IPathContext.cs); JS accepts any object with the canvas-like methods
// moveTo, lineTo, closePath, arc, rect.
namespace D3Net;
