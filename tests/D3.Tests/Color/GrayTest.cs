// Port of d3-color/test/gray-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorGrayTest
{
    // it("gray(l[, opacity]) is an alias for lab(l, 0, 0[, opacity])")
    [Fact]
    public void GrayIsAnAliasForLab()
    {
        AssertLabEqual(D3.Gray(120), 120, 0, 0, 1);
        AssertLabEqual(D3.Gray(120, 0.5), 120, 0, 0, 0.5);
        AssertLabEqual(D3.Gray(120, null), 120, 0, 0, 1);
        AssertLabEqual(D3.Gray(120, null), 120, 0, 0, 1); // JS: gray(120, undefined)
    }
}
