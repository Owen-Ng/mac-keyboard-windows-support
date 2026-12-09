using MacKeys.Core;

namespace MacKeys.App;

/// <summary>Injects key presses with SendInput.</summary>
internal static unsafe class KeySender
{
    /// <summary>Tag on our injected events, for anyone debugging with a key logger.</summary>
    private const nuint Signature = 0x4D4B4559; // "MKEY"

    public static void Send(IEnumerable<KeyOut> keys)
    {
        var list = keys.ToList();
        if (list.Count == 0) return;

        var inputs = stackalloc Native.INPUT[list.Count];
        for (var i = 0; i < list.Count; i++)
        {
            var (vk, down) = (list[i].Vk, list[i].Down);
            var flags = down ? 0 : Native.KEYEVENTF_KEYUP;
            if (IsExtended(vk)) flags |= Native.KEYEVENTF_EXTENDEDKEY;
            inputs[i] = new Native.INPUT
            {
                type = Native.INPUT_KEYBOARD,
                ki = new Native.KEYBDINPUT
                {
                    wVk = vk,
                    wScan = (ushort)Native.MapVirtualKeyW(vk, Native.MAPVK_VK_TO_VSC),
                    dwFlags = flags,
                    dwExtraInfo = Signature,
                },
            };
        }
        var sent = Native.SendInput((uint)list.Count, inputs, sizeof(Native.INPUT));
        if (sent != list.Count)
            DebugLog.Write($"    SendInput sent {sent} of {list.Count} (error {System.Runtime.InteropServices.Marshal.GetLastPInvokeError()})");
    }

    // Keys with an E0 scan-code prefix. Without the flag, arrows and Home/End act like the number pad.
    private static bool IsExtended(ushort vk) => vk is
        Vk.Left or Vk.Up or Vk.Right or Vk.Down or Vk.Home or Vk.End or Vk.PageUp or Vk.PageDown or
        Vk.Delete or 0x2D /* Insert */ or Vk.LWin or Vk.RWin or Vk.RCtrl or Vk.RAlt or 0x5D /* Apps */ or
        Vk.VolumeMute or Vk.VolumeDown or Vk.VolumeUp or Vk.MediaNext or Vk.MediaPrev or Vk.MediaPlayPause;
}
