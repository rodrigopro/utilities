using System.Security.Cryptography;
using System.Text;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

public class SymmetricEncryptorTests
{
    private static readonly string Key1 = SymmetricEncryptor.GenerateKey();
    private static readonly string Key2 = SymmetricEncryptor.GenerateKey();

    [Fact]
    public void Round_trip_returns_original_text()
    {
        using var encryptor = Create("k1", ("k1", Key1));

        Assert.Equal("dado sensível", encryptor.Decrypt(encryptor.Encrypt("dado sensível")));
        Assert.Equal("", encryptor.Decrypt(encryptor.Encrypt("")));
    }

    [Fact]
    public void Round_trip_works_for_bytes()
    {
        using var encryptor = Create("k1", ("k1", Key1));
        var data = RandomNumberGenerator.GetBytes(10_000);

        Assert.Equal(data, encryptor.Decrypt(encryptor.Encrypt(data)));
    }

    [Fact]
    public void Encryption_is_not_deterministic()
    {
        using var encryptor = Create("k1", ("k1", Key1));

        Assert.NotEqual(encryptor.Encrypt("dado"), encryptor.Encrypt("dado"));
    }

    [Fact]
    public void Envelope_starts_with_version_and_key_id()
    {
        using var encryptor = Create("k1", ("k1", Key1));

        var envelope = encryptor.Encrypt(Encoding.UTF8.GetBytes("dado"));

        Assert.Equal(1, envelope[0]);
        Assert.Equal(2, envelope[1]);
        Assert.Equal("k1"u8.ToArray(), envelope[2..4]);
        Assert.Equal(4 + 12 + 16 + 4, envelope.Length);
    }

    [Fact]
    public void Associated_data_must_match()
    {
        using var encryptor = Create("k1", ("k1", Key1));
        var cipherText = encryptor.Encrypt("dado", "cliente:1");

        Assert.Equal("dado", encryptor.Decrypt(cipherText, "cliente:1"));
        Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(cipherText, "cliente:2"));
        Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(cipherText));
    }

    [Fact]
    public void Tampered_value_is_rejected()
    {
        using var encryptor = Create("k1", ("k1", Key1));
        var envelope = encryptor.Encrypt(Encoding.UTF8.GetBytes("dado sensível"));

        for (var i = 4; i < envelope.Length; i++)
        {
            var tampered = (byte[])envelope.Clone();
            tampered[i] ^= 0x01;

            Assert.ThrowsAny<CryptographicException>(() => encryptor.Decrypt(tampered));
        }
    }

    [Fact]
    public void Old_data_is_decrypted_after_rotation()
    {
        using var before = Create("k1", ("k1", Key1));
        using var after = Create("k2", ("k1", Key1), ("k2", Key2));

        var old = before.Encrypt("antigo");
        var current = after.Encrypt("novo");

        Assert.Equal("antigo", after.Decrypt(old));
        Assert.Equal("k2", Encoding.UTF8.GetString(Convert.FromBase64String(current).AsSpan(2, 2)));
    }

    [Fact]
    public void Removed_key_is_reported()
    {
        using var before = Create("k1", ("k1", Key1));
        using var after = Create("k2", ("k2", Key2));

        var exception = Assert.Throws<CryptographicException>(() => after.Decrypt(before.Encrypt("antigo")));

        Assert.Contains("'k1'", exception.Message, StringComparison.Ordinal);
        Assert.Contains("not configured", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Same_id_with_other_key_is_rejected()
    {
        using var first = Create("k1", ("k1", Key1));
        using var second = Create("k1", ("k1", Key2));

        Assert.ThrowsAny<CryptographicException>(() => second.Decrypt(first.Encrypt("dado")));
    }

    [Fact]
    public void Unsupported_version_and_malformed_values_are_rejected()
    {
        using var encryptor = Create("k1", ("k1", Key1));
        var envelope = encryptor.Encrypt(new byte[] { 1, 2, 3 });
        envelope[0] = 9;

        var exception = Assert.Throws<CryptographicException>(() => encryptor.Decrypt(envelope));

        Assert.Contains("unsupported format version 9", exception.Message, StringComparison.Ordinal);
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt(new byte[] { 1 }));
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt(new byte[] { 1, 2, (byte)'k', (byte)'1', 0 }));
        Assert.Throws<CryptographicException>(() => encryptor.Decrypt("não é base64"));
    }

    [Theory]
    [InlineData(16)]
    [InlineData(24)]
    [InlineData(33)]
    public void Key_with_wrong_size_is_refused(int size)
    {
        var options = Options("k1", ("k1", Convert.ToBase64String(new byte[size])));

        var exception = Assert.Throws<ArgumentException>(() => new SymmetricEncryptor(options));
        var validation = new SymmetricEncryptionOptionsValidator().Validate(null, options);

        Assert.Contains("256-bit", exception.Message, StringComparison.Ordinal);
        Assert.True(validation.Failed);
        Assert.Contains("Cryptography:Symmetric:Keys:k1", validation.FailureMessage, StringComparison.Ordinal);
    }

    [Fact]
    public void Current_key_must_be_configured()
    {
        var exception = Assert.Throws<ArgumentException>(() => new SymmetricEncryptor(Options("k9", ("k1", Key1))));

        Assert.Contains("'k9' is not one of the configured keys", exception.Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => new SymmetricEncryptor(Options(null)));
        Assert.Throws<ArgumentException>(() => new SymmetricEncryptor(Options("k1", ("k1", "não é base64"))));
    }

    [Fact]
    public void Concurrent_round_trips_return_original_texts()
    {
        using var encryptor = Create("k1", ("k1", Key1));

        Parallel.For(0, 1_000, i => Assert.Equal($"valor-{i}", encryptor.Decrypt(encryptor.Encrypt($"valor-{i}"))));
    }

    [Fact]
    public void Disposed_encryptor_throws()
    {
        var encryptor = Create("k1", ("k1", Key1));
        encryptor.Dispose();

        Assert.Throws<ObjectDisposedException>(() => encryptor.Encrypt("dado"));
    }

    private static SymmetricEncryptor Create(string currentKeyId, params (string Id, string Key)[] keys) =>
        new(Options(currentKeyId, keys));

    private static SymmetricEncryptionOptions Options(string? currentKeyId, params (string Id, string Key)[] keys)
    {
        var options = new SymmetricEncryptionOptions { CurrentKeyId = currentKeyId };

        foreach (var (id, key) in keys)
        {
            options.Keys[id] = key;
        }

        return options;
    }
}
