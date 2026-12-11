using System.Security.Cryptography;
using System.Text;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

public class HybridEncryptorTests(RsaKeysFixture keys) : IClassFixture<RsaKeysFixture>
{
    [Fact]
    public void Text_of_1_mb_is_restored()
    {
        using var encryptor = Create();
        var text = string.Concat(Enumerable.Repeat("conteúdo grande ", 1_048_576 / 16));

        Assert.Equal(text, encryptor.Decrypt(encryptor.Encrypt(text)));
    }

    [Fact]
    public void Bytes_and_empty_content_are_restored()
    {
        using var encryptor = Create();
        var data = RandomNumberGenerator.GetBytes(5_000);

        Assert.Equal(data, encryptor.Decrypt(encryptor.Encrypt(data)));
        Assert.Equal("", encryptor.Decrypt(encryptor.Encrypt("")));
    }

    [Fact]
    public void Each_encryption_uses_a_new_session_key()
    {
        using var encryptor = Create();

        Assert.NotEqual(encryptor.Encrypt("dado"), encryptor.Encrypt("dado"));
    }

    [Fact]
    public void Envelope_has_version_and_wrapped_key()
    {
        using var encryptor = Create();

        var envelope = encryptor.Encrypt(Encoding.UTF8.GetBytes("dado"));

        Assert.Equal(1, envelope[0]);
        Assert.Equal(256, (envelope[1] << 8) | envelope[2]);
        Assert.Equal(3 + 256 + 12 + 16 + 4, envelope.Length);
    }

    [Fact]
    public void Tampered_content_is_rejected()
    {
        using var encryptor = Create();
        var envelope = encryptor.Encrypt(Encoding.UTF8.GetBytes("dado sensível"));

        foreach (var index in new[] { 3, 100, 258, 259, 271, 287, envelope.Length - 1 })
        {
            var tampered = (byte[])envelope.Clone();
            tampered[index] ^= 0x01;

            Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(tampered));
        }
    }

    [Fact]
    public void Content_for_another_key_is_rejected()
    {
        using var encryptor = Create();
        using var other = new HybridEncryptor(new RsaCodecOptions { PrivateKey = keys.OtherPrivateKeyPem });

        Assert.ThrowsAny<CryptographicException>(() => other.Decrypt(encryptor.Encrypt("dado")));
    }

    [Fact]
    public void Unsupported_version_is_rejected()
    {
        using var encryptor = Create();
        var envelope = encryptor.Encrypt(Encoding.UTF8.GetBytes("dado"));
        envelope[0] = 2;

        var exception = Assert.Throws<CryptographicException>(() => encryptor.Decrypt(envelope));

        Assert.Contains("unsupported format version 2", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Malformed_values_are_rejected()
    {
        using var encryptor = Create();

        Assert.Throws<CryptographicException>(() => encryptor.Decrypt(new byte[] { 1 }));
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt(new byte[] { 1, 0, 5, 0, 0 }));
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt("não é base64"));
    }

    [Fact]
    public void Public_key_only_encrypts()
    {
        using var publicOnly = new HybridEncryptor(new RsaCodecOptions { PublicKey = keys.PublicKeyPem });
        using var full = Create();

        var cipherText = publicOnly.Encrypt("dado");

        Assert.False(publicOnly.CanDecrypt);
        Assert.Equal("dado", full.Decrypt(cipherText));
        Assert.Throws<InvalidOperationException>(() => publicOnly.Decrypt(cipherText));
    }

    [Fact]
    public void Generated_encrypted_key_pair_is_supported()
    {
        using var encryptor = new HybridEncryptor(new RsaCodecOptions
        {
            PrivateKey = keys.Generated.PrivateKeyPem,
            PrivateKeyPassword = RsaKeysFixture.GeneratedPassword,
        });

        Assert.Equal("dado", encryptor.Decrypt(encryptor.Encrypt("dado")));
    }

    [Fact]
    public void Concurrent_round_trips_return_original_texts()
    {
        using var encryptor = Create();

        Parallel.For(0, 200, i => Assert.Equal($"valor-{i}", encryptor.Decrypt(encryptor.Encrypt($"valor-{i}"))));
    }

    private HybridEncryptor Create() => new(new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem });
}
