using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>
/// Holding Command over a link shows the hand pointer (VS Code, browsers): Windows apps look for Ctrl,
/// so Ctrl is held while Command is down and the mouse moves.
/// </summary>
public class CommandHoverTests : RemapperTestBase
{
    private string Move() => R.ProcessMouseMove().ToString();
    private string Wheel(int delta) => R.ProcessWheel(delta, horizontal: false).ToString();
    private string MouseDown(MouseButton b) => R.ProcessMouse(b, down: true).ToString();
    private string MouseUp(MouseButton b) => R.ProcessMouse(b, down: false).ToString();

    [Fact]
    public void Moving_the_mouse_without_Cmd_does_nothing() => Assert.Equal("pass", Move());

    [Fact]
    public void Moving_the_mouse_with_Cmd_held_holds_Ctrl()
    {
        Down(Vk.LWin);
        Assert.Equal("pass: +LCtrl", Move());
        Assert.Equal("pass", Move());
    }

    [Fact]
    public void Releasing_Cmd_releases_the_hover_Ctrl()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block: -LCtrl", Up(Vk.LWin));
    }

    [Fact]
    public void A_shortcut_after_hovering_lets_go_of_the_hover_Ctrl_first()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block: -LCtrl +LCtrl +C -C -LCtrl", Down(Vk.C));
        Assert.Equal("block", Up(Vk.LWin));
    }

    [Fact]
    public void Cmd_Q_after_hovering_quits_instead_of_locking()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block: -LCtrl +LAlt +F4 -F4 -LAlt", Down(Vk.Q));
    }

    [Fact]
    public void Cmd_click_after_hovering_reuses_the_hover_Ctrl()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block: +LeftButton", MouseDown(MouseButton.Left));
        Assert.Equal("block: -LeftButton", MouseUp(MouseButton.Left));
        Assert.Equal("block: -LCtrl", Up(Vk.LWin));
    }

    [Fact]
    public void Scrolling_after_hovering_keeps_the_hover_Ctrl_so_the_page_zooms()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("pass", Wheel(120));
        Assert.Equal("block: -LCtrl", Up(Vk.LWin));
    }

    [Fact]
    public void Scrolling_with_Cmd_held_and_no_hover_Ctrl_sends_Ctrl_wheel()
    {
        Down(Vk.LWin);
        Assert.Equal("block: +LCtrl Wheel(-120) -LCtrl", Wheel(-120));
    }

    [Fact]
    public void Scrolling_without_Cmd_passes_through()
    {
        Assert.Equal("pass", Wheel(-120));
    }

    [Fact]
    public void Right_click_after_hovering_reuses_the_hover_Ctrl()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block: +RightButton", MouseDown(MouseButton.Right));
        Assert.Equal("block: -RightButton", MouseUp(MouseButton.Right));
        Assert.Equal("block: -LCtrl", Up(Vk.LWin));
    }

    [Fact]
    public void Pressing_the_real_left_Ctrl_during_hover_takes_it_over()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("block", Down(Vk.LCtrl));
        Assert.Equal("pass", Up(Vk.LCtrl));
        Assert.Equal("block", Up(Vk.LWin));
    }

    [Fact]
    public void No_hover_Ctrl_when_Ctrl_is_already_held()
    {
        Down(Vk.LCtrl);
        Down(Vk.LWin);
        Assert.Equal("pass", Move());
    }

    [Fact]
    public void No_hover_Ctrl_while_the_app_switcher_is_open()
    {
        Down(Vk.LWin);
        Down(Vk.Tab);
        Assert.Equal("pass", Move());
    }

    [Fact]
    public void Reset_during_hover_releases_Ctrl()
    {
        Down(Vk.LWin);
        Move();
        Assert.Equal("-LCtrl", string.Join(' ', R.Reset()));
    }
}
