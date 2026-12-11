using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// A valid CPF, stored without mask.
/// </summary>
/// <remarks>
/// Instances are created only from valid documents, with <see cref="Parse(string)"/> or <see cref="TryParse(string?, out Cpf)"/>,
/// and are equal when they represent the same document, with or without mask. <c>default(Cpf)</c> is not a valid
/// document: reading <see cref="Value"/> or formatting it throws <see cref="InvalidOperationException"/>.
/// Formats: <c>"F"</c> (default) with mask, <c>"N"</c> without mask.
/// In JSON, the value is written without mask and read with or without mask.
/// </remarks>
[JsonConverter(typeof(CpfJsonConverter))]
public readonly record struct Cpf : ISpanParsable<Cpf>, ISpanFormattable
{
    private readonly string? _value;

    private Cpf(string value) => _value = value;

    /// <summary>
    /// The document without mask (11 digits).
    /// </summary>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cpf)</c>.</exception>
    public string Value => _value ?? throw new InvalidOperationException("The CPF is not initialized. Create it with Cpf.Parse or Cpf.TryParse.");

    /// <summary>
    /// Parses a CPF, with or without mask.
    /// </summary>
    /// <param name="s">The CPF.</param>
    /// <returns>The CPF.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="s"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="s"/> is not a valid CPF.</exception>
    public static Cpf Parse(string s)
    {
        ArgumentNullException.ThrowIfNull(s);
        return Parse(s.AsSpan());
    }

    /// <summary>
    /// Parses a CPF, with or without mask.
    /// </summary>
    /// <param name="s">The CPF.</param>
    /// <returns>The CPF.</returns>
    /// <exception cref="FormatException"><paramref name="s"/> is not a valid CPF.</exception>
    public static Cpf Parse(ReadOnlySpan<char> s) =>
        TryParse(s, out var result) ? result : throw new FormatException("The value is not a valid CPF.");

    /// <summary>
    /// Tries to parse a CPF, with or without mask.
    /// </summary>
    /// <param name="s">The CPF.</param>
    /// <param name="result">The CPF when valid; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a valid CPF; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse([NotNullWhen(true)] string? s, out Cpf result) => TryParse(s.AsSpan(), out result);

    /// <summary>
    /// Tries to parse a CPF, with or without mask.
    /// </summary>
    /// <param name="s">The CPF.</param>
    /// <param name="result">The CPF when valid; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> when <paramref name="s"/> is a valid CPF; otherwise, <see langword="false"/>.</returns>
    public static bool TryParse(ReadOnlySpan<char> s, out Cpf result)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CpfLength];

        if (DocumentRules.TryNormalizeCpf(s, buffer))
        {
            result = new Cpf(new string(buffer));
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Returns the CPF with mask.
    /// </summary>
    /// <returns>The formatted CPF.</returns>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cpf)</c>.</exception>
    public override string ToString() => DocumentRules.ApplyPattern(Value, DocumentRules.CpfPattern);

    /// <summary>
    /// Formats the CPF.
    /// </summary>
    /// <param name="format"><c>"F"</c> or <see langword="null"/> for the masked document, <c>"N"</c> for the document without mask.</param>
    /// <returns>The formatted CPF.</returns>
    /// <exception cref="FormatException"><paramref name="format"/> is not supported.</exception>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cpf)</c>.</exception>
    public string ToString(string? format) => format switch
    {
        null or "" or "F" => ToString(),
        "N" => Value,
        _ => throw UnsupportedFormat(format),
    };

    /// <summary>
    /// Tries to format the CPF into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination buffer.</param>
    /// <param name="charsWritten">The number of characters written.</param>
    /// <param name="format"><c>"F"</c> or empty for the masked document, <c>"N"</c> for the document without mask.</param>
    /// <returns><see langword="true"/> when the buffer is large enough; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="FormatException"><paramref name="format"/> is not supported.</exception>
    /// <exception cref="InvalidOperationException">The instance is <c>default(Cpf)</c>.</exception>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default)
    {
        if (format.IsEmpty || format.SequenceEqual("F"))
        {
            return DocumentRules.TryApplyPattern(Value, DocumentRules.CpfPattern, destination, out charsWritten);
        }

        if (format.SequenceEqual("N"))
        {
            var written = Value.AsSpan().TryCopyTo(destination);
            charsWritten = written ? Value.Length : 0;
            return written;
        }

        throw UnsupportedFormat(format.ToString());
    }

    static Cpf IParsable<Cpf>.Parse(string s, IFormatProvider? provider) => Parse(s);

    static bool IParsable<Cpf>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Cpf result) =>
        TryParse(s, out result);

    static Cpf ISpanParsable<Cpf>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    static bool ISpanParsable<Cpf>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Cpf result) =>
        TryParse(s, out result);

    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString(format);

    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
        TryFormat(destination, out charsWritten, format);

    private static FormatException UnsupportedFormat(string format) =>
        new($"The format '{format}' is not supported. Use \"F\" or \"N\".");
}
