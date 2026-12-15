// Part of the C# element tree (src/D3/Dom) — the JS global `document` as seen from D3 code.
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// The global document — what D3's JavaScript calls <c>document</c> (used by <c>D3.Select(string)</c>,
    /// <c>D3.SelectAll(string)</c>, <c>D3.Create</c>, <c>D3.Selection()</c>). Same as <see cref="DomDocument.Global"/>:
    /// the document installed for the current async flow by <see cref="DomDocument.UseGlobal"/>, else the process-wide
    /// default. Setting it replaces the process-wide default.
    /// </summary>
    public static DomDocument Document
    {
        get => DomDocument.Global;
        set => DomDocument.Global = value;
    }
}
