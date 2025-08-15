using MCVideoPlayerDatapackTemplate.Json;
using System.Text.Json.Serialization;

namespace MCVideoPlayerDatapackTemplate;

[JsonSourceGenerationOptions(
    WriteIndented = false,
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(PackMCMeta))]
[JsonSerializable(typeof(Pack))]
[JsonSerializable(typeof(TagFile))]
public sealed partial class AppJsonSerializerContext : JsonSerializerContext;