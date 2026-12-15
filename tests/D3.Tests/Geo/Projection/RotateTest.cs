// Port of d3-geo/test/projection/rotate-test.js
using static D3Net.Tests.GeoAsserts;

namespace D3Net.Tests;

public class GeoProjectionRotateTest
{
    // it("a rotation of a degenerate polygon should not break")
    [Fact]
    public void ARotationOfADegeneratePolygonShouldNotBreak()
    {
        var projection = D3.GeoMercator().Rotate([-134.300, 25.776]).Scale(750).Translate([0, 0]);
        AssertPathEqual(D3.GeoPath(projection).Invoke(GeoJson.Parse("""
            {
              "type": "Polygon",
              "coordinates": [
                [
                  [125.67351590459046, -14.17673705310531],
                  [125.67351590459046, -14.173276873687367],
                  [125.67351590459046, -14.173276873687367],
                  [125.67351590459046, -14.169816694269425],
                  [125.67351590459046, -14.17673705310531]
                ]
              ]
            }
            """)), "M-111.644162,-149.157654L-111.647235,-149.203744L-111.647235,-149.203744L-111.650307,-149.249835Z");
    }
}
