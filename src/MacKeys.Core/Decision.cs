namespace MacKeys.Core;

/// <summary>Something the host must do on the remapper's behalf.</summary>
public abstract record Output;

/// <summary>Inject a key press or release.</summary>
public sealed record KeyOut(ushort Vk, bool Down) : Output
{
    public override string ToString() => (Down ? "+" : "-") + MacKeys.Core.Vk.Name(Vk);
}

public enum MouseButton { Left, Right, Middle }

/// <summary>Inject a mouse button press or release at the current pointer position.</summary>
public sealed record MouseOut(MouseButton Button, bool Down) : Output
{
    public override string ToString() => (Down ? "+" : "-") + Button + "Button";
}

/// <summary>Inject a scroll-wheel turn (120 = one notch; positive is up or right).</summary>
public sealed record WheelOut(int Delta, bool Horizontal) : Output
{
    public override string ToString() => (Horizontal ? "HWheel" : "Wheel") + $"({Delta})";
}

/// <summary>A system action that has no key code (brightness, Do Not Disturb).</summary>
public sealed record CommandOut(Command Command) : Output
{
    public override string ToString() => Command.ToString();
}

public enum Command
{
    BrightnessDown,
    BrightnessUp,
    ToggleDoNotDisturb,
    /// <summary>Open Windows Search, or close it if it is already open (like Spotlight).</summary>
    ToggleSearch,
    /// <summary>Snipping Tool, for screenshots and screen recording (Command + Shift + 5).</summary>
    OpenSnippingTool,
    LockScreen,
    /// <summary>Minimize the front window.</summary>
    MinimizeWindow,
    /// <summary>Minimize every window of the front app (Windows has no "hide").</summary>
    HideApp,
}

/// <summary>What to do with one physical key event.</summary>
public sealed record Decision(bool Suppress, IReadOnlyList<Output> Outputs)
{
    public static readonly Decision Pass = new(false, []);

    public static Decision Block(params Output[] outputs) => new(true, outputs);

    /// <summary>"pass", "block", "block: +LCtrl +C -C -LCtrl", or "pass: +LCtrl" (let the event through, then inject).</summary>
    public override string ToString() =>
        (Suppress ? "block" : "pass") + (Outputs.Count == 0 ? "" : ": " + string.Join(' ', Outputs));
}
