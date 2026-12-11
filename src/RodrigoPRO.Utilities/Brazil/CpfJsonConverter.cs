using System.Text.Json;
using System.Text.Json.Serialization;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Reads a <see cref="Cpf"/> from a JSON string, with or without mask, and writes it without mask.
/// Also supports <see cref="Cpf"/> as dictionary key.
/// </summary>
public sealed class CpfJsonConverter : JsonConverter<Cpf>
{
    /// <inheritdoc />
    public override Cpf Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String
            ? Parse(reader.GetString())
            : throw new JsonException("A CPF must be a JSON string.");

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, Cpf value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.Value);
    }

    /// <inheritdoc />
    public override Cpf ReadAsPropertyName(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        Parse(reader.GetString());

    /// <inheritdoc />
    public override void WriteAsPropertyName(Utf8JsonWriter writer, Cpf value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WritePropertyName(value.Value);
    }

    private static Cpf Parse(string? value) =>
        Cpf.TryParse(value, out var result) ? result : throw new JsonException("The value is not a valid CPF.");
}
