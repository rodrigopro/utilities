using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

public class RSACodecTests(RsaKeysFixture keys) : IClassFixture<RsaKeysFixture>
{
    // OAEP encryption

    [Fact]
    public void Round_trip_returns_original_text()
    {
        using var codec = keys.CreateCodec();

        Assert.Equal("olá, mundo", codec.Decrypt(codec.Encrypt("olá, mundo")));
    }

    [Fact]
    public void Encryption_is_not_deterministic()
    {
        using var codec = keys.CreateCodec();

        Assert.NotEqual(codec.Encrypt("olá, mundo"), codec.Encrypt("olá, mundo"));
    }

    [Fact]
    public void Encryption_uses_oaep_sha256_padding()
    {
        using var codec = keys.CreateCodec();
        using var rsa = RSA.Create();
        rsa.ImportFromPem(keys.PrivateKeyPem);

        var cipherText = Convert.FromBase64String(codec.Encrypt("olá, mundo"));

        Assert.Equal("olá, mundo", System.Text.Encoding.UTF8.GetString(rsa.Decrypt(cipherText, RSAEncryptionPadding.OaepSHA256)));
        Assert.ThrowsAny<CryptographicException>(() => rsa.Decrypt(cipherText, RSAEncryptionPadding.Pkcs1));
    }

    // Content preservation

    [Theory]
    [InlineData("   ")]
    [InlineData("\t\n")]
    [InlineData("😀 ação")]
    public void White_space_and_unicode_are_preserved(string value)
    {
        using var codec = keys.CreateCodec();

        Assert.Equal(value, codec.Decrypt(codec.Encrypt(value)));
    }

    [Fact]
    public void Empty_string_is_returned_as_empty()
    {
        using var codec = keys.CreateCodec();

        Assert.Equal("", codec.Encrypt(""));
        Assert.Equal("", codec.Decrypt(""));
    }

    [Fact]
    public void Null_input_throws()
    {
        using var codec = keys.CreateCodec();

        Assert.Throws<ArgumentNullException>(() => codec.Encrypt(null!));
        Assert.Throws<ArgumentNullException>(() => codec.Decrypt(null!));
    }

    // Size limit

    [Fact]
    public void Text_larger_than_key_capacity_throws_with_limit()
    {
        var codec = keys.GeneratedCodec;

        var exception = Assert.Throws<ArgumentException>(() => codec.Encrypt(new string('a', 600)));

        Assert.Equal(4096, codec.KeySize);
        Assert.Equal(446, codec.MaxPlainTextBytes);
        Assert.Contains("446", exception.Message, StringComparison.Ordinal);
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void Text_at_key_capacity_is_encrypted()
    {
        var codec = keys.GeneratedCodec;
        var value = new string('a', 446);

        Assert.Equal(value, codec.Decrypt(codec.Encrypt(value)));
    }

    // Key generation

    [Fact]
    public void Generated_key_pair_is_usable()
    {
        Assert.StartsWith("-----BEGIN ENCRYPTED PRIVATE KEY-----", keys.Generated.PrivateKeyPem, StringComparison.Ordinal);
        Assert.StartsWith("-----BEGIN PUBLIC KEY-----", keys.Generated.PublicKeyPem, StringComparison.Ordinal);
        Assert.Equal("segredo", keys.GeneratedCodec.Decrypt(keys.GeneratedCodec.Encrypt("segredo")));

        using var publicOnly = new RSACodec(new RsaCodecOptions { PublicKey = keys.Generated.PublicKeyPem });
        Assert.Equal("segredo", keys.GeneratedCodec.Decrypt(publicOnly.Encrypt("segredo")));
    }

    [Fact]
    public void Generated_private_key_uses_pbkdf2_sha256_with_600000_iterations()
    {
        var der = Convert.FromBase64String(string.Concat(keys.Generated.PrivateKeyPem
            .Split('\n')
            .Where(line => !line.StartsWith("-----", StringComparison.Ordinal))));

        // The PBKDF2 parameters contain the iteration count 600000 (0x0927C0) encoded as a DER INTEGER.
        Assert.True(der.AsSpan().IndexOf(new byte[] { 0x02, 0x03, 0x09, 0x27, 0xC0 }) >= 0);
    }

    [Fact]
    public void Key_smaller_than_2048_bits_is_refused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RsaKeyGenerator.Generate("s3nha", 1024));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Key_generation_requires_password(string? password) =>
        Assert.ThrowsAny<ArgumentException>(() => RsaKeyGenerator.Generate(password!, 2048));

    // Key formats

    [Fact]
    public void Base64_encrypted_pkcs8_key_from_version_1_is_accepted()
    {
        using var codec = new RSACodec(new RsaCodecOptions
        {
            PrivateKey = LegacyRsaFixture.PrivateKeyBase64,
            PrivateKeyPassword = LegacyRsaFixture.Password,
        });

        Assert.Equal("olá", codec.Decrypt(codec.Encrypt("olá")));
    }

