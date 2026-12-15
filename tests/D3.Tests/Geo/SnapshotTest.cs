// Port of d3-geo/test/snapshot-test.js
// Upstream renders each function of snapshots.js with node-canvas and compares the PNG with test/snapshots/<name>.png
// via pixelmatch. The core library has no canvas, so each snapshot is compared instead as the exact sequence of
// drawing calls (exact doubles), against tests/D3.Tests/Geo/data/snapshots/<name>.json recorded from the real d3-geo
// in node by gen-snapshots.mjs (same render functions, recording context): number of calls, SHA-256 of the whole
// sequence, and a sample of individual calls (for diagnostics).
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace D3Net.Tests;

public class GeoSnapshotTest
{
    private static void AssertSnapshot(string name, List<string> lines)
    {
        var file = TestPaths.Data("Geo", "data", "snapshots", name + ".json");
        Assert.True(File.Exists(file), $"{file} missing: run gen-snapshots.mjs (see its header)");
        using var doc = JsonDocument.Parse(File.ReadAllText(file));
        var root = doc.RootElement;
        foreach (var sample in root.GetProperty("samples").EnumerateArray())
        {
            var i = sample[0].GetInt32();
            Assert.True(i < lines.Count, $"{name}: only {lines.Count} calls, expected {root.GetProperty("count").GetInt32()}");
            Assert.Equal(sample[1].GetString(), lines[i]);
        }
        Assert.Equal(root.GetProperty("count").GetInt32(), lines.Count);
        var sha = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\n", lines))));
        Assert.Equal(root.GetProperty("sha256").GetString(), sha);
    }

    // it(`snapshot ${name}`) for each export of snapshots.js
    [WorldFact] public void SnapshotAzimuthalEqualArea() => AssertSnapshot("azimuthalEqualArea", GeoSnapshots.AzimuthalEqualArea());
    [WorldFact] public void SnapshotAzimuthalEquidistant() => AssertSnapshot("azimuthalEquidistant", GeoSnapshots.AzimuthalEquidistant());
    [WorldFact] public void SnapshotConicConformal() => AssertSnapshot("conicConformal", GeoSnapshots.ConicConformal());
    [WorldFact] public void SnapshotConicEqualArea() => AssertSnapshot("conicEqualArea", GeoSnapshots.ConicEqualArea());
    [WorldFact] public void SnapshotConicEquidistant() => AssertSnapshot("conicEquidistant", GeoSnapshots.ConicEquidistant());
    [WorldFact] public void SnapshotEqualEarth() => AssertSnapshot("equalEarth", GeoSnapshots.EqualEarth());
    [WorldFact] public void SnapshotEquirectangular() => AssertSnapshot("equirectangular", GeoSnapshots.Equirectangular());
    [WorldFact] public void SnapshotGnomonic() => AssertSnapshot("gnomonic", GeoSnapshots.Gnomonic());
    [WorldFact] public void SnapshotMercator() => AssertSnapshot("mercator", GeoSnapshots.Mercator());
    [WorldFact] public void SnapshotNaturalEarth1() => AssertSnapshot("naturalEarth1", GeoSnapshots.NaturalEarth1());
    [WorldFact] public void SnapshotAngleorient30() => AssertSnapshot("angleorient30", GeoSnapshots.Angleorient30());
    [WorldFact] public void SnapshotOrthographic() => AssertSnapshot("orthographic", GeoSnapshots.Orthographic());
    [WorldFact] public void SnapshotStereographic() => AssertSnapshot("stereographic", GeoSnapshots.Stereographic());
    [WorldFact] public void SnapshotTransverseMercator() => AssertSnapshot("transverseMercator", GeoSnapshots.TransverseMercator());
    [Fact] public void SnapshotAlbers() => AssertSnapshot("albers", GeoSnapshots.Albers());
    [Fact] public void SnapshotAlbersUsa() => AssertSnapshot("albersUsa", GeoSnapshots.AlbersUsa());
}
