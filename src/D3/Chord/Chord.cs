// Port of d3-chord/src/chord.js
namespace D3Net;

public static partial class D3
{
    /// <summary>
    /// Constructs a new chord layout with the default settings (undirected, not transposed).
    /// Port of <c>d3.chord()</c>.
    /// </summary>
    public static ChordLayout Chord() => new(false, false);

    /// <summary>
    /// A chord layout that transposes the input matrix: <c>matrix[i][j]</c> is read as <c>matrix[j][i]</c>.
    /// Port of <c>d3.chordTranspose()</c>.
    /// </summary>
    public static ChordLayout ChordTranspose() => new(false, true);

    /// <summary>
    /// A chord layout for unidirectional flows: the chord from i to j and the chord from j to i are separate
    /// (one-way) chords. Port of <c>d3.chordDirected()</c>.
    /// </summary>
    public static ChordLayout ChordDirected() => new(true, false);
}

/// <summary>
/// A subgroup (one end of a chord): <c>{index, startAngle, endAngle, value}</c>.
/// </summary>
public sealed class ChordSubgroup : IRibbonSubgroup
{
    /// <summary>The node (group) index i.</summary>
    public int Index { get; set; }

    /// <summary>The start angle in radians.</summary>
    public double StartAngle { get; set; }

    /// <summary>The end angle in radians.</summary>
    public double EndAngle { get; set; }

    /// <summary>The flow value <c>matrix[i][j]</c>.</summary>
    public double Value { get; set; }

    /// <summary>Chord subgroups have no <c>radius</c> property: JS <c>d.radius</c> is undefined, i.e. NaN.</summary>
    double IRibbonSubgroup.Radius => double.NaN;
}

/// <summary>
/// A chord group (the arc of one node): <c>{index, startAngle, endAngle, value}</c>.
/// </summary>
public sealed class ChordGroup
{
    /// <summary>The node index i.</summary>
    public int Index { get; set; }

    /// <summary>The start angle in radians.</summary>
    public double StartAngle { get; set; }

    /// <summary>The end angle in radians.</summary>
    public double EndAngle { get; set; }

    /// <summary>The total outgoing flow value for node i (plus the incoming flow for a directed layout).</summary>
    public double Value { get; set; }
}

/// <summary>
/// A chord: the flow between two nodes, <c>{source, target}</c>.
/// </summary>
public sealed class Chord : IRibbon<ChordSubgroup>
{
    /// <summary>The source subgroup. For an undirected layout, the larger of the two flows.</summary>
    public ChordSubgroup Source { get; set; } = null!;

    /// <summary>The target subgroup.</summary>
    public ChordSubgroup Target { get; set; } = null!;
}

/// <summary>
/// The result of a chord layout: the list of chords, carrying the groups as <see cref="Groups"/>
/// (JS: an array with an extra <c>groups</c> property).
/// </summary>
public sealed class Chords : List<Chord>
{
    /// <summary>Creates an empty chord list.</summary>
    public Chords() { }

    /// <summary>Creates a chord list with the given chords.</summary>
    public Chords(IEnumerable<Chord> chords) : base(chords) { }

    /// <summary>The groups, in node-index order (<c>chords.groups</c>).</summary>
    public List<ChordGroup> Groups { get; set; } = [];
}

/// <summary>
/// The chord layout returned by <see cref="D3.Chord"/>, <see cref="D3.ChordTranspose"/> and
/// <see cref="D3.ChordDirected"/>. Call <see cref="Invoke"/> with a square matrix.
/// </summary>
public sealed class ChordLayout
{
    private readonly bool directed;
    private readonly bool transpose;
    private double padAngle;
    private Func<double, double, double>? sortGroups;
    private Func<double, double, double>? sortSubgroups;
    private Func<Chord, Chord, double>? sortChords;
    private Func<double, double, double>? sortChordsOriginal; // JS sortChords._

    internal ChordLayout(bool directed, bool transpose)
    {
        this.directed = directed;
        this.transpose = transpose;
    }

    private static List<int> Range(int i, int j)
    {
        var r = new List<int>(Math.Max(0, j - i));
        for (var k = i; k < j; ++k) r.Add(k);
        return r;
    }

    private static Func<Chord, Chord, double> CompareValue(Func<double, double, double> compare) =>
        (a, b) => compare(a.Source.Value + a.Target.Value, b.Source.Value + b.Target.Value);

    private static double At(IReadOnlyList<IReadOnlyList<double>> matrix, int i, int j)
    {
        // JS matrix[i][j]; a missing entry is undefined → NaN in the Float64Array.
        var row = matrix[i];
        return j < row.Count ? row[j] : double.NaN;
    }

