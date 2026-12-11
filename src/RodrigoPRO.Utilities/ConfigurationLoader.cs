using Microsoft.Extensions.Configuration;

namespace RodrigoPRO.Utilities;

/// <summary>
/// Builds the configuration of applications that do not use the .NET generic host, with the same sources and
/// precedence: the base JSON file, the environment JSON file, environment variables and command line arguments.
/// </summary>
public static class ConfigurationLoader
{
    /// <summary>
    /// The environment name used when none is configured.
    /// </summary>
    public const string DefaultEnvironmentName = "Production";

    /// <summary>
    /// Creates a configuration builder with all sources, so that more providers can be added before building.
    /// </summary>
    /// <param name="options">The loader options. When <see langword="null"/>, the defaults are used.</param>
    /// <returns>The configuration builder.</returns>
    /// <exception cref="FileNotFoundException">The base file is required and does not exist.</exception>
    public static IConfigurationBuilder CreateBuilder(ConfigurationLoaderOptions? options = null) =>
        CreateBuilder(options ?? new ConfigurationLoaderOptions(), Environment.GetEnvironmentVariable);

    /// <summary>
    /// Builds the configuration with all sources.
    /// </summary>
    /// <param name="options">The loader options. When <see langword="null"/>, the defaults are used.</param>
    /// <returns>The configuration root.</returns>
    /// <exception cref="FileNotFoundException">The base file is required and does not exist.</exception>
    /// <exception cref="InvalidDataException">A JSON file is invalid. The message contains the file and the error position.</exception>
    public static IConfigurationRoot Load(ConfigurationLoaderOptions? options = null) => Build(CreateBuilder(options));

    /// <summary>
    /// Builds the configuration with all sources, using <paramref name="args"/> as command line arguments.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <returns>The configuration root.</returns>
    /// <exception cref="FileNotFoundException">The base file is required and does not exist.</exception>
    /// <exception cref="InvalidDataException">A JSON file is invalid. The message contains the file and the error position.</exception>
    public static IConfigurationRoot Load(string[] args) => Load(new ConfigurationLoaderOptions { Args = args });

    internal static IConfigurationBuilder CreateBuilder(ConfigurationLoaderOptions options, Func<string, string?> getEnvironmentVariable)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(options.FileName);

        var basePath = Path.GetFullPath(options.BasePath ?? AppContext.BaseDirectory);
        var baseFile = Path.GetFullPath(options.FileName, basePath);

        if (!options.Optional && !File.Exists(baseFile))
        {
            throw new FileNotFoundException($"The configuration file '{baseFile}' was not found.", baseFile);
        }

        var environmentName = ResolveEnvironmentName(options, getEnvironmentVariable);
        var environmentFile = Path.Combine(
            Path.GetDirectoryName(baseFile)!,
            $"{Path.GetFileNameWithoutExtension(baseFile)}.{environmentName}{Path.GetExtension(baseFile)}");

        var builder = new ConfigurationBuilder()
            .AddJsonFile(baseFile, optional: options.Optional, reloadOnChange: false)
            .AddJsonFile(environmentFile, optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(options.EnvironmentVariablesPrefix);

        if (options.Args is { Count: > 0 } args)
        {
            builder.AddCommandLine([.. args]);
        }

        return builder;
    }

    internal static string ResolveEnvironmentName(ConfigurationLoaderOptions options, Func<string, string?> getEnvironmentVariable) =>
        NullIfEmpty(options.EnvironmentName)
        ?? NullIfEmpty(getEnvironmentVariable("DOTNET_ENVIRONMENT"))
        ?? NullIfEmpty(getEnvironmentVariable("ASPNETCORE_ENVIRONMENT"))
        ?? DefaultEnvironmentName;

    private static IConfigurationRoot Build(IConfigurationBuilder builder)
    {
        try
        {
            return builder.Build();
        }
        catch (InvalidDataException ex) when (ex.InnerException is not null)
        {
            // The JSON provider reports the file in the outer exception and the position in the innermost one.
            var messages = new List<string>();

            for (Exception? current = ex; current is not null; current = current.InnerException)
            {
                messages.Add(current.Message);
            }

            throw new InvalidDataException(string.Join(" ", messages), ex);
        }
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
