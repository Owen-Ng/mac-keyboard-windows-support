using MacKeys.Core;

namespace MacKeys.Core.Tests;

public class ControlTests : RemapperTestBase
{
    public ControlTests() => Down(Vk.LCtrl);

    [Fact]
    public void Ctrl_C_passes_through() => Assert.Equal("pass", Down(Vk.C));

    [Fact]
    public void Ctrl_Left_switches_to_the_desktop_on_the_left() =>
        Assert.Equal("block: +LWin +Left -Left -LWin", Down(Vk.Left));

    [Fact]
    public void Ctrl_Right_switches_to_the_desktop_on_the_right() =>
        Assert.Equal("block: +LWin +Right -Right -LWin", Down(Vk.Right));

    [Fact]
    public void Ctrl_Up_opens_Task_View() =>
        Assert.Equal("block: -LCtrl +LWin +Tab -Tab -LWin +LCtrl", Down(Vk.Up));
}
