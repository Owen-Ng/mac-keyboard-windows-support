using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>F1–F12 pressed without fn do what their Magic Keyboard icons show.</summary>
public class FunctionRowTests : RemapperTestBase
{
    [Theory]
    [InlineData(1, "block: BrightnessDown")]
    [InlineData(2, "block: BrightnessUp")]
    [InlineData(3, "block: +LWin +Tab -Tab -LWin")]
    [InlineData(4, "block: +LWin +S -S -LWin")]
    [InlineData(5, "block: +LWin +H -H -LWin")]
    [InlineData(6, "block: ToggleDoNotDisturb")]
    [InlineData(7, "block: +MediaPrev -MediaPrev")]
    [InlineData(8, "block: +MediaPlayPause -MediaPlayPause")]
    [InlineData(9, "block: +MediaNext -MediaNext")]
    [InlineData(10, "block: +VolumeMute -VolumeMute")]
    [InlineData(11, "block: +VolumeDown -VolumeDown")]
    [InlineData(12, "block: +VolumeUp -VolumeUp")]
    public void F_key_alone_runs_its_icon_action(int n, string expected)
    {
        Assert.Equal(expected, Down(F(n)));
        Assert.Equal("block", Up(F(n)));
    }

    [Fact]
    public void Holding_F12_keeps_raising_the_volume()
    {
        Down(F(12));
        Assert.Equal("block: +VolumeUp -VolumeUp", Down(F(12)));
    }
}
