using Microsoft.Extensions.Configuration;

namespace RodrigoPRO.Utilities;

/// <summary>
/// Helpers to build an application configuration.
/// </summary>
public class Configuration
{
    /// <summary>
    /// Loads the configuration from a required JSON file.
    /// </summary>
    /// <param name="path">Path to the JSON file. Relative paths are resolved against the current working directory.</param>
    /// <returns>The configuration root built from the file.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    public static IConfigurationRoot LoadFromJsonFile(string path)
        => new ConfigurationBuilder().AddJsonFile(path, optional: false).Build();
}
