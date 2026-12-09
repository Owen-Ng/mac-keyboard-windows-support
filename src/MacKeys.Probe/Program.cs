// Feasibility probe: logs what an Apple Magic Keyboard sends to Windows.
//
// Two sources are logged side by side:
//   HOOK  - the low-level keyboard hook (WH_KEYBOARD_LL), which the real app will use for normal keys.
//   RAW   - Raw Input from every HID collection on Apple devices, which is where the Fn key may appear.
//
// Run it, press keys (especially Fn alone, Fn+F-keys, F-keys alone), then press Ctrl+C.
// Everything is also written to probe-log.txt next to the current directory.

using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace MacKeys.Probe;

internal static unsafe partial class Program
{
    private const ushort AppleUsbVendorId = 0x05AC;       // USB vendor ID
    private const ushort AppleBluetoothVendorId = 0x004C; // Bluetooth SIG company ID

    private static bool IsApple(uint? vid) => vid is AppleUsbVendorId or AppleBluetoothVendorId;

    private static readonly Dictionary<nint, string> DeviceNames = new();
    private static StreamWriter? _log;
    private static Native.WndProc? _wndProc;       // kept alive so the GC does not collect the delegate
    private static Native.HookProc? _hookProc;

    private static int Main()
    {
        _log = new StreamWriter("probe-log.txt", append: false) { AutoFlush = true };
        Log($"Mac keyboard probe started {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        Console.CancelKeyPress += (_, _) => { Log("Stopped."); _log.Dispose(); Environment.Exit(0); };

        var hwnd = CreateMessageWindow();
        var hidUsages = ListDevices();
        RegisterRawInput(hwnd, hidUsages);
        InstallHook();

        Log("");
        Log("Press keys now. Ctrl+C to stop.");
        Log("");

        while (Native.GetMessageW(out var msg, 0, 0, 0) > 0)
        {
            Native.TranslateMessage(in msg);
            Native.DispatchMessageW(in msg);
        }
        return 0;
    }

    private static void Log(string line)
    {
        Console.WriteLine(line);
        _log?.WriteLine(line);
    }

    // ---------- devices ----------

    private static HashSet<(ushort Page, ushort Usage)> ListDevices()
    {
        var usages = new HashSet<(ushort, ushort)>();
        uint count = 0;
        var size = (uint)sizeof(Native.RAWINPUTDEVICELIST);
        Native.GetRawInputDeviceList(null, ref count, size);
        var list = new Native.RAWINPUTDEVICELIST[count];
        fixed (Native.RAWINPUTDEVICELIST* p = list)
            Native.GetRawInputDeviceList(p, ref count, size);

        Log($"Input devices ({count}):");
        foreach (var dev in list)
        {
            var name = GetDeviceName(dev.hDevice);
            DeviceNames[dev.hDevice] = ShortName(name);
            var vid = VendorFromName(name);
            var info = GetDeviceInfo(dev.hDevice);
            var apple = IsApple(vid) || (info.Type == Native.RIM_TYPEHID && IsApple(info.VendorId));
            var marker = apple ? "APPLE" : "     ";

            switch (dev.dwType)
            {
                case Native.RIM_TYPEKEYBOARD:
                    Log($"  {marker} keyboard  {ShortName(name)}");
                    break;
                case Native.RIM_TYPEHID:
                    Log($"  {marker} hid       page=0x{info.UsagePage:X4} usage=0x{info.Usage:X4} vid=0x{info.VendorId:X4} pid=0x{info.ProductId:X4}  {ShortName(name)}");
                    if (apple) usages.Add((info.UsagePage, info.Usage));
                    break;
            }
        }
        return usages;
    }

    private static string GetDeviceName(nint device)
    {
        uint chars = 0;
        Native.GetRawInputDeviceInfoW(device, Native.RIDI_DEVICENAME, null, ref chars);
        if (chars == 0) return "";
        var buf = new char[chars];
        fixed (char* p = buf)
            Native.GetRawInputDeviceInfoW(device, Native.RIDI_DEVICENAME, p, ref chars);
        return new string(buf).TrimEnd('\0');
    }

    private readonly record struct DeviceInfo(uint Type, uint VendorId, uint ProductId, ushort UsagePage, ushort Usage);

    private static DeviceInfo GetDeviceInfo(nint device)
    {
        // RID_DEVICE_INFO: cbSize, dwType, then a union. For HID: vendor, product, version, usagePage, usage.
        const uint infoSize = 32; // sizeof(RID_DEVICE_INFO)
        var buf = stackalloc byte[(int)infoSize];
        *(uint*)buf = infoSize;
        uint size = infoSize;
        if ((int)Native.GetRawInputDeviceInfoW(device, Native.RIDI_DEVICEINFO, buf, ref size) <= 0)
            return default;
        var type = *(uint*)(buf + 4);
        if (type != Native.RIM_TYPEHID) return new DeviceInfo(type, 0, 0, 0, 0);
        return new DeviceInfo(type, *(uint*)(buf + 8), *(uint*)(buf + 12), *(ushort*)(buf + 20), *(ushort*)(buf + 22));
    }

    // USB paths look like ...VID_05AC&PID_029C..., Bluetooth ones like ...VID&0205AC_PID&029C...
    private static ushort? VendorFromName(string name)
    {
        var m = Regex.Match(name, @"VID[_&]([0-9A-Fa-f]{4,6})", RegexOptions.IgnoreCase);
        if (!m.Success) return null;
        var hex = m.Groups[1].Value;
        return Convert.ToUInt16(hex[^4..], 16);
    }

    private static string ShortName(string name) =>
        name.Length > 90 ? name[..90] + "…" : name;

    // ---------- raw input ----------

    private static nint CreateMessageWindow()
    {
        _wndProc = WndProc;
        fixed (char* cls = "MacKeysProbe")
        {
            var wc = new Native.WNDCLASSEXW
            {
                cbSize = (uint)sizeof(Native.WNDCLASSEXW),
                lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProc),
                hInstance = Native.GetModuleHandleW(null),
                lpszClassName = cls,
            };
            if (Native.RegisterClassExW(in wc) == 0)
                throw new InvalidOperationException($"RegisterClassEx failed: {Marshal.GetLastPInvokeError()}");
            var hwnd = Native.CreateWindowExW(0, cls, cls, 0, 0, 0, 0, 0, Native.HWND_MESSAGE, 0, wc.hInstance, 0);
            if (hwnd == 0)
                throw new InvalidOperationException($"CreateWindowEx failed: {Marshal.GetLastPInvokeError()}");
            return hwnd;
        }
    }

