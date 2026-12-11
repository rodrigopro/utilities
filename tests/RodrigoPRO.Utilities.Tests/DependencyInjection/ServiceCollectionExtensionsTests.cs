using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RodrigoPRO.Utilities.DependencyInjection;
using RodrigoPRO.Utilities.Security.Cryptography;
using RodrigoPRO.Utilities.Tests.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.DependencyInjection;

public class ServiceCollectionExtensionsTests(RsaKeysFixture keys) : IClassFixture<RsaKeysFixture>
{
    [Fact]
    public void Codec_is_resolved_as_singleton()
    {
        using var provider = new ServiceCollection()
            .AddRodrigoPROUtilities(Configuration(("Cryptography:RSAPrivateKey", keys.PrivateKeyPem)))
            .BuildServiceProvider();

        var codec = provider.GetRequiredService<IAsymmetricCryptoCodec>();

        Assert.Same(codec, provider.GetRequiredService<IAsymmetricCryptoCodec>());
        Assert.Same(codec, provider.GetRequiredService<RSACodec>());
        Assert.Equal("olá", codec.Decrypt(codec.Encrypt("olá")));
    }

    [Fact]
    public void Options_are_bound_with_configuration_key_names()
    {
        using var provider = new ServiceCollection()
            .AddRodrigoPROUtilities(Configuration(
                ("Cryptography:RSAPrivateKey", LegacyRsaFixture.PrivateKeyBase64),
                ("Cryptography:RSAPassword", LegacyRsaFixture.Password),
                ("Cryptography:RSAPublicKey", null),
                ("Cryptography:AllowLegacyPkcs1Decryption", "true")))
            .BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<RsaCodecOptions>>().Value;

        Assert.Equal(LegacyRsaFixture.PrivateKeyBase64, options.PrivateKey);
        Assert.Equal(LegacyRsaFixture.Password, options.PrivateKeyPassword);
        Assert.True(options.AllowLegacyPkcs1Decryption);
        Assert.Equal(LegacyRsaFixture.PlainText, provider.GetRequiredService<IAsymmetricCryptoCodec>().Decrypt(LegacyRsaFixture.CipherText));
    }

    [Fact]
    public void Consumer_implementation_is_preserved()
    {
        var custom = new FakeCodec();
        var services = new ServiceCollection().AddSingleton<IAsymmetricCryptoCodec>(custom);

        services.AddRodrigoPROUtilities(Configuration(("Cryptography:RSAPrivateKey", keys.PrivateKeyPem)));

        using var provider = services.BuildServiceProvider();
        Assert.Same(custom, provider.GetRequiredService<IAsymmetricCryptoCodec>());
    }

    [Fact]
    public void Calling_twice_does_not_duplicate_registrations()
    {
        var configuration = Configuration(("Cryptography:RSAPrivateKey", keys.PrivateKeyPem));
        var services = new ServiceCollection().AddRodrigoPROUtilities(configuration);
        var count = services.Count;

        services.AddRodrigoPROUtilities(configuration);

        Assert.Equal(count, services.Count);
        Assert.Single(services, descriptor => descriptor.ServiceType == typeof(IAsymmetricCryptoCodec));
        Assert.Single(services, descriptor => descriptor.ServiceType == typeof(IValidateOptions<RsaCodecOptions>));
    }

