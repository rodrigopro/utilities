using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// A valid CNPJ, numeric or alphanumeric, stored without mask and with uppercase letters.
/// </summary>
/// <remarks>
/// Instances are created only from valid documents, with <see cref="Parse(string)"/> or <see cref="TryParse(string?, out Cnpj)"/>,
/// and are equal when they represent the same document, with or without mask. <c>default(Cnpj)</c> is not a valid
/// document: reading <see cref="Value"/> or formatting it throws <see cref="InvalidOperationException"/>.
/// Formats: <c>"F"</c> (default) with mask, <c>"N"</c> without mask.
/// In JSON, the value is written without mask and read with or without mask.
/// </remarks>
[JsonConverter(typeof(CnpjJsonConverter))]
public readonly record struct Cnpj : ISpanParsable<Cnpj>, ISpanFormattable
{
    private readonly string? _value;

    private Cnpj(string value) => _value = value;

    /// <summary>
    /// The document without mask (14 characters, uppercase).
    /// </summary>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cnpj)</c>.</exception>
    public string Value => _value ?? throw new InvalidOperationException("The CNPJ is not initialized. Create it with Cnpj.Parse or Cnpj.TryParse.");

    /// <summary>
    /// Parses a CNPJ, with or without mask.
    /// </summary>
    /// <param name="s">The CNPJ.</param>
    /// <returns>The CNPJ.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="s"/> is not a valid CNPJ.</exception>
    public static Cnpj Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse(s.AsSpan());
    }

    /// <summary>
    /// Parses a CNPJ, with or without mask.
    /// </summary>
    /// <param name="s">The CNPJ.</param>
    /// <returns>The CNPJ.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not a valid CNPJ.</exception>
    public static Cnpj Parse(ReadOnlySpan<char> s) =>
        TryParse(s, out var result) ? result : throw new FormatException("The value is not a valid CNPJ.");

    /// <summary>
    /// Tries to parse a CNPJ, with or without mask.
    /// </summary>
    /// <param name="s">The CNPJ.</param>
    /// <param name="result">The CNPJ when valid; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a valid CNPJ; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out Cnpj result) => TryParse(s.AsSpan(), out result);

    /// <summary>
    /// Tries to parse a CNPJ, with or without mask.
    /// </summary>
    /// <param name="s">The CNPJ.</param>
    /// <param name="result">The CNPJ when valid; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a valid CNPJ; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out Cnpj result)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CnpjLength];

        if (DocumentRules.TryNormalizeCnpj(s, buffer))
        {
            result = new Cnpj(new string(buffer));
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Returns the CNPJ with mask.
    /// </summary>
    /// <returns>The formatted CNPJ.</returns>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cnpj)</c>.</exception>
    public override string ToString() => DocumentRules.ApplyPattern(Value, DocumentRules.CnpjPattern);

    /// <summary>
    /// Formats the CNPJ.
    /// </summary>
    /// <param name="format"><c>"F"</c> or <see langword="null"/> for the masked document, <c>"N"</c> for the document without mask.</param>
    /// <returns>The formatted CNPJ.</returns>
    /// <exception cref="FormatException"><paramref name="format"/> is not supported.</exception>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cnpj)</c>.</exception>
    public string ToString(string? format) => format switch
    {
        null or "" or "F" => ToString(),
        "N" => Value,
        _ => throw UnsupportedFormat(format),
    };

    /// <summary>
    /// Tries to format the CNPJ into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination buffer.</param>
    /// <param name="charsWritten">The number of characters written.</param>
    /// <param name="format"><c>"F"</c> or empty for the masked document, <c>"N"</c> for the document without mask.</param>
    /// <returns><see langword="true"/> when the buffer is large enough; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="FormatException"><paramref name="format"/> is not supported.</exception>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cnpj)</c>.</exception>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default)
    {
        if (format.IsEmpty || format.SequenceEqual("F"))
        {
            return DocumentRules.TryApplyPattern(Value, DocumentRules.CnpjPattern, destination, out charsWritten);
        }

        if (format.SequenceEqual("N"))
        {
            var written = Value.AsSpan().TryCopyTo(destination);
            charsWritten = written ? Value.Length : 0;
            return written;
        }

        throw UnsupportedFormat(format.ToString());
    }

    static Cnpj IParsable<Cnpj>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Cnpj>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Cnpj result) =>
        TryParse(s, out result);

    static Cnpj ISpanParsable<Cnpj>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<Cnpj>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Cnpj result) =>
        TryParse(s, out result);

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString(format);

    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(destination, out charsWritten, format);

    private static FormatException UnsupportedFormat(string format) =>
        new($"The format '{format}' is not supported. Use \"F\" or \"N\".");
}
