namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Authenticated encryption of application data with a secret key, with key rotation.
/// </summary>
public interface ISymmetricEncryptor
{
    /// <summary>
    /// Encrypts a text with the current key.
    /// </summary>
    /// <param name="plainText">The text.</param>
    /// <param name="associatedData">
    /// Optional data bound to the encrypted value (for example, the record identifier), which must be given again to decrypt.
    /// It is not encrypted nor stored.
    /// </param>
    /// <returns>The encrypted value, encoded as Base64.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is <see langword="null"/>.</exception>
    string Encrypt(string plainText, string? associatedData = null);

    /// <summary>
    /// Decrypts a value produced by <see cref="Encrypt(string, string?)"/>.
    /// </summary>
    /// <param name="cipherText">The encrypted value, encoded as Base64.</param>
    /// <param name="associatedData">The associated data given on encryption.</param>
    /// <returns>The text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cipherText"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The value was tampered with, the associated data differs, the key is no longer configured or the format is not supported.
    /// </exception>
    string Decrypt(string cipherText, string? associatedData = null);

    /// <summary>
    /// Encrypts bytes with the current key.
    /// </summary>
    /// <param name="plainText">The bytes.</param>
    /// <param name="associatedData">Optional data bound to the encrypted value, which must be given again to decrypt.</param>
    /// <returns>The encrypted envelope.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is <see langword="null"/>.</exception>
    byte[] Encrypt(byte[] plainText, byte[]? associatedData = null);

    /// <summary>
    /// Decrypts an envelope produced by <see cref="Encrypt(byte[], byte[])"/>.
    /// </summary>
    /// <param name="cipherText">The encrypted envelope.</param>
    /// <param name="associatedData">The associated data given on encryption.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cipherText"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The value was tampered with, the associated data differs, the key is no longer configured or the format is not supported.
    /// </exception>
    byte[] Decrypt(byte[] cipherText, byte[]? associatedData = null);
}