    [Fact]
    public async Task Host_fails_to_start_without_key_when_rsa_codec_is_registered_explicitly()
    {
        using var host = BuildHost(services => services.AddRsaCodec, []);

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("Cryptography:RSAPrivateKey", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_fails_to_start_with_wrong_password()
    {
        using var host = BuildHost(
            services => services.AddRodrigoPROUtilities,
            ("Cryptography:RSAPrivateKey", keys.Generated.PrivateKeyPem),
            ("Cryptography:RSAPassword", "senha-errada"));

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("Cryptography:RSAPrivateKey", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("senha-errada", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_starts_with_valid_key()
    {
        using var host = BuildHost(services => services.AddRodrigoPROUtilities, ("Cryptography:RSAPublicKey", keys.PublicKeyPem));

        await host.StartAsync(TestContext.Current.CancellationToken);

        Assert.False(host.Services.GetRequiredService<RSACodec>().CanDecrypt);
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task General_registration_without_any_section_starts_and_registers_nothing()
    {
        using var host = BuildHost(services => services.AddRodrigoPROUtilities, []);

        await host.StartAsync(TestContext.Current.CancellationToken);

        Assert.Null(host.Services.GetService<IAsymmetricCryptoCodec>());
        Assert.Null(host.Services.GetService<IHybridEncryptor>());
        Assert.Null(host.Services.GetService<ISymmetricEncryptor>());
        Assert.Null(host.Services.GetService<IPasswordHasher>());
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task General_registration_resolves_configured_sections()
    {
        using var host = BuildHost(
            services => services.AddRodrigoPROUtilities,
            ("Cryptography:Symmetric:CurrentKeyId", "k1"),
            ("Cryptography:Symmetric:Keys:k1", SymmetricEncryptor.GenerateKey()),
            ("Cryptography:PasswordHashing:Iterations", "210000"));

        await host.StartAsync(TestContext.Current.CancellationToken);

        var symmetric = host.Services.GetRequiredService<ISymmetricEncryptor>();
        var hasher = host.Services.GetRequiredService<IPasswordHasher>();

        Assert.Equal("dado", symmetric.Decrypt(symmetric.Encrypt("dado")));
        Assert.Contains("$i=210000$", hasher.HashPassword("senha"), StringComparison.Ordinal);
        Assert.Same(symmetric, host.Services.GetRequiredService<SymmetricEncryptor>());
        Assert.Null(host.Services.GetService<IAsymmetricCryptoCodec>());
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public void Explicit_rsa_registration_also_registers_hybrid_encryption_only()
    {
        using var provider = new ServiceCollection()
            .AddRsaCodec(Configuration(("Cryptography:RSAPrivateKey", keys.PrivateKeyPem)))
            .BuildServiceProvider();

        var hybrid = provider.GetRequiredService<IHybridEncryptor>();

        Assert.Equal("olá", hybrid.Decrypt(hybrid.Encrypt("olá")));
        Assert.NotNull(provider.GetService<IAsymmetricCryptoCodec>());
        Assert.Null(provider.GetService<ISymmetricEncryptor>());
        Assert.Null(provider.GetService<IPasswordHasher>());
    }

    [Fact]
    public void Password_hasher_can_be_registered_without_section()
    {
        using var provider = new ServiceCollection()
            .AddPasswordHasher(Configuration())
            .BuildServiceProvider();

        Assert.StartsWith("$pbkdf2-sha256$v=1$i=600000$", provider.GetRequiredService<IPasswordHasher>().HashPassword("x"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_fails_to_start_with_short_symmetric_key()
    {
        using var host = BuildHost(
            services => services.AddRodrigoPROUtilities,
            ("Cryptography:Symmetric:CurrentKeyId", "k1"),
            ("Cryptography:Symmetric:Keys:k1", Convert.ToBase64String(new byte[16])));

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("Cryptography:Symmetric:Keys:k1", exception.Message, StringComparison.Ordinal);
        Assert.Contains("256-bit", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_fails_to_start_with_too_few_iterations()
    {
        using var host = BuildHost(services => services.AddRodrigoPROUtilities, ("Cryptography:PasswordHashing:Iterations", "10000"));

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("210000", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Each_registration_is_idempotent()
    {
        var configuration = Configuration(
            ("Cryptography:RSAPrivateKey", keys.PrivateKeyPem),
            ("Cryptography:Symmetric:CurrentKeyId", "k1"),
            ("Cryptography:Symmetric:Keys:k1", SymmetricEncryptor.GenerateKey()),
            ("Cryptography:PasswordHashing:Iterations", "600000"));
        var services = new ServiceCollection().AddRodrigoPROUtilities(configuration);
        var count = services.Count;

        services.AddRodrigoPROUtilities(configuration).AddRsaCodec(configuration).AddSymmetricEncryption(configuration).AddPasswordHasher(configuration);

        Assert.Equal(count, services.Count);
    }

    private static IHost BuildHost(
        Func<IServiceCollection, Func<IConfiguration, IServiceCollection>> register,
        params (string Key, string? Value)[] values)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Configuration.AddInMemoryCollection(values.ToDictionary(pair => pair.Key, pair => pair.Value));
        register(builder.Services)(builder.Configuration);
        return builder.Build();
    }

    private static IConfiguration Configuration(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(values.ToDictionary(pair => pair.Key, pair => pair.Value))
            .Build();

    private sealed class FakeCodec : IAsymmetricCryptoCodec
    {
        public string Encrypt(string value) => value;

        public string Decrypt(string value) => value;

        public bool TryDecrypt(string? value, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? plainText)
        {
            plainText = value;
            return value is not null;
        }
    }
}
