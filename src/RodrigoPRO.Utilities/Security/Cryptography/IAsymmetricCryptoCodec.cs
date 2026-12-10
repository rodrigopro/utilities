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
    /// <param name="value">The plain text. Any non-empty text is encrypted, including white space.</param>
    /// <returns>The encrypted value encoded as Base64, or an empty string when <paramref name="value"/> is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> exceeds the maximum size supported by the key.</exception>
    string Encrypt(string value);

    /// <summary>
    /// Decrypts a value produced by <see cref="Encrypt(string)"/>.
    /// </summary>
    /// <param name="value">The encrypted value encoded as Base64.</param>
    /// <returns>The plain text, or an empty string when <paramref name="value"/> is empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// <paramref name="value"/> is not a valid encrypted text for the configured key.
    /// </exception>
    /// <exception cref="InvalidOperationException">The codec has no private key.</exception>
    string Decrypt(string value);

    /// <summary>
    /// Tries to decrypt a value produced by <see cref="Encrypt(string)"/>, without throwing for invalid input.
    /// </summary>
    /// <param name="value">The value to decrypt.</param>
    /// <param name="plainText">The plain text when the value could be decrypted; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the value could be decrypted; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="InvalidOperationException">The codec has no private key.</exception>
    bool TryDecrypt(string? value, [NotNullWhen(true)] out string? plainText);
}
