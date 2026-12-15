// Port of d3/src/index.js (the umbrella package).
// Every `export * from "d3-…"` line is covered by the module folders next to this file;
// the only export the bundle adds on its own is `version`.
namespace D3Net;

public static partial class D3
{
    /// <summary>The version of D3 this library is a port of (<c>d3.version</c>).</summary>
    public static string Version => "7.9.2";
}
