using System.Text;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Options of <see cref="SymmetricEncryptor"/>, bound to the <c>Cryptography:Symmetric</c> configuration section.
/// </summary>
/// <remarks>
/// Example: <c>{ "CurrentKeyId": "2026-12", "Keys": { "2026-12": "&lt;Base64 of 32 bytes&gt;" } }</c>.
/// To rotate, add a new key, make it current and keep the previous ones while data encrypted with them exists.
/// </remarks>
public sealed class SymmetricEncryptionOptions
{
    /// <summary>
    /// The configuration section that holds the options.
    /// </summary>
    public const string SectionName = "Cryptography:Symmetric";

    /// <summary>
    /// The key size, in bytes (AES-256).
    /// </summary>
    public const int KeySize = 32;

    /// <summary>
    /// The largest key identifier, in UTF-8 bytes.
    /// </summary>
    public const int MaximumKeyIdLength = 255;

    /// <summary>
    /// The identifier of the key used to encrypt. Must be one of <see cref="Keys"/>.
    /// </summary>
    public string? CurrentKeyId { get; set; }

    /// <summary>
    /// The keys, by identifier, as Base64 of 32 random bytes. Generate one with
    /// <see cref="SymmetricEncryptor.GenerateKey"/>.
    /// </summary>
    public IDictionary<string, string> Keys { get; } = new Dictionary<string, string>(StringComparer.Ordinal);

    internal IEnumerable<string> Validate()
    {
        if (Keys.Count == 0)
        {
            yield return $"{SectionName}:{nameof(Keys)} must contain at least one key.";
        }

        foreach (var (id, key) in Keys)
        {
            if (string.IsNullOrEmpty(id) || Encoding.UTF8.GetByteCount(id) > MaximumKeyIdLength)
            {
                yield return $"{SectionName}:{nameof(Keys)}: key identifiers must have 1 to {MaximumKeyIdLength} UTF-8 bytes.";
            }

            if (DecodeKey(key) is null)
            {
                yield return $"{SectionName}:{nameof(Keys)}:{id} must be Base64 of a 256-bit key ({KeySize} bytes).";
            }
        }

        if (string.IsNullOrEmpty(CurrentKeyId))
        {
            yield return $"{SectionName}:{nameof(CurrentKeyId)} is required.";
        }
        else if (!Keys.ContainsKey(CurrentKeyId))
        {
            yield return $"{SectionName}:{nameof(CurrentKeyId)} '{CurrentKeyId}' is not one of the configured keys.";
        }
    }

    internal static byte[]? DecodeKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        var buffer = new byte[(key.Length * 3 / 4) + 3];

        if (Convert.TryFromBase64String(key.Trim(), buffer, out var written) && written == KeySize)
        {
            return buffer[..KeySize];
        }

        return null;
    }
}
