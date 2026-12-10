using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// RSA implementation of <see cref="IAsymmetricCryptoCodec"/>, using OAEP-SHA256 padding.
/// </summary>
/// <remarks>
/// The key is loaded and validated once, when the codec is created. Instances are safe for concurrent use and are
/// meant to be shared (for example, registered as a singleton).
/// </remarks>
public sealed partial class RSACodec : IAsymmetricCryptoCodec, IDisposable
{
    private const int OaepSha256Overhead = (2 * 32) + 2;

    private static readonly RSAEncryptionPadding Padding = RSAEncryptionPadding.OaepSHA256;

    private readonly byte[]? _privateKey;
    private readonly byte[] _publicKey;
    private readonly bool _allowLegacyPkcs1Decryption;
    private bool _disposed;

    /// <summary>
    /// Creates a codec from options.
    /// </summary>
    /// <param name="options">The codec options.</param>
    /// <param name="logger">Optional logger, used to warn when legacy decryption is enabled.</param>
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public RSACodec(RsaCodecOptions options, ILogger<RSACodec>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        using var rsa = RSA.Create();

        if (!string.IsNullOrWhiteSpace(options.PrivateKey))
        {
            ImportPrivateKey(rsa, options.PrivateKey, options.PrivateKeyPassword);
            _privateKey = rsa.ExportRSAPrivateKey();

            if (!string.IsNullOrWhiteSpace(options.PublicKey))
            {
                EnsureSameKey(rsa, options.PublicKey);
            }
        }
        else if (!string.IsNullOrWhiteSpace(options.PublicKey))
        {
            ImportPublicKey(rsa, options.PublicKey);
        }
        else
        {
            throw new CryptographicException(
                $"No RSA key was configured. Set {RsaCodecOptions.SectionName}:RSAPrivateKey or {RsaCodecOptions.SectionName}:RSAPublicKey.");
        }

        _publicKey = rsa.ExportSubjectPublicKeyInfo();
        KeySize = rsa.KeySize;
        MaxPlainTextBytes = (KeySize / 8) - OaepSha256Overhead;
        _allowLegacyPkcs1Decryption = options.AllowLegacyPkcs1Decryption;

        if (_allowLegacyPkcs1Decryption)
        {
            LogLegacyDecryptionEnabled(logger ?? NullLogger<RSACodec>.Instance);
        }
    }

    /// <summary>
    /// Creates a codec from options provided by the options pattern.
    /// </summary>
    /// <param name="options">The codec options.</param>
    /// <param name="logger">Optional logger, used to warn when legacy decryption is enabled.</param>
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public RSACodec(IOptions<RsaCodecOptions> options, ILogger<RSACodec>? logger = null)
        : this((options ?? throw new ArgumentNullException(nameof(options))).Value, logger)
    {
    }

    /// <summary>
    /// Creates a codec that reads its options from the <c>Cryptography</c> section of <paramref name="configuration"/>,
    /// falling back to the <c>RSA_PRIVATE_KEY</c> and <c>RSA_PASSWORD</c> environment variables.
    /// </summary>
    /// <param name="configuration">The application configuration.</param>
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public RSACodec(IConfiguration configuration)
        : this(RsaCodecOptions.FromConfiguration(configuration))
    {
    }

    /// <summary>
    /// The key size, in bits.
    /// </summary>
    public int KeySize { get; }

    /// <summary>
    /// The largest text, in UTF-8 bytes, that can be encrypted with the configured key.
    /// </summary>
    public int MaxPlainTextBytes { get; }

    /// <summary>
    /// Whether the codec has a private key and can decrypt.
    /// </summary>
    public bool CanDecrypt => _privateKey is not null;

    /// <inheritdoc />
    public string Encrypt(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (value.Length == 0)
        {
            return string.Empty;
        }

        var plainText = Encoding.UTF8.GetBytes(value);

        if (plainText.Length > MaxPlainTextBytes)
        {
            throw new ArgumentException(
                $"The text has {plainText.Length} UTF-8 bytes, but a {KeySize}-bit RSA key encrypts at most {MaxPlainTextBytes} bytes. Use hybrid encryption for larger texts.",
                nameof(value));
        }

        using var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(_publicKey, out _);

        return Convert.ToBase64String(rsa.Encrypt(plainText, Padding));
    }

    /// <inheritdoc />
    public string Decrypt(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryDecryptCore(value, out var plainText)
            ? plainText
            : throw new CryptographicException("The value is not a valid encrypted text for the configured key.");
    }

    /// <inheritdoc />
    public bool TryDecrypt(string? value, [NotNullWhen(true)] out string? plainText)
    {
        if (value is null)
        {
            plainText = null;
            return false;
        }

        return TryDecryptCore(value, out plainText);
    }

