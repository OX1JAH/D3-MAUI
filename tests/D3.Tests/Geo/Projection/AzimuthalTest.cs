// Port of d3-geo/test/projection/azimuthal-test.js
namespace D3Net.Tests;

public class GeoProjectionAzimuthalTest
{
    // it("azimuthal projections don't crash on the antipode")
    [Fact]
    public void AzimuthalProjectionsDontCrashOnTheAntipode()
    {
        foreach (var p in new[]
        {
            D3.GeoAzimuthalEqualArea().Invoke([180, 0]),
            D3.GeoAzimuthalEqualArea().Invoke([-180, 0]),
            D3.GeoAzimuthalEquidistant().Invoke([180, 0])
        })
        {
            Assert.True(Math.Abs(p[0]) < double.PositiveInfinity);
            Assert.True(Math.Abs(p[1]) < double.PositiveInfinity);
        }
    }
}
