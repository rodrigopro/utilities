using System.Text.Json;
using System.Text.Json.Serialization;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Reads a <see cref="Cnpj"/> from a JSON string, with or without mask, and writes it without mask.
/// Also supports <see cref="Cnpj"/> as dictionary key.
/// </summary>
public sealed class CnpjJsonConverter : JsonConverter<Cnpj>
{
    /// <inheritdoc />
    public override Cnpj Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String
            ? Parse(reader.GetString())
            : throw new JsonException("A CNPJ must be a JSON string.");

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Cnpj value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.Value);
    }

    /// <inheritdoc />
    public override Cnpj ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Parse(reader.GetString());

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, Cnpj value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WritePropertyName(value.Value);
    }

    private static Cnpj Parse(string? value) =>
        Cnpj.TryParse(value, out var result) ? result : throw new JsonException("The value is not a valid CNPJ.");
}
