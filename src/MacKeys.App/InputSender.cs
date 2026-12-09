using MacKeys.Core;

namespace MacKeys.App;

/// <summary>Injects key and mouse-button events with one SendInput call, so their order is kept.</summary>
internal static unsafe class InputSender
{
    /// <summary>Tag on our injected events, for anyone debugging with a key logger.</summary>
    private const nuint Signature = 0x4D4B4559; // "MKEY"

    public static void Send(IEnumerable<Output> outputs)
    {
        var list = outputs.Where(o => o is KeyOut or MouseOut or WheelOut).ToList();
        if (list.Count == 0) return;

        var inputs = stackalloc Native.INPUT[list.Count];
        for (var i = 0; i < list.Count; i++)
            inputs[i] = list[i] switch
            {
                KeyOut k => Key(k.Vk, k.Down),
                MouseOut m => Mouse(m.Button, m.Down),
                WheelOut w => Wheel(w.Delta, w.Horizontal),
                _ => throw new InvalidOperationException(),
            };

        var sent = Native.SendInput((uint)list.Count, inputs, sizeof(Native.INPUT));
        if (sent != list.Count)
            DebugLog.Write($"    SendInput sent {sent} of {list.Count} (error {System.Runtime.InteropServices.Marshal.GetLastPInvokeError()})");
    }

    private static Native.INPUT Key(ushort vk, bool down)
    {
        var flags = down ? 0 : Native.KEYEVENTF_KEYUP;
        if (IsExtended(vk)) flags |= Native.KEYEVENTF_EXTENDEDKEY;
        return new Native.INPUT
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

    // No MOVE flag, so the click happens wherever the pointer is.
    private static Native.INPUT Mouse(MouseButton button, bool down) => new()
    {
        type = Native.INPUT_MOUSE,
        mi = new Native.MOUSEINPUT
        {
            dwFlags = (button, down) switch
            {
                (MouseButton.Left, true) => Native.MOUSEEVENTF_LEFTDOWN,
                (MouseButton.Left, false) => Native.MOUSEEVENTF_LEFTUP,
                (MouseButton.Right, true) => Native.MOUSEEVENTF_RIGHTDOWN,
                (MouseButton.Right, false) => Native.MOUSEEVENTF_RIGHTUP,
                (MouseButton.Middle, true) => Native.MOUSEEVENTF_MIDDLEDOWN,
                _ => Native.MOUSEEVENTF_MIDDLEUP,
            },
            dwExtraInfo = Signature,
        },
    };

    private static Native.INPUT Wheel(int delta, bool horizontal) => new()
    {
        type = Native.INPUT_MOUSE,
        mi = new Native.MOUSEINPUT
        {
            mouseData = unchecked((uint)delta),
            dwFlags = horizontal ? Native.MOUSEEVENTF_HWHEEL : Native.MOUSEEVENTF_WHEEL,
            dwExtraInfo = Signature,
        },
    };

    // Keys with an E0 scan-code prefix. Without the flag, arrows and Home/End act like the number pad.
    private static bool IsExtended(ushort vk) => vk is
        Vk.Left or Vk.Up or Vk.Right or Vk.Down or Vk.Home or Vk.End or Vk.PageUp or Vk.PageDown or
        Vk.Delete or 0x2D /* Insert */ or Vk.PrintScreen or Vk.LWin or Vk.RWin or Vk.RCtrl or Vk.RAlt or 0x5D /* Apps */ or
        Vk.VolumeMute or Vk.VolumeDown or Vk.VolumeUp or Vk.MediaNext or Vk.MediaPrev or Vk.MediaPlayPause;
}
