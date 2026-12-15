// Port of d3-scale-chromatic/test/index-test.js
using System.Reflection;

namespace D3Net.Tests;

public class ScaleChromaticIndexTest
{
    // The d3-scale-chromatic exports as C# members of D3: every Scheme* property, and every Interpolate* property whose
    // type is Func<double, string> (d3-interpolate's exports are methods or properties of other delegate types).
    // Names are mapped back to JS (first letter lower-cased).
    internal static string[] ExportedNames() =>
        typeof(D3).GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(p => p.Name.StartsWith("Scheme", StringComparison.Ordinal)
                || (p.Name.StartsWith("Interpolate", StringComparison.Ordinal) && p.PropertyType == typeof(Func<double, string>)))
            .Select(p => char.ToLowerInvariant(p.Name[0]) + p.Name[1..])
            .Order(StringComparer.Ordinal)
            .ToArray();

    // it("exports the expected schemes", () => { assert.deepStrictEqual(Object.keys(d3).sort(), [ … ]); });
    [Fact]
    public void ExportsTheExpectedSchemes()
    {
        Assert.Equal(new[]
        {
            "interpolateBlues",
            "interpolateBrBG",
            "interpolateBuGn",
            "interpolateBuPu",
            "interpolateCividis",
            "interpolateCool",
            "interpolateCubehelixDefault",
            "interpolateGnBu",
            "interpolateGreens",
            "interpolateGreys",
            "interpolateInferno",
            "interpolateMagma",
            "interpolateOrRd",
            "interpolateOranges",
            "interpolatePRGn",
            "interpolatePiYG",
            "interpolatePlasma",
            "interpolatePuBu",
            "interpolatePuBuGn",
            "interpolatePuOr",
            "interpolatePuRd",
            "interpolatePurples",
            "interpolateRainbow",
            "interpolateRdBu",
            "interpolateRdGy",
            "interpolateRdPu",
            "interpolateRdYlBu",
            "interpolateRdYlGn",
            "interpolateReds",
            "interpolateSinebow",
            "interpolateSpectral",
            "interpolateTurbo",
            "interpolateViridis",
            "interpolateWarm",
            "interpolateYlGn",
            "interpolateYlGnBu",
            "interpolateYlOrBr",
            "interpolateYlOrRd",
            "schemeAccent",
            "schemeBlues",
            "schemeBrBG",
            "schemeBuGn",
            "schemeBuPu",
            "schemeCategory10",
            "schemeDark2",
            "schemeGnBu",
            "schemeGreens",
            "schemeGreys",
            "schemeObservable10",
            "schemeOrRd",
            "schemeOranges",
            "schemePRGn",
            "schemePaired",
            "schemePastel1",
            "schemePastel2",
            "schemePiYG",
            "schemePuBu",
            "schemePuBuGn",
            "schemePuOr",
            "schemePuRd",
            "schemePurples",
            "schemeRdBu",
            "schemeRdGy",
            "schemeRdPu",
            "schemeRdYlBu",
            "schemeRdYlGn",
            "schemeReds",
            "schemeSet1",
            "schemeSet2",
            "schemeSet3",
            "schemeSpectral",
            "schemeTableau10",
            "schemeYlGn",
            "schemeYlGnBu",
            "schemeYlOrBr",
            "schemeYlOrRd",
        }, ExportedNames());
    }
}
