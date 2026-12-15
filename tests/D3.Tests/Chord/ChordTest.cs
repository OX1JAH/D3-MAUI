// Port of d3-chord/test/chord-test.js
using static D3Net.Tests.ChordAsserts;

namespace D3Net.Tests;

public class ChordChordTest
{
    // From http://mkweb.bcgsc.ca/circos/guide/tables/
    private static readonly double[][] matrix =
    [
        [11975,  5871, 8916, 2868],
        [ 1951, 10048, 2060, 6171],
        [ 8010, 16145, 8090, 8045],
        [ 1013,   990,  940, 6907]
    ];

    // it("chord() has the expected defaults", ...)
    [Fact]
    public void Chord_has_the_expected_defaults()
    {
        var c = D3.Chord();
        Assert.Equal(0, c.PadAngle());
        Assert.Null(c.SortGroups());
        Assert.Null(c.SortSubgroups());
        Assert.Null(c.SortChords());
        var chords = c.Invoke(matrix);
        AssertGroups(chords.Groups,
            new(0, 0.0000000, 1.8617078, 29630),
            new(1, 1.8617078, 3.1327961, 20230),
            new(2, 3.1327961, 5.6642915, 40290),
            new(3, 5.6642915, 6.2831853,  9850));
        AssertChords(chords,
            (new(0, 0.0000000, 0.7524114, 11975), new(0, 0.0000000, 0.7524114, 11975)),
            (new(0, 0.7524114, 1.1212972,  5871), new(1, 1.8617078, 1.9842927,  1951)),
            (new(0, 1.1212972, 1.6815060,  8916), new(2, 3.1327961, 3.6360793,  8010)),
            (new(0, 1.6815060, 1.8617078,  2868), new(3, 5.6642915, 5.7279402,  1013)),
            (new(1, 1.9842927, 2.6156272, 10048), new(1, 1.9842927, 2.6156272, 10048)),
            (new(2, 3.6360793, 4.6504996, 16145), new(1, 2.6156272, 2.7450608,  2060)),
            (new(1, 2.7450608, 3.1327961,  6171), new(3, 5.7279402, 5.7901437,   990)),
            (new(2, 4.6504996, 5.1588092,  8090), new(2, 4.6504996, 5.1588092,  8090)),
            (new(2, 5.1588092, 5.6642915,  8045), new(3, 5.7901437, 5.8492056,   940)),
            (new(3, 5.8492056, 6.2831853,  6907), new(3, 5.8492056, 6.2831853,  6907)));
    }

    // it("chord.padAngle(angle) sets the pad angle", ...)
    [Fact]
    public void Chord_padAngle_sets_the_pad_angle()
    {
        var c = D3.Chord().SortSubgroups((a, b) => b - a);
        Assert.Same(c, c.PadAngle(0.05));
        Assert.Equal(0.05, c.PadAngle());
        var chords = c.Invoke(matrix);
        AssertGroups(chords.Groups,
            new(0, 0.0000000, 1.80244780, 29630),
            new(1, 1.8524478, 3.08307619, 20230),
            new(2, 3.1330761, 5.58399155, 40290),
            new(3, 5.6339915, 6.23318530,  9850));
        AssertChords(chords,
            (new(0, 0.0000000, 0.7284614, 11975), new(0, 0.0000000, 0.7284614, 11975)),
            (new(0, 1.2708382, 1.6279820,  5871), new(1, 2.9643932, 3.0830761,  1951)),
            (new(0, 0.7284614, 1.2708382,  8916), new(2, 5.0967284, 5.5839915,  8010)),
            (new(0, 1.6279820, 1.8024478,  2868), new(3, 6.0541571, 6.1157798,  1013)),
            (new(1, 1.8524478, 2.4636862, 10048), new(1, 1.8524478, 2.4636862, 10048)),
            (new(2, 3.1330761, 4.1152064, 16145), new(1, 2.8390796, 2.9643932,  2060)),
            (new(1, 2.4636862, 2.8390796,  6171), new(3, 6.1157798, 6.1760033,   990)),
            (new(2, 4.1152064, 4.6073361,  8090), new(2, 4.1152064, 4.6073361,  8090)),
            (new(2, 4.6073361, 5.0967284,  8045), new(3, 6.1760033, 6.2331853,   940)),
            (new(3, 5.6339915, 6.0541571,  6907), new(3, 5.6339915, 6.0541571,  6907)));
    }
}
