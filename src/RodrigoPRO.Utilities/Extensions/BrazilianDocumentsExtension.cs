using System.Diagnostics.CodeAnalysis;
using RodrigoPRO.Utilities.Brazil;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Validation, normalization and formatting of Brazilian documents: CPF, CNPJ, CEP, PIS/PASEP/NIS/NIT, phone numbers
/// and Pix keys.
/// </summary>
/// <remarks>
/// CPF, CNPJ and PIS are accepted with or without their usual mask. Only the separators <c>.</c>, <c>/</c>, <c>-</c>
/// and space are ignored; any other unexpected character makes the document invalid.
/// CNPJ validation supports both the numeric format and the alphanumeric format introduced by
/// IN RFB nº 2.229/2024, in which the first 12 positions may contain the letters <c>A</c> to <c>Z</c>.
/// </remarks>
[SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case",
    Justification = "IsCPF and IsCNPJ are obsolete aliases kept for compatibility during 2.x.")]
public static class BrazilianDocumentsExtension
{
    // CPF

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
        Span<char> buffer = stackalloc char[DocumentRules.CpfLength];
        return DocumentRules.TryNormalizeCpf(value, buffer);
    }

    /// <summary>
    /// Returns a valid CPF without its mask, ready to be stored.
    /// </summary>
    /// <param name="value">The CPF, with or without the <c>000.000.000-00</c> mask.</param>
    /// <returns>The 11 digits of the CPF.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CPF.</exception>
    public static string NormalizeCpf(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CpfLength];
        return DocumentRules.TryNormalizeCpf(value, buffer) ? new string(buffer) : throw Invalid("CPF");
    }

    /// <summary>
    /// Formats a valid CPF with the <c>000.000.000-00</c> mask.
    /// </summary>
    /// <param name="value">The CPF, with or without mask.</param>
    /// <returns>The formatted CPF.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CPF.</exception>
    public static string FormatCpf(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CpfLength];
        return DocumentRules.TryNormalizeCpf(value, buffer)
            ? DocumentRules.ApplyPattern(buffer, DocumentRules.CpfPattern)
            : throw Invalid("CPF");
    }

    // CNPJ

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
        Span<char> buffer = stackalloc char[DocumentRules.CnpjLength];
        return DocumentRules.TryNormalizeCnpj(value, buffer);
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
        Span<char> buffer = stackalloc char[DocumentRules.CnpjLength];
        return DocumentRules.TryNormalizeCnpj(value, buffer) ? new string(buffer) : throw Invalid("CNPJ");
    }

    /// <summary>
    /// Formats a valid CNPJ with the <c>00.000.000/0000-00</c> mask and uppercase letters.
    /// </summary>
    /// <param name="value">The CNPJ, with or without mask.</param>
    /// <returns>The formatted CNPJ.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CNPJ.</exception>
    public static string FormatCnpj(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CnpjLength];
        return DocumentRules.TryNormalizeCnpj(value, buffer)
            ? DocumentRules.ApplyPattern(buffer, DocumentRules.CnpjPattern)
            : throw Invalid("CNPJ");
    }

    // CEP

    /// <summary>
    /// Checks whether a text is a valid CEP: 8 digits, optionally with a hyphen after the fifth digit.
    /// </summary>
    /// <param name="value">The CEP, as <c>00000000</c> or <c>00000-000</c>.</param>
    /// <returns><see langword="true"/> when the CEP is valid; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Only the format is checked; the CEP is not looked up in the postal service database.</remarks>
    public static bool IsCep([NotNullWhen(true)] this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CepLength];
        return DocumentRules.TryNormalizeCep(value, buffer);
    }

    /// <summary>
    /// Returns the 8 digits of a valid CEP.
    /// </summary>
    /// <param name="value">The CEP, as <c>00000000</c> or <c>00000-000</c>.</param>
    /// <returns>The 8 digits of the CEP.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CEP.</exception>
    public static string NormalizeCep(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CepLength];
        return DocumentRules.TryNormalizeCep(value, buffer) ? new string(buffer) : throw Invalid("CEP");
    }

    /// <summary>
    /// Formats a valid CEP with the <c>00000-000</c> mask.
    /// </summary>
    /// <param name="value">The CEP, as <c>00000000</c> or <c>00000-000</c>.</param>
    /// <returns>The formatted CEP.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid CEP.</exception>
    public static string FormatCep(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.CepLength];
        return DocumentRules.TryNormalizeCep(value, buffer)
            ? DocumentRules.ApplyPattern(buffer, DocumentRules.CepPattern)
            : throw Invalid("CEP");
    }

    // PIS/PASEP/NIS/NIT

    /// <summary>
    /// Checks whether a text is a valid PIS, PASEP, NIS or NIT (they share the same numbering).
    /// </summary>
    /// <param name="value">The number, with or without the <c>000.00000.00-0</c> mask.</param>
    /// <returns><see langword="true"/> when the check digit is valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsPis([NotNullWhen(true)] this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.PisLength];
        return DocumentRules.TryNormalizePis(value, buffer);
    }

    /// <summary>
    /// Returns the 11 digits of a valid PIS/PASEP/NIS/NIT.
    /// </summary>
    /// <param name="value">The number, with or without mask.</param>
    /// <returns>The 11 digits.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid PIS/PASEP/NIS/NIT.</exception>
    public static string NormalizePis(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.PisLength];
        return DocumentRules.TryNormalizePis(value, buffer) ? new string(buffer) : throw Invalid("PIS/PASEP/NIS/NIT");
    }

    /// <summary>
    /// Formats a valid PIS/PASEP/NIS/NIT with the <c>000.00000.00-0</c> mask.
    /// </summary>
    /// <param name="value">The number, with or without mask.</param>
    /// <returns>The formatted number.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid PIS/PASEP/NIS/NIT.</exception>
    public static string FormatPis(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.PisLength];
        return DocumentRules.TryNormalizePis(value, buffer)
            ? DocumentRules.ApplyPattern(buffer, DocumentRules.PisPattern)
            : throw Invalid("PIS/PASEP/NIS/NIT");
    }

    // Phone

    /// <summary>
    /// Checks whether a text is a valid Brazilian phone number: an area code (DDD) in use followed by a mobile number
    /// (9 digits starting with 9) or a landline number (8 digits starting with 2 to 5).
    /// </summary>
    /// <param name="value">
    /// The phone, optionally preceded by <c>+55</c> or <c>55</c>, with or without spaces, parentheses and hyphens.
    /// </param>
    /// <returns><see langword="true"/> when the phone is valid; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Special numbers, such as <c>0800</c> and <c>4004</c>, are not accepted.</remarks>
    public static bool IsBrazilianPhone([NotNullWhen(true)] this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.MaxPhoneLength];
        return DocumentRules.TryNormalizePhone(value, buffer, out _);
    }

    /// <summary>
    /// Returns the area code and number of a valid Brazilian phone, without country code or mask.
    /// </summary>
    /// <param name="value">The phone.</param>
    /// <returns>10 (landline) or 11 (mobile) digits.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid Brazilian phone.</exception>
    public static string NormalizeBrazilianPhone(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.MaxPhoneLength];
        return DocumentRules.TryNormalizePhone(value, buffer, out var length)
            ? new string(buffer[..length])
            : throw Invalid("Brazilian phone number");
    }

    /// <summary>
    /// Formats a valid Brazilian phone as <c>(00) 00000-0000</c> (mobile) or <c>(00) 0000-0000</c> (landline).
    /// </summary>
    /// <param name="value">The phone.</param>
    /// <returns>The formatted phone, without country code.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not a valid Brazilian phone.</exception>
    public static string FormatBrazilianPhone(this string? value)
    {
        Span<char> buffer = stackalloc char[DocumentRules.MaxPhoneLength];
        return DocumentRules.TryNormalizePhone(value, buffer, out var length)
            ? DocumentRules.ApplyPattern(buffer[..length], DocumentRules.PhonePattern(length))
            : throw Invalid("Brazilian phone number");
    }

    // Pix

    /// <summary>
    /// Identifies the type of a Pix key.
    /// </summary>
    /// <param name="value">The key.</param>
    /// <returns>
    /// The key type, or <see cref="PixKeyType.Invalid"/> when the text is not a valid key. Phone keys must start with
    /// <c>+55</c>, as in the DICT format (<c>+5511987654321</c>), so that they are not confused with a CPF.
    /// </returns>
    public static PixKeyType GetPixKeyType(this string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return PixKeyType.Invalid;
        }

        if (value.TrimStart().StartsWith('+'))
        {
            Span<char> buffer = stackalloc char[DocumentRules.MaxPhoneLength];
            return DocumentRules.TryNormalizePhone(value, buffer, out _, requireCountryCode: true)
                ? PixKeyType.Phone
                : PixKeyType.Invalid;
        }

        if (value.IsCpf())
        {
            return PixKeyType.Cpf;
        }

        if (value.IsCnpj())
        {
            return PixKeyType.Cnpj;
        }

        if (value.IsEmail())
        {
            return PixKeyType.Email;
        }

        return Guid.TryParseExact(value, "D", out _) ? PixKeyType.Random : PixKeyType.Invalid;
    }

    // Obsolete aliases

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

    private static FormatException Invalid(string document) => new($"The value is not a valid {document}.");
}
