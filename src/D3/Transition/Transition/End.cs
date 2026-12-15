// Port of d3-transition/src/transition/end.js
namespace D3Net;

public partial class Transition
{
    // JS pushes {value: …} entries without a name; a name containing a space can never be addressed by a typename.
    private const string EndEntryName = " ";

    /// <summary>
    /// Returns a task that completes when every selected element finishes this transition (transition.end(); JS returns
    /// a Promise). If the transition on any element is cancelled or interrupted, the task is cancelled (JS: the promise
    /// rejects), so awaiting it throws <see cref="TaskCanceledException"/>. An empty transition completes immediately.
    /// If registering fails (e.g. the transition is already running: "too late; already running"), the task faults
    /// with that exception instead of throwing, as a JS promise executor would. Continuations never run
    /// synchronously inside the timer callback (like promise reactions, they are queued).
    /// </summary>
    public Task End()
    {
        Dispatch? on0 = null, on1 = null;
        var that = this;
        int id = that._id, size = that.Size();
        var promise = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            var cancel = new DispatchEntry(EndEntryName, (_, _) => promise.TrySetCanceled());
            var end = new DispatchEntry(EndEntryName, (_, _) => { if (--size == 0) promise.TrySetResult(); });

            that.Each((node, _, _, _) =>
            {
                var schedule = TransitionScheduler.Set(node, id);
                var on = schedule.On;

                // If this node shared a dispatch with the previous node,
                // just assign the updated shared dispatch and we’re done!
                // Otherwise, copy-on-write.
                if (!ReferenceEquals(on, on0))
                {
                    on1 = (on0 = on).Copy();
                    on1._["cancel"].Add(cancel);
                    on1._["interrupt"].Add(cancel);
                    on1._["end"].Add(end);
                }

                schedule.On = on1!;
            });

            // The selection was empty, resolve end immediately
            if (size == 0) promise.TrySetResult();
        }
        catch (Exception e)
        {
            promise.TrySetException(e);
        }
        return promise.Task;
    }
}
