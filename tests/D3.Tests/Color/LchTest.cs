// Port of d3-color/test/lch-test.js
using static D3Net.Tests.ColorAsserts;

namespace D3Net.Tests;

public class ColorLchTest
{
    // it("lch(color) is equivalent to hcl(color)")
    [Fact]
    public void LchColorIsEquivalentToHclColor()
    {
        AssertHclEqual(D3.Lch("#abc"), 252.37145234745182, 11.223567114593477, 74.96879980931759, 1);
        AssertHclEqual(D3.Lch(D3.Rgb("#abc")), 252.37145234745182, 11.223567114593477, 74.96879980931759, 1);
    }

    // it("lch(l, c, h[, opacity]) is equivalent to hcl(h, c, l[, opacity])")
    [Fact]
    public void LchLchIsEquivalentToHclHcl()
    {
        AssertHclEqual(D3.Lch(74, 11, 252), 252, 11, 74, 1);
        AssertHclEqual(D3.Lch(74, 11, 252), 252, 11, 74, 1);
        AssertHclEqual(D3.Lch(74, 11, 252, null), 252, 11, 74, 1);
        AssertHclEqual(D3.Lch(74, 11, 252, null), 252, 11, 74, 1); // JS: lch(74, 11, 252, undefined)
        AssertHclEqual(D3.Lch(74, 11, 252, 0.5), 252, 11, 74, 0.5);
    }
}
