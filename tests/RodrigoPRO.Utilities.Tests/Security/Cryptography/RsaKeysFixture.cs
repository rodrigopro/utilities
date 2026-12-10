using System.Security.Cryptography;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

/// <summary>
/// Keys shared by the RSA tests, generated once because key generation is slow.
/// </summary>
public sealed class RsaKeysFixture
{
    public const string GeneratedPassword = "s3nha";

    public RsaKeysFixture()
    {
        using var rsa = RSA.Create(2048);
        PrivateKeyPem = rsa.ExportPkcs8PrivateKeyPem();
        RsaPrivateKeyPem = rsa.ExportRSAPrivateKeyPem();
        PublicKeyPem = rsa.ExportSubjectPublicKeyInfoPem();
        PublicKeyBase64 = Convert.ToBase64String(rsa.ExportSubjectPublicKeyInfo());

        using var other = RSA.Create(2048);
        OtherPrivateKeyPem = other.ExportPkcs8PrivateKeyPem();
        OtherPublicKeyPem = other.ExportSubjectPublicKeyInfoPem();

        Generated = RsaKeyGenerator.Generate(GeneratedPassword);
        GeneratedCodec = new RSACodec(new RsaCodecOptions
        {
            PrivateKey = Generated.PrivateKeyPem,
            PrivateKeyPassword = GeneratedPassword,
        });
    }

    /// <summary>2048-bit key as an unencrypted PKCS#8 PEM.</summary>
    public string PrivateKeyPem { get; }

    /// <summary>The same key as a PKCS#1 PEM.</summary>
    public string RsaPrivateKeyPem { get; }

    public string PublicKeyPem { get; }

    public string PublicKeyBase64 { get; }

    public string OtherPrivateKeyPem { get; }

    public string OtherPublicKeyPem { get; }

    /// <summary>4096-bit pair created by <see cref="RsaKeyGenerator"/> with <see cref="GeneratedPassword"/>.</summary>
    public RsaKeyPair Generated { get; }

    public RSACodec GeneratedCodec { get; }

    public RSACodec CreateCodec(bool allowLegacy = false) =>
        new(new RsaCodecOptions { PrivateKey = PrivateKeyPem, AllowLegacyPkcs1Decryption = allowLegacy });
}