    /// <summary>
    /// Computes the chord layout for the specified square matrix of size n×n, where <c>matrix[i][j]</c> is the
    /// flow from node i to node j. Returns the list of chords; <see cref="Chords.Groups"/> holds the groups.
    /// </summary>
    public Chords Invoke(IReadOnlyList<IReadOnlyList<double>> matrix)
    {
        var n = matrix.Count;
        var groupSums = new double[n];
        var groupIndex = Range(0, n);
        var chords = new Chord?[n * n];
        var groups = new ChordGroup[n];
        double k = 0, dx;

        var m = new double[n * n];
        for (var i = 0; i < n * n; ++i)
            m[i] = transpose ? At(matrix, i % n, i / n) : At(matrix, i / n, i % n);

        double dir = directed ? 1 : 0;

        // Compute the scaling factor from value to angle in [0, 2pi].
        for (var i = 0; i < n; ++i)
        {
            double x = 0;
            for (var j = 0; j < n; ++j) x += m[i * n + j] + dir * m[j * n + i];
            k += groupSums[i] = x;
        }
        k = Js.Max(0, ChordMath.Tau - padAngle * n) / k;
        dx = k != 0 && !double.IsNaN(k) ? padAngle : ChordMath.Tau / n;

        // Compute the angles for each group and constituent chord.
        {
            double x = 0;
            if (sortGroups != null)
            {
                var sg = sortGroups;
                Js.StableSort(groupIndex, (int a, int b) => sg(groupSums[a], groupSums[b]));
            }
            foreach (var i in groupIndex)
            {
                var x0 = x;
                if (directed)
                {
                    var subgroupIndex = Range(~n + 1, n).Where(j => Js.Truthy(j < 0 ? m[~j * n + i] : m[i * n + j])).ToList();
                    if (sortSubgroups != null)
                    {
                        var ss = sortSubgroups;
                        Js.StableSort(subgroupIndex, (int a, int b) => ss(a < 0 ? -m[~a * n + i] : m[i * n + a], b < 0 ? -m[~b * n + i] : m[i * n + b]));
                    }
                    foreach (var j in subgroupIndex)
                    {
                        if (j < 0)
                        {
                            var chord = chords[~j * n + i] ??= new Chord();
                            var start = x;
                            chord.Target = new ChordSubgroup { Index = i, StartAngle = start, EndAngle = x += m[~j * n + i] * k, Value = m[~j * n + i] };
                        }
                        else
                        {
                            var chord = chords[i * n + j] ??= new Chord();
                            var start = x;
                            chord.Source = new ChordSubgroup { Index = i, StartAngle = start, EndAngle = x += m[i * n + j] * k, Value = m[i * n + j] };
                        }
                    }
                    groups[i] = new ChordGroup { Index = i, StartAngle = x0, EndAngle = x, Value = groupSums[i] };
                }
                else
                {
                    var subgroupIndex = Range(0, n).Where(j => Js.Truthy(m[i * n + j]) || Js.Truthy(m[j * n + i])).ToList();
                    if (sortSubgroups != null)
                    {
                        var ss = sortSubgroups;
                        Js.StableSort(subgroupIndex, (int a, int b) => ss(m[i * n + a], m[i * n + b]));
                    }
                    foreach (var j in subgroupIndex)
                    {
                        Chord chord;
                        if (i < j)
                        {
                            chord = chords[i * n + j] ??= new Chord();
                            var start = x;
                            chord.Source = new ChordSubgroup { Index = i, StartAngle = start, EndAngle = x += m[i * n + j] * k, Value = m[i * n + j] };
                        }
                        else
                        {
                            chord = chords[j * n + i] ??= new Chord();
                            var start = x;
                            chord.Target = new ChordSubgroup { Index = i, StartAngle = start, EndAngle = x += m[i * n + j] * k, Value = m[i * n + j] };
                            if (i == j) chord.Source = chord.Target;
                        }
                        if (chord.Source is not null && chord.Target is not null && chord.Source.Value < chord.Target.Value)
                        {
                            var source = chord.Source;
                            chord.Source = chord.Target;
                            chord.Target = source;
                        }
                    }
                    groups[i] = new ChordGroup { Index = i, StartAngle = x0, EndAngle = x, Value = groupSums[i] };
                }
                x += dx;
            }
        }

        // Remove empty chords.
        var result = new Chords(chords.Where(c => c is not null)!) { Groups = [.. groups] };
        if (sortChords != null) Js.StableSort(result, sortChords);
        return result;
    }

    /// <summary>Returns the pad angle (the gap between adjacent groups, in radians). Defaults to 0.</summary>
    public double PadAngle() => padAngle;

    /// <summary>Sets the pad angle to <c>max(0, angle)</c> and returns this layout.</summary>
    public ChordLayout PadAngle(double angle)
    {
        padAngle = Js.Max(0, angle);
        return this;
    }

    /// <summary>Returns the group comparator, or null (the default: groups are not sorted).</summary>
    public Func<double, double, double>? SortGroups() => sortGroups;

    /// <summary>
    /// Sets the group comparator (comparing the groups' total values) and returns this layout; null disables sorting.
    /// </summary>
    public ChordLayout SortGroups(Func<double, double, double>? compare)
    {
        sortGroups = compare;
        return this;
    }

    /// <summary>Returns the subgroup comparator, or null (the default).</summary>
    public Func<double, double, double>? SortSubgroups() => sortSubgroups;

    /// <summary>
    /// Sets the subgroup comparator (comparing the subgroups' values, i.e. <c>matrix[i][j]</c>) and returns this
    /// layout; null disables sorting.
    /// </summary>
    public ChordLayout SortSubgroups(Func<double, double, double>? compare)
    {
        sortSubgroups = compare;
        return this;
    }

    /// <summary>Returns the chord comparator, or null (the default).</summary>
    public Func<double, double, double>? SortChords() => sortChordsOriginal;

    /// <summary>
    /// Sets the chord comparator (comparing <c>source.value + target.value</c> of two chords; this determines the
    /// z-order of the chords) and returns this layout; null disables sorting.
    /// </summary>
    public ChordLayout SortChords(Func<double, double, double>? compare)
    {
        if (compare == null)
        {
            sortChords = null;
            sortChordsOriginal = null;
        }
        else
        {
            sortChords = CompareValue(compare);
            sortChordsOriginal = compare;
        }
        return this;
    }
}
