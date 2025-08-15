namespace MCVideoPlayerDatapackTemplate;

public enum Facing
{
    South,
    West,
    North,
    East
}

public static class FacingExtension
{
    public static string AsString(this Facing facing)
    {
        return facing switch
        {
            Facing.South => "south",
            Facing.West => "west",
            Facing.North => "north",
            Facing.East => "east",
            _ => facing.ToString(),
        };
    }
}