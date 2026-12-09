using System.Xml.Linq;
using MacKeys.Core;

namespace MacKeys.Core.Tests;

public class StartupTaskTests
{
    private static readonly XNamespace Ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
    private readonly XDocument _xml = XDocument.Parse(StartupTask.BuildXml(@"C:\Apps\MacKeys\MacKeys.exe", @"PC\alex"));

    private string Value(params string[] path) =>
        path.Aggregate(_xml.Root!, (e, name) => e.Element(Ns + name)!).Value;

    [Fact]
    public void Starts_at_this_users_logon() => Assert.Equal(@"PC\alex", Value("Triggers", "LogonTrigger", "UserId"));

    [Fact]
    public void Runs_with_admin_rights_so_admin_windows_are_remapped() =>
        Assert.Equal("HighestAvailable", Value("Principals", "Principal", "RunLevel"));

    [Fact]
    public void Runs_in_the_users_desktop_session() =>
        Assert.Equal("InteractiveToken", Value("Principals", "Principal", "LogonType"));

    [Fact]
    public void Never_times_out() => Assert.Equal("PT0S", Value("Settings", "ExecutionTimeLimit"));

    [Fact]
    public void Keeps_running_on_battery()
    {
        Assert.Equal("false", Value("Settings", "DisallowStartIfOnBatteries"));
        Assert.Equal("false", Value("Settings", "StopIfGoingOnBatteries"));
    }

    [Fact]
    public void Launches_the_app() => Assert.Equal(@"C:\Apps\MacKeys\MacKeys.exe", Value("Actions", "Exec", "Command"));
}