    private static void RegisterRawInput(nint hwnd, HashSet<(ushort Page, ushort Usage)> hidUsages)
    {
        // Keyboards (page 1, usage 6) and consumer controls (page 0x0C, usage 1) always,
        // plus every collection found on an Apple device (vendor pages are where Fn may live).
        var all = new HashSet<(ushort, ushort)>(hidUsages) { (0x01, 0x06), (0x0C, 0x01) };
        Log("");
        foreach (var (page, usage) in all)
        {
            var rid = new Native.RAWINPUTDEVICE
            {
                usUsagePage = page,
                usUsage = usage,
                dwFlags = Native.RIDEV_INPUTSINK,
                hwndTarget = hwnd,
            };
            var ok = Native.RegisterRawInputDevices(&rid, 1, (uint)sizeof(Native.RAWINPUTDEVICE));
            Log($"Listening to page=0x{page:X4} usage=0x{usage:X4}: {(ok ? "ok" : $"FAILED ({Marshal.GetLastPInvokeError()})")}");
        }
    }

    private static nint WndProc(nint hwnd, uint msg, nint wParam, nint lParam)
    {
        if (msg == Native.WM_INPUT) OnRawInput(lParam);
        return Native.DefWindowProcW(hwnd, msg, wParam, lParam);
    }

