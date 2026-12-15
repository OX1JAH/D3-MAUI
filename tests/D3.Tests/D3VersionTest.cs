// The umbrella package's own export: d3.version (expected value from node d3@7.9.2).
namespace D3Net.Tests;

public class D3VersionTest
{
    [Fact]
    public void VersionIsThePortedD3Version() => Assert.Equal("7.9.2", D3.Version);
}
