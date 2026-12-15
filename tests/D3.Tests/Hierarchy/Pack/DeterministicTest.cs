// Port of d3-hierarchy/test/pack/deterministic-test.js
namespace D3Net.Tests;

public class HierarchyPackDeterministicTest
{
    // it("pack is deterministic", ...)
    [Fact]
    public void Pack_is_deterministic()
    {
        var paths = new[] { 41, 41, 11, 11, 4, 4 }
            .SelectMany((n, i) => Enumerable.Range(0, n).Select(j => (i, j)))
            .Select(p => $"/{p.i}/{p.i}-{p.j}")
            .ToList();
        var data = D3.Stratify<string>().Path(d => d).Invoke(paths);
        var packer = D3.Pack().Size([100, 100]).Padding(0);
        var pack1 = packer.Invoke(D3.Hierarchy(data, d => d.Children).Count());
        for (var i = 0; i < 40; ++i)
        {
            AssertDeepEqual(packer.Invoke(D3.Hierarchy(data, d => d.Children).Count()), pack1);
        }
    }

    // assert.deepStrictEqual on two hierarchies built from the same data: same structure, same data objects, and
    // identical numbers (Object.is) in every field.
    private static void AssertDeepEqual<T>(HierarchyNode<T> actual, HierarchyNode<T> expected)
    {
        Assert.True(ReferenceEquals(expected.Data, actual.Data));
        Assert.Equal(expected.Depth, actual.Depth);
        Assert.Equal(expected.Height, actual.Height);
        Assert.Equal(expected.Value, actual.Value);
        Assert.Equal(expected.Id, actual.Id);
        foreach (var (a, e) in new[] { (actual.X, expected.X), (actual.Y, expected.Y), (actual.R, expected.R), (actual.X0, expected.X0), (actual.Y0, expected.Y0), (actual.X1, expected.X1), (actual.Y1, expected.Y1) })
            Assert.Equal(BitConverter.DoubleToInt64Bits(e), BitConverter.DoubleToInt64Bits(a));
        Assert.Equal(expected.Children == null, actual.Children == null);
        if (expected.Children != null)
        {
            Assert.Equal(expected.Children.Count, actual.Children!.Count);
            for (var i = 0; i < expected.Children.Count; ++i) AssertDeepEqual(actual.Children[i], expected.Children[i]);
        }
    }
}
