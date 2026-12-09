using System.Management;
using MacKeys.Core;

namespace MacKeys.App;

/// <summary>Runs actions that have no key code. Slow work runs off the hook thread.</summary>
internal static class SystemCommands
{
    private const int BrightnessStep = 10;
    private static readonly object BrightnessLock = new();

    public static void Run(Command command)
    {
        switch (command)
        {
            case Command.BrightnessDown:
                Task.Run(() => ChangeBrightness(-BrightnessStep));
                break;
            case Command.BrightnessUp:
                Task.Run(() => ChangeBrightness(+BrightnessStep));
                break;
            case Command.ToggleSearch:
                ToggleSearch();
                break;
            case Command.ToggleDoNotDisturb:
                // Windows has no public API to toggle Do Not Disturb, so open the notification
                // centre (Win+N), where its bell button is.
                InputSender.Send([new KeyOut(Vk.LWin, true), new KeyOut(0x4E /* N */, true), new KeyOut(0x4E, false), new KeyOut(Vk.LWin, false)]);
                break;
        }
    }

    // Win+S opens Search but pressing it again leaves Search open; Esc closes it.
    private static void ToggleSearch()
    {
        if (IsSearchInFront())
            InputSender.Send([new KeyOut(Vk.Escape, true), new KeyOut(Vk.Escape, false)]);
        else
            InputSender.Send([new KeyOut(Vk.LWin, true), new KeyOut(Vk.S, true), new KeyOut(Vk.S, false), new KeyOut(Vk.LWin, false)]);
    }

    private static bool IsSearchInFront()
    {
        Native.GetWindowThreadProcessId(Native.GetForegroundWindow(), out var pid);
        try
        {
            using var p = System.Diagnostics.Process.GetProcessById((int)pid);
            // SearchHost on Windows 11, SearchApp on Windows 10.
            return p.ProcessName is "SearchHost" or "SearchApp";
        }
        catch (ArgumentException)
        {
            return false;  // the process exited
        }
    }

    private static void ChangeBrightness(int delta)
    {
        lock (BrightnessLock)
        {
            try { ChangeBuiltInBrightness(delta); } catch { /* no built-in display */ }
            try { ChangeExternalBrightness(delta); } catch { /* monitor without DDC/CI */ }
        }
    }

    // Laptop and all-in-one screens.
    private static void ChangeBuiltInBrightness(int delta)
    {
        int current;
        using (var get = new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentBrightness FROM WmiMonitorBrightness"))
        {
            var first = get.Get().Cast<ManagementObject>().FirstOrDefault();
            if (first is null) return;
            current = Convert.ToInt32(first["CurrentBrightness"]);
        }
        var target = (byte)Math.Clamp(current + delta, 0, 100);
        using var set = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM WmiMonitorBrightnessMethods");
        foreach (ManagementObject m in set.Get())
            m.InvokeMethod("WmiSetBrightness", [(uint)1, target]);
    }

    // External monitors that support DDC/CI.
    private static void ChangeExternalBrightness(int delta)
    {
        Native.EnumDisplayMonitors(0, 0, (hMonitor, _, _, _) =>
        {
            if (!Native.GetNumberOfPhysicalMonitorsFromHMONITOR(hMonitor, out var count) || count == 0) return true;
            var monitors = new Native.PHYSICAL_MONITOR[count];
            if (!Native.GetPhysicalMonitorsFromHMONITOR(hMonitor, count, monitors)) return true;
            try
            {
                foreach (var m in monitors)
                {
                    if (!Native.GetMonitorBrightness(m.hPhysicalMonitor, out var min, out var cur, out var max)) continue;
                    var step = (int)(max - min) * Math.Abs(delta) / 100 * Math.Sign(delta);
                    var target = (uint)Math.Clamp((int)cur + step, (int)min, (int)max);
                    Native.SetMonitorBrightness(m.hPhysicalMonitor, target);
                }
            }
            finally
            {
                Native.DestroyPhysicalMonitors(count, monitors);
            }
            return true;
        }, 0);
    }
}
