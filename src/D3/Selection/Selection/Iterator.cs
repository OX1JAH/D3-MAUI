// Port of d3-selection/src/selection/iterator.js
namespace D3Net;

public partial class Selection
{
    private IEnumerable<DomEventTarget> Iterator()
    {
        for (int j = 0, m = _groups.Length; j < m; ++j)
        {
            var group = _groups[j];
            for (int i = 0, n = group.Length; i < n; ++i)
            {
                var node = group[i];
                if (node != null) yield return node;
            }
        }
    }
}
