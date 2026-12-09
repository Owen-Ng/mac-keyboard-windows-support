using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using MacKeys.Core;

namespace MacKeys.App;

/// <summary>Creates and removes the logon task with schtasks. Changes need admin rights, so Windows asks (UAC).</summary>
internal static class StartupTaskManager
{
    public static bool IsInstalled()
    {
        using var p = Process.Start(new ProcessStartInfo("schtasks", $"/Query /TN {StartupTask.Name}")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        })!;
        p.WaitForExit();
        return p.ExitCode == 0;
    }

    /// <summary>The permanent home of the app, so a copy run from Downloads can be cleaned up safely.</summary>
    public static readonly string InstallDir =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "MacKeys");

    /// <summary>Copies the running app to <see cref="InstallDir"/> (if it is not already there) and returns that path.</summary>
    public static string CopyToInstallDir(string runningExe)
    {
        var target = Path.Combine(InstallDir, "MacKeys.exe");
        if (!string.Equals(Path.GetFullPath(runningExe), target, StringComparison.OrdinalIgnoreCase))
        {
            Directory.CreateDirectory(InstallDir);
            File.Copy(runningExe, target, overwrite: true);
        }
        return target;
    }

    /// <returns>False if the person declined the admin prompt or schtasks failed.</returns>
    public static bool Install(string runningExe)
    {
        var exePath = CopyToInstallDir(runningExe);
        var user = $"{Environment.UserDomainName}\\{Environment.UserName}";
        var xmlPath = Path.Combine(Path.GetTempPath(), "MacKeys-task.xml");
        // schtasks reads task XML as UTF-16.
        File.WriteAllText(xmlPath, "<?xml version=\"1.0\" encoding=\"UTF-16\"?>\r\n" + StartupTask.BuildXml(exePath, user),
            Encoding.Unicode);
        try
        {
            return RunElevated($"/Create /TN {StartupTask.Name} /XML \"{xmlPath}\" /F");
        }
        finally
        {
            File.Delete(xmlPath);
        }
    }

    public static bool Uninstall() => RunElevated($"/Delete /TN {StartupTask.Name} /F");

    private static bool RunElevated(string args)
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo("schtasks", args)
            {
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden,
            })!;
            p.WaitForExit();
            return p.ExitCode == 0;
        }
        catch (Win32Exception)
        {
            return false;  // UAC prompt declined
        }
    }
}
