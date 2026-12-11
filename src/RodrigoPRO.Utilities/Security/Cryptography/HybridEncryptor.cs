using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Hybrid implementation of <see cref="IHybridEncryptor"/>: each message is encrypted with a new random AES-256-GCM key,
/// which is wrapped with RSA-OAEP-SHA256. Uses the same keys and options as <see cref="RSACodec"/>.
/// </summary>
/// <remarks>
/// <para>
/// Envelope (version 1): <c>version (1 byte) | wrapped key length (2 bytes, big-endian) | wrapped key | nonce (12 bytes) | tag (16 bytes) | cipher text</c>.
/// The header (version and wrapped key) is authenticated by AES-GCM.
/// </para>
/// <para>Instances are safe for concurrent use.</para>
/// </remarks>
public sealed class HybridEncryptor : IHybridEncryptor, IDisposable
{
    private const byte Version = 1;
    private const int ContentKeySize = 32;
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int HeaderPrefixSize = 3;

    private static readonly RSAEncryptionPadding Padding = RSAEncryptionPadding.OaepSHA256;

    private readonly RsaKeyMaterial _keys;
    private bool _disposed;

    /// <summary>
    /// Creates an encryptor.
    /// </summary>
    /// <param name="options">The RSA options (section <c>Cryptography</c>).</param>
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public HybridEncryptor(RsaCodecOptions options)
    {
        _keys = RsaKeyMaterial.Load(options);
    }

    /// <summary>
    /// Creates an encryptor from options provided by the options pattern.
    /// </summary>
    /// <param name="options">The RSA options (section <c>Cryptography</c>).</param>
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public HybridEncryptor(IOptions<RsaCodecOptions> options)
        : this((options ?? throw new ArgumentNullException(nameof(options))).Value)
    {
    }

    /// <summary>
    /// Whether the encryptor has a private key and can decrypt.
    /// </summary>
    public bool CanDecrypt => _keys.PrivateKey is not null;

    /// <inheritdoc />
    public string Encrypt(string plainText)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(plainText)));
    }

    /// <inheritdoc />
    public string Decrypt(string cipherText)
    {
        ArgumentNullException.ThrowIfNull(cipherText);

        byte[] envelope;

        try
        {
            envelope = Convert.FromBase64String(cipherText);
        }
        catch (FormatException ex)
        {
            throw new CryptographicException("The encrypted value is not valid Base64.", ex);
        }

        return Encoding.UTF8.GetString(Decrypt(envelope));
    }

    /// <inheritdoc />
    public byte[] Encrypt(byte[] plainText)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var contentKey = RandomNumberGenerator.GetBytes(ContentKeySize);

        try
        {
            byte[] wrappedKey;

            using (var rsa = _keys.CreatePublic())
            {
                wrappedKey = rsa.Encrypt(contentKey, Padding);
            }

            var headerLength = HeaderPrefixSize + wrappedKey.Length;
            var envelope = new byte[headerLength + NonceSize + TagSize + plainText.Length];
            envelope[0] = Version;
            BinaryPrimitives.WriteUInt16BigEndian(envelope.AsSpan(1, 2), (ushort)wrappedKey.Length);
            wrappedKey.CopyTo(envelope, HeaderPrefixSize);

            var nonce = envelope.AsSpan(headerLength, NonceSize);
            RandomNumberGenerator.Fill(nonce);

            using var aes = new AesGcm(contentKey, TagSize);
            aes.Encrypt(
                nonce,
                plainText,
                envelope.AsSpan(headerLength + NonceSize + TagSize),
                envelope.AsSpan(headerLength + NonceSize, TagSize),
                envelope.AsSpan(0, headerLength));

            return envelope;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(contentKey);
        }
    }

    /// <inheritdoc />
    public byte[] Decrypt(byte[] cipherText)
    {
        ArgumentNullException.ThrowIfNull(cipherText);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (cipherText.Length < HeaderPrefixSize)
        {
            throw InvalidEnvelope();
        }

        if (cipherText[0] != Version)
        {
            throw new CryptographicException($"The encrypted value uses the unsupported format version {cipherText[0]}.");
        }

        var wrappedKeyLength = BinaryPrimitives.ReadUInt16BigEndian(cipherText.AsSpan(1, 2));
        var headerLength = HeaderPrefixSize + wrappedKeyLength;

        if (wrappedKeyLength != _keys.KeySize / 8 || cipherText.Length < headerLength + NonceSize + TagSize)
        {
            throw InvalidEnvelope();
        }

        using var rsa = _keys.CreatePrivate();
        var contentKey = rsa.Decrypt(cipherText.AsSpan(HeaderPrefixSize, wrappedKeyLength), Padding);

        try
        {
            if (contentKey.Length != ContentKeySize)
            {
                throw InvalidEnvelope();
            }

            var cipher = cipherText.AsSpan(headerLength + NonceSize + TagSize);
            var plainText = new byte[cipher.Length];

            using var aes = new AesGcm(contentKey, TagSize);
            aes.Decrypt(
                cipherText.AsSpan(headerLength, NonceSize),
                cipher,
                cipherText.AsSpan(headerLength + NonceSize, TagSize),
                plainText,
                cipherText.AsSpan(0, headerLength));

            return plainText;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(contentKey);
        }
    }

    /// <summary>
    /// Clears the private key from memory.
    /// </summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            _disposed = true;
            _keys.Clear();
        }
    }

    private static CryptographicException InvalidEnvelope() => new("The encrypted value is malformed.");
}
