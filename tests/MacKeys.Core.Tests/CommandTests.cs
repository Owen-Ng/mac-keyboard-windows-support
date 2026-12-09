using MacKeys.Core;

namespace MacKeys.Core.Tests;

public class CommandTests : RemapperTestBase
{
    [Fact]
    public void Plain_key_passes_through()
    {
        Assert.Equal("pass", Down(Vk.A));
        Assert.Equal("pass", Up(Vk.A));
    }

    [Fact]
    public void Cmd_tapped_alone_reaches_windows_never()
    {
        Assert.Equal("block", Down(Vk.LWin));
        Assert.Equal("block", Up(Vk.LWin));
    }

    [Fact]
    public void Cmd_C_sends_Ctrl_C()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +C -C -LCtrl", Down(Vk.C));
        Assert.Equal("block", Up(Vk.C));
    }

    [Fact]
    public void Cmd_letter_held_repeats_Ctrl_letter()
    {
        Down(Vk.LWin);
        Down(Vk.V);
        Assert.Equal("block: +LCtrl +V -V -LCtrl", Down(Vk.V));
    }

    [Fact]
    public void Cmd_Shift_T_keeps_the_physical_Shift()
    {
        Assert.Equal("pass", Down(Vk.LShift));
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +T -T -LCtrl", Down(Vk.T));
    }

    [Fact]
    public void Key_pressed_before_Cmd_still_releases_normally()
    {
        Down(Vk.C);
        Down(Vk.LWin);
        Assert.Equal("pass", Up(Vk.C));
    }

    [Fact]
    public void Cmd_W_sends_Ctrl_W()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +W -W -LCtrl", Down(Vk.W));
    }

    [Fact]
    public void Cmd_Q_sends_Alt_F4()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LAlt +F4 -F4 -LAlt", Down(Vk.Q));
    }

    [Fact]
    public void Cmd_Shift_Z_sends_Ctrl_Y_without_Shift()
    {
        Down(Vk.LShift);
        Down(Vk.LWin);
        Assert.Equal("block: -LShift +LCtrl +Y -Y -LCtrl +LShift", Down(Vk.Z));
    }

    [Fact]
    public void Cmd_Space_opens_Windows_Search()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LWin +S -S -LWin", Down(Vk.Space));
    }

    [Fact]
    public void Cmd_released_after_combo_sends_nothing()
    {
        Down(Vk.LWin);
        Down(Vk.C);
        Up(Vk.C);
        Assert.Equal("block", Up(Vk.LWin));
    }
}
