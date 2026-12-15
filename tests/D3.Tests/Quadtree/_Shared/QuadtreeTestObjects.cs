// Test helper (no JS file): typed stand-ins for the JS objects used by x-test.js and y-test.js.
using System.Collections;

namespace D3Net.Tests;

/// <summary>
/// Typed stand-in for JS objects such as <c>{x: 1, 1: 2}</c> / <c>{0: 1, y: 2}</c>: an indexable list of
/// numbers (so the default accessors <c>d[0]</c>/<c>d[1]</c> work; a missing index is NaN like JS undefined)
/// with named <c>x</c>/<c>y</c> properties. Equality is by value, mirroring deepStrictEqual in the tests.
/// </summary>
public sealed class QuadtreeObj(double x, double y, double i0, double i1) : IReadOnlyList<double>
{
    /// <summary>Named property <c>x</c> (NaN when absent).</summary>
    public double x { get; } = x;
    /// <summary>Named property <c>y</c> (NaN when absent).</summary>
    public double y { get; } = y;
    private readonly double[] items = [i0, i1];

    /// <summary>JS <c>{x: x, 1: v1}</c>.</summary>
    public static QuadtreeObj WithX(double x, double v1) => new(x, double.NaN, double.NaN, v1);
    /// <summary>JS <c>{0: v0, y: y}</c>.</summary>
    public static QuadtreeObj WithY(double v0, double y) => new(double.NaN, y, v0, double.NaN);

    /// <inheritdoc/>
    public double this[int index] => items[index];
    /// <inheritdoc/>
    public int Count => items.Length;
    /// <inheritdoc/>
    public IEnumerator<double> GetEnumerator() => ((IEnumerable<double>)items).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static bool Same(double a, double b) => a.Equals(b);
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is QuadtreeObj o && Same(x, o.x) && Same(y, o.y) && Same(items[0], o.items[0]) && Same(items[1], o.items[1]);
    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(x, y, items[0], items[1]);
}
