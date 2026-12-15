// Port of d3-array/src/index.js
// index.js only re-exports the module's functions (each lives in its own file, on the partial class D3) plus the
// InternMap / InternSet classes (src/D3/InternMap). The one definition it adds is the deprecated alias
// `histogram` = `bin`, ported in Bin.cs as D3.Histogram().
namespace D3Net;
