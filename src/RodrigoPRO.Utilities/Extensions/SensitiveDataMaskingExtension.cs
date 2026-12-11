using RodrigoPRO.Utilities.Brazil;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Masks personal data for display and logging, following the data minimization principle of the LGPD.
/// </summary>
/// <remarks>
/// The specific methods never expose invalid input: when the value is not a valid document, e-mail or phone, the
/// whole text is masked. <see langword="null"/> returns an empty string.
/// </remarks>
public static class SensitiveDataMaskingExtension
{
    private const char MaskChar = '*';

    /// <summary>
    /// Masks a CPF, showing only the 4th to 9th digits, as in <c>***.982.247-**</c>.
    /// </summary>
    /// <param name="value">The CPF, with or without mask.</param>
    /// <returns>The masked CPF, or the whole text masked when it is not a valid CPF.</returns>
    public static string MaskCpf(this string? value)
    {
        Span<char> document = stackalloc char[DocumentRules.CpfLength];

        if (!DocumentRules.TryNormalizeCpf(value, document))
        {
            return MaskAll(value);
        }

        Span<char> formatted = stackalloc char[DocumentRules.CpfPattern.Length];
        DocumentRules.TryApplyPattern(document, DocumentRules.CpfPattern, formatted, out _);
        formatted[..3].Fill(MaskChar);
        formatted[^2..].Fill(MaskChar);
        return new string(formatted);
    }

    /// <summary>
    /// Masks a CNPJ, showing only its root (first 8 characters), as in <c>11.222.333/****-**</c>.
    /// </summary>
    /// <param name="value">The CNPJ, numeric or alphanumeric, with or without mask.</param>
    /// <returns>The masked CNPJ, or the whole text masked when it is not a valid CNPJ.</returns>
    public static string MaskCnpj(this string? value)
    {
        Span<char> document = stackalloc char[DocumentRules.CnpjLength];

        if (!DocumentRules.TryNormalizeCnpj(value, document))
        {
            return MaskAll(value);
        }

        Span<char> formatted = stackalloc char[DocumentRules.CnpjPattern.Length];
        DocumentRules.TryApplyPattern(document, DocumentRules.CnpjPattern, formatted, out _);
        formatted[11..15].Fill(MaskChar);
        formatted[^2..].Fill(MaskChar);
        return new string(formatted);
    }

    /// <summary>
    /// Masks an e-mail address, keeping the first character of the local part and the domain,
    /// as in <c>f*****@exemplo.com</c>.
    /// </summary>
    /// <param name="value">The e-mail address.</param>
    /// <returns>The masked e-mail, or the whole text masked when it is not a valid e-mail.</returns>
    public static string MaskEmail(this string? value)
    {
        if (!value.IsEmail())
        {
            return MaskAll(value);
        }

        var at = value.LastIndexOf('@');
        var visible = at > 1 ? 1 : 0;

        return string.Concat(value.AsSpan(0, visible), new string(MaskChar, at - visible), value.AsSpan(at));
    }

    /// <summary>
    /// Masks a Brazilian phone number, keeping the area code and the last 4 digits,
    /// as in <c>(11) *****-4321</c>.
    /// </summary>
    /// <param name="value">The phone, with or without country code and mask.</param>
    /// <returns>The masked phone, or the whole text masked when it is not a valid Brazilian phone.</returns>
    public static string MaskBrazilianPhone(this string? value)
    {
        Span<char> phone = stackalloc char[DocumentRules.MaxPhoneLength];

        if (!DocumentRules.TryNormalizePhone(value, phone, out var length))
        {
            return MaskAll(value);
        }

        var pattern = DocumentRules.PhonePattern(length);
        Span<char> formatted = stackalloc char[pattern.Length];
        DocumentRules.TryApplyPattern(phone[..length], pattern, formatted, out _);
        formatted[5..^5].Fill(MaskChar);
        return new string(formatted);
    }

    /// <summary>
    /// Masks a text, keeping <paramref name="visibleStart"/> characters at the start and <paramref name="visibleEnd"/>
    /// at the end. When the text is not longer than the visible characters, the whole text is masked.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="visibleStart">Characters kept at the start.</param>
    /// <param name="visibleEnd">Characters kept at the end.</param>
    /// <param name="maskChar">The mask character.</param>
    /// <returns>The masked text, or an empty string when <paramref name="value"/> is <see langword="null"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="visibleStart"/> or <paramref name="visibleEnd"/> is negative.</exception>
    /// <remarks>Characters are counted as UTF-16 code units.</remarks>
    public static string Mask(this string? value, int visibleStart, int visibleEnd, char maskChar = MaskChar)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(visibleStart);
        ArgumentOutOfRangeException.ThrowIfNegative(visibleEnd);

        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        if (value.Length <= visibleStart + visibleEnd)
        {
            return new string(maskChar, value.Length);
        }

        return string.Create(value.Length, (value, visibleStart, visibleEnd, maskChar), static (span, state) =>
        {
            state.value.AsSpan().CopyTo(span);
            span[state.visibleStart..^state.visibleEnd].Fill(state.maskChar);
        });
    }

    private static string MaskAll(string? value) => value is null ? string.Empty : new string(MaskChar, value.Length);
}
