namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Encrypts content of any size for the holder of an RSA private key.
/// </summary>
public interface IHybridEncryptor
{
    /// <summary>
    /// Encrypts a text with the public key.
    /// </summary>
    /// <param name="plainText">The text, of any size.</param>
    /// <returns>The encrypted envelope, encoded as Base64.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is <see langword="null"/>.</exception>
    string Encrypt(string plainText);

    /// <summary>
    /// Decrypts a value produced by <see cref="Encrypt(string)"/> with the private key.
    /// </summary>
    /// <param name="cipherText">The encrypted envelope, encoded as Base64.</param>
    /// <returns>The text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cipherText"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The value was tampered with, was encrypted for another key or uses an unsupported format.
    /// </exception>
    /// <exception cref="InvalidOperationException">Only the public key is configured.</exception>
    string Decrypt(string cipherText);

    /// <summary>
    /// Encrypts bytes with the public key.
    /// </summary>
    /// <param name="plainText">The bytes, of any size.</param>
    /// <returns>The encrypted envelope.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="plainText"/> is <see langword="null"/>.</exception>
    byte[] Encrypt(byte[] plainText);

    /// <summary>
    /// Decrypts an envelope produced by <see cref="Encrypt(byte[])"/> with the private key.
    /// </summary>
    /// <param name="cipherText">The encrypted envelope.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="cipherText"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.Security.Cryptography.CryptographicException">
    /// The value was tampered with, was encrypted for another key or uses an unsupported format.
    /// </exception>
    /// <exception cref="InvalidOperationException">Only the public key is configured.</exception>
    byte[] Decrypt(byte[] cipherText);
}
