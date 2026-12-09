using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>Control + click is a right-click, as on a Mac.</summary>
public class ControlClickTests : RemapperTestBase
{
    private string MouseDown(MouseButton b) => R.ProcessMouse(b, down: true).ToString();
    private string MouseUp(MouseButton b) => R.ProcessMouse(b, down: false).ToString();

    [Fact]
    public void Ctrl_click_becomes_a_right_click_without_Ctrl()
    {
        Down(Vk.LCtrl);
        Assert.Equal("block: -LCtrl +RightButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -RightButton +LCtrl", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Releasing_Ctrl_before_the_button_does_not_press_Ctrl_again()
    {
        Down(Vk.LCtrl);
        MouseDown(MouseButton.Left);
        Assert.Equal("block", Up(Vk.LCtrl));
        Assert.Equal("block: -RightButton", MouseUp(MouseButton.Left));
    }

    [Fact]
    public void Ctrl_key_repeat_during_a_Ctrl_click_stays_hidden_from_Windows()
    {
        Down(Vk.LCtrl);
        MouseDown(MouseButton.Left);
        Assert.Equal("block", Down(Vk.LCtrl));
    }

    [Fact]
    public void Ctrl_right_click_passes_through()
    {
        Down(Vk.LCtrl);
        Assert.Equal("pass", MouseDown(MouseButton.Right));
    }

    [Fact]
    public void Cmd_Ctrl_click_is_still_a_Ctrl_click()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("block: +LeftButton", MouseDown(MouseButton.Left));
    }

    [Fact]
    public void Reset_during_a_Ctrl_click_releases_the_right_button()
    {
        Down(Vk.LCtrl);
        MouseDown(MouseButton.Left);
        Assert.Equal("-RightButton", string.Join(' ', R.Reset()));
    }
}
