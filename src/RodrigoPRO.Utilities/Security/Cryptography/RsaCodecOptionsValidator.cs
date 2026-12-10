using System.Security.Cryptography;
using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Validates <see cref="RsaCodecOptions"/> by loading the configured keys, so that invalid settings stop the
/// application on startup instead of failing on the first operation.
/// </summary>
public sealed class RsaCodecOptionsValidator : IValidateOptions<RsaCodecOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, RsaCodecOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.PrivateKey) && string.IsNullOrWhiteSpace(options.PublicKey))
        {
            return ValidateOptionsResult.Fail(
                $"No RSA key was configured. Set {RsaCodecOptions.SectionName}:RSAPrivateKey (or {RsaCodecOptions.SectionName}:RSAPublicKey to only encrypt).");
        }

        try
        {
            using var codec = new RSACodec(options);
            return ValidateOptionsResult.Success;
        }
        catch (CryptographicException ex)
        {
            var key = string.IsNullOrWhiteSpace(options.PrivateKey) ? "RSAPublicKey" : "RSAPrivateKey";
            return ValidateOptionsResult.Fail($"{RsaCodecOptions.SectionName}:{key}: {ex.Message}");
        }
    }
}
