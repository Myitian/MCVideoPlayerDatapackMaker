using System.Runtime.CompilerServices;

namespace MCVideoPlayerDatapackTemplate;

[InterpolatedStringHandler]
public readonly ref struct TextWriterInterpolatedStringHandler
{
    private readonly TextWriter _writer;
    public TextWriterInterpolatedStringHandler(int literalLength, int formattedCount, TextWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);
        _writer = writer;
    }
    public void AppendLiteral(string value)
    {
        _writer.Write(value);
    }
    public void AppendFormatted<T>(T value)
    {
        _writer.Write(value?.ToString());
    }
    public void AppendFormatted<T>(T value, string? format) where T : IFormattable
    {
        _writer.Write(value?.ToString(format, null));
    }
    public void AppendFormatted<T>(T value, int alignment)
    {
        if (value?.ToString() is string str)
        {
            if (alignment > 0)
                _writer.Write(str.PadLeft(alignment));
            else if (alignment < 0)
                _writer.Write(str.PadRight(-alignment));
            else
                _writer.Write(str);
        }
    }
    public void AppendFormatted<T>(T value, int alignment, string? format) where T : IFormattable
    {
        if (value?.ToString(format, null) is string str)
        {
            if (alignment > 0)
                _writer.Write(str.PadLeft(alignment));
            else if (alignment < 0)
                _writer.Write(str.PadRight(-alignment));
            else
                _writer.Write(str);
        }
    }
    public void AppendFormatted(string? value)
    {
        _writer.Write(value);
    }
    public void AppendFormatted(ReadOnlySpan<char> value)
    {
        _writer.Write(value);
    }
    public void AppendFormatted(object? value)
    {
        _writer.Write(value);
    }
}