    /// <summary>
    /// Clears the private key from memory.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_privateKey is not null)
        {
            CryptographicOperations.ZeroMemory(_privateKey);
        }
    }

    /// <summary>
    /// Encrypts a text.
    /// </summary>
    /// <param name="value">The plain text.</param>
    /// <returns>The encrypted value encoded as Base64.</returns>
    [Obsolete("Use Encrypt instead. White space is now encrypted instead of returning an empty string.")]
    public string Encode(string value) => Encrypt(value);

    /// <summary>
    /// Decrypts a value produced by <see cref="Encrypt(string)"/>.
    /// </summary>
    /// <param name="value">The encrypted value encoded as Base64.</param>
    /// <returns>The plain text.</returns>
    [Obsolete("Use Decrypt instead.")]
    public string Decode(string value) => Decrypt(value);

    /// <summary>
    /// Checks whether a value can be decrypted with the configured key.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <returns><see langword="true"/> when the value can be decrypted; otherwise, <see langword="false"/>.</returns>
    [Obsolete("Use TryDecrypt instead.")]
    public bool IsEncoded(string value) => !string.IsNullOrEmpty(value) && TryDecrypt(value, out _);

    /// <summary>
    /// Checks whether a value can be decrypted with the configured key.
    /// </summary>
    /// <param name="value">The value to check.</param>
    /// <param name="error">The failure message when the value cannot be decrypted; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the value can be decrypted; otherwise, <see langword="false"/>.</returns>
    [Obsolete("Use TryDecrypt instead.")]
    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Obsolete member kept for compatibility.")]
    public bool IsEncoded(string value, out string? error)
    {
        if (IsEncoded(value))
        {
            error = null;
            return true;
        }

        error = "The value is not a valid encrypted text for the configured key.";
        return false;
    }

    /// <summary>
    /// Generates a new private key protected by a password.
    /// </summary>
    /// <param name="password">The password used to protect the private key.</param>
    /// <returns>The private key, as an <c>ENCRYPTED PRIVATE KEY</c> PEM.</returns>
    [Obsolete("Use RsaKeyGenerator.Generate instead, which also returns the public key.")]
    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Obsolete instance member kept for compatibility.")]
    public string KeyGen(string password) => RsaKeyGenerator.Generate(password).PrivateKeyPem;

    private bool TryDecryptCore(string value, [NotNullWhen(true)] out string? plainText)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_privateKey is null)
        {
            throw new InvalidOperationException("The codec was configured only with a public key and cannot decrypt.");
        }

        plainText = null;

        if (value.Length == 0)
        {
            plainText = string.Empty;
            return true;
        }

        var cipherText = new byte[KeySize / 8];

        if (!Convert.TryFromBase64String(value, cipherText, out var written) || written != cipherText.Length)
        {
            return false;
        }

        using var rsa = RSA.Create();
        rsa.ImportRSAPrivateKey(_privateKey, out _);

        if (TryDecrypt(rsa, cipherText, Padding, out var bytes)
            || (_allowLegacyPkcs1Decryption && TryDecrypt(rsa, cipherText, RSAEncryptionPadding.Pkcs1, out bytes)))
        {
            try
            {
                plainText = new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
                return true;
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
        }

        return false;
    }

    private static bool TryDecrypt(RSA rsa, byte[] cipherText, RSAEncryptionPadding padding, [NotNullWhen(true)] out byte[]? plainText)
    {
        try
        {
            plainText = rsa.Decrypt(cipherText, padding);
            return true;
        }
        catch (CryptographicException)
        {
            plainText = null;
            return false;
        }
    }

    private static void ImportPrivateKey(RSA rsa, string key, string? password)
    {
        var isPem = IsPem(key);
        var isEncryptedPem = isPem && key.Contains("ENCRYPTED PRIVATE KEY", StringComparison.Ordinal);

        if (isEncryptedPem && string.IsNullOrEmpty(password))
        {
            throw new CryptographicException("The RSA private key is encrypted, but no password was configured.");
        }

        try
        {
            if (isEncryptedPem)
            {
                rsa.ImportFromEncryptedPem(key, password);
            }
            else if (isPem)
            {
                rsa.ImportFromPem(key);
            }
            else if (string.IsNullOrEmpty(password))
            {
                rsa.ImportPkcs8PrivateKey(Convert.FromBase64String(key.Trim()), out _);
            }
            else
            {
                rsa.ImportEncryptedPkcs8PrivateKey(password, Convert.FromBase64String(key.Trim()), out _);
            }

            // Fails when the key contains only public parameters.
            CryptographicOperations.ZeroMemory(rsa.ExportRSAPrivateKey());
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
        {
            throw new CryptographicException(
                "The RSA private key could not be loaded. Check that it is a valid PEM or Base64 PKCS#8 key and that the password is correct.",
                ex);
        }
    }

    private static void ImportPublicKey(RSA rsa, string key)
    {
        try
        {
            if (IsPem(key))
            {
                rsa.ImportFromPem(key);
            }
            else
            {
                rsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(key.Trim()), out _);
            }
        }
        catch (Exception ex) when (ex is CryptographicException or FormatException or ArgumentException)
        {
            throw new CryptographicException(
                "The RSA public key could not be loaded. Check that it is a valid PEM or Base64 SubjectPublicKeyInfo key.",
                ex);
        }
    }

    private static void EnsureSameKey(RSA privateKey, string publicKey)
    {
        using var rsa = RSA.Create();
        ImportPublicKey(rsa, publicKey);

        var expected = privateKey.ExportParameters(includePrivateParameters: false);
        var actual = rsa.ExportParameters(includePrivateParameters: false);

        if (!expected.Modulus.AsSpan().SequenceEqual(actual.Modulus)
            || !expected.Exponent.AsSpan().SequenceEqual(actual.Exponent))
        {
            throw new CryptographicException("The configured RSA public key does not match the private key.");
        }
    }

    private static bool IsPem(string key) => key.Contains("-----BEGIN", StringComparison.Ordinal);

    [LoggerMessage(
        EventId = 1,
        Level = LogLevel.Warning,
        Message = "RSA legacy PKCS#1 v1.5 decryption is enabled. Disable AllowLegacyPkcs1Decryption once existing data has been re-encrypted.")]
    private static partial void LogLegacyDecryptionEnabled(ILogger logger);
}
