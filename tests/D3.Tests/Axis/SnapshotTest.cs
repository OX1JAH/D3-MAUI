// Port of d3-axis/test/snapshot-test.js
namespace D3Net.Tests;

// @vitest-environment jsdom: SelectionJsdomTest installs a fresh global document per test.
public class AxisSnapshotTest : SelectionJsdomTest
{
    public static TheoryData<string> Names => [.. AxisSnapshots.All.Keys];

    // for (const [name, snapshot] of Object.entries(snapshots)) {
    //   it(`snapshot ${name}`, async () => {
    //     const node = await snapshot();
    //     const actual = `<!DOCTYPE html>\n${beautify.html(node.outerHTML, {indent_size: 2})}`;
    //     const outfile = resolve("./test/snapshots", `${basename(name, ".js")}.html`);
    //     ...
    //     assert(actual === expected, `${name} must match snapshot …`);
    // The expected files are the upstream snapshots, copied unchanged. js-beautify is not available in .NET, so both
    // sides are compared with the formatting whitespace removed (AxisSnapshots.Normalize).
    [Theory]
    [MemberData(nameof(Names))]
    public void Snapshot(string name)
    {
        var node = AxisSnapshots.All[name]();
        var actual = node.OuterHTML;
        var expected = File.ReadAllText(TestPaths.Data("Axis", "snapshots", name + ".html"));
        Assert.Equal(AxisSnapshots.Normalize(expected), AxisSnapshots.Normalize(actual));
        // The serializer output itself has no formatting whitespace to remove.
        Assert.Equal(AxisSnapshots.Normalize(actual), actual);
    }
}
