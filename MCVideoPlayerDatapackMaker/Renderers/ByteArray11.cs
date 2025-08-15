using System.Runtime.CompilerServices;

namespace MCVideoPlayerDatapackMaker.Renderers;

[InlineArray(11)]
public struct ByteArray11
{
    private byte _;

    public int WriteInt32String(int value)
    {
        value.TryFormat(this, out int bytes);
        return bytes;
    }
}