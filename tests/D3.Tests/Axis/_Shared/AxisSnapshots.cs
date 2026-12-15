// Port of d3-axis/test/snapshots.js
namespace D3Net.Tests;

/// <summary>The snapshot builders of d3-axis's tests (each returns the root svg node).</summary>
public static class AxisSnapshots
{
    // export function axisLeftScaleLinear() {
    //   const svg = create("svg");
    //   svg.append("g").call(axisLeft(scaleLinear()));
    //   return svg.node();
    // }
    public static DomElement AxisLeftScaleLinear()
    {
        var svg = D3.Create("svg");
        svg.Append("g").Call(D3.AxisLeft(D3.ScaleLinear()));
        return (DomElement)svg.Node()!;
    }

    // export function axisLeftScaleLinearNonNumericRange() {
    //   const svg = create("svg");
    //   svg.append("g").call(axisLeft(scaleLinear().range([0, "500"])));
    //   return svg.node();
    // }
    public static DomElement AxisLeftScaleLinearNonNumericRange()
    {
        var svg = D3.Create("svg");
        svg.Append("g").Call(D3.AxisLeft(D3.ScaleLinear<object?>().Range(new object?[] { 0, "500" })));
        return (DomElement)svg.Node()!;
    }

    /// <summary>All snapshots by name (JS <c>Object.entries(snapshots)</c>).</summary>
    public static readonly IReadOnlyDictionary<string, Func<DomElement>> All = new Dictionary<string, Func<DomElement>>
    {
        ["axisLeftScaleLinear"] = AxisLeftScaleLinear,
        ["axisLeftScaleLinearNonNumericRange"] = AxisLeftScaleLinearNonNumericRange,
    };

    /// <summary>
    /// Markup with the formatting whitespace js-beautify adds removed: the <c>&lt;!DOCTYPE html&gt;</c> line and any
    /// whitespace between two tags. Axis markup has no text node that is only whitespace, and js-beautify never
    /// changes the inside of a tag or of a text node here, so this compares the serialized DOM exactly otherwise.
    /// </summary>
    public static string Normalize(string html)
    {
        html = html.Replace("\r\n", "\n");
        if (html.StartsWith("<!DOCTYPE html>", StringComparison.Ordinal)) html = html["<!DOCTYPE html>".Length..];
        return System.Text.RegularExpressions.Regex.Replace(html, @">\s+<", "><").Trim();
    }
}
