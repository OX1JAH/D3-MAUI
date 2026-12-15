// Port of d3-hierarchy/src/index.js
namespace D3Net;

// JS index.js only re-exports. C# equivalents:
//   cluster            → D3.Cluster()                      (Cluster.cs)
//   hierarchy, Node    → D3.Hierarchy(...), HierarchyNode<T> (Hierarchy/Index.cs)
//   pack               → D3.Pack()                         (Pack/Index.cs)
//   packSiblings       → D3.PackSiblings(circles)          (Pack/Siblings.cs)
//   packEnclose        → D3.PackEnclose(circles)           (Pack/Enclose.cs)
//   partition          → D3.Partition()                    (Partition.cs)
//   stratify           → D3.Stratify() / D3.Stratify<T>()  (Stratify.cs)
//   tree               → D3.Tree()                         (Tree.cs)
//   treemap            → D3.Treemap()                      (Treemap/Index.cs)
//   treemapBinary      → D3.TreemapBinary                  (Treemap/Binary.cs)
//   treemapDice        → D3.TreemapDice                    (Treemap/Dice.cs)
//   treemapSlice       → D3.TreemapSlice                   (Treemap/Slice.cs)
//   treemapSliceDice   → D3.TreemapSliceDice               (Treemap/SliceDice.cs)
//   treemapSquarify    → D3.TreemapSquarify                (Treemap/Squarify.cs)
//   treemapResquarify  → D3.TreemapResquarify              (Treemap/Resquarify.cs)
