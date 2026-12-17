using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>Screenshots, emoji, lock, minimize, hide, full screen and tab switching.</summary>
public class MacExtrasTests : RemapperTestBase
{
    [Fact]
    public void Cmd_Shift_3_takes_a_full_screenshot()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: -LShift +LWin +PrintScreen -PrintScreen -LWin +LShift", Down(Vk.D3));
    }

    [Fact]
    public void Cmd_Shift_4_snips_an_area()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: +LWin +S -S -LWin", Down(Vk.D4));
    }

    [Fact]
    public void Cmd_Shift_5_opens_the_Snipping_Tool()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: OpenSnippingTool", Down(Vk.D5));
    }

    [Fact]
    public void Cmd_3_without_Shift_is_still_Ctrl_3()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +3 -3 -LCtrl", Down(Vk.D3));
    }

    [Fact]
    public void Ctrl_Cmd_Space_opens_the_emoji_picker()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("block: -LCtrl +LWin +. -. -LWin +LCtrl", Down(Vk.Space));
    }

    [Fact]
    public void Ctrl_Cmd_Q_locks_the_screen()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("block: LockScreen", Down(Vk.Q));
    }

    [Fact]
    public void Cmd_M_minimizes_the_window()
    {
        Down(Vk.LWin);
        Assert.Equal("block: MinimizeWindow", Down(Vk.M));
    }

    [Fact]
    public void Cmd_Shift_M_is_still_Ctrl_Shift_M()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +M -M -LCtrl", Down(Vk.M));
    }

    [Fact]
    public void Cmd_H_hides_the_app()
    {
        Down(Vk.LWin);
        Assert.Equal("block: HideApp", Down(Vk.H));
    }

    [Fact]
    public void Cmd_Shift_H_is_still_Ctrl_Shift_H()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +H -H -LCtrl", Down(Vk.H));
    }

    [Fact]
    public void Cmd_Option_F_opens_find_and_replace()
    {
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +H -H -LCtrl", Down(Vk.F));
    }

    [Fact]
    public void Cmd_Y_opens_browser_history()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +H -H -LCtrl", Down(Vk.Y));
    }

    [Fact]
    public void Ctrl_Cmd_F_toggles_full_screen()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("block: -LCtrl +F11 -F11 +LCtrl", Down(Vk.F));
    }

    [Fact]
    public void Cmd_Option_unmapped_key_sends_Ctrl_Alt_key()
    {
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +LAlt +T -T -LAlt -LCtrl", Down(Vk.T));
        Assert.Equal("block", Up(Vk.T));
        Assert.Equal("block", Up(Vk.LAlt));
    }

    [Fact]
    public void Cmd_Option_Shift_key_keeps_Shift()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +LAlt +S -S -LAlt -LCtrl", Down(Vk.S));
    }

    [Theory]
    [InlineData(Vk.Left, "block: +LCtrl +PageUp -PageUp -LCtrl")]
    [InlineData(Vk.Right, "block: +LCtrl +PageDown -PageDown -LCtrl")]
    public void Cmd_Option_arrow_switches_tabs(ushort arrow, string expected)
    {
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal(expected, Down(arrow));
    }
}
