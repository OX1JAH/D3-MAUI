// Some tests install process-wide hosts (TimerScheduler.Default.Host, DragTimeouts.Default, D3Maui): run serially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
