// Port of d3-transition/src/transition/schedule.js
using System.Collections;

namespace D3Net;

/// <summary>
/// The states of a transition schedule (JS <c>CREATED</c> … <c>ENDED</c> exported by <c>schedule.js</c>). A schedule
/// moves strictly forward: created → scheduled (its timer fired once, the delay is now known) → starting (the
/// <c>start</c> event is being dispatched) → started (tweens initialized, waiting for the first tick) → running →
/// ending (the last tick, <c>end</c> being dispatched) → ended.
/// </summary>
public static class TransitionState
{
    /// <summary>Created; the delay, duration, easing, tweens and listeners may still be changed.</summary>
    public const int Created = 0;

    /// <summary>Scheduled: the delay is fixed; <c>start</c> listeners can no longer be added.</summary>
    public const int Scheduled = 1;

    /// <summary>The <c>start</c> event is being dispatched.</summary>
    public const int Starting = 2;

    /// <summary>Started: tweens are initialized; the first tick is pending.</summary>
    public const int Started = 3;

    /// <summary>Running: ticking every frame; timing and tweens are frozen.</summary>
    public const int Running = 4;

    /// <summary>The final tick (t = 1) and the <c>end</c> event.</summary>
    public const int Ending = 5;

    /// <summary>Ended, interrupted or cancelled.</summary>
    public const int Ended = 6;
}

/// <summary>A named tween of a schedule (JS <c>{name, value}</c>): <see cref="Value"/> is the tween factory as passed.</summary>
public sealed class TransitionTween
{
    internal TransitionTween(string name, Delegate value, SelectionFn<object?> invoke)
    {
        Name = name;
        Value = value;
        Invoke = invoke;
    }

    /// <summary>The tween name (e.g. <c>"attr.fill"</c>, <c>"style.color"</c>, <c>"text"</c>).</summary>
    public string Name { get; }

    /// <summary>The tween factory exactly as registered (what <see cref="Transition.Tween(string)"/> returns).</summary>
    public Delegate Value { get; }

    /// <summary>The factory in its full shape, JS <c>value.call(node, d, i, group)</c>; returns the tween function or null.</summary>
    internal SelectionFn<object?> Invoke { get; }
}

/// <summary>
/// The per-node, per-transition schedule (JS <c>node.__transition[id]</c>): name, index and group (the context for
/// callbacks), the event dispatcher, the tweens, the timing (time, delay, duration, ease), the timer and the state.
/// The fields are public and mutable like the JS object; use the transition's methods to change them.
/// </summary>
public sealed class TransitionSchedule
{
    /// <summary>The transition name (null for the default name).</summary>
    public string? Name;

    /// <summary>The node's index in <see cref="Group"/> (passed to callbacks).</summary>
    public int Index;

    /// <summary>The node's group (passed to callbacks).</summary>
    public IReadOnlyList<DomEventTarget?> Group = [];

    /// <summary>The event dispatcher: <c>start</c>, <c>end</c>, <c>cancel</c>, <c>interrupt</c> (copied on write).</summary>
    public Dispatch On = null!;

    /// <summary>The tweens, in registration order (the array is copied on write).</summary>
    public TransitionTween[] Tween = [];

    /// <summary>The reference time in milliseconds (the scheduler's clock) the delay is relative to.</summary>
    public double Time;

    /// <summary>The delay in milliseconds.</summary>
    public double Delay;

    /// <summary>The duration in milliseconds.</summary>
    public double Duration;

    /// <summary>The easing function.</summary>
    public Func<double, double> Ease = null!;

    /// <summary>The timer driving this schedule.</summary>
    public Timer Timer = null!;

    /// <summary>The state, one of the <see cref="TransitionState"/> constants.</summary>
    public int State;

    /// <summary>
    /// Values computed by value functions when the transition was defined (JS <c>schedule.value</c>; keys
    /// <c>"attr.name"</c>, <c>"style.name"</c>, <c>"text"</c>); null until first used.
    /// </summary>
    public Dictionary<string, object?>? Value;
}

