using MCVideoPlayerDatapackTemplate;

namespace MCVideoPlayerDatapackMaker.Renderers;

public interface IRenderer
{
    void Initialize(string name, Facing facing, StreamWriter sw);
    void Remove(StreamWriter sw);
    IEnumerable<(string, Either<Stream, StreamWriter>)> WriteFrames(string @namesapce, string id, OutputProvider outputProvider);
}
