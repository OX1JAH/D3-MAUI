// Port of d3-transition/test/selection/interrupt-test.js
using static D3Net.Tests.TransitionAsserts;
using static D3Net.Tests.TransitionTestLoop;

namespace D3Net.Tests;

[Collection(D3TimerCollection.Name)]
public sealed class TransitionSelectionInterruptTest : TransitionJsdomTest
{
    // it("selection.interrupt() returns the selection")
    [Fact]
    public void SelectionInterruptReturnsTheSelection() => Run(() =>
    {
        var s = D3.Select(document);
        Assert.Same(s, s.Interrupt());
    });

    // it("selection.interrupt() cancels any pending transitions on the selected elements")
    [Fact]
    public void SelectionInterruptCancelsAnyPendingTransitionsOnTheSelectedElements() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition();
        var t2 = t1.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt());
        Assert.Null(Schedules(root));
    });

    // it("selection.interrupt() only cancels pending transitions with the null name")
    [Fact]
    public void SelectionInterruptOnlyCancelsPendingTransitionsWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt());
        Assert.True(Has(root, t1._id));
        Assert.False(Has(root, t2._id));
    });

    // it("selection.interrupt(null) only cancels pending transitions with the null name")
    [Fact]
    public void SelectionInterruptNullOnlyCancelsPendingTransitionsWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt(null));
        Assert.True(Has(root, t1._id));
        Assert.False(Has(root, t2._id));
    });

    // it("selection.interrupt(undefined) only cancels pending transitions with the null name")
    [Fact]
    public void SelectionInterruptUndefinedOnlyCancelsPendingTransitionsWithTheNullName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt((object?)null));
        Assert.True(Has(root, t1._id));
        Assert.False(Has(root, t2._id));
    });

    // it("selection.interrupt(name) only cancels pending transitions with the specified name")
    [Fact]
    public void SelectionInterruptNameOnlyCancelsPendingTransitionsWithTheSpecifiedName() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt("foo"));
        Assert.False(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
    });

    // it("selection.interrupt(name) coerces the name to a string")
    [Fact]
    public void SelectionInterruptNameCoercesTheNameToAString() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t1 = s.Transition("foo");
        var t2 = s.Transition();
        Assert.True(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
        Assert.Same(s, s.Interrupt(new TransitionToStringObject("foo")));
        Assert.False(Has(root, t1._id));
        Assert.True(Has(root, t2._id));
    });

    // it("selection.interrupt() does nothing if there is no transition on the selected elements")
    [Fact]
    public void SelectionInterruptDoesNothingIfThereIsNoTransitionOnTheSelectedElements() => Run(() =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        Assert.Null(Schedules(root));
        Assert.Same(s, s.Interrupt());
        Assert.Null(Schedules(root));
    });

    // it("selection.interrupt() dispatches an interrupt event to the started transition on the selected elements")
    [Fact]
    public void SelectionInterruptDispatchesAnInterruptEventToTheStartedTransitionOnTheSelectedElements() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int interrupts = 0;
        var s = D3.Select(root);
        var t = s.Transition().On("interrupt", () => { ++interrupts; });
        await Promise(resolve => D3.Timeout(_ =>
        {
            var schedule = Schedule(root, t._id);
            Assert.Equal(TransitionState.Started, schedule.State);
            s.Interrupt();
            Assert.Null(schedule.Timer._call);
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(Schedules(root));
            Assert.Equal(1, interrupts);
            resolve();
        }));
    });

    // it("selection.interrupt() destroys the schedule after dispatching the interrupt event")
    [Fact]
    public void SelectionInterruptDestroysTheScheduleAfterDispatchingTheInterruptEvent() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        Transition t = null!;
        Action interrupted = null!;
        interrupted = () =>
        {
            Assert.Equal(0, t.Delay());
            Assert.Equal(250, t.Duration());
            Assert.Same(interrupted, t.On("interrupt"));
        };
        t = s.Transition().On("interrupt", interrupted);
        await Promise(resolve => D3.Timeout(_ =>
        {
            s.Interrupt();
            resolve();
        }));
    });

    // it("selection.interrupt() does not dispatch an interrupt event to a starting transition")
    [Fact]
    public void SelectionInterruptDoesNotDispatchAnInterruptEventToAStartingTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int interrupts = 0;
        var s = D3.Select(root);
        var t = s.Transition().On("interrupt", () => { ++interrupts; });
        await Promise(resolve => t.On("start", () =>
        {
            var schedule = Schedule(root, t._id);
            Assert.Equal(TransitionState.Starting, schedule.State);
            s.Interrupt();
            Assert.Null(schedule.Timer._call);
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(Schedules(root));
            Assert.Equal(0, interrupts);
            resolve();
        }));
    });

    // it("selection.interrupt() prevents a created transition from starting")
    [Fact]
    public void SelectionInterruptPreventsACreatedTransitionFromStarting() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int starts = 0;
        var s = D3.Select(root);
        var t = s.Transition().On("start", () => { ++starts; });
        var schedule = Schedule(root, t._id);
        Assert.Equal(TransitionState.Created, schedule.State);
        s.Interrupt();
        Assert.Null(schedule.Timer._call);
        Assert.Equal(TransitionState.Ended, schedule.State);
        Assert.Null(Schedules(root));
        await Timeout(10);
        Assert.Equal(0, starts);
    });

    // it("selection.interrupt() prevents a scheduled transition from starting")
    [Fact]
    public void SelectionInterruptPreventsAScheduledTransitionFromStarting() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int starts = 0;
        var s = D3.Select(root);
        var t = s.Transition().Delay(50).On("start", () => { ++starts; });
        var schedule = Schedule(root, t._id);
        await Timeout();
        Assert.Equal(TransitionState.Scheduled, schedule.State);
        s.Interrupt();
        Assert.Null(schedule.Timer._call);
        Assert.Equal(TransitionState.Ended, schedule.State);
        Assert.Null(Schedules(root));
        await Timeout(60);
        Assert.Equal(0, starts);
    });

    // it("selection.interrupt() prevents a starting transition from initializing tweens")
    [Fact]
    public void SelectionInterruptPreventsAStartingTransitionFromInitializingTweens() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int tweens = 0;
        var s = D3.Select(root);
        var t = s.Transition().Tween("tween", () => { ++tweens; });
        var schedule = Schedule(root, t._id);
        await Promise(resolve => t.On("start", () =>
        {
            Assert.Equal(TransitionState.Starting, schedule.State);
            s.Interrupt();
            Assert.Null(schedule.Timer._call);
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(Schedules(root));
            resolve();
        }));
        await Timeout(10);
        Assert.Equal(0, tweens);
    });

    // it("selection.interrupt() during tween initialization prevents an active transition from continuing")
    [Fact]
    public void SelectionInterruptDuringTweenInitializationPreventsAnActiveTransitionFromContinuing() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int tweens = 0;
        var s = D3.Select(root);
        var t = s.Transition().Tween("tween", () => { s.Interrupt(); return _ => { ++tweens; }; });
        var schedule = Schedule(root, t._id);
        await Timeout(10);
        Assert.Null(schedule.Timer._call);
        Assert.Equal(TransitionState.Ended, schedule.State);
        Assert.Null(Schedules(root));
        Assert.Equal(0, tweens);
    });

    // it("selection.interrupt() prevents an active transition from continuing")
    [Fact]
    public void SelectionInterruptPreventsAnActiveTransitionFromContinuing() => Run(async () =>
    {
        var root = document.DocumentElement!;
        bool interrupted = false;
        int tweens = 0;
        var s = D3.Select(root);
        var t = s.Transition().Tween("tween", () => _ => { if (interrupted) ++tweens; });
        var schedule = Schedule(root, t._id);
        await Promise(resolve => D3.Timeout(_ =>
        {
            interrupted = true;
            Assert.Equal(TransitionState.Started, schedule.State);
            s.Interrupt();
            Assert.Null(schedule.Timer._call);
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(Schedules(root));
            resolve();
        }, 10));
        await Timeout(50);
        Assert.Equal(0, tweens);
    });

    // it("selection.interrupt() during the final tween invocation prevents the end event from being dispatched")
    [Fact]
    public void SelectionInterruptDuringTheFinalTweenInvocationPreventsTheEndEventFromBeingDispatched() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int ends = 0;
        var s = D3.Select(root);
        TransitionSchedule schedule = null!;
        Action<double> tween() => t =>
        {
            if (t >= 1)
            {
                Assert.Equal(TransitionState.Ending, schedule.State);
                s.Interrupt();
            }
        };
        var t = s.Transition().Duration(50).Tween("tween", tween).On("end", () => { ++ends; });
        schedule = Schedule(root, t._id);
        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Null(schedule.Timer._call);
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(Schedules(root));
            Assert.Equal(0, ends);
            resolve();
        }, 60));
    });

    // it("selection.interrupt() has no effect on an ended transition")
    [Fact]
    public void SelectionInterruptHasNoEffectOnAnEndedTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        var s = D3.Select(root);
        var t = s.Transition().Duration(50);
        var schedule = Schedule(root, t._id);
        await t.End();
        Assert.Equal(TransitionState.Ended, schedule.State);
        Assert.Null(schedule.Timer._call);
        s.Interrupt();
        Assert.Equal(TransitionState.Ended, schedule.State);
        Assert.Null(schedule.Timer._call);
        Assert.Null(Schedules(root));
    });

    // it("selection.interrupt() has no effect on an interrupting transition")
    [Fact]
    public void SelectionInterruptHasNoEffectOnAnInterruptingTransition() => Run(async () =>
    {
        var root = document.DocumentElement!;
        int interrupts = 0;
        var s = D3.Select(root);

        void interrupted()
        {
            ++interrupts;
            s.Interrupt();
        }

        var t = s.Transition().Duration(50).On("interrupt", interrupted);
        var schedule = Schedule(root, t._id);

        await Promise(resolve => D3.Timeout(_ =>
        {
            Assert.Equal(TransitionState.Started, schedule.State);
            s.Interrupt();
            Assert.Equal(TransitionState.Ended, schedule.State);
            Assert.Null(schedule.Timer._call);
            Assert.Equal(1, interrupts);
            resolve();
        }));
    });
}
