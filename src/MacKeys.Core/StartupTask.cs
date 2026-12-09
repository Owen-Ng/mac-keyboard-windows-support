using System.Xml.Linq;

namespace MacKeys.Core;

/// <summary>Task Scheduler definition that starts the app at logon with admin rights.</summary>
public static class StartupTask
{
    public const string Name = "MacKeys";

    private static readonly XNamespace Ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";

    /// <summary>
    /// Admin rights let the app remap keys in admin windows (Task Manager, admin terminals).
    /// The default 72-hour time limit and battery rules are switched off so it keeps running.
    /// </summary>
    public static string BuildXml(string exePath, string userId)
    {
        XElement E(string name, params object[] content) => new(Ns + name, content);

        var doc = new XDocument(
            E("Task", new XAttribute("version", "1.2"),
                E("RegistrationInfo", E("Description", "Mac keyboard shortcuts on Windows")),
                E("Triggers", E("LogonTrigger", E("Enabled", "true"), E("UserId", userId))),
                E("Principals", E("Principal", new XAttribute("id", "Author"),
                    E("UserId", userId),
                    E("LogonType", "InteractiveToken"),
                    E("RunLevel", "HighestAvailable"))),
                E("Settings",
                    E("MultipleInstancesPolicy", "IgnoreNew"),
                    E("DisallowStartIfOnBatteries", "false"),
                    E("StopIfGoingOnBatteries", "false"),
                    E("ExecutionTimeLimit", "PT0S"),
                    E("Priority", "4")),
                E("Actions", new XAttribute("Context", "Author"), E("Exec", E("Command", exePath)))));

        return doc.ToString();
    }
}