/// <summary>
/// A node's schedules by transition id (JS <c>node.__transition</c>, an object with integer keys, so iteration is in
/// ascending id order). Stored as the expando property <c>"__transition"</c>; see <see cref="Of"/>.
/// </summary>
public sealed class TransitionSchedules : IEnumerable<KeyValuePair<int, TransitionSchedule>>
{
    /// <summary>The expando property name (JS <c>__transition</c>).</summary>
    public const string PropertyName = "__transition";

    private readonly SortedDictionary<int, TransitionSchedule> _map = new();

    /// <summary>The schedules of <paramref name="node"/>, or null when it has none (JS <c>node.__transition</c>).</summary>
    public static TransitionSchedules? Of(DomEventTarget node) => node.GetProperty(PropertyName) as TransitionSchedules;

    /// <summary>The number of schedules.</summary>
    public int Count => _map.Count;

    /// <summary>Whether a schedule with the given transition id exists (JS <c>id in node.__transition</c>).</summary>
    public bool ContainsKey(int id) => _map.ContainsKey(id);

    /// <summary>The schedule with the given transition id.</summary>
    public TransitionSchedule this[int id] => _map[id];

    /// <summary>Gets the schedule with the given transition id.</summary>
    public bool TryGetValue(int id, out TransitionSchedule schedule) => _map.TryGetValue(id, out schedule!);

    /// <summary>The transition ids, ascending.</summary>
    public IEnumerable<int> Keys => _map.Keys;

    // JS for…in over the object: a snapshot of the keys, skipping keys deleted while iterating (as V8 does).
    internal int[] KeySnapshot() => [.. _map.Keys];

    internal void Set(int id, TransitionSchedule schedule) => _map[id] = schedule;

    internal void Remove(int id) => _map.Remove(id);

    /// <inheritdoc/>
    public IEnumerator<KeyValuePair<int, TransitionSchedule>> GetEnumerator() => _map.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

/// <summary>The timing a new schedule copies (JS <c>timing</c>: <c>{time, delay, duration, ease}</c>).</summary>
internal readonly record struct TransitionTiming(double Time, double Delay, double Duration, Func<double, double> Ease)
{
    public static TransitionTiming Of(TransitionSchedule s) => new(s.Time, s.Delay, s.Duration, s.Ease);
}

/// <summary>The functions of schedule.js (internal).</summary>
internal static class TransitionScheduler
{
    private static readonly Dispatch EmptyOn = D3.Dispatch("start", "end", "cancel", "interrupt");
    private static readonly TransitionTween[] EmptyTween = [];

    /// <summary>JS default export <c>schedule(node, name, id, index, group, timing)</c>.</summary>
    public static void Schedule(DomEventTarget node, string? name, int id, int index, IReadOnlyList<DomEventTarget?> group, TransitionTiming timing)
    {
        var schedules = TransitionSchedules.Of(node);
        if (schedules == null) node.SetProperty(TransitionSchedules.PropertyName, new TransitionSchedules());
        else if (schedules.ContainsKey(id)) return;
        Create(node, id, new TransitionSchedule
        {
            Name = name,
            Index = index, // For context during callback.
            Group = group, // For context during callback.
            On = EmptyOn,
            Tween = EmptyTween,
            Time = timing.Time,
            Delay = timing.Delay,
            Duration = timing.Duration,
            Ease = timing.Ease,
            Timer = null!,
            State = TransitionState.Created,
        });
    }

    /// <summary>The schedule, which must not be scheduled yet (JS <c>init</c>).</summary>
    public static TransitionSchedule Init(DomEventTarget node, int id)
    {
        var schedule = Get(node, id);
        if (schedule.State > TransitionState.Created) throw new InvalidOperationException("too late; already scheduled");
        return schedule;
    }

    /// <summary>The schedule, which must not be running yet (JS <c>set</c>).</summary>
    public static TransitionSchedule Set(DomEventTarget node, int id)
    {
        var schedule = Get(node, id);
        if (schedule.State > TransitionState.Started) throw new InvalidOperationException("too late; already running");
        return schedule;
    }

    /// <summary>The schedule (JS <c>get</c>).</summary>
    public static TransitionSchedule Get(DomEventTarget node, int id)
    {
        var schedules = TransitionSchedules.Of(node);
        if (schedules == null || !schedules.TryGetValue(id, out var schedule)) throw new InvalidOperationException("transition not found");
        return schedule;
    }

