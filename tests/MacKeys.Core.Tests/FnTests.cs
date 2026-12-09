using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>The Magic Keyboard's fn key is invisible to Windows, so right Command acts as fn.</summary>
public class FnTests : RemapperTestBase
{
    [Fact]
    public void Fn_tapped_alone_switches_input_language()
    {
        Assert.Equal("block", Down(Vk.RWin));
        Assert.Equal("block: +LWin +Space -Space -LWin", Up(Vk.RWin));
    }

    [Fact]
    public void Fn_held_with_key_repeat_still_counts_as_a_tap()
    {
        Down(Vk.RWin);
        Down(Vk.RWin);
        Assert.Equal("block: +LWin +Space -Space -LWin", Up(Vk.RWin));
    }

    [Fact]
    public void Fn_F5_sends_a_real_F5()
    {
        Down(Vk.RWin);
        Assert.Equal("block: +F5 -F5", Down(F(5)));
        Assert.Equal("block", Up(F(5)));
    }

    [Fact]
    public void Fn_used_in_a_combo_does_not_switch_language()
    {
        Down(Vk.RWin);
        Down(F(5));
        Up(F(5));
        Assert.Equal("block", Up(Vk.RWin));
    }

    [Theory]
    [InlineData(Vk.Backspace, "block: +Delete -Delete")]
    [InlineData(Vk.Up, "block: +PageUp -PageUp")]
    [InlineData(Vk.Down, "block: +PageDown -PageDown")]
    [InlineData(Vk.Left, "block: +Home -Home")]
    [InlineData(Vk.Right, "block: +End -End")]
    public void Fn_with_editing_key_sends_its_Mac_equivalent(ushort key, string expected)
    {
        Down(Vk.RWin);
        Assert.Equal(expected, Down(key));
    }

    [Fact]
    public void Fn_Shift_Right_keeps_Shift_to_select()
    {
        Down(Vk.LShift);
        Down(Vk.RWin);
        Assert.Equal("block: +End -End", Down(Vk.Right));
    }
}
