using System.Security.Cryptography;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Generates RSA key pairs that can be loaded by <see cref="RSACodec"/>.
/// </summary>
public static class RsaKeyGenerator
{
    /// <summary>
    /// The smallest key size accepted, in bits.
    /// </summary>
    public const int MinimumKeySize = 2048;

    /// <summary>
    /// The default key size, in bits.
    /// </summary>
    public const int DefaultKeySize = 4096;

    /// <summary>
    /// PBKDF2-SHA256 iterations used to protect the private key.
    /// </summary>
    public const int Pbkdf2Iterations = 600_000;

    /// <summary>
    /// Generates a new key pair. The private key is encrypted with AES-256-CBC and a key derived from
    /// <paramref name="password"/> with PBKDF2-SHA256 (<see cref="Pbkdf2Iterations"/> iterations).
    /// </summary>
    /// <param name="password">The password that protects the private key.</param>
    /// <param name="keySize">The key size, in bits. At least <see cref="MinimumKeySize"/>.</param>
    /// <returns>The PEM-encoded key pair.</returns>
    /// <exception cref="ArgumentException"><paramref name="password"/> is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="keySize"/> is smaller than <see cref="MinimumKeySize"/>.</exception>
    public static RsaKeyPair Generate(string password, int keySize = DefaultKeySize)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        ArgumentOutOfRangeException.ThrowIfLessThan(keySize, MinimumKeySize);

        using var rsa = RSA.Create(keySize);

        var parameters = new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, Pbkdf2Iterations);

        return new RsaKeyPair(
            rsa.ExportEncryptedPkcs8PrivateKeyPem(password.AsSpan(), parameters),
            rsa.ExportSubjectPublicKeyInfoPem());
    }
}
