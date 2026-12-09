using System.ComponentModel;
using System.Runtime.InteropServices;

namespace MacKeys.App;

/// <summary>
/// Global low-level keyboard hook. Calls <see cref="KeyEvent"/> for every physical key event;
/// injected events (ours and other tools') are passed through untouched.
/// </summary>
internal sealed unsafe class KeyboardHook : IDisposable
{
    /// <summary>Returns true to block the event.</summary>
    public delegate bool KeyHandler(ushort vk, bool down);

    private readonly KeyHandler _handler;
    private readonly Native.HookProc _proc;  // held so the GC keeps the callback alive
    private nint _hook;

    public KeyboardHook(KeyHandler handler)
    {
        _handler = handler;
        _proc = HookProc;
        _hook = Native.SetWindowsHookExW(Native.WH_KEYBOARD_LL, Marshal.GetFunctionPointerForDelegate(_proc),
            Native.GetModuleHandleW(null), 0);
        if (_hook == 0) throw new Win32Exception(Marshal.GetLastPInvokeError(), "Could not install the keyboard hook");
    }

    private nint HookProc(int code, nint wParam, nint lParam)
    {
        if (code >= 0)
        {
            var k = (Native.KBDLLHOOKSTRUCT*)lParam;
            if ((k->flags & Native.LLKHF_INJECTED) != 0)
            {
                if (DebugLog.Enabled)
                    DebugLog.Write($"    seen injected {(wParam is Native.WM_KEYDOWN or Native.WM_SYSKEYDOWN ? "down" : "up  ")} {Core.Vk.Name((ushort)k->vkCode)}");
            }
            else
            {
                var down = wParam is Native.WM_KEYDOWN or Native.WM_SYSKEYDOWN;
                try
                {
                    if (_handler((ushort)k->vkCode, down)) return 1;
                }
                catch (Exception e)
                {
                    // Never let an exception kill the hook: pass the key through instead.
                    DebugLog.Write($"ERROR {e}");
                }
            }
        }
        return Native.CallNextHookEx(_hook, code, wParam, lParam);
    }

    public void Dispose()
    {
        if (_hook == 0) return;
        Native.UnhookWindowsHookEx(_hook);
        _hook = 0;
    }
}
