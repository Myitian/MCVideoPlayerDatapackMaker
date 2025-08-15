using System.Text.Json.Serialization;

namespace MCVideoPlayerDatapackTemplate.Json;

public readonly struct TagFile(string value)
{
    [JsonConverter(typeof(SingleStringArrayJsonConverter))]
    public readonly string Values => value;
}
