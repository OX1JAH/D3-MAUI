// Port of d3-drag/test/export-test.js
using System.Reflection;

namespace D3Net.Tests;

public class DragExportTest
{
    // it("drag methods", () => {
    //   assert.deepStrictEqual(Object.keys(d3), ["drag", "dragDisable", "dragEnable"]);
    // });
    [Fact]
    public void DragMethods()
    {
        // The C# D3 class holds every module's exports; the d3-drag ones are the members named Drag*.
        var names = typeof(D3).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(m => m.Name)
            .Where(n => n.StartsWith("Drag", StringComparison.Ordinal))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(["Drag", "DragDisable", "DragEnable"], names);
    }
}
