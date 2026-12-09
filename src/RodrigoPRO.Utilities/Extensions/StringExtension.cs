using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Sanitization, normalization and validation helpers for strings.
/// </summary>
public static partial class StringExtension
{
    /// <summary>
    /// Checks whether a text can be parsed as an e-mail address.
    /// </summary>
    /// <param name="value">The text to check.</param>
    /// <returns><see langword="true"/> when the text is accepted by <see cref="MailAddress"/>; otherwise, <see langword="false"/>.</returns>
    public static bool IsEmail(this string value)
    {
        try
        {
            _ = new MailAddress(value);
        }
        catch
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// Lowercases an e-mail address and removes its spaces.
    /// </summary>
    /// <param name="value">The e-mail address.</param>
    /// <returns>The formatted e-mail address.</returns>
    public static string FormatEmail(this string value) => value.ToLower(CultureInfo.CurrentCulture).Replace(" ", "");

    /// <summary>
    /// Replaces repeated spaces with a single space and removes leading and trailing spaces.
    /// </summary>
    /// <param name="value">The text to normalize.</param>
    /// <returns>The normalized text.</returns>
    public static string RemoveDoubleSpacing(this string value)
    {
        var components = value.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return string.Join(' ', components);
    }

    /// <summary>
    /// Converts a text to a lowercase, hyphen-separated slug.
    /// </summary>
    /// <param name="value">The text to convert.</param>
    /// <returns>The slug.</returns>
    public static string ToSlug(this string value)
    {
        var components = LettersAndDigitsOnlyRegex().Replace(value, " ").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return string.Join('-', components).ToLower(CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Replaces every character that is not an ASCII digit with a space.
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The sanitized text.</returns>
    public static string DigitsOnly(this string value) => DigitsOnlyRegex().Replace(value, " ");

    /// <summary>
    /// Replaces every character that is not an ASCII letter with a space.
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The sanitized text.</returns>
    public static string LettersOnly(this string value) => LettersOnlyRegex().Replace(value, " ");

    /// <summary>
    /// Replaces every character that is not an ASCII letter or digit with a space.
    /// </summary>
    /// <param name="value">The text to sanitize.</param>
    /// <returns>The sanitized text.</returns>
    public static string LettersAndDigitsOnly(this string value) => LettersAndDigitsOnlyRegex().Replace(value, " ");

    /// <summary>
    /// Normalizes the spacing of a person's name and applies the requested casing.
    /// </summary>
    /// <param name="value">The name.</param>
    /// <param name="fullNameFormat">The casing to apply.</param>
    /// <returns>The formatted name.</returns>
    public static string ToFullName(this string value, FullNameFormat fullNameFormat = FullNameFormat.AsItComes)
    {
        value = value.RemoveDoubleSpacing();

        return fullNameFormat switch
        {
            FullNameFormat.CamelCase => CultureInfo.InvariantCulture.TextInfo.ToTitleCase(value),
            FullNameFormat.UpperCase => value.ToUpper(CultureInfo.CurrentCulture),
            FullNameFormat.LowerCase => value.ToLower(CultureInfo.CurrentCulture),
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
        /// <summary>Capitalizes the first letter of each word.</summary>
        CamelCase = 1,
        /// <summary>Converts the name to uppercase.</summary>
        UpperCase = 2,
        /// <summary>Converts the name to lowercase.</summary>
        LowerCase = 3
    }

    [GeneratedRegex(@"[^0-9]")]
    private static partial Regex DigitsOnlyRegex();

    [GeneratedRegex("[^a-zA-Z]")]
    private static partial Regex LettersOnlyRegex();

    [GeneratedRegex("[^a-zA-Z0-9]")]
    private static partial Regex LettersAndDigitsOnlyRegex();
}
