namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Options of <see cref="PasswordHasher"/>, bound to the <c>Cryptography:PasswordHashing</c> configuration section.
/// </summary>
public sealed class PasswordHashingOptions
{
    /// <summary>
    /// The configuration section that holds the options.
    /// </summary>
    public const string SectionName = "Cryptography:PasswordHashing";

    /// <summary>
    /// The default number of PBKDF2-HMAC-SHA256 iterations, as recommended by OWASP.
    /// </summary>
    public const int DefaultIterations = 600_000;

    /// <summary>
    /// The smallest number of iterations accepted.
    /// </summary>
    public const int MinimumIterations = 210_000;

    /// <summary>
    /// The number of PBKDF2-HMAC-SHA256 iterations used for new hashes. At least <see cref="MinimumIterations"/>.
    /// </summary>
    public int Iterations { get; set; } = DefaultIterations;

    internal IEnumerable<string> Validate()
    {
        if (Iterations < MinimumIterations)
        {
            yield return $"{SectionName}:{nameof(Iterations)} is {Iterations}, but at least {MinimumIterations} iterations are required.";
        }
    }
}
