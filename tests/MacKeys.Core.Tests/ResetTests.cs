using MacKeys.Core;

namespace MacKeys.Core.Tests;

/// <summary>Turning the app off mid-combo must not leave injected keys stuck down.</summary>
public class ResetTests : RemapperTestBase
{
    private string Reset() => string.Join(' ', R.Reset());

    [Fact]
    public void Reset_with_nothing_held_sends_nothing() => Assert.Equal("", Reset());

    [Fact]
    public void Reset_during_Cmd_Tab_releases_the_injected_Alt()
    {
        Down(Vk.LWin);
        Down(Vk.Tab);
        Assert.Equal("-LAlt", Reset());
    }

    [Fact]
    public void Reset_during_Option_Z_releases_Z_then_Alt()
    {
        Down(Vk.LAlt);
        Down(Vk.Z);
        Assert.Equal("-Z -LAlt", Reset());
    }

    [Fact]
    public void After_reset_keys_pass_through_again()
    {
        Down(Vk.LWin);
        Reset();
        Assert.Equal("pass", Down(Vk.C));
    }
}
