// Lives in Core (moved from src/D3/InternMap by the orchestrator) so Core's JsDate can implement it.
namespace D3Net;

/// <summary>
/// The C# counterpart of the JavaScript <c>valueOf()</c> protocol. Objects implementing it are interned by
/// <see cref="InternMap{TKey,TValue}"/> / <see cref="InternSet{T}"/> using the primitive value returned by
/// <see cref="ValueOf"/>, and are coerced through it by the JS-semantics comparisons in d3-array.
/// </summary>
public interface IValueOf
{
    /// <summary>Returns the primitive value of this object (like JavaScript <c>Object.prototype.valueOf</c>).</summary>
    object? ValueOf();
}
