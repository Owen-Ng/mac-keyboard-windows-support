using MacKeys.Core;

namespace MacKeys.Core.Tests;

public class CommandNavigationTests : RemapperTestBase
{
    public CommandNavigationTests() => Down(Vk.LWin);

    [Theory]
    [InlineData(Vk.Left, "block: +Home -Home")]
    [InlineData(Vk.Right, "block: +End -End")]
    [InlineData(Vk.Up, "block: +LCtrl +Home -Home -LCtrl")]
    [InlineData(Vk.Down, "block: +LCtrl +End -End -LCtrl")]
    public void Cmd_arrow_jumps_to_line_or_document_edge(ushort arrow, string expected) =>
        Assert.Equal(expected, Down(arrow));

    [Fact]
    public void Cmd_Shift_arrow_selects_to_line_edge()
    {
        Down(Vk.LShift);
        Assert.Equal("block: +Home -Home", Down(Vk.Left));
    }

    [Fact]
    public void Cmd_Backspace_deletes_to_start_of_line()
    {
        Assert.Equal("block: +LShift +Home -Home -LShift +Backspace -Backspace", Down(Vk.Backspace));
    }

    [Fact]
    public void Cmd_open_bracket_goes_back() =>
        Assert.Equal("block: +LAlt +Left -Left -LAlt", Down(Vk.OpenBracket));

    [Fact]
    public void Cmd_close_bracket_goes_forwa rd() =>
        Assert.Equal("block: +LAlt +Right -Right -LAlt", Down(Vk.CloseBracket));

    [Fact]
    public void Cmd_open_brace_with_Shift_goes_back_without_Shift()
    {
        Down(Vk.LShift);
        Assert.Equal("block: -LShift +LAlt +Left -Left -LAlt +LShift", Down(Vk.OpenBracket));
    }

    [Fact]
    public void Cmd_Tab_holds_Alt_until_Cmd_is_released()
    {
        Assert.Equal("block: +LAlt +Tab -Tab", Down(Vk.Tab));
        Assert.Equal("block", Up(Vk.Tab));
        Assert.Equal("block: +Tab -Tab", Down(Vk.Tab));
        Up(Vk.Tab);
        Assert.Equal("block: -LAlt", Up(Vk.LWin));
    }

    [Fact]
    public void Cmd_Shift_Tab_steps_backwards()
    {
        Down(Vk.LShift);
        Assert.Equal("block: +LAlt +Tab -Tab", Down(Vk.Tab));
    }

    [Fact]
    public void Arrows_move_through_the_open_app_switcher()
    {
        Down(Vk.Tab);
        Up(Vk.Tab);
        Assert.Equal("block: +Right -Right", Down(Vk.Right));
    }
}
