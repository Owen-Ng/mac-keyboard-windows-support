using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>Windows-only shortcuts must not leak through the Mac layout.</summary>
public class BlockedWindowsShortcutTests : RemapperTestBase
{
    [Fact]
    public void Option_F4_runs_the_Spotlight_icon_action_not_Alt_F4()
    {
        Down(Vk.LAlt);
        Assert.Equal("block: +LWin +S -S -LWin", Down(Vk.F4));
    }

    [Fact]
    public void Option_F12_still_raises_the_volume()
    {
        Down(Vk.LAlt);
        Assert.Equal("block: +VolumeUp -VolumeUp", Down(Vk.F12));
    }

    [Theory]
    [InlineData(Vk.Tab)]
    [InlineData(Vk.Space)]
    [InlineData(Vk.Escape)]
    public void Option_with_Tab_Space_or_Esc_sends_the_plain_key_without_Alt(ushort key)
    {
        Down(Vk.LAlt);
        var name = Vk.Name(key);
        Assert.Equal($"block: +{name} -{name}", Down(key));
    }

    [Fact]
    public void Cmd_Esc_does_nothing()
    {
        Down(Vk.LWin);
        Assert.Equal("block", Down(Vk.Escape));
        Assert.Equal("block", Up(Vk.Escape));
    }

    [Fact]
    public void Ctrl_Esc_does_not_open_Start()
    {
        Down(Vk.LCtrl);
        Assert.Equal("block", Down(Vk.Escape));
    }

    [Fact]
    public void Cmd_Option_Esc_opens_Task_Manager_like_Force_Quit()
    {
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +LShift +Esc -Esc -LShift -LCtrl", Down(Vk.Escape));
    }
}
