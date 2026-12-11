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
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the library services: <see cref="IAsymmetricCryptoCodec"/> and <see cref="RSACodec"/> as singletons
    /// configured from the <c>Cryptography</c> section of <paramref name="configuration"/>.
    /// </summary>
    /// <remarks>
    /// The options are validated when the host starts. Services already registered are kept, and calling this
    /// method more than once has no further effect.
    /// </remarks>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddRodrigoPROUtilities(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (services.Any(descriptor => descriptor.ServiceType == typeof(RegistrationMarker)))
        {
            return services;
        }

        services.AddSingleton<RegistrationMarker>();

        services.AddOptions<RsaCodecOptions>()
            .Bind(configuration.GetSection(RsaCodecOptions.SectionName))
            .PostConfigure(options => RsaCodecOptions.ApplyLegacyEnvironmentVariables(options, Environment.GetEnvironmentVariable))
            .ValidateOnStart();

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IValidateOptions<RsaCodecOptions>, RsaCodecOptionsValidator>());
        services.TryAddSingleton(provider => new RSACodec(
            provider.GetRequiredService<IOptions<RsaCodecOptions>>(),
            provider.GetService<ILogger<RSACodec>>()));
        services.TryAddSingleton<IAsymmetricCryptoCodec>(provider => provider.GetRequiredService<RSACodec>());

        return services;
    }

    private sealed class RegistrationMarker;
}
