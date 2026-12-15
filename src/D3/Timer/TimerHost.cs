// Not a port of a JS file: the C# stand-in for the browser/Node globals d3-timer/src/timer.js uses
// (performance.now, requestAnimationFrame, setTimeout/clearTimeout, setInterval/clearInterval).
namespace D3Net;

/// <summary>
/// The environment a <see cref="TimerScheduler"/> runs on: a clock plus "request animation frame", "set timeout" and
/// "set interval" primitives — exactly the globals <c>d3-timer</c> reads in JavaScript.
/// <para>
/// <b>Contract for implementers.</b>
/// <list type="bullet">
/// <item><see cref="Now"/>: a monotonic clock in milliseconds (JS <c>performance.now()</c>); should be &gt; 0.</item>
/// <item><see cref="RequestFrame"/>: call the callback once, at the next frame (JS
/// <c>requestAnimationFrame</c>). The default implementation is the Node fallback d3 uses when
/// <c>requestAnimationFrame</c> is missing: <c>SetTimeout(callback, 17)</c>. A UI host (MAUI) overrides it to run on
/// the next display refresh.</item>
/// <item><see cref="SetTimeout"/>/<see cref="ClearTimeout"/> and <see cref="SetInterval"/>/<see cref="ClearInterval"/>:
/// one-shot and repeating callbacks after <c>delay</c> ms, returning an opaque non-null handle; clearing a handle
/// that already fired or was cleared must be a no-op.</item>
/// <item>Callbacks may be invoked on any thread and from any context: the scheduler wraps every callback it passes
/// so that it runs under <see cref="TimerScheduler.SyncRoot"/>. A host therefore needs no locking of its own for the
/// scheduler's sake, but it must never invoke a callback synchronously from inside <c>RequestFrame</c>,
/// <c>SetTimeout</c> or <c>SetInterval</c> (JS never does) — always later.</item>
/// <item>Exceptions thrown by a callback (i.e. by user timer callbacks) propagate out of the callback; the host
/// decides how to report them (a browser logs them and keeps running).</item>
/// </list>
/// </para>
/// </summary>
public abstract class TimerHost
{
    /// <summary>The current time in milliseconds (JS <c>performance.now()</c>).</summary>
    public abstract double Now();

    /// <summary>
    /// Requests that <paramref name="callback"/> be called once at the next animation frame (JS
    /// <c>requestAnimationFrame</c>). Default: <c>SetTimeout(callback, 17)</c>, as d3-timer does without
    /// <c>requestAnimationFrame</c>.
    /// </summary>
    public virtual void RequestFrame(Action callback) => SetTimeout(callback, 17);

    /// <summary>Calls <paramref name="callback"/> once after <paramref name="delay"/> ms (JS <c>setTimeout</c>); returns a handle.</summary>
    public abstract object SetTimeout(Action callback, double delay);

    /// <summary>Cancels a pending <see cref="SetTimeout"/> (JS <c>clearTimeout</c>).</summary>
    public abstract void ClearTimeout(object handle);

    /// <summary>Calls <paramref name="callback"/> every <paramref name="delay"/> ms (JS <c>setInterval</c>); returns a handle.</summary>
    public abstract object SetInterval(Action callback, double delay);

    /// <summary>Cancels a <see cref="SetInterval"/> (JS <c>clearInterval</c>).</summary>
    public abstract void ClearInterval(object handle);
}
