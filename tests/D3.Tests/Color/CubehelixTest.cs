// Port of d3-color/test/cubehelix-test.js
namespace D3Net.Tests;

public class ColorCubehelixTest
{
    // it("cubehelix(…) returns an instance of cubehelix and color")
    [Fact]
    public void CubehelixReturnsAnInstanceOfCubehelixAndColor()
    {
        object c = D3.Cubehelix("steelblue");
        Assert.True(c is Cubehelix);
        Assert.True(c is Color);
    }
}
