using System.Text.Json;

namespace MacKeys.Core;

/// <summary>User settings stored as JSON, e.g. %APPDATA%\MacKeys\settings.json.</summary>
public sealed class Settings
{
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public bool Enabled { get; set; } = true;

    /// <summary>The first-run "look for the icon" message has been shown.</summary>
    public bool WelcomeShown { get; set; }

    /// <summary>Reads settings; a missing or unreadable file gives the defaults.</summary>
    public static Settings Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Json) ?? new Settings();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return new Settings();
        }
    }

    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(this, Json));
    }
}
