using MacKeys.Core;

namespace MacKeys.Core.Tests;

public abstract class RemapperTestBase
{
    protected readonly Remapper R = new();

    protected string Down(ushort vk) => R.Process(vk, down: true).ToString();
    protected string Up(ushort vk) => R.Process(vk, down: false).ToString();

    /// <summary>Virtual-key code of F1..F12.</summary>
    protected static ushort F(int n) => (ushort)(Vk.F1 + n - 1);
}
