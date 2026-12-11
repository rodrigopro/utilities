using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// AES-256-GCM implementation of <see cref="ISymmetricEncryptor"/>.
/// </summary>
/// <remarks>
/// <para>
/// Envelope (version 1): <c>version (1 byte) | key id length (1 byte) | key id (UTF-8) | nonce (12 bytes) | tag (16 bytes) | cipher text</c>.
/// The header (version and key id) is authenticated together with the associated data. Each message uses a random
/// 96-bit nonce: rotate keys well before 2^32 messages per key.
/// </para>
/// <para>Instances are safe for concurrent use.</para>
/// </remarks>
public sealed class SymmetricEncryptor : ISymmetricEncryptor, IDisposable
{
    private const byte Version = 1;
    private const int NonceSize = 12;
    private const int TagSize = 16;

    private readonly Dictionary<string, byte[]> _keys;
    private readonly string _currentKeyId;
    private readonly byte[] _currentHeader;
    private bool _disposed;

    /// <summary>
    /// Creates an encryptor.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public SymmetricEncryptor(SymmetricEncryptionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var errors = options.Validate().ToList();

        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors), nameof(options));
        }

        _keys = options.Keys.ToDictionary(pair => pair.Key, pair => SymmetricEncryptionOptions.DecodeKey(pair.Value)!, StringComparer.Ordinal);
        _currentKeyId = options.CurrentKeyId!;
        _currentHeader = CreateHeader(_currentKeyId);
    }

    /// <summary>
    /// Creates an encryptor from options provided by the options pattern.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public SymmetricEncryptor(IOptions<SymmetricEncryptionOptions> options)
        : this((options ?? throw new ArgumentNullException(nameof(options))).Value)
    {
    }

    /// <summary>
    /// Generates a new random 256-bit key, encoded as Base64, to be added to <see cref="SymmetricEncryptionOptions.Keys"/>.
    /// </summary>
    /// <returns>The key.</returns>
    public static string GenerateKey() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(SymmetricEncryptionOptions.KeySize));

    /// <inheritdoc />
    public string Encrypt(string plainText, string? associatedData = null)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        return Convert.ToBase64String(Encrypt(Encoding.UTF8.GetBytes(plainText), ToBytes(associatedData)));
    }

    /// <inheritdoc />
    public string Decrypt(string cipherText, string? associatedData = null)
    {
        ArgumentNullException.ThrowIfNull(cipherText);
        return Encoding.UTF8.GetString(Decrypt(FromBase64(cipherText), ToBytes(associatedData)));
    }

    /// <inheritdoc />
    public byte[] Encrypt(byte[] plainText, byte[]? associatedData = null)
    {
        ArgumentNullException.ThrowIfNull(plainText);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var header = _currentHeader;
        var envelope = new byte[header.Length + NonceSize + TagSize + plainText.Length];
        header.CopyTo(envelope, 0);

        var nonce = envelope.AsSpan(header.Length, NonceSize);
        var tag = envelope.AsSpan(header.Length + NonceSize, TagSize);
        var cipher = envelope.AsSpan(header.Length + NonceSize + TagSize);
        RandomNumberGenerator.Fill(nonce);

        using var aes = new AesGcm(_keys[_currentKeyId], TagSize);
        aes.Encrypt(nonce, plainText, cipher, tag, AuthenticatedData(header, associatedData));

        return envelope;
    }

    /// <inheritdoc />
    public byte[] Decrypt(byte[] cipherText, byte[]? associatedData = null)
    {
        ArgumentNullException.ThrowIfNull(cipherText);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (cipherText.Length < 2)
        {
            throw InvalidEnvelope();
        }

        if (cipherText[0] != Version)
        {
            throw new CryptographicException($"The encrypted value uses the unsupported format version {cipherText[0]}.");
        }

        var headerLength = 2 + cipherText[1];

        if (cipherText[1] == 0 || cipherText.Length < headerLength + NonceSize + TagSize)
        {
            throw InvalidEnvelope();
        }

        var keyId = DecodeKeyId(cipherText.AsSpan(2, cipherText[1]));

        if (!_keys.TryGetValue(keyId, out var key))
        {
            throw new CryptographicException($"The key '{keyId}' used to encrypt the value is not configured.");
        }

        var header = cipherText.AsSpan(0, headerLength);
        var nonce = cipherText.AsSpan(headerLength, NonceSize);
        var tag = cipherText.AsSpan(headerLength + NonceSize, TagSize);
        var cipher = cipherText.AsSpan(headerLength + NonceSize + TagSize);
        var plainText = new byte[cipher.Length];

        using var aes = new AesGcm(key, TagSize);
        aes.Decrypt(nonce, cipher, tag, plainText, AuthenticatedData(header, associatedData));

        return plainText;
    }

    /// <summary>
    /// Clears the keys from memory.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        foreach (var key in _keys.Values)
        {
            CryptographicOperations.ZeroMemory(key);
        }
    }

    private static byte[] CreateHeader(string keyId)
    {
        var id = Encoding.UTF8.GetBytes(keyId);
        var header = new byte[2 + id.Length];
        header[0] = Version;
        header[1] = (byte)id.Length;
        id.CopyTo(header, 2);
        return header;
    }

    private static byte[] AuthenticatedData(ReadOnlySpan<byte> header, byte[]? associatedData)
    {
        var data = new byte[header.Length + (associatedData?.Length ?? 0)];
        header.CopyTo(data);
        associatedData?.CopyTo(data, header.Length);
        return data;
    }

    private static string DecodeKeyId(ReadOnlySpan<byte> bytes)
    {
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException ex)
        {
            throw new CryptographicException("The encrypted value is malformed.", ex);
        }
    }

    private static byte[]? ToBytes(string? value) => value is null ? null : Encoding.UTF8.GetBytes(value);

    private static byte[] FromBase64(string value)
    {
        try
        {
            return Convert.FromBase64String(value);
        }
        catch (FormatException ex)
        {
            throw new CryptographicException("The encrypted value is not valid Base64.", ex);
        }
    }

    private static CryptographicException InvalidEnvelope() => new("The encrypted value is malformed.");
}
