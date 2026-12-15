// Port of d3-selection/src/selection/call.js
namespace D3Net;

public partial class Selection
{
    /// <summary>Calls <paramref name="callback"/> with this selection and returns this selection (selection.call).</summary>
    public Selection Call(Action<Selection> callback)
    {
        callback(this);
        return this;
    }

    /// <summary>selection.call(f, a).</summary>
    public Selection Call<T1>(Action<Selection, T1> callback, T1 a)
    {
        callback(this, a);
        return this;
    }

    /// <summary>selection.call(f, a, b).</summary>
    public Selection Call<T1, T2>(Action<Selection, T1, T2> callback, T1 a, T2 b)
    {
        callback(this, a, b);
        return this;
    }

    /// <summary>selection.call(f, a, b, c).</summary>
    public Selection Call<T1, T2, T3>(Action<Selection, T1, T2, T3> callback, T1 a, T2 b, T3 c)
    {
        callback(this, a, b, c);
        return this;
    }

    /// <summary>selection.call(component): applies a reusable component such as an axis or a zoom behaviour.</summary>
    public Selection Call(ISelectionCallable component)
    {
        component.Invoke(this);
        return this;
    }

    /// <summary>
    /// JS <c>selection.call(f, ...args)</c> with untyped extra arguments: <paramref name="callback"/> receives this
    /// selection and the arguments array.
    /// </summary>
    public Selection Call(Action<Selection, object?[]> callback, params object?[] args)
    {
        callback(this, args);
        return this;
    }
}
