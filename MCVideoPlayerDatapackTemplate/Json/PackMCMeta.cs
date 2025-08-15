namespace MCVideoPlayerDatapackTemplate.Json;

public readonly struct PackMCMeta(string desc, int min, int max)
{
    public readonly Pack Pack { get; } = new(desc, min, max);
}
