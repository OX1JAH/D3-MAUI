// Port of d3-selection/src/selection/join.js
namespace D3Net;

public partial class Selection
{
    /// <summary>
    /// Appends, updates and removes elements to match the data of the last join (selection.join): entering data get
    /// a new <paramref name="onenter"/> element appended; <paramref name="onupdate"/> (if given) is applied to the
    /// update selection; exiting elements are removed (or passed to <paramref name="onexit"/>). Returns the merged
    /// enter + update selection in data order.
    /// </summary>
    public Selection Join(string onenter, Func<Selection, ISelectionSource?>? onupdate = null, Action<Selection>? onexit = null) =>
        JoinCore(enter => enter.Append(onenter), onupdate, onexit);

    /// <summary>selection.join(enter, update, exit) with an enter callback (which may return a selection, a transition, or null).</summary>
    public Selection Join(Func<Selection, ISelectionSource?> onenter, Func<Selection, ISelectionSource?>? onupdate = null, Action<Selection>? onexit = null) =>
        JoinCore(onenter, onupdate, onexit);

    private Selection JoinCore(Func<Selection, ISelectionSource?> onenter, Func<Selection, ISelectionSource?>? onupdate, Action<Selection>? onexit)
    {
        Selection? enter = Enter(), update = this;
        var exit = Exit();
        var e = onenter(enter);
        enter = e?.Selection();
        if (onupdate != null)
        {
            var u = onupdate(update);
            update = u?.Selection();
        }
        if (onexit == null) exit.Remove(); else onexit(exit);
        return enter != null && update != null ? enter.Merge(update).Order() : update!;
    }
}
