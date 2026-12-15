// Port of d3-chord/test/asserts.js (assertInDelta), specialised to chord layout results.
namespace D3Net.Tests;

/// <summary>Helpers for d3-chord tests.</summary>
public static class ChordAsserts
{
    /// <summary>JS inDeltaNumber: <c>actual &gt;= expected - delta &amp;&amp; actual &lt;= expected + delta</c>.</summary>
    public static void AssertInDelta(double actual, double expected, double delta = 1e-6) =>
        Assert.True(actual >= expected - delta && actual <= expected + delta, $"{Js.NumberToString(actual)} should be within {Js.NumberToString(delta)} of {Js.NumberToString(expected)}");

    /// <summary>Expected group / subgroup tuple <c>{index, startAngle, endAngle, value}</c>.</summary>
    public readonly record struct G(int Index, double StartAngle, double EndAngle, double Value);

    /// <summary>assertInDelta(chords.groups, [...]).</summary>
    public static void AssertGroups(IReadOnlyList<ChordGroup> actual, params G[] expected)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var i = 0; i < expected.Length; ++i)
        {
            AssertInDelta(actual[i].Index, expected[i].Index);
            AssertInDelta(actual[i].StartAngle, expected[i].StartAngle);
            AssertInDelta(actual[i].EndAngle, expected[i].EndAngle);
            AssertInDelta(actual[i].Value, expected[i].Value);
        }
    }

    /// <summary>assertInDelta(subgroup, {...}).</summary>
    public static void AssertSubgroup(ChordSubgroup actual, G expected)
    {
        AssertInDelta(actual.Index, expected.Index);
        AssertInDelta(actual.StartAngle, expected.StartAngle);
        AssertInDelta(actual.EndAngle, expected.EndAngle);
        AssertInDelta(actual.Value, expected.Value);
    }

    /// <summary>assertInDelta(chords, [{source, target}, ...]).</summary>
    public static void AssertChords(IReadOnlyList<Chord> actual, params (G Source, G Target)[] expected)
    {
        Assert.Equal(expected.Length, actual.Count);
        for (var i = 0; i < expected.Length; ++i)
        {
            AssertSubgroup(actual[i].Source, expected[i].Source);
            AssertSubgroup(actual[i].Target, expected[i].Target);
        }
    }
}
