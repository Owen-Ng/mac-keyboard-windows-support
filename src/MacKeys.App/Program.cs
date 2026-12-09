namespace MacKeys.App;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--log")) DebugLog.Start();

        // One copy only: two hooks would remap every key twice.
        using var mutex = new Mutex(initiallyOwned: true, @"Local\MacKeys.SingleInstance", out var first);
        if (!first) return;

        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApp());
    }
}
