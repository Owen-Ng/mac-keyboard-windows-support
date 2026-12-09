namespace MacKeys.App;

/// <summary>Optional key log for troubleshooting. Start the app with --log; written to %APPDATA%\MacKeys\debug.log.</summary>
internal static class DebugLog
{
    public static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MacKeys", "debug.log");

    private static StreamWriter? _writer;

    public static bool Enabled => _writer is not null;

    public static void Start()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        _writer = new StreamWriter(FilePath, append: false) { AutoFlush = true };
        Write($"Mac Keys debug log, started {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
    }

    public static void Write(string line) => _writer?.WriteLine($"{DateTime.Now:HH:mm:ss.fff}  {line}");
}
