// Port of d3-hierarchy/test/pack/enclose-test.js
namespace D3Net.Tests;

public class HierarchyPackEncloseTest
{
    // https://github.com/d3/d3-hierarchy/issues/188
    // it("packEnclose(circles) handles a tricky case", ...)
    [Fact]
    public void PackEnclose_handles_a_tricky_case()
    {
        var e = D3.PackEnclose(
        [
            new PackCircle(14.5, 48.5, 7.585),
            new PackCircle(9.5, 79.5, 2.585),
            new PackCircle(15.5, 73.5, 8.585),
        ])!;
        Assert.Equal(20.790781637717107, e.R);
        Assert.Equal(12.80193548387092, e.X);
        Assert.Equal(61.59615384615385, e.Y);
    }
}
