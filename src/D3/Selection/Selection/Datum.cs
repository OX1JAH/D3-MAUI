// Port of d3-selection/src/selection/datum.js
using System.Runtime.CompilerServices;

namespace D3Net;

public partial class Selection
{
    /// <summary>The datum of the first selected node (selection.datum()).</summary>
    public object? Datum() => Node()!.Datum;

    /// <summary>The datum of the first selected node as <typeparamref name="T"/>.</summary>
    public T Datum<T>() => SelectionFns.As<T>(Node()!.Datum);

    /// <summary>
    /// Sets the datum of every selected node without a join (selection.datum(value)); null removes it. A delegate
    /// is treated as a value function.
    /// </summary>
    public Selection Datum(object? value) => Property(DomEventTarget.DataPropertyName, value);

    /// <summary>Sets each node's datum to the result of <paramref name="value"/> (a null result removes it); a null function removes all data.</summary>
    [OverloadResolutionPriority(1)]
    public Selection Datum(SelectionFn<object?>? value) => Property(DomEventTarget.DataPropertyName, value);

    /// <summary>selection.datum with a <c>d =&gt; …</c> function.</summary>
    public Selection Datum(Func<object?, object?>? value) => Property(DomEventTarget.DataPropertyName, value);

    /// <summary>selection.datum with a <c>(d, i) =&gt; …</c> function.</summary>
    public Selection Datum(Func<object?, int, object?>? value) => Property(DomEventTarget.DataPropertyName, value);

    /// <summary>selection.datum with a typed current datum.</summary>
    public Selection Datum<T>(Func<T, object?>? value) => Property(DomEventTarget.DataPropertyName, value);

    /// <summary>selection.datum with a typed current datum and index.</summary>
    public Selection Datum<T>(Func<T, int, object?>? value) => Property(DomEventTarget.DataPropertyName, value);
}
