using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.DependencyInjection;

/// <summary>
/// Registers the library services in an <see cref="IServiceCollection"/>.
/// </summary>
/// <remarks>
/// All services are singletons whose options are validated when the host starts. Services already registered are
/// kept, and calling a method more than once has no further effect.
/// </remarks>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers each library service whose configuration is present:
    /// the RSA codec and hybrid encryptor when an RSA key is configured (<c>Cryptography:RSAPrivateKey</c>,
    /// <c>Cryptography:RSAPublicKey</c> or the legacy <c>RSA_PRIVATE_KEY</c> environment variable), the symmetric
    /// encryptor when <c>Cryptography:Symmetric</c> exists and the password hasher when
    /// <c>Cryptography:PasswordHashing</c> exists.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddRodrigoPROUtilities(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        var rsa = configuration.GetSection(RsaCodecOptions.SectionName);

        if (!string.IsNullOrWhiteSpace(rsa["RSAPrivateKey"])
            || !string.IsNullOrWhiteSpace(rsa["RSAPublicKey"])
            || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(RsaCodecOptions.LegacyPrivateKeyVariable)))
        {
            services.AddRsaCodec(configuration);
        }

        if (configuration.GetSection(SymmetricEncryptionOptions.SectionName).Exists())
        {
            services.AddSymmetricEncryption(configuration);
        }

        if (configuration.GetSection(PasswordHashingOptions.SectionName).Exists())
        {
            services.AddPasswordHasher(configuration);
        }

        return services;
    }

    /// <summary>
    /// Registers <see cref="IAsymmetricCryptoCodec"/>, <see cref="RSACodec"/>, <see cref="IHybridEncryptor"/> and
    /// <see cref="HybridEncryptor"/>, configured from the <c>Cryptography</c> section (with the legacy
    /// <c>RSA_PRIVATE_KEY</c> and <c>RSA_PASSWORD</c> environment variables as fallback). A missing or invalid key
    /// stops the host on startup.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddRsaCodec(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (!TryMarkRegistered<RsaCodecOptions>(services))
        {
            return services;
        }

        services.AddOptions<RsaCodecOptions>()
            .Bind(configuration.GetSection(RsaCodecOptions.SectionName))
            .PostConfigure(options => RsaCodecOptions.ApplyLegacyEnvironmentVariables(options, Environment.GetEnvironmentVariable))
            .ValidateOnStart();

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<RsaCodecOptions>, RsaCodecOptionsValidator>());
        services.TryAddSingleton(provider => new RSACodec(
            provider.GetRequiredService<IOptions<RsaCodecOptions>>(),
            provider.GetService<ILogger<RSACodec>>()));
        services.TryAddSingleton<IAsymmetricCryptoCodec>(provider => provider.GetRequiredService<RSACodec>());
        services.TryAddSingleton(provider => new HybridEncryptor(provider.GetRequiredService<IOptions<RsaCodecOptions>>()));
        services.TryAddSingleton<IHybridEncryptor>(provider => provider.GetRequiredService<HybridEncryptor>());

        return services;
    }

    /// <summary>
    /// Registers <see cref="ISymmetricEncryptor"/> and <see cref="SymmetricEncryptor"/>, configured from the
    /// <c>Cryptography:Symmetric</c> section. Missing or invalid keys stop the host on startup.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddSymmetricEncryption(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (!TryMarkRegistered<SymmetricEncryptionOptions>(services))
        {
            return services;
        }

        services.AddOptions<SymmetricEncryptionOptions>()
            .Bind(configuration.GetSection(SymmetricEncryptionOptions.SectionName))
            .ValidateOnStart();

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<SymmetricEncryptionOptions>, SymmetricEncryptionOptionsValidator>());
        services.TryAddSingleton(provider => new SymmetricEncryptor(provider.GetRequiredService<IOptions<SymmetricEncryptionOptions>>()));
        services.TryAddSingleton<ISymmetricEncryptor>(provider => provider.GetRequiredService<SymmetricEncryptor>());

        return services;
    }

    /// <summary>
    /// Registers <see cref="IPasswordHasher"/> and <see cref="PasswordHasher"/>, configured from the
    /// <c>Cryptography:PasswordHashing</c> section when present (defaults otherwise). Invalid options stop the host
    /// on startup.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddPasswordHasher(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (!TryMarkRegistered<PasswordHashingOptions>(services))
        {
            return services;
        }

        services.AddOptions<PasswordHashingOptions>()
            .Bind(configuration.GetSection(PasswordHashingOptions.SectionName))
            .ValidateOnStart();

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<PasswordHashingOptions>, PasswordHashingOptionsValidator>());
        services.TryAddSingleton(provider => new PasswordHasher(provider.GetRequiredService<IOptions<PasswordHashingOptions>>()));
        services.TryAddSingleton<IPasswordHasher>(provider => provider.GetRequiredService<PasswordHasher>());

        return services;
    }

    private static bool TryMarkRegistered<TOptions>(IServiceCollection services)
    {
        if (services.Any(descriptor => descriptor.ServiceType == typeof(RegistrationMarker<TOptions>)))
        {
            return false;
        }

        services.AddSingleton<RegistrationMarker<TOptions>>();
        return true;
    }

    private sealed class RegistrationMarker<TOptions>;
}