    private static void OnRawInput(nint hRawInput)
    {
        uint size = 0;
        var headerSize = (uint)sizeof(Native.RAWINPUTHEADER);
        Native.GetRawInputData(hRawInput, Native.RID_INPUT, null, ref size, headerSize);
        if (size == 0) return;
        var buf = new byte[size];
        fixed (byte* p = buf)
        {
            if (Native.GetRawInputData(hRawInput, Native.RID_INPUT, p, ref size, headerSize) != size) return;
            var header = (Native.RAWINPUTHEADER*)p;
            var body = p + headerSize;
            var dev = DeviceNames.TryGetValue(header->hDevice, out var n) ? n : $"0x{header->hDevice:X}";

            if (header->dwType == Native.RIM_TYPEKEYBOARD)
            {
                var kb = (Native.RAWKEYBOARD*)body;
                var state = (kb->Flags & 1) == 0 ? "down" : "up  ";
                var e0 = (kb->Flags & 2) != 0 ? "E0" : "  ";
                Log($"RAW  key  {state} vk=0x{kb->VKey:X2} ({VkName(kb->VKey),-14}) scan=0x{kb->MakeCode:X2} {e0}  {Tail(dev)}");
            }
            else if (header->dwType == Native.RIM_TYPEHID)
            {
                var sizeHid = *(uint*)body;
                var countHid = *(uint*)(body + 4);
                var data = body + 8;
                var sb = new StringBuilder();
                for (var i = 0; i < sizeHid * countHid; i++)
                    sb.Append(data[i].ToString("X2")).Append(' ');
                Log($"RAW  hid  [{sb.ToString().TrimEnd()}]  {Tail(dev)}");
            }
        }
    }

    private static string Tail(string dev) => dev.Length > 50 ? "…" + dev[^50..] : dev;

    // ---------- low-level hook ----------

    private static void InstallHook()
    {
        _hookProc = HookProc;
        var hook = Native.SetWindowsHookExW(Native.WH_KEYBOARD_LL, Marshal.GetFunctionPointerForDelegate(_hookProc),
            Native.GetModuleHandleW(null), 0);
        Log($"Keyboard hook: {(hook != 0 ? "ok" : $"FAILED ({Marshal.GetLastPInvokeError()})")}");
    }

    private static nint HookProc(int code, nint wParam, nint lParam)
    {
        if (code >= 0)
        {
            var k = (Native.KBDLLHOOKSTRUCT*)lParam;
            var up = (k->flags & 0x80) != 0;
            var ext = (k->flags & 0x01) != 0 ? "ext" : "   ";
            var inj = (k->flags & 0x10) != 0 ? "injected" : "";
            Log($"HOOK key  {(up ? "up  " : "down")} vk=0x{k->vkCode:X2} ({VkName(k->vkCode),-14}) scan=0x{k->scanCode:X2} {ext} {inj}");
        }
        return Native.CallNextHookEx(0, code, wParam, lParam);
    }

    private static string VkName(uint vk) => vk switch
    {
        >= 0x70 and <= 0x87 => $"F{vk - 0x6F}",
        >= 0x41 and <= 0x5A => ((char)vk).ToString(),
        >= 0x30 and <= 0x39 => ((char)vk).ToString(),
        0x08 => "Backspace", 0x09 => "Tab", 0x0D => "Enter", 0x1B => "Esc", 0x20 => "Space",
        0x10 => "Shift", 0x11 => "Ctrl", 0x12 => "Alt",
        0xA0 => "LShift", 0xA1 => "RShift", 0xA2 => "LCtrl", 0xA3 => "RCtrl", 0xA4 => "LAlt", 0xA5 => "RAlt",
        0x5B => "LWin", 0x5C => "RWin", 0x5D => "Apps",
        0x25 => "Left", 0x26 => "Up", 0x27 => "Right", 0x28 => "Down",
        0x2E => "Delete", 0x14 => "CapsLock",
        0xAD => "VolumeMute", 0xAE => "VolumeDown", 0xAF => "VolumeUp",
        0xB0 => "MediaNext", 0xB1 => "MediaPrev", 0xB3 => "MediaPlayPause",
        0xDB => "[ {", 0xDD => "] }",
        0xFF => "none (0xFF)",
        _ => "",
    };
}
