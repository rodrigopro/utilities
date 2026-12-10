using Microsoft.Extensions.Configuration;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Options of <see cref="RSACodec"/>, bound to the <c>Cryptography</c> configuration section.
/// </summary>
public sealed class RsaCodecOptions
{
    /// <summary>
    /// The configuration section that holds the options.
    /// </summary>
    public const string SectionName = "Cryptography";

    /// <summary>
    /// Legacy environment variable read when the configuration does not define the private key.
    /// </summary>
    public const string LegacyPrivateKeyVariable = "RSA_PRIVATE_KEY";

    /// <summary>
    /// Legacy environment variable read when the configuration does not define the private key password.
    /// </summary>
    public const string LegacyPasswordVariable = "RSA_PASSWORD";

    /// <summary>
    /// The private key, as PEM (<c>ENCRYPTED PRIVATE KEY</c>, <c>PRIVATE KEY</c> or <c>RSA PRIVATE KEY</c>)
    /// or as Base64 of a PKCS#8 key. Configuration key: <c>Cryptography:RSAPrivateKey</c>.
    /// </summary>
    [ConfigurationKeyName("RSAPrivateKey")]
    public string? PrivateKey { get; set; }

    /// <summary>
    /// The password of an encrypted private key. Configuration key: <c>Cryptography:RSAPassword</c>.
    /// </summary>
    [ConfigurationKeyName("RSAPassword")]
    public string? PrivateKeyPassword { get; set; }

    /// <summary>
    /// The public key, as PEM (<c>PUBLIC KEY</c> or <c>RSA PUBLIC KEY</c>) or as Base64 of a
    /// SubjectPublicKeyInfo. Used to encrypt when no private key is configured.
    /// Configuration key: <c>Cryptography:RSAPublicKey</c>.
    /// </summary>
    [ConfigurationKeyName("RSAPublicKey")]
    public string? PublicKey { get; set; }

    /// <summary>
    /// Allows decrypting texts encrypted with PKCS#1 v1.5 padding by version 1.x.
    /// Enable only while migrating existing data: this mode exposes the codec to padding oracle attacks.
    /// Configuration key: <c>Cryptography:AllowLegacyPkcs1Decryption</c>.
    /// </summary>
    public bool AllowLegacyPkcs1Decryption { get; set; }

    /// <summary>
    /// Reads the options from the <c>Cryptography</c> section of <paramref name="configuration"/>, falling back to the
    /// <c>RSA_PRIVATE_KEY</c> and <c>RSA_PASSWORD</c> environment variables when the section does not define them.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The options.</returns>
    public static RsaCodecOptions FromConfiguration(IConfiguration configuration) =>
        FromConfiguration(configuration, Environment.GetEnvironmentVariable);

    internal static RsaCodecOptions FromConfiguration(IConfiguration configuration, Func<string, string?> getEnvironmentVariable)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(SectionName);
        var options = new RsaCodecOptions
        {
            PrivateKey = NullIfEmpty(section["RSAPrivateKey"]),
            PrivateKeyPassword = NullIfEmpty(section["RSAPassword"]),
            PublicKey = NullIfEmpty(section["RSAPublicKey"]),
            AllowLegacyPkcs1Decryption = bool.TryParse(section[nameof(AllowLegacyPkcs1Decryption)], out var legacy) && legacy,
        };

        ApplyLegacyEnvironmentVariables(options, getEnvironmentVariable);
        return options;
    }

    internal static void ApplyLegacyEnvironmentVariables(RsaCodecOptions options, Func<string, string?> getEnvironmentVariable)
    {
        if (options.PrivateKey is null && options.PublicKey is null)
        {
            options.PrivateKey = NullIfEmpty(getEnvironmentVariable(LegacyPrivateKeyVariable));
        }

        options.PrivateKeyPassword ??= NullIfEmpty(getEnvironmentVariable(LegacyPasswordVariable));
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
