using UIKit;

namespace D3Gallery;

public static class Program
{
    private static void Main(string[] args)
    {
        // Platform truth check (see SnapshotMode): renders every chart with the CoreGraphics canvas and exits before
        // UIApplication.Main, so no window, Dock icon or theme change ever appears on screen.
        if (SnapshotMode.Directory is { Length: > 0 } dir)
        {
            System.Environment.Exit(SnapshotMode.Run(dir));
            return;
        }
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
