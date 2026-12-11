using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Mail;
using System.Text;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Sanitization, normalization and validation helpers for strings.
/// </summary>
/// <remarks>
/// Validation predicates (<c>Is*</c>) return <see langword="false"/> for <see langword="null"/> input.
/// Transformations throw <see cref="ArgumentNullException"/> for <see langword="null"/> input.
/// </remarks>
public static class StringExtension
{
    private const int MaxEmailLength = 254;
    private const int MaxEmailLocalPartLength = 64;

    private static readonly HashSet<string> NameParticles = new(StringComparer.OrdinalIgnoreCase)
    {
        "da", "de", "do", "das", "dos", "e",
    };

    /// <summary>
    /// Checks whether a text is a plain e-mail address, such as <c>name@example.com</c>.
    /// </summary>
    /// <param name="value">The text to check.</param>
    /// <returns>
    /// <see langword="true"/> when the text is an address without display name or white space,
    /// with a non-empty local part of at most 64 characters, a domain containing at least one dot
    /// and a total length of at most 254 characters; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool IsEmail([NotNullWhen(true)] this string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxEmailLength || value.Any(char.IsWhiteSpace))
        {
            return false;
        }

        if (!MailAddress.TryCreate(value, out var address) || !string.Equals(address.Address, value, StringComparison.Ordinal))
        {
            return false;
        }

