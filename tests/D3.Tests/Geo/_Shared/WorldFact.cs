namespace D3Net.Tests;

/// <summary>
/// A [Fact] for tests that use world-atlas@1.1.4 <c>world/50m.json</c> (upstream reads it from
/// <c>node_modules/world-atlas/world/50m.json</c>). That package is not installed in d3-main/node_modules and could
/// not be downloaded, so the file is expected at <c>tests/D3.Tests/Geo/data/world-50m.json</c>; the test is skipped
/// while it is missing and runs automatically once it is provided.
/// </summary>
public sealed class WorldFactAttribute : FactAttribute
{
    public WorldFactAttribute()
    {
        if (!GeoTestData.HasWorld50m)
            Skip = "Needs world-atlas@1.1.4 world/50m.json (not installed in d3-main/node_modules; no network): put it at tests/D3.Tests/Geo/data/world-50m.json";
    }
}
