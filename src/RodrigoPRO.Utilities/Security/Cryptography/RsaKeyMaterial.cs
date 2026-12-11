using System.Security.Cryptography;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// RSA keys loaded and validated from <see cref="RsaCodecOptions"/>, shared by the RSA codec and the hybrid encryptor.
/// </summary>
/// <param name="PrivateKey">The PKCS#1 private key, or <see langword="null"/> in public-key-only mode.</param>
/// <param name="PublicKey">The SubjectPublicKeyInfo public key.</param>
/// <param name="KeySize">The key size, in bits.</param>
internal sealed record RsaKeyMaterial(byte[]? PrivateKey, byte[] PublicKey, int KeySize)
{
    /// <exception cref="CryptographicException">No key is configured, a key cannot be read or the password is wrong.</exception>
    public static RsaKeyMaterial Load(RsaCodecOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        using var rsa = RSA.Create();
        byte[]? privateKey = null;

        if (!string.IsNullOrWhiteSpace(options.PrivateKey))
        {
            ImportPrivateKey(rsa, options.PrivateKey, options.PrivateKeyPassword);
            privateKey = rsa.ExportRSAPrivateKey();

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

        return new RsaKeyMaterial(privateKey, rsa.ExportSubjectPublicKeyInfo(), rsa.KeySize);
    }

    /// <summary>Creates an RSA instance with the public key. The caller disposes it.</summary>
    public RSA CreatePublic()
    {
        var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(PublicKey, out _);
        return rsa;
    }

    /// <summary>Creates an RSA instance with the private key. The caller disposes it.</summary>
    /// <exception cref="InvalidOperationException">Only the public key is configured.</exception>
    public RSA CreatePrivate()
    {
        if (PrivateKey is null)
        {
            throw new InvalidOperationException("Only a public RSA key is configured, so decryption is not possible.");
        }

        var rsa = RSA.Create();
        rsa.ImportRSAPrivateKey(PrivateKey, out _);
        return rsa;
    }

    /// <summary>Clears the private key from memory.</summary>
    public void Clear()
    {
        if (PrivateKey is not null)
        {
            CryptographicOperations.ZeroMemory(PrivateKey);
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
}
