using System.Diagnostics.CodeAnalysis;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Encrypts and decrypts short texts with an asymmetric key pair.
/// </summary>
public interface IAsymmetricCryptoCodec
{
    /// <summary>
    /// Encrypts a text.
    /// </summary>
    /// <param name="value">The plain text.</param>
    /// <returns>The encrypted value encoded as Base64, or an empty string when <paramref name="value"/> is null or white space.</returns>
    string Encode(string value);

    /// <summary>
    /// Decrypts a value produced by <see cref="Encode(string)"/>.
    /// </summary>
    /// <param name="value">The encrypted value encoded as Base64.</param>
    /// <returns>The plain text, or an empty string when <paramref name="value"/> is null or white space.</returns>
    string Decode(string value);

    /// <summary>
    /// Checks whether a value can be decrypted with the configured key.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true"/> when the value can be decrypted; otherwise, <see langword="false"/>.</returns>
    bool IsEncoded(string value);

    /// <summary>
    /// Checks whether a value can be decrypted with the configured key.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="error">The failure message when the value cannot be decrypted; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the value can be decrypted; otherwise, <see langword="false"/>.</returns>
    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Kept for compatibility; this member is replaced by TryDecrypt in the hardened codec.")]
    bool IsEncoded(string value, out string? error);

    /// <summary>
    /// Generates a new private key protected by a password.
    /// </summary>
    /// <param name="password">The password used to protect the private key.</param>
    /// <returns>The encrypted private key.</returns>
    string KeyGen(string password);
}