    private static void Create(DomEventTarget node, int id, TransitionSchedule self)
    {
        var schedules = TransitionSchedules.Of(node)!;
        Action<DomEventTarget, double>?[] tween = [];

        // Initialize the self timer when the transition is created.
        // Note the actual delay is not known until the first callback!
        schedules.Set(id, self);
        self.Timer = D3.Timer(Schedule, 0, self.Time);

        void Schedule(double elapsed)
        {
            self.State = TransitionState.Scheduled;
            self.Timer.Restart(Start, self.Delay, self.Time);

            // If the elapsed delay is less than our first sleep, start immediately.
            if (self.Delay <= elapsed) Start(elapsed - self.Delay);
        }

        void Start(double elapsed)
        {
            int i, j, n;
            TransitionSchedule? o;

            // If the state is not SCHEDULED, then we previously errored on start.
            if (self.State != TransitionState.Scheduled) { Stop(); return; }

            foreach (int k in schedules.KeySnapshot())
            {
                if (!schedules.TryGetValue(k, out o)) continue;
                if (o.Name != self.Name) continue;

                // While this element already has a starting transition during this frame,
                // defer starting an interrupting transition until that transition has a
                // chance to tick (and possibly end); see d3/d3-transition#54!
                if (o.State == TransitionState.Started) { D3.Timeout(Start); return; }

                // Interrupt the active transition, if any.
                if (o.State == TransitionState.Running)
                {
                    o.State = TransitionState.Ended;
                    o.Timer.Stop();
                    o.On.Call("interrupt", node, node.Datum, o.Index, o.Group);
                    schedules.Remove(k);
                }

                // Cancel any pre-empted transitions.
                else if (k < id)
                {
                    o.State = TransitionState.Ended;
                    o.Timer.Stop();
                    o.On.Call("cancel", node, node.Datum, o.Index, o.Group);
                    schedules.Remove(k);
                }
            }

            // Defer the first tick to end of the current frame; see d3/d3#1576.
            // Note the transition may be canceled after start and before the first tick!
            // Note this must be scheduled before the start event; see d3/d3-transition#16!
            // Assuming this is successful, subsequent callbacks go straight to tick.
            D3.Timeout(_ =>
            {
                if (self.State == TransitionState.Started)
                {
                    self.State = TransitionState.Running;
                    self.Timer.Restart(Tick, self.Delay, self.Time);
                    Tick(elapsed);
                }
            });

            // Dispatch the start event.
            // Note this must be done before the tween are initialized.
            self.State = TransitionState.Starting;
            self.On.Call("start", node, node.Datum, self.Index, self.Group);
            if (self.State != TransitionState.Starting) return; // interrupted
            self.State = TransitionState.Started;

            // Initialize the tween, deleting null tween.
            tween = new Action<DomEventTarget, double>?[n = self.Tween.Length];
            for (i = 0, j = -1; i < n; ++i)
            {
                var r = self.Tween[i].Invoke(node, node.Datum, self.Index, self.Group);
                if (Js.Truthy(r)) tween[++j] = TransitionFns.TweenFunction(r!);
            }
            Array.Resize(ref tween, j + 1);
        }

        void Tick(double elapsed)
        {
            double t;
            if (elapsed < self.Duration) t = self.Ease(elapsed / self.Duration);
            else { self.Timer.Restart(_ => Stop()); self.State = TransitionState.Ending; t = 1; }
            int i = -1, n = tween.Length;

            while (++i < n)
            {
                var f = tween[i] ?? throw new InvalidOperationException("Cannot read properties of undefined (reading 'call')");
                f(node, t);
            }

            // Dispatch the end event.
            if (self.State == TransitionState.Ending)
            {
                self.On.Call("end", node, node.Datum, self.Index, self.Group);
                Stop();
            }
        }

        void Stop()
        {
            self.State = TransitionState.Ended;
            self.Timer.Stop();
            schedules.Remove(id);
            if (schedules.Count > 0) return;
            node.DeleteProperty(TransitionSchedules.PropertyName);
        }
    }
}
