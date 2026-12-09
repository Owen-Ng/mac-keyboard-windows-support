using MacKeys.Core;

namespace MacKeys.Core.Tests;

public class OptionTests : RemapperTestBase
{
    [Fact]
    public void Option_tapped_alone_reaches_windows_never()
    {
        Assert.Equal("block", Down(Vk.LAlt));
        Assert.Equal("block", Up(Vk.LAlt));
    }

    [Theory]
    [InlineData(Vk.Left, "block: +LCtrl +Left -Left -LCtrl")]
    [InlineData(Vk.Right, "block: +LCtrl +Right -Right -LCtrl")]
    [InlineData(Vk.Up, "block: +LCtrl +Up -Up -LCtrl")]
    [InlineData(Vk.Down, "block: +LCtrl +Down -Down -LCtrl")]
    [InlineData(Vk.Backspace, "block: +LCtrl +Backspace -Backspace -LCtrl")]
    public void Option_with_arrow_or_Backspace_works_by_word(ushort key, string expected)
    {
        Down(Vk.LAlt);
        Assert.Equal(expected, Down(key));
    }

    [Fact]
    public void Option_Shift_Right_selects_a_word()
    {
        Down(Vk.LShift);
        Down(Vk.LAlt);
        Assert.Equal("block: +LCtrl +Right -Right -LCtrl", Down(Vk.Right));
    }

    [Fact]
    public void Right_Option_behaves_like_left_Option()
    {
        Assert.Equal("block", Down(Vk.RAlt));
        Assert.Equal("block: +LCtrl +Left -Left -LCtrl", Down(Vk.Left));
    }

    [Fact]
    public void Option_Z_sends_Alt_Z_for_VS_Code_word_wrap()
    {
        Down(Vk.LAlt);
        Assert.Equal("block: +LAlt +Z", Down(Vk.Z));
        Assert.Equal("block: -Z", Up(Vk.Z));
        Assert.Equal("block: -LAlt", Up(Vk.LAlt));
    }

    [Fact]
    public void Option_arrow_after_Option_Z_lifts_Alt_for_the_jump()
    {
        Down(Vk.LAlt);
        Down(Vk.Z);
        Up(Vk.Z);
        Assert.Equal("block: -LAlt +LCtrl +Left -Left -LCtrl +LAlt", Down(Vk.Left));
    }
}
