using System.ComponentModel;
using System.Runtime.InteropServices;
using MacKeys.Core;

namespace MacKeys.App;

/// <summary>
/// Global low-level mouse hook for button presses (needed for Command + click).
/// Pointer moves and injected events pass straight through.
/// </summary>
internal sealed unsafe class MouseHook : IDisposable
{
    /// <summary>Returns true to block the event.</summary>
    public delegate bool ButtonHandler(MouseButton button, bool down);

    private readonly ButtonHandler _handler;
    private readonly Native.HookProc _proc;  // held so the GC keeps the callback alive
    private nint _hook;

    public MouseHook(ButtonHandler handler)
    {
        _handler = handler;
        _proc = HookProc;
        _hook = Native.SetWindowsHookExW(Native.WH_MOUSE_LL, Marshal.GetFunctionPointerForDelegate(_proc),
            Native.GetModuleHandleW(null), 0);
        if (_hook == 0) throw new Win32Exception(Marshal.GetLastPInvokeError(), "Could not install the mouse hook");
    }

    private nint HookProc(int code, nint wParam, nint lParam)
    {
        if (code >= 0 && ToButton(wParam) is var (button, down))
        {
            var m = (Native.MSLLHOOKSTRUCT*)lParam;
            if ((m->flags & Native.LLMHF_INJECTED) == 0)
            {
                try
                {
                    if (_handler(button, down)) return 1;
                }
                catch (Exception e)
                {
                    DebugLog.Write($"ERROR {e}");
                }
            }
        }
        return Native.CallNextHookEx(_hook, code, wParam, lParam);
    }

    private static (MouseButton, bool)? ToButton(nint message) => message switch
    {
        Native.WM_LBUTTONDOWN => (MouseButton.Left, true),
        Native.WM_LBUTTONUP => (MouseButton.Left, false),
        Native.WM_RBUTTONDOWN => (MouseButton.Right, true),
        Native.WM_RBUTTONUP => (MouseButton.Right, false),
        Native.WM_MBUTTONDOWN => (MouseButton.Middle, true),
        Native.WM_MBUTTONUP => (MouseButton.Middle, false),
        _ => null,
    };

    public void Dispose()
    {
        if (_hook == 0) return;
        Native.UnhookWindowsHookEx(_hook);
        _hook = 0;
    }
}
