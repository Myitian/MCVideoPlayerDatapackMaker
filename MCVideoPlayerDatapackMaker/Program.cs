using ArgumentParser;
using MCVideoPlayerDatapackMaker.Renderers;
using MCVideoPlayerDatapackTemplate;
using System.IO.Compression;

namespace MCVideoPlayerDatapackMaker;

sealed class Program
{
    const string ArgHelp = "--help";
    const string ArgInput = "--input";
    const string ArgOutput = "--output";
    const string ArgIdentifier = "--identifier";
    const string ArgFrameCount = "--frame-count";
    const string ArgDisplayName = "--display-name";
    const string ArgRenderer = "--renderer";
    const string ArgWidth = "--width";
    const string ArgHeight = "--height";
    const string ArgFrameRate = "--frame-rate";
    const string ArgMaterial = "--material";
    const string ArgScaleOptions = "--scale-options";
    const string ArgPaletteOptions = "--palette-options";

    static bool IsValidIdentifier(ReadOnlySpan<char> identifier)
    {
        if (identifier.IsEmpty)
            return false;
        foreach (char c in identifier)
        {
            if (c is not ((>= '0' and <= '9') or (>= 'a' and <= 'z') or '_' or '-' or '.'))
                return false;
        }
        return true;
    }

    static int Main(string[] args)
    {
        Console.InputEncoding = Template.UTF8NoBOM;
        Console.OutputEncoding = Template.UTF8NoBOM;

        ArgParser argx = new(args,
            new(ArgHelp, 0, "-h", "-?"),
            new(ArgInput, 1, "-in", "-i") { Info = "string: Input media file path" },
            new(ArgOutput, 1, "-out", "-o") { Info = "string: Output ZIP file path" },
            new(ArgIdentifier, 1, "-id", "-d") { Info = "string: Identifier, accepted={matching [a-z0-9_-]+}" },
            new(ArgFrameCount, 1, "-frame", "-f") { Info = "int32: Frame count, accepted={>0}" },
            new(ArgDisplayName, 1, "-name", "-n") { Info = "string: Display name, default \"video_player:{identifier}\"" },
            new(ArgRenderer, 1, "-render", "-re") { Info = "string: Renderer name, default=null, accepted={\"shelf\" or \"grayshelf\"}" },
            new(ArgWidth, 1, "-w") { Info = "int32: Render width (blocks)" },
            new(ArgHeight, 1, "-h") { Info = "int32: Render height (blocks)" },
            new(ArgFrameRate, 1, "-fr", "-r") { Info = "string: Render frame rate, default \"20\"" },
            new(ArgMaterial, 1, "-mat", "-m") { Info = "string: Material name" },
            new(ArgScaleOptions, 1) { Info = "string: Lavfi filter `scale` options, accepted={\"\" or starts with ':'}" },
            new(ArgPaletteOptions, 1) { Info = "string: Lavfi filter `paletteuse` options, accepted={\"\" or starts with '='}" }
        );
        if (argx.Results.ContainsKey(ArgHelp))
        {
            argx.WriteString(Console.Error);
            return 0;
        }
        if (!argx.TryGetString(ArgOutput, out string? output) || string.IsNullOrEmpty(output))
        {
            Console.Error.WriteLine("valid output is required");
            argx.WriteString(Console.Error);
            return 1;
        }
        if (!argx.TryGetString(ArgIdentifier, out string? id) || id is null || !IsValidIdentifier(id))
        {
            Console.Error.WriteLine("valid identifier is required");
            argx.WriteString(Console.Error);
            return 1;
        }
        int? overrideFrameCount = null;
        if (argx.TryGet(ArgFrameCount, out int frameCount))
        {
            if (frameCount < 0)
            {
                Console.Error.WriteLine("override frame-count is invalid");
                argx.WriteString(Console.Error);
                return 1;
            }
            overrideFrameCount = frameCount;
        }
        if (!argx.TryGetString(ArgDisplayName, out string? displayName))
            displayName = null;
        if (!argx.TryGetString(ArgFrameRate, out string? frameRate) || string.IsNullOrEmpty(frameRate))
            frameRate = "20";
        IRenderer? renderer = NullRenderer.Instance;
        do
        {
            if (!argx.TryGetString(ArgRenderer, out string? rendererName))
                break;
            if (TryLoadShelfRenderer(argx, frameRate, ref renderer, rendererName) is int code)
            {
                if (code is 0)
                    break;
                return code;
            }
            // TODO: Other renderers
        } while (false);

        FileInfo outputFile = new(output);
        outputFile.Directory?.Create();
        using (FileStream fs = outputFile.Open(FileMode.Create, FileAccess.Write, FileShare.Read))
        {
            using ZipArchive zip = new(fs, ZipArchiveMode.Create);
            Stream outputProvider(string path) => zip.CreateEntry(path).Open();

            int realFrameCount = 0;
            foreach ((string path, Either<Stream, StreamWriter> either) in renderer.WriteFrames(
                "video_player",
                id,
                outputProvider))
            {
                Console.Out.WriteLine(path);
                realFrameCount++;
                if (overrideFrameCount.HasValue && overrideFrameCount.Value <= realFrameCount)
                    break;
            }
            foreach ((string path, Either<Stream, StreamWriter> either) in Template.Generate(
                "video_player",
                id,
                overrideFrameCount ?? realFrameCount,
                outputProvider,
                renderer.Initialize,
                renderer.Remove,
                displayName))
            {
                Console.Out.WriteLine(path);
            }
        }
        Console.Out.WriteLine("* Done!");
        return 0;
    }

    private static int? TryLoadShelfRenderer(ArgParser argx, string frameRate, ref IRenderer renderer, string? rendererName)
    {
        bool? shelfMode = null;
        if (StringComparer.OrdinalIgnoreCase.Equals(rendererName, "shelf"))
            shelfMode = true;
        else if (StringComparer.OrdinalIgnoreCase.Equals(rendererName, "grayshelf"))
            shelfMode = false;
        if (shelfMode.HasValue)
        {
            if (!argx.TryGetString(ArgInput, out string? input) || input is null or "" or "-")
            {
                Console.Error.WriteLine("valid input is required when using ShelfRenderer");
                argx.WriteString(Console.Error);
                return 1;
            }
            if (!argx.TryGet(ArgWidth, out int width) || width < 0)
            {
                Console.Error.WriteLine("valid width is required when using ShelfRenderer");
                argx.WriteString(Console.Error);
                return 1;
            }
            if (!argx.TryGet(ArgHeight, out int height) || height < 0)
            {
                Console.Error.WriteLine("valid height is required when using ShelfRenderer");
                argx.WriteString(Console.Error);
                return 1;
            }
            if (!argx.TryGetString(ArgMaterial, out string? material) || material is null or "")
                material = "minecraft:pale_oak_shelf";
            if (!argx.TryGetString(ArgScaleOptions, out string? scaleOptions) || scaleOptions is null or "")
                scaleOptions = ":flags=lanczos";
            if (!argx.TryGetString(ArgPaletteOptions, out string? paletteOptions) || paletteOptions is null)
                paletteOptions = "";
            if (shelfMode.Value)
                renderer = new ShelfRenderer<ShelfRenderer.Colorful>(input, width, height, frameRate, material, scaleOptions, paletteOptions);
            else
                renderer = new ShelfRenderer<ShelfRenderer.GrayScale>(input, width, height, frameRate, material, scaleOptions, paletteOptions);
            return 0;
        }
        return null;
    }
}