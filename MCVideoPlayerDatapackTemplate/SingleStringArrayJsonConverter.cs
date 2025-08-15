using System.Text.Json;
using System.Text.Json.Serialization;

namespace MCVideoPlayerDatapackTemplate;

public sealed class SingleStringArrayJsonConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
            throw new JsonException("Expected start of array");
        if (!reader.Read())
            throw new JsonException("Unexpected end of JSON input");
        string? result = reader.GetString();
        if (!reader.Read())
            throw new JsonException("Unexpected end of JSON input");
        if (reader.TokenType != JsonTokenType.EndArray)
            throw new JsonException("Expected end of array");
        return result;
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        if (value is not null)
            writer.WriteStringValue(value);
        writer.WriteEndArray();
    }
}