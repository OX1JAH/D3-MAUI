// Port of d3-brush/test/export-test.js
using System.Reflection;

namespace D3Net.Tests;

public class BrushExportTest
{
    // it("brush methods", () => {
    //   assert.deepStrictEqual(Object.keys(d3).sort(), [
    //     "brush", "brushSelection", "brushX", "brushY"
    //   ]);
    // });
    [Fact]
    public void BrushMethods()
    {
        // The C# D3 class holds every module's exports; the d3-brush ones are the members named Brush*.
        var names = typeof(D3).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Select(m => m.Name)
            .Where(n => n.StartsWith("Brush", StringComparison.Ordinal))
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(["Brush", "BrushSelection", "BrushX", "BrushY"], names);
    }
}