        return address.User.Length is > 0 and <= MaxEmailLocalPartLength && IsQualifiedDomain(address.Host);
    }

    /// <summary>
    /// Normalizes an e-mail address for comparison and storage: removes every white-space character
    /// and converts it to lowercase, independently of the current culture.
    /// </summary>
    /// <param name="value">The e-mail address.</param>
    /// <returns>The normalized e-mail address.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string NormalizeEmail(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Keep(value, static c => !char.IsWhiteSpace(c)).ToLowerInvariant();
    }

    /// <summary>
    /// Normalizes an e-mail address. Use <see cref="NormalizeEmail(string)"/> instead.
    /// </summary>
    /// <param name="value">The e-mail address.</param>
    /// <returns>The normalized e-mail address.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [Obsolete("Use NormalizeEmail instead. This method will be removed in version 3.0.")]
    public static string FormatEmail(this string value) => value.NormalizeEmail();

    /// <summary>
    /// Replaces each sequence of white-space characters (spaces, tabs, line breaks) with a single space
    /// and removes leading and trailing white space.
    /// </summary>
    /// <param name="value">The text to normalize.</param>
    /// <returns>The normalized text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string RemoveDoubleSpacing(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    /// <summary>
    /// Replaces accented characters with their base letter, for example <c>"Ação"</c> becomes <c>"Acao"</c>.
    /// </summary>
    /// <param name="value">The text to convert.</param>
    /// <returns>The text without diacritics.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string RemoveDiacritics(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var decomposed = value.Normalize(NormalizationForm.FormD);
        var withoutMarks = Keep(decomposed, static c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark);

        return withoutMarks.Normalize(NormalizationForm.FormC);
    }

    /// <summary>
    /// Converts a text to a URL slug: lowercase ASCII letters and digits separated by single hyphens,
    /// for example <c>"Ação Rápida!"</c> becomes <c>"acao-rapida"</c>.
    /// </summary>
    /// <param name="value">The text to convert.</param>
    /// <returns>The slug, without leading or trailing hyphens.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string ToSlug(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        var text = value.RemoveDiacritics().ToLowerInvariant();
        var slug = new StringBuilder(text.Length);
        var pendingSeparator = false;

        foreach (var c in text)
        {
            if (char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c))
            {
                if (pendingSeparator && slug.Length > 0)
                {
                    slug.Append('-');
                }

                slug.Append(c);
                pendingSeparator = false;
            }
            else
            {
                pendingSeparator = true;
            }
        }

        return slug.ToString();
    }

    /// <summary>
    /// Removes every character that is not an ASCII digit (<c>0</c>–<c>9</c>).
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The digits of <paramref name="value"/>, in their original order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string DigitsOnly(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Keep(value, char.IsAsciiDigit);
    }

    /// <summary>
    /// Removes every character that is not a letter. Accented letters are preserved.
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The letters of <paramref name="value"/>, in their original order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string LettersOnly(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Keep(value.Normalize(NormalizationForm.FormC), char.IsLetter);
    }

    /// <summary>
    /// Removes every character that is not a letter or an ASCII digit. Accented letters are preserved.
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The letters and digits of <paramref name="value"/>, in their original order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static string LettersAndDigitsOnly(this string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Keep(value.Normalize(NormalizationForm.FormC), static c => char.IsLetter(c) || char.IsAsciiDigit(c));
    }

    /// <summary>
    /// Normalizes the spacing of a person's name and applies the requested casing.
    /// </summary>
    /// <param name="value">The name.</param>
    /// <param name="fullNameFormat">The casing to apply.</param>
    /// <returns>The formatted name.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// <see cref="FullNameFormat.TitleCase"/> capitalizes each word regardless of its original casing
    /// and keeps the particles <c>da</c>, <c>de</c>, <c>do</c>, <c>das</c>, <c>dos</c> and <c>e</c>
    /// in lowercase unless they are the first word: <c>"RODRIGO DA SILVA"</c> becomes <c>"Rodrigo da Silva"</c>.
    /// </remarks>
    public static string ToFullName(this string value, FullNameFormat fullNameFormat = FullNameFormat.AsItComes)
    {
        ArgumentNullException.ThrowIfNull(value);

        value = value.RemoveDoubleSpacing();

        return fullNameFormat switch
        {
            FullNameFormat.TitleCase => ToNameTitleCase(value),
            FullNameFormat.UpperCase => value.ToUpperInvariant(),
            FullNameFormat.LowerCase => value.ToLowerInvariant(),
            _ => value,
        };
    }

    /// <summary>
    /// Casing options for <see cref="ToFullName(string, FullNameFormat)"/>.
    /// </summary>
    public enum FullNameFormat
    {
        /// <summary>Keeps the original casing.</summary>
        AsItComes = 0,

        /// <summary>Capitalizes each word, keeping name particles such as <c>da</c> and <c>dos</c> in lowercase.</summary>
        TitleCase = 1,

        /// <summary>Capitalizes each word. Use <see cref="TitleCase"/> instead.</summary>
        [Obsolete("Use TitleCase instead. This member will be removed in version 3.0.")]
        CamelCase = TitleCase,

        /// <summary>Converts the name to uppercase.</summary>
        UpperCase = 2,

        /// <summary>Converts the name to lowercase.</summary>
        LowerCase = 3,
    }

    private static string ToNameTitleCase(string name)
    {
        var words = name.Split(' ');

        for (var i = 0; i < words.Length; i++)
        {
            var word = words[i].ToLowerInvariant();

            words[i] = i > 0 && NameParticles.Contains(word) ? word : CapitalizeWord(word);
        }

        return string.Join(' ', words);
    }

    /// <summary>
    /// Capitalizes the first letter of the word and every letter that follows a hyphen or an apostrophe,
    /// as in <c>"Maria-Clara"</c> and <c>"D'Ávila"</c>.
    /// </summary>
    private static string CapitalizeWord(string word)
    {
        var chars = word.ToCharArray();
        var capitalizeNext = true;

        for (var i = 0; i < chars.Length; i++)
        {
            if (capitalizeNext && char.IsLetter(chars[i]))
            {
                chars[i] = char.ToUpperInvariant(chars[i]);
                capitalizeNext = false;
            }
            else if (chars[i] is '-' or '\'' or '’')
            {
                capitalizeNext = true;
            }
        }

        return new string(chars);
    }

    private static bool IsQualifiedDomain(string host)
    {
        var labels = host.Split('.');

        return labels.Length >= 2 && labels.All(static label =>
            label.Length > 0
            && label[0] != '-'
            && label[^1] != '-'
            && label.All(static c => char.IsLetterOrDigit(c) || c == '-'));
    }

    private static string Keep(string value, Func<char, bool> predicate)
    {
        var count = 0;

        foreach (var c in value)
        {
            if (predicate(c))
            {
                count++;
            }
        }

        if (count == value.Length)
        {
            return value;
        }

        return string.Create(count, (value, predicate), static (span, state) =>
        {
            var index = 0;

            foreach (var c in state.value)
            {
                if (state.predicate(c))
                {
                    span[index++] = c;
                }
            }
        });
    }
}
