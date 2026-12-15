// Port of d3-hierarchy/test/pack/siblings-test.js
namespace D3Net.Tests;

public class HierarchyPackSiblingsTest
{
    // it("packSiblings(circles) produces a non-overlapping layout of circles", ...)
    [Fact]
    public void PackSiblings_produces_a_non_overlapping_layout_of_circles()
    {
        Permute(new double[] { 100, 200, 500, 70, 3 }.Select(CircleValue).ToList(), p => { if (IntersectsAny(D3.PackSiblings(p))) Assert.Fail(string.Join(",", p.Select(c => Js.NumberToString(c.R)))); });
        Permute(new double[] { 3, 30, 50, 400, 600 }.Select(CircleValue).ToList(), p => { if (IntersectsAny(D3.PackSiblings(p))) Assert.Fail(string.Join(",", p.Select(c => Js.NumberToString(c.R)))); });
        Permute(new double[] { 1, 1, 3, 30, 50, 400, 600 }.Select(CircleValue).ToList(), p => { if (IntersectsAny(D3.PackSiblings(p))) Assert.Fail(string.Join(",", p.Select(c => Js.NumberToString(c.R)))); });
        Assert.False(IntersectsAny(D3.PackSiblings(new[] { 0.24155803737254639, 0.06349736576607135, 0.4721808601742349, 0.7469141449305542, 1.6399276349079663 }.Select(CircleRadius).ToList())));
        Assert.False(IntersectsAny(D3.PackSiblings(new double[] { 2, 9071, 79, 51, 325, 867, 546, 19773, 371, 16, 165781, 10474, 6928, 40201, 31062, 14213, 8626, 12, 299, 1075, 98918, 4738, 664, 2694, 2619, 51237, 21431, 99, 5920, 1117, 321, 519162, 33559, 234, 4207 }.Select(CircleValue).ToList())));
        Assert.False(IntersectsAny(D3.PackSiblings(new[] { 0.3371386860049076, 58.65337373332081, 2.118883785686244, 1.7024669121097333, 5.834919697833051, 8.949453403094978, 6.792586534702093, 105.30490014617664, 6.058936212213754, 0.9535722042975694, 313.7636051642043 }.Select(CircleRadius).ToList())));
        Assert.False(IntersectsAny(D3.PackSiblings(new[] { 6.26551789195159, 1.707773433636342, 9.43220282933871, 9.298909705475646, 5.753163715613753, 8.882383159012575, 0.5819319661882536, 2.0234859171687747, 2.096171518434433, 9.762727931304937 }.Select(CircleRadius).ToList())));
        Assert.False(IntersectsAny(D3.PackSiblings(new[] { 9.153035316963035, 9.86048622524424, 8.3974499571329, 7.8338007571397865, 8.78260490259886, 6.165829618300345, 7.134819943097564, 7.803701771392344, 5.056638985134191, 7.424601077645588, 8.538658023474753, 2.4616388562274896, 0.5444633747829343, 9.005740508584667 }.Select(CircleRadius).ToList())));
        Assert.False(IntersectsAny(D3.PackSiblings(new[] { 2.23606797749979, 52.07088264296293, 5.196152422706632, 20.09975124224178, 357.11557267679996, 4.898979485566356, 14.7648230602334, 17.334875731491763 }.Select(CircleRadius).ToList())));
    }

    // it("packSiblings(circles) can successfully pack a circle with a tiny radius", ...)
    [Fact]
    public void PackSiblings_can_successfully_pack_a_circle_with_a_tiny_radius()
    {
        Assert.False(IntersectsAny(D3.PackSiblings(new[]
        {
            0.5672035864083508,
            0.6363498687452267,
            0.5628456216244132,
            1.5619458670239148,
            1.5658933259424268,
            0.9195955097595698,
            0.4747083763630309,
            0.38341282734497434,
            1.3475593361729394,
            0.7492342961633259,
            1.0716990115071823,
            0.31686823341701664,
            2.8766442376551415e-7
        }.Select(CircleRadius).ToList())));
    }

    // it("packSiblings accepts large circles", ...)
    [Fact]
    public void PackSiblings_accepts_large_circles()
    {
        AssertCircles(D3.PackSiblings(new List<PackCircle> { new(1e+11), new(1), new(1) }),
            (1e+11, 0, 0), (1, 1e+11 + 1, 0), (1, 1e+11 + 1, 2));
        AssertCircles(D3.PackSiblings(new List<PackCircle> { new(1e+16), new(1), new(1) }),
            (1e+16, 0, 0), (1, 1e+16 + 1, 0), (1, 1e+16 + 1, 2));
    }

    private static void AssertCircles(List<PackCircle> actual, params (double r, double x, double y)[] expected) =>
        Assert.Equal(expected, actual.Select(c => (c.R, c.X, c.Y)).ToArray());

    private static void Swap<T>(List<T> array, int i, int j) => (array[i], array[j]) = (array[j], array[i]);

    private static void Permute<T>(List<T> array, Action<List<T>> f, int? n = null)
    {
        var m = n ?? array.Count;
        if (m == 1) { f(array); return; }
        for (var i = 0; i < m - 1; ++i)
        {
            Permute(array, f, m - 1);
            Swap(array, (m & 1) != 0 ? 0 : i, m - 1);
        }
        Permute(array, f, m - 1);
    }

    private static PackCircle CircleValue(double value) => new(Math.Sqrt(value));

    private static PackCircle CircleRadius(double radius) => new(radius);

    private static bool IntersectsAny(List<PackCircle> circles)
    {
        for (int i = 0, n = circles.Count; i < n; ++i)
        {
            for (int j = i + 1; j < n; ++j)
            {
                if (Intersects(circles[i], circles[j]))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private static bool Intersects(PackCircle a, PackCircle b)
    {
        double dr = a.R + b.R - 1e-6, dx = b.X - a.X, dy = b.Y - a.Y;
        return dr > 0 && dr * dr > dx * dx + dy * dy;
    }
}
