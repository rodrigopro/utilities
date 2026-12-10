using System.Diagnostics.CodeAnalysis;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Validation and normalization of Brazilian identification documents (CPF and CNPJ).
/// </summary>
/// <remarks>
/// Documents are accepted with or without their usual mask. Only the separators <c>.</c>, <c>/</c>, <c>-</c>
/// and space are ignored; any other unexpected character makes the document invalid.
/// CNPJ validation supports both the numeric format and the alphanumeric format introduced by
/// IN RFB nº 2.229/2024, in which the first 12 positions may contain the letters <c>A</c> to <c>Z</c>.
/// </remarks>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case",
    Justification = "IsCPF and IsCNPJ are obsolete aliases kept for compatibility during 2.x.")]
public static class BrazilianDocumentsExtension
{
    private const int CpfLength = 11;
    private const int CnpjLength = 14;

    private static ReadOnlySpan<int> CpfFirstWeights => [10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CpfSecondWeights => [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CnpjFirstWeights => [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CnpjSecondWeights => [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    /// <summary>
    /// Checks whether a text is a valid CPF.
    /// </summary>
    /// <param name="value">The CPF, with or without the <c>000.000.000-00</c> mask.</param>
    /// <returns>
    /// <see langword="true"/> when the text contains exactly 11 digits with valid check digits;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsCpf([NotNullWhen(true)] this string? value)
    {
        Span<char> buffer = stackalloc char[CpfLength];
        return TryNormalizeCpf(value, buffer);
    }

    /// <summary>
    /// Checks whether a text is a valid CNPJ, numeric or alphanumeric.
    /// </summary>
    /// <param name="value">The CNPJ, with or without the <c>00.000.000/0000-00</c> mask. Letters are case-insensitive.</param>
    /// <returns>
    /// <see langword="true"/> when the text contains 12 alphanumeric characters followed by 2 valid numeric
    /// check digits; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsCnpj([NotNullWhen(true)] this string? value)
    {
        Span<char> buffer = stackalloc char[CnpjLength];
        return TryNormalizeCnpj(value, buffer);
    }

    /// <summary>
    /// Returns a valid CPF without its mask, ready to be stored.
    /// </summary>
    /// <param name="value">The CPF, with or without the <c>000.000.000-00</c> mask.</param>
    /// <returns>The 11 digits of the CPF.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CPF.</exception>
    public static string NormalizeCpf(this string? value)
    {
        Span<char> buffer = stackalloc char[CpfLength];
        return TryNormalizeCpf(value, buffer)
            ? new string(buffer)
            : throw new FormatException("The value is not a valid CPF.");
    }

    /// <summary>
    /// Returns a valid CNPJ without its mask and with uppercase letters, ready to be stored.
    /// </summary>
    /// <param name="value">The CNPJ, with or without the <c>00.000.000/0000-00</c> mask.</param>
    /// <returns>The 14 characters of the CNPJ.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CNPJ.</exception>
    /// <remarks>
    /// Alphanumeric CNPJs cannot be stored in numeric columns: persist the result as a 14-character text.
    /// </remarks>
    public static string NormalizeCnpj(this string? value)
    {
        Span<char> buffer = stackalloc char[CnpjLength];
        return TryNormalizeCnpj(value, buffer)
            ? new string(buffer)
            : throw new FormatException("The value is not a valid CNPJ.");
    }

    /// <summary>
    /// Checks whether a text is a valid CPF.
    /// </summary>
    /// <param name="value">The CPF, with or without mask.</param>
    /// <returns><see langword="true"/> when the CPF is valid; otherwise, <see langword="false"/>.</returns>
    [Obsolete("Use IsCpf instead. This alias will be removed in the next major version.")]
    public static bool IsCPF(this string value) => value.IsCpf();

    /// <summary>
    /// Checks whether a text is a valid CNPJ.
    /// </summary>
    /// <param name="value">The CNPJ, with or without mask.</param>
    /// <returns><see langword="true"/> when the CNPJ is valid; otherwise, <see langword="false"/>.</returns>
    [Obsolete("Use IsCnpj instead. This alias will be removed in the next major version.")]
    public static bool IsCNPJ(this string value) => value.IsCnpj();

    private static bool TryNormalizeCpf(string? value, Span<char> destination)
    {
        if (!TryStripMask(value, destination, allowLettersUntil: 0))
        {
            return false;
        }

        return !IsRepeated(destination)
            && HasValidCheckDigits(destination, CpfFirstWeights, CpfSecondWeights);
    }

    private static bool TryNormalizeCnpj(string? value, Span<char> destination)
    {
        if (!TryStripMask(value, destination, allowLettersUntil: CnpjLength - 2))
        {
            return false;
        }

        return !IsRepeated(destination)
            && HasValidCheckDigits(destination, CnpjFirstWeights, CnpjSecondWeights);
    }

    /// <summary>
    /// Copies the document characters to <paramref name="destination"/>, skipping mask separators.
    /// Letters are accepted (and converted to uppercase) only in positions before <paramref name="allowLettersUntil"/>.
    /// </summary>
    private static bool TryStripMask(string? value, Span<char> destination, int allowLettersUntil)
    {
        if (string.IsNullOrEmpty(value))
        {
            return false;
        }

        var length = 0;

        foreach (var c in value)
        {
            if (c is '.' or '/' or '-' or ' ')
            {
                continue;
            }

            if (length == destination.Length)
            {
                return false;
            }

            if (char.IsAsciiDigit(c))
            {
                destination[length++] = c;
            }
            else if (length < allowLettersUntil && char.IsAsciiLetter(c))
            {
                destination[length++] = char.ToUpperInvariant(c);
            }
            else
            {
                return false;
            }
        }

        return length == destination.Length;
    }

    private static bool IsRepeated(ReadOnlySpan<char> document) =>
        !document[1..].ContainsAnyExcept(document[0]);

    private static bool HasValidCheckDigits(ReadOnlySpan<char> document, ReadOnlySpan<int> firstWeights, ReadOnlySpan<int> secondWeights)
    {
        var bodyLength = firstWeights.Length;

        return document[bodyLength] - '0' == ComputeCheckDigit(document[..bodyLength], firstWeights)
            && document[bodyLength + 1] - '0' == ComputeCheckDigit(document[..(bodyLength + 1)], secondWeights);
    }

    /// <summary>
    /// Computes a modulo 11 check digit, using the ASCII code minus 48 as the value of each character.
    /// For digits this is the traditional numeric value; for letters it follows the alphanumeric CNPJ rule
    /// (<c>A</c> = 17 … <c>Z</c> = 42).
    /// </summary>
    private static int ComputeCheckDigit(ReadOnlySpan<char> body, ReadOnlySpan<int> weights)
    {
        var sum = 0;

        for (var i = 0; i < body.Length; i++)
        {
            sum += (body[i] - '0') * weights[i];
        }

        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
