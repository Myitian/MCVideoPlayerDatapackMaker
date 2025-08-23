using System.Buffers;
using System.Diagnostics;
using System.Drawing;

namespace MCVideoPlayerDatapackMaker;

public class FFmpegVideoDecoder : IDisposable
{
    private readonly Process ffmpeg;
    private readonly Stream input;
    private readonly Stream output;
    private readonly byte[] buffer;
    private readonly Memory<byte> memory;
    private readonly bool fromPool;

    public int FrameSize { get; }
    public int Index { get; protected set; }
    public Size Size { get; protected set; }
    public bool IsRunning { get; protected set; }

    public FFmpegVideoDecoder(
        int frameSize,
        string sourceFile,
        string ffmpegName = "ffmpeg",
        ReadOnlySpan<string> inputOptions = default,
        ReadOnlySpan<string> outputOptions = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(frameSize);
        FrameSize = frameSize;
        if (frameSize <= 1048576 * 4)
        {
            fromPool = true;
            buffer = ArrayPool<byte>.Shared.Rent(frameSize);
            memory = buffer.AsMemory(0, frameSize);
        }
        else
        {
            fromPool = false;
            buffer = GC.AllocateUninitializedArray<byte>(frameSize);
            memory = buffer;
        }

        ProcessStartInfo psi = new(ffmpegName)
        {
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        foreach (string option in inputOptions)
            psi.ArgumentList.Add(option);
        psi.ArgumentList.Add("-i");
        psi.ArgumentList.Add(sourceFile);
        foreach (string option in outputOptions)
            psi.ArgumentList.Add(option);
        psi.ArgumentList.Add("-");
        ffmpeg = Process.Start(psi) ?? throw new Exception();
        input = ffmpeg.StandardInput.BaseStream;
        output = ffmpeg.StandardOutput.BaseStream;
        IsRunning = true;
    }
    public void Write(ReadOnlySpan<byte> data)
    {
        input.Write(data);
    }
    public ValueTask WriteAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default)
    {
        return input.WriteAsync(data, cancellationToken);
    }
    public void CloseInput()
    {
        input.Dispose();
    }
    public ValueTask CloseInputAsync()
    {
        return input.DisposeAsync();
    }
    public Memory<byte> DecodeFrame()
    {
        return memory[..output.ReadAtLeast(memory.Span, FrameSize, false)];
    }
    public async ValueTask<Memory<byte>> DecodeFrameAsync()
    {
        return memory[..await output.ReadAtLeastAsync(memory, FrameSize, false)];
    }
    public void Kill()
    {
        input.Dispose();
        ffmpeg.Kill();
        IsRunning = false;
    }
    public void Dispose()
    {
        input.Dispose();
        output.Dispose();
        ffmpeg.WaitForExit();
        IsRunning = false;
        if (fromPool)
            ArrayPool<byte>.Shared.Return(buffer);
        GC.SuppressFinalize(this);
    }
}
