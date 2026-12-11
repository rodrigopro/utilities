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
    public async Task Host_fails_to_start_without_key()
    {
        using var host = BuildHost();

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("Cryptography:RSAPrivateKey", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_fails_to_start_with_wrong_password()
    {
        using var host = BuildHost(
            ("Cryptography:RSAPrivateKey", keys.Generated.PrivateKeyPem),
            ("Cryptography:RSAPassword", "senha-errada"));

        var exception = await Assert.ThrowsAsync<OptionsValidationException>(() => host.StartAsync(TestContext.Current.CancellationToken));

        Assert.Contains("Cryptography:RSAPrivateKey", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("senha-errada", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Host_starts_with_valid_key()
    {
        using var host = BuildHost(("Cryptography:RSAPublicKey", keys.PublicKeyPem));

        await host.StartAsync(TestContext.Current.CancellationToken);

        Assert.False(host.Services.GetRequiredService<RSACodec>().CanDecrypt);
        await host.StopAsync(TestContext.Current.CancellationToken);
    }

    private static IHost BuildHost(params (string Key, string? Value)[] values)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Configuration.AddInMemoryCollection(values.ToDictionary(pair => pair.Key, pair => pair.Value));
        builder.Services.AddRodrigoPROUtilities(builder.Configuration);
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
