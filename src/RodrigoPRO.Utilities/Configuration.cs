using Microsoft.Extensions.Configuration;

namespace RodrigoPRO.Utilities;

/// <summary>
/// Helpers to build an application configuration.
/// </summary>
[Obsolete("Use ConfigurationLoader instead.")]
public class Configuration
{
    /// <summary>
    /// Loads the configuration from a required JSON file.
    /// </summary>
    /// <param name="path">Path to the JSON file. Relative paths are resolved against the application folder.</param>
    /// <returns>The configuration root built from the file.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    [Obsolete("Use ConfigurationLoader.Load instead, which also reads the environment file, environment variables and command line arguments, and reports invalid JSON with the error position.")]
    public static IConfigurationRoot LoadFromJsonFile(string path)
        => new ConfigurationBuilder().AddJsonFile(path, optional: false).Build();
}
