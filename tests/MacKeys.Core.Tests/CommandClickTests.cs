using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>Command + click becomes Ctrl + click: open link in new tab, multi-select files.</summary>
public class CommandClickTests : RemapperTestBase
{
    private string MouseDown(MouseButton b) => R.ProcessMouse(b, down: true).ToString();
    private string MouseUp(MouseButton b) => R.ProcessMouse(b, down: false).ToString();

    [Fact]
    public void Click_without_Cmd_passes_through()
    {
        Assert.Equal("pass", MouseDown(MouseButton.Left));
        Assert.Equal("pass", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Cmd_click_holds_Ctrl_for_the_click()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton -LCtrl", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Cmd_click_with_Ctrl_already_held_adds_no_second_Ctrl()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("block: +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Releasing_Cmd_before_the_button_still_releases_Ctrl_after_it()
    {
        Down(Vk.LWin);
        MouseDown(MouseButton.Left);
        Assert.Equal("block", Up(Vk.LWin));
        Assert.Equal("block: -LeftButton -LCtrl", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Cmd_right_click_holds_Ctrl_too()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +RightButton", MouseDown(MouseButton.Right));
        Assert.Equal("block: -RightButton -LCtrl", MouseUp(MouseButton.Right));
    }

    [Fact]
    public void Cmd_middle_click_holds_Ctrl_too()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl +MiddleButton", MouseDown(MouseButton.Middle));
        Assert.Equal("block: -MiddleButton -LCtrl", MouseUp(MouseButton.Middle));
    }

    [Fact]
    public void Option_click_holds_Alt_for_the_click()
    {
        Down(Vk.LAlt);
        Assert.Equal("block: +LAlt +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton -LAlt", MouseUp(MouseButton.Left));
        Assert.Equal("block", Up(Vk.LAlt));
    }

    [Fact]
    public void Releasing_Option_before_the_button_still_releases_Alt_after_it()
    {
        Down(Vk.LAlt);
        MouseDown(MouseButton.Left);
        Assert.Equal("block", Up(Vk.LAlt));
        Assert.Equal("block: -LeftButton -LAlt", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Option_click_after_Option_Z_reuses_the_held_Alt()
    {
        Down(Vk.LAlt);
        Down(Vk.Z);
        Up(Vk.Z);
        Assert.Equal("block: +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton", MouseUp(MouseButton.Left));
        Assert.Equal("block: -LAlt", Up(Vk.LAlt));
    }

    [Fact]
    public void Cmd_Option_click_holds_Ctrl_and_Alt()
    {
        Down(Vk.LWin);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +LAlt +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton -LAlt -LCtrl", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Reset_during_an_Option_click_releases_the_button_and_Alt()
    {
        Down(Vk.LAlt);
        MouseDown(MouseButton.Left);
        Assert.Equal("-LeftButton -LAlt", string.Join(' ', R.Reset()));
    }

    [Fact]
    public void Cmd_C_during_a_Cmd_click_does_not_press_Ctrl_twice()
    {
        Down(Vk.LWin);
        MouseDown(MouseButton.Left);
        Assert.Equal("block: +C -C", Down(Vk.C));
    }

    [Fact]
    public void Cmd_Q_during_a_Cmd_click_quits_instead_of_locking()
    {
        Down(Vk.LWin);
        MouseDown(MouseButton.Left);
        Assert.Equal("block: -LCtrl +LAlt +F4 -F4 -LAlt +LCtrl", Down(Vk.Q));
    }

    [Fact]
    public void Reset_during_a_Cmd_click_releases_the_button_and_Ctrl()
    {
        Down(Vk.LWin);
        MouseDown(MouseButton.Left);
        Assert.Equal("-LeftButton -LCtrl", string.Join(' ', R.Reset()));
    }
}
