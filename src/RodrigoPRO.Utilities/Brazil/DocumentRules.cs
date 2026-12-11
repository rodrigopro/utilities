using System.Collections.Frozen;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Single source of the rules of Brazilian documents, shared by the extensions, value types, validation attributes,
/// generator and masking.
/// </summary>
internal static class DocumentRules
{
    public const int CpfLength = 11;
    public const int CnpjLength = 14;
    public const int CnpjBodyLength = 12;
    public const int CepLength = 8;
    public const int PisLength = 11;
    public const int MaxPhoneLength = 11;

    public const string CpfPattern = "###.###.###-##";
    public const string CnpjPattern = "##.###.###/####-##";
    public const string CepPattern = "#####-###";
    public const string PisPattern = "###.#####.##-#";
    public const string MobilePhonePattern = "(##) #####-####";
    public const string LandlinePhonePattern = "(##) ####-####";

    private const string CountryCode = "55";

    /// <summary>
    /// Area codes (DDD) in use, according to the Anatel numbering plan (Plano Geral de Códigos Nacionais),
    /// checked in December 2026.
    /// </summary>
    private static readonly FrozenSet<int> AreaCodes = new[]
    {
        11, 12, 13, 14, 15, 16, 17, 18, 19,
        21, 22, 24, 27, 28,
        31, 32, 33, 34, 35, 37, 38,
        41, 42, 43, 44, 45, 46, 47, 48, 49,
        51, 53, 54, 55,
        61, 62, 63, 64, 65, 66, 67, 68, 69,
        71, 73, 74, 75, 77, 79,
        81, 82, 83, 84, 85, 86, 87, 88, 89,
        91, 92, 93, 94, 95, 96, 97, 98, 99,
    }.ToFrozenSet();

