namespace MacKeys.Core;

/// <summary>Windows virtual-key codes used by the remapper.</summary>
public static class Vk
{
    public const ushort Backspace = 0x08;
    public const ushort Tab = 0x09;
    public const ushort Enter = 0x0D;
    public const ushort Escape = 0x1B;
    public const ushort Space = 0x20;
    public const ushort PageUp = 0x21;
    public const ushort PageDown = 0x22;
    public const ushort End = 0x23;
    public const ushort Home = 0x24;
    public const ushort Left = 0x25;
    public const ushort Up = 0x26;
    public const ushort Right = 0x27;
    public const ushort Down = 0x28;
    public const ushort PrintScreen = 0x2C;
    public const ushort Delete = 0x2E;

    public const ushort D3 = 0x33;
    public const ushort D4 = 0x34;
    public const ushort D5 = 0x35;

    public const ushort A = 0x41;
    public const ushort C = 0x43;
    public const ushort F = 0x46;
    public const ushort H = 0x48;
    public const ushort M = 0x4D;
    public const ushort Q = 0x51;
    public const ushort S = 0x53;
    public const ushort T = 0x54;
    public const ushort V = 0x56;
    public const ushort W = 0x57;
    public const ushort X = 0x58;
    public const ushort Y = 0x59;
    public const ushort Z = 0x5A;

    public const ushort LWin = 0x5B;   // left Command
    public const ushort RWin = 0x5C;   // right Command, used as fn

    public const ushort F1 = 0x70;
    public const ushort F4 = 0x73;
    public const ushort F11 = 0x7A;
    public const ushort F12 = 0x7B;

    public const ushort LShift = 0xA0;
    public const ushort RShift = 0xA1;
    public const ushort LCtrl = 0xA2;
    public const ushort RCtrl = 0xA3;
    public const ushort LAlt = 0xA4;   // Option
    public const ushort RAlt = 0xA5;

    public const ushort VolumeMute = 0xAD;
    public const ushort VolumeDown = 0xAE;
    public const ushort VolumeUp = 0xAF;
    public const ushort MediaNext = 0xB0;
    public const ushort MediaPrev = 0xB1;
    public const ushort MediaPlayPause = 0xB3;

    public const ushort Period = 0xBE;
    public const ushort OpenBracket = 0xDB;   // [ {
    public const ushort CloseBracket = 0xDD;  // ] }

    public static bool IsLetterOrDigit(ushort vk) => vk is >= 0x30 and <= 0x39 or >= 0x41 and <= 0x5A;
    public static bool IsFunctionKey(ushort vk) => vk is >= F1 and <= F12;

    public static string Name(ushort vk) => vk switch
    {
        Backspace => "Backspace", Tab => "Tab", Enter => "Enter", Escape => "Esc", Space => "Space",
        PageUp => "PageUp", PageDown => "PageDown", End => "End", Home => "Home",
        Left => "Left", Up => "Up", Right => "Right", Down => "Down", Delete => "Delete", PrintScreen => "PrintScreen",
        LWin => "LWin", RWin => "RWin",
        LShift => "LShift", RShift => "RShift", LCtrl => "LCtrl", RCtrl => "RCtrl", LAlt => "LAlt", RAlt => "RAlt",
        VolumeMute => "VolumeMute", VolumeDown => "VolumeDown", VolumeUp => "VolumeUp",
        MediaNext => "MediaNext", MediaPrev => "MediaPrev", MediaPlayPause => "MediaPlayPause",
        OpenBracket => "[", CloseBracket => "]", Period => ".",
        _ when IsFunctionKey(vk) => $"F{vk - F1 + 1}",
        _ when IsLetterOrDigit(vk) => ((char)vk).ToString(),
        _ => $"0x{vk:X2}",
    };
}
