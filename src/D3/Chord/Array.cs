// Port of d3-chord/src/array.js
namespace D3Net;

// JS: export var slice = Array.prototype.slice;
// ribbon.js uses slice.call(arguments) to copy the generator's argument list so that the first argument can be
// replaced by the source/target subgroup. In C# the generator's arguments are a fixed (datum, index) pair, so the
// copy is made by passing (subgroup, index) directly; no helper is needed (see Ribbon.cs).