    private static ReadOnlySpan<int> CpfFirstWeights => [10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CpfSecondWeights => [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CnpjFirstWeights => [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> CnpjSecondWeights => [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static ReadOnlySpan<int> PisWeights => [3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    public static IReadOnlySet<int> ValidAreaCodes => AreaCodes;

    // CPF and CNPJ

    public static bool TryNormalizeCpf(ReadOnlySpan<char> value, Span<char> destination) =>
        TryStripMask(value, destination[..CpfLength], allowLettersUntil: 0)
        && !IsRepeated(destination[..CpfLength])
        && HasValidCheckDigits(destination[..CpfLength], CpfFirstWeights, CpfSecondWeights);

    public static bool TryNormalizeCnpj(ReadOnlySpan<char> value, Span<char> destination) =>
        TryStripMask(value, destination[..CnpjLength], allowLettersUntil: CnpjBodyLength)
        && !IsRepeated(destination[..CnpjLength])
        && HasValidCheckDigits(destination[..CnpjLength], CnpjFirstWeights, CnpjSecondWeights);

    /// <summary>Writes the two check digits of a CPF whose first 9 digits are filled.</summary>
    public static void CompleteCpf(Span<char> document) =>
        CompleteMod11(document[..CpfLength], CpfFirstWeights, CpfSecondWeights);

    /// <summary>Writes the two check digits of a CNPJ whose first 12 characters are filled.</summary>
    public static void CompleteCnpj(Span<char> document) =>
        CompleteMod11(document[..CnpjLength], CnpjFirstWeights, CnpjSecondWeights);

    // PIS/PASEP/NIS/NIT

    public static bool TryNormalizePis(ReadOnlySpan<char> value, Span<char> destination) =>
        TryStripMask(value, destination[..PisLength], allowLettersUntil: 0)
        && !IsRepeated(destination[..PisLength])
        && destination[PisLength - 1] - '0' == ComputePisCheckDigit(destination[..(PisLength - 1)]);

    /// <summary>Writes the check digit of a PIS whose first 10 digits are filled.</summary>
    public static void CompletePis(Span<char> document) =>
        document[PisLength - 1] = (char)('0' + ComputePisCheckDigit(document[..(PisLength - 1)]));

    // CEP

    public static bool TryNormalizeCep(ReadOnlySpan<char> value, Span<char> destination)
    {
        if (value.Length == CepLength && !value.ContainsAnyExceptInRange('0', '9'))
        {
            value.CopyTo(destination);
        }
        else if (value.Length == CepLength + 1
            && value[5] == '-'
            && !value[..5].ContainsAnyExceptInRange('0', '9')
            && !value[6..].ContainsAnyExceptInRange('0', '9'))
        {
            value[..5].CopyTo(destination);
            value[6..].CopyTo(destination[5..]);
        }
        else
        {
            return false;
        }

        return !IsRepeated(destination[..CepLength]);
    }

    // Phone

    /// <summary>
    /// Normalizes a Brazilian phone number to its area code followed by the number (10 or 11 digits).
    /// </summary>
    /// <param name="value">The phone, optionally with <c>+55</c> or <c>55</c>, spaces, parentheses and hyphens.</param>
    /// <param name="destination">A buffer of at least <see cref="MaxPhoneLength"/> characters.</param>
    /// <param name="length">The number of characters written.</param>
    /// <param name="requireCountryCode">Whether the number must start with <c>+55</c>.</param>
    public static bool TryNormalizePhone(ReadOnlySpan<char> value, Span<char> destination, out int length, bool requireCountryCode = false)
    {
        length = 0;
        value = value.Trim(' ');

        var hasPlus = !value.IsEmpty && value[0] == '+';

        if (hasPlus)
        {
            value = value[1..];
        }
        else if (requireCountryCode)
        {
            return false;
        }

        Span<char> digits = stackalloc char[MaxPhoneLength + CountryCode.Length];
        var count = 0;

        foreach (var c in value)
        {
            if (c is ' ' or '(' or ')' or '-')
            {
                continue;
            }

            if (!char.IsAsciiDigit(c) || count == digits.Length)
            {
                return false;
            }

            digits[count++] = c;
        }

        ReadOnlySpan<char> national = digits[..count];

        if (hasPlus || count > MaxPhoneLength)
        {
            if (!national.StartsWith(CountryCode))
            {
                return false;
            }

            national = national[CountryCode.Length..];
        }

        if (national.Length is not (MaxPhoneLength or MaxPhoneLength - 1)
            || !AreaCodes.Contains(((national[0] - '0') * 10) + (national[1] - '0')))
        {
            return false;
        }

        var subscriber = national[2..];
        var valid = subscriber.Length == 9 ? subscriber[0] == '9' : subscriber[0] is >= '2' and <= '5';

        if (!valid)
        {
            return false;
        }

        national.CopyTo(destination);
        length = national.Length;
        return true;
    }

    public static string PhonePattern(int length) => length == MaxPhoneLength ? MobilePhonePattern : LandlinePhonePattern;

    // Formatting

    /// <summary>Formats <paramref name="value"/> by replacing each <c>#</c> of <paramref name="pattern"/> with the next character.</summary>
    public static string ApplyPattern(ReadOnlySpan<char> value, string pattern)
    {
        Span<char> buffer = stackalloc char[pattern.Length];
        TryApplyPattern(value, pattern, buffer, out var written);
        return new string(buffer[..written]);
    }

    public static bool TryApplyPattern(ReadOnlySpan<char> value, string pattern, Span<char> destination, out int charsWritten)
    {
        if (destination.Length < pattern.Length)
        {
            charsWritten = 0;
            return false;
        }

        var next = 0;

        for (var i = 0; i < pattern.Length; i++)
        {
            destination[i] = pattern[i] == '#' ? value[next++] : pattern[i];
        }

        charsWritten = pattern.Length;
        return true;
    }

    // Shared algorithms

    /// <summary>
    /// Copies the document characters to <paramref name="destination"/>, skipping the separators <c>.</c>, <c>/</c>,
    /// <c>-</c> and space. Letters are accepted (and converted to uppercase) only before <paramref name="allowLettersUntil"/>.
    /// </summary>
    private static bool TryStripMask(ReadOnlySpan<char> value, Span<char> destination, int allowLettersUntil)
    {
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

    public static bool IsRepeated(ReadOnlySpan<char> document) =>
        !document[1..].ContainsAnyExcept(document[0]);

    private static bool HasValidCheckDigits(ReadOnlySpan<char> document, ReadOnlySpan<int> firstWeights, ReadOnlySpan<int> secondWeights)
    {
        var bodyLength = firstWeights.Length;

        return document[bodyLength] - '0' == ComputeCheckDigit(document[..bodyLength], firstWeights)
            && document[bodyLength + 1] - '0' == ComputeCheckDigit(document[..(bodyLength + 1)], secondWeights);
    }

    private static void CompleteMod11(Span<char> document, ReadOnlySpan<int> firstWeights, ReadOnlySpan<int> secondWeights)
    {
        var bodyLength = firstWeights.Length;
        document[bodyLength] = (char)('0' + ComputeCheckDigit(document[..bodyLength], firstWeights));
        document[bodyLength + 1] = (char)('0' + ComputeCheckDigit(document[..(bodyLength + 1)], secondWeights));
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

    private static int ComputePisCheckDigit(ReadOnlySpan<char> body)
    {
        var sum = 0;

        for (var i = 0; i < body.Length; i++)
        {
            sum += (body[i] - '0') * PisWeights[i];
        }

        var digit = 11 - (sum % 11);
        return digit >= 10 ? 0 : digit;
    }
}
