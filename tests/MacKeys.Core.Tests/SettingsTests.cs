using MacKeys.Core;

namespace MacKeys.Core.Tests;

public sealed class SettingsTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "MacKeysTests-" + Guid.NewGuid().ToString("N"));
    private string FilePath => Path.Combine(_dir, "settings.json");

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    [Fact]
    public void Missing_file_means_enabled() => Assert.True(Settings.Load(FilePath).Enabled);

    [Fact]
    public void Disabled_state_survives_a_restart()
    {
        new Settings { Enabled = false }.Save(FilePath);
        Assert.False(Settings.Load(FilePath).Enabled);
    }

    [Fact]
    public void Welcome_message_is_not_yet_shown_on_first_run() => Assert.False(Settings.Load(FilePath).WelcomeShown);

    [Fact]
    public void Welcome_message_is_shown_only_once()
    {
        new Settings { WelcomeShown = true }.Save(FilePath);
        Assert.True(Settings.Load(FilePath).WelcomeShown);
    }

    [Fact]
    public void Corrupt_file_falls_back_to_enabled()
    {
        Directory.CreateDirectory(_dir);
        File.WriteAllText(FilePath, "{ not json");
        Assert.True(Settings.Load(FilePath).Enabled);
    }
}