    [Fact]
    public void Unencrypted_pem_keys_are_accepted()
    {
        using var pkcs8 = new RSACodec(new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem });
        using var pkcs1 = new RSACodec(new RsaCodecOptions { PrivateKey = keys.RsaPrivateKeyPem });

        Assert.Equal("olá", pkcs1.Decrypt(pkcs8.Encrypt("olá")));
    }

    [Fact]
    public void Matching_public_key_is_accepted_with_private_key()
    {
        using var codec = new RSACodec(new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem, PublicKey = keys.PublicKeyBase64 });

        Assert.True(codec.CanDecrypt);
    }

    // Configuration

    [Fact]
    public void Configuration_is_used_without_debugger()
    {
        var configuration = BuildConfiguration(keys.PrivateKeyPem);

        var options = RsaCodecOptions.FromConfiguration(configuration, name => name == "RSA_PRIVATE_KEY" ? keys.OtherPrivateKeyPem : null);

        Assert.False(System.Diagnostics.Debugger.IsAttached);
        Assert.Equal(keys.PrivateKeyPem, options.PrivateKey);
    }

    [Fact]
    public void Codec_built_from_configuration_uses_configured_key()
    {
        using var reference = keys.CreateCodec();
        using var codec = new RSACodec(BuildConfiguration(keys.PrivateKeyPem));

        Assert.Equal("olá", reference.Decrypt(codec.Encrypt("olá")));
    }

    [Fact]
    public void Legacy_environment_variables_are_used_as_fallback()
    {
        var environment = new Dictionary<string, string?>
        {
            ["RSA_PRIVATE_KEY"] = LegacyRsaFixture.PrivateKeyBase64,
            ["RSA_PASSWORD"] = LegacyRsaFixture.Password,
        };

        var options = RsaCodecOptions.FromConfiguration(BuildConfiguration(null), name => environment.GetValueOrDefault(name));

        Assert.Equal(LegacyRsaFixture.PrivateKeyBase64, options.PrivateKey);
        Assert.Equal(LegacyRsaFixture.Password, options.PrivateKeyPassword);
    }

    [Fact]
    public void Configuration_reads_public_key_and_legacy_flag()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Cryptography:RSAPublicKey"] = keys.PublicKeyPem,
                ["Cryptography:AllowLegacyPkcs1Decryption"] = "true",
            })
            .Build();

        var options = RsaCodecOptions.FromConfiguration(configuration, _ => "ignored");

        Assert.Null(options.PrivateKey);
        Assert.Equal(keys.PublicKeyPem, options.PublicKey);
        Assert.True(options.AllowLegacyPkcs1Decryption);
    }

    [Fact]
    public void Options_pattern_constructor_is_supported()
    {
        using var codec = new RSACodec(Options.Create(new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem }));

        Assert.Equal("olá", codec.Decrypt(codec.Encrypt("olá")));
    }

    // Fail fast

    [Fact]
    public void Missing_key_fails_on_construction()
    {
        var exception = Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions()));

        Assert.Contains("No RSA key", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Wrong_password_fails_on_construction_without_exposing_it()
    {
        const string wrongPassword = "senha-errada-123";

        var exception = Assert.ThrowsAny<CryptographicException>(() => new RSACodec(new RsaCodecOptions
        {
            PrivateKey = keys.Generated.PrivateKeyPem,
            PrivateKeyPassword = wrongPassword,
        }));

        Assert.DoesNotContain(wrongPassword, exception.ToString(), StringComparison.Ordinal);
        Assert.DoesNotContain("BEGIN", exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Encrypted_key_without_password_fails_on_construction() =>
        Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions { PrivateKey = keys.Generated.PrivateKeyPem }));

    [Theory]
    [InlineData("not a key")]
    [InlineData("-----BEGIN PRIVATE KEY-----\nAAAA\n-----END PRIVATE KEY-----")]
    public void Unreadable_private_key_fails_on_construction(string key) =>
        Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions { PrivateKey = key }));

    [Fact]
    public void Public_key_configured_as_private_key_fails_on_construction() =>
        Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions { PrivateKey = keys.PublicKeyPem }));

    [Fact]
    public void Unreadable_public_key_fails_on_construction() =>
        Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions { PublicKey = "not a key" }));

    [Fact]
    public void Mismatched_public_key_fails_on_construction() =>
        Assert.Throws<CryptographicException>(() => new RSACodec(new RsaCodecOptions
        {
            PrivateKey = keys.PrivateKeyPem,
            PublicKey = keys.OtherPublicKeyPem,
        }));

    // Encrypt-only mode

    [Fact]
    public void Public_key_only_codec_encrypts_but_cannot_decrypt()
    {
        using var publicOnly = new RSACodec(new RsaCodecOptions { PublicKey = keys.PublicKeyPem });
        using var full = keys.CreateCodec();

        var cipherText = publicOnly.Encrypt("olá");

        Assert.False(publicOnly.CanDecrypt);
        Assert.Equal("olá", full.Decrypt(cipherText));
        Assert.Throws<InvalidOperationException>(() => publicOnly.Decrypt(cipherText));
        Assert.Throws<InvalidOperationException>(() => publicOnly.TryDecrypt(cipherText, out _));
    }

    // TryDecrypt

    [Theory]
    [InlineData(null)]
    [InlineData("não sou cifrado")]
    [InlineData("AAAA")]
    public void TryDecrypt_returns_false_for_invalid_input(string? value)
    {
        using var codec = keys.CreateCodec();

        Assert.False(codec.TryDecrypt(value, out var plainText));
        Assert.Null(plainText);
    }

    [Fact]
    public void TryDecrypt_returns_false_for_text_encrypted_with_another_key()
    {
        using var codec = keys.CreateCodec();
        using var other = new RSACodec(new RsaCodecOptions { PrivateKey = keys.OtherPrivateKeyPem });

        Assert.False(codec.TryDecrypt(other.Encrypt("olá"), out _));
        Assert.Throws<CryptographicException>(() => codec.Decrypt(other.Encrypt("olá")));
    }

    [Fact]
    public void TryDecrypt_returns_plain_text_for_valid_input()
    {
        using var codec = keys.CreateCodec();

        Assert.True(codec.TryDecrypt(codec.Encrypt("olá"), out var plainText));
        Assert.Equal("olá", plainText);
    }

    // Legacy decryption

    [Fact]
    public void Legacy_text_is_decrypted_when_legacy_mode_is_enabled()
    {
        using var codec = LegacyCodec(allowLegacy: true);

        Assert.Equal(LegacyRsaFixture.PlainText, codec.Decrypt(LegacyRsaFixture.CipherText));
        Assert.Equal("novo", codec.Decrypt(codec.Encrypt("novo")));
    }

    [Fact]
    public void Legacy_text_is_rejected_by_default()
    {
        using var codec = LegacyCodec(allowLegacy: false);

        Assert.Throws<CryptographicException>(() => codec.Decrypt(LegacyRsaFixture.CipherText));
    }

    [Fact]
    public void Legacy_mode_logs_a_warning()
    {
        var logger = new CapturingLogger();

        using var codec = new RSACodec(
            new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem, AllowLegacyPkcs1Decryption = true },
            logger);

        var entry = Assert.Single(logger.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.Contains("AllowLegacyPkcs1Decryption", entry.Message, StringComparison.Ordinal);
    }

    // Concurrency

    [Fact]
    public void Concurrent_round_trips_return_original_texts()
    {
        using var codec = keys.CreateCodec();

        Parallel.For(0, 1_000, i =>
        {
            var value = $"valor-{i}";
            Assert.Equal(value, codec.Decrypt(codec.Encrypt(value)));
        });
    }

    // Lifetime and obsolete members

    [Fact]
    public void Disposed_codec_throws()
    {
        var codec = keys.CreateCodec();
        var cipherText = codec.Encrypt("olá");

        codec.Dispose();
        codec.Dispose();

        Assert.Throws<ObjectDisposedException>(() => codec.Encrypt("olá"));
        Assert.Throws<ObjectDisposedException>(() => codec.Decrypt(cipherText));
    }

#pragma warning disable CS0618 // Testing the obsolete members on purpose.
    [Fact]
    public void Obsolete_members_delegate_to_new_api()
    {
        using var codec = keys.CreateCodec();

        var cipherText = codec.Encode("olá");

        Assert.Equal("olá", codec.Decode(cipherText));
        Assert.True(codec.IsEncoded(cipherText));
        Assert.False(codec.IsEncoded(""));
        Assert.False(codec.IsEncoded("não sou cifrado", out var error));
        Assert.NotNull(error);
        Assert.True(codec.IsEncoded(cipherText, out error));
        Assert.Null(error);
    }
#pragma warning restore CS0618

    private static RSACodec LegacyCodec(bool allowLegacy) => new(new RsaCodecOptions
    {
        PrivateKey = LegacyRsaFixture.PrivateKeyBase64,
        PrivateKeyPassword = LegacyRsaFixture.Password,
        AllowLegacyPkcs1Decryption = allowLegacy,
    });

    private static IConfiguration BuildConfiguration(string? privateKey) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Cryptography:RSAPrivateKey"] = privateKey })
            .Build();

    private sealed class CapturingLogger : ILogger<RSACodec>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }
}
