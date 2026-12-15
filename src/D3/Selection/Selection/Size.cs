// Port of d3-selection/src/selection/size.js
namespace D3Net;

public partial class Selection
{
    /// <summary>The number of non-null nodes (selection.size).</summary>
    public int Size()
    {
        int size = 0;
        foreach (var _ in this) ++size;
        return size;
    }
}
