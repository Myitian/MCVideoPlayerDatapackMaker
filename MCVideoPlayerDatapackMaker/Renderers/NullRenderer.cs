using MCVideoPlayerDatapackTemplate;

namespace MCVideoPlayerDatapackMaker.Renderers;

public sealed class NullRenderer : IRenderer
{
    public static readonly NullRenderer Instance = new();
    public void Initialize(string name, Facing facing, StreamWriter sw) { }
    public void Remove(StreamWriter sw) { }
    public IEnumerable<(string, Either<Stream, StreamWriter>)> WriteFrames(string @namespace, string id, OutputProvider outputProvider) => [];
}
