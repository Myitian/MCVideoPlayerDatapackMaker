namespace MCVideoPlayerDatapackTemplate.Json;

public readonly struct Pack(string desc, int min, int max)
{
    public readonly string Description => desc;
    public readonly int MinFormat => min;
    public readonly int MaxFormat => max;
}
