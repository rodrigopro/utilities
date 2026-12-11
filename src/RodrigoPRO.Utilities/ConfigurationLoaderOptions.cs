namespace RodrigoPRO.Utilities;

/// <summary>
/// Options of <see cref="ConfigurationLoader"/>.
/// </summary>
public sealed class ConfigurationLoaderOptions
{
    /// <summary>
    /// The folder used to resolve relative file names. Defaults to the application folder
    /// (<see cref="AppContext.BaseDirectory"/>), regardless of the process working directory.
    /// </summary>
    public string? BasePath { get; set; }

    /// <summary>
    /// The base JSON file. Defaults to <c>appsettings.json</c>. The environment file is derived from it
    /// (for example, <c>appsettings.Production.json</c>).
    /// </summary>
    public string FileName { get; set; } = "appsettings.json";

    /// <summary>
    /// Whether the base JSON file may be missing. Defaults to <see langword="false"/>.
    /// The environment file is always optional.
    /// </summary>
    public bool Optional { get; set; }

    /// <summary>
    /// The environment name. When not set, it is read from <c>DOTNET_ENVIRONMENT</c>, then from
    /// <c>ASPNETCORE_ENVIRONMENT</c>, and defaults to <c>Production</c>.
    /// </summary>
    public string? EnvironmentName { get; set; }

    /// <summary>
    /// Prefix of the environment variables to load; the prefix is removed from the keys.
    /// When not set, all environment variables are loaded.
    /// </summary>
    public string? EnvironmentVariablesPrefix { get; set; }

    /// <summary>
    /// Command line arguments, such as <c>--Cryptography:RSAPassword=value</c>. They have the highest precedence.
    /// </summary>
    public IReadOnlyList<string>? Args { get; set; }
}
