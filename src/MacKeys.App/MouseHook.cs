using System.ComponentModel;
using System.Runtime.InteropServices;
using MacKeys.Core;

namespace MacKeys.App;

/// <summary>
/// Global low-level mouse hook: buttons (Command + click, Control + click), pointer moves (Command + hover
/// over links) and the scroll wheel. Injected events pass straight through.
/// </summary>
internal sealed unsafe class MouseHook : IDisposable
{
    /// <summary>Returns true to block the event.</summary>
    public delegate bool ButtonHandler(MouseButton button, bool down);

    /// <summary>Returns true to block the event.</summary>
    public delegate bool WheelHandler(int delta, bool horizontal);

    private readonly ButtonHandler _handler;
    private readonly Action _onMove;
    private readonly WheelHandler _onWheel;
    private readonly Native.HookProc _proc;  // held so the GC keeps the callback alive
    private nint _hook;

    public MouseHook(ButtonHandler handler, Action onMove, WheelHandler onWheel)
    {
        _handler = handler;
        _onMove = onMove;
        _onWheel = onWheel;
        _proc = HookProc;
        _hook = Native.SetWindowsHookExW(Native.WH_MOUSE_LL, Marshal.GetFunctionPointerForDelegate(_proc),
            Native.GetModuleHandleW(null), 0);
        if (_hook == 0) throw new Win32Exception(Marshal.GetLastPInvokeError(), "Could not install the mouse hook");
    }

    private nint HookProc(int code, nint wParam, nint lParam)
    {
        if (code >= 0)
        {
            var m = (Native.MSLLHOOKSTRUCT*)lParam;
            if ((m->flags & Native.LLMHF_INJECTED) == 0)
            {
                try
                {
                    switch (wParam)
                    {
                        case Native.WM_MOUSEMOVE:
                            _onMove();  // moves are never blocked
                            break;
                        case Native.WM_MOUSEWHEEL or Native.WM_MOUSEHWHEEL:
                            var delta = (short)(m->mouseData >> 16);
                            if (_onWheel(delta, wParam == Native.WM_MOUSEHWHEEL)) return 1;
                            break;
                        default:
                            if (ToButton(wParam) is var (button, down) && _handler(button, down)) return 1;
                            break;
                    }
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
