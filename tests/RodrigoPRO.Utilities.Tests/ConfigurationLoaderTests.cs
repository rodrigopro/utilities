using Microsoft.Extensions.Configuration;

namespace RodrigoPRO.Utilities.Tests;

public sealed class ConfigurationLoaderTests : IDisposable
{
    private static readonly Func<string, string?> NoEnvironment = _ => null;

    private readonly string _folder = Directory.CreateTempSubdirectory("config-loader-").FullName;

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    // Layered configuration

    [Fact]
    public void Environment_variable_overrides_file()
    {
        var prefix = $"RPU_TEST_{Guid.NewGuid():N}_";
        WriteJson("appsettings.json", """{ "Cryptography": { "RSAPassword": "a" } }""");
        Environment.SetEnvironmentVariable($"{prefix}Cryptography__RSAPassword", "b");

        try
        {
            var configuration = ConfigurationLoader.Load(new ConfigurationLoaderOptions
            {
                BasePath = _folder,
                EnvironmentVariablesPrefix = prefix,
            });

            Assert.Equal("b", configuration["Cryptography:RSAPassword"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable($"{prefix}Cryptography__RSAPassword", null);
        }
    }

    [Fact]
    public void Environment_file_overrides_base_file()
    {
        WriteJson("appsettings.json", """{ "Key": "base", "Other": "base" }""");
        WriteJson("appsettings.Staging.json", """{ "Key": "staging" }""");

        var configuration = Build(new ConfigurationLoaderOptions { BasePath = _folder }, Env("DOTNET_ENVIRONMENT", "Staging"));

        Assert.Equal("staging", configuration["Key"]);
        Assert.Equal("base", configuration["Other"]);
    }

    [Fact]
    public void Command_line_has_highest_precedence()
    {
        var prefix = $"RPU_TEST_{Guid.NewGuid():N}_";
        WriteJson("appsettings.json", """{ "Chave": "arquivo" }""");
        WriteJson("appsettings.Production.json", """{ "Chave": "ambiente-arquivo" }""");
        Environment.SetEnvironmentVariable($"{prefix}Chave", "variavel");

        try
        {
            var configuration = ConfigurationLoader.Load(new ConfigurationLoaderOptions
            {
                BasePath = _folder,
                EnvironmentName = "Production",
                EnvironmentVariablesPrefix = prefix,
                Args = ["--Chave=valor"],
            });

            Assert.Equal("valor", configuration["Chave"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable($"{prefix}Chave", null);
        }
    }

    [Fact]
    public void Load_with_args_uses_command_line()
    {
        var configuration = ConfigurationLoader.Load(new ConfigurationLoaderOptions
        {
            BasePath = _folder,
            Optional = true,
            EnvironmentVariablesPrefix = $"RPU_TEST_{Guid.NewGuid():N}_",
            Args = ["--Cryptography:RSAPassword", "x"],
        });

        Assert.Equal("x", configuration["Cryptography:RSAPassword"]);
    }

    [Fact]
    public void Builder_accepts_additional_providers()
    {
        WriteJson("appsettings.json", """{ "Key": "file" }""");

        var configuration = ConfigurationLoader.CreateBuilder(new ConfigurationLoaderOptions { BasePath = _folder })
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Key"] = "memory" })
            .Build();

        Assert.Equal("memory", configuration["Key"]);
    }

    // Environment name

    [Fact]
    public void Environment_defaults_to_production()
    {
        WriteJson("appsettings.json", """{ "Key": "base" }""");
        WriteJson("appsettings.Production.json", """{ "Key": "production" }""");

        Assert.Equal("Production", ConfigurationLoader.ResolveEnvironmentName(new ConfigurationLoaderOptions(), NoEnvironment));
        Assert.Equal("production", Build(new ConfigurationLoaderOptions { BasePath = _folder }, NoEnvironment)["Key"]);
    }

    [Fact]
    public void Environment_precedence_is_option_then_dotnet_then_aspnetcore()
    {
        var both = Env("DOTNET_ENVIRONMENT", "Staging", "ASPNETCORE_ENVIRONMENT", "Development");

        Assert.Equal("Development", ConfigurationLoader.ResolveEnvironmentName(new ConfigurationLoaderOptions(), Env("ASPNETCORE_ENVIRONMENT", "Development")));
        Assert.Equal("Staging", ConfigurationLoader.ResolveEnvironmentName(new ConfigurationLoaderOptions(), both));
        Assert.Equal("Test", ConfigurationLoader.ResolveEnvironmentName(new ConfigurationLoaderOptions { EnvironmentName = "Test" }, both));
    }

    [Fact]
    public void Environment_file_name_is_derived_from_custom_file_name()
    {
        WriteJson("settings.json", """{ "Key": "base" }""");
        WriteJson("settings.Staging.json", """{ "Key": "staging" }""");

        var configuration = Build(new ConfigurationLoaderOptions { BasePath = _folder, FileName = "settings.json", EnvironmentName = "Staging" }, NoEnvironment);

        Assert.Equal("staging", configuration["Key"]);
    }

    // Errors

    [Fact]
    public void Missing_required_file_reports_absolute_path()
    {
        var expected = Path.Combine(_folder, "appsettings.json");

        var exception = Assert.Throws<FileNotFoundException>(() => ConfigurationLoader.Load(new ConfigurationLoaderOptions { BasePath = _folder }));

        Assert.Equal(expected, exception.FileName);
        Assert.Contains(expected, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Missing_optional_base_file_is_ignored()
    {
        var configuration = Build(new ConfigurationLoaderOptions { BasePath = _folder, Optional = true }, NoEnvironment);

        Assert.Null(configuration["Key"]);
    }

    [Fact]
    public void Missing_environment_file_is_ignored()
    {
        WriteJson("appsettings.json", """{ "Key": "base" }""");

        var configuration = Build(new ConfigurationLoaderOptions { BasePath = _folder, EnvironmentName = "Staging" }, NoEnvironment);

        Assert.Equal("base", configuration["Key"]);
    }

    [Fact]
    public void Invalid_json_reports_file_and_position()
    {
        WriteJson("appsettings.json", "{ \"Key\": \"value\",\n  \"Broken\": }");

        var exception = Assert.Throws<InvalidDataException>(() => ConfigurationLoader.Load(new ConfigurationLoaderOptions
        {
            BasePath = _folder,
            EnvironmentVariablesPrefix = $"RPU_TEST_{Guid.NewGuid():N}_",
        }));

        Assert.Contains(Path.Combine(_folder, "appsettings.json"), exception.Message, StringComparison.Ordinal);
        Assert.Contains("LineNumber: 1", exception.Message, StringComparison.Ordinal);
    }

#pragma warning disable CS0618 // Testing the obsolete API on purpose.
    [Fact]
    public void Obsolete_LoadFromJsonFile_keeps_original_behavior()
    {
        var path = WriteJson("legacy.json", """{ "Cryptography": { "RSAPassword": "example" } }""");

        var configuration = Configuration.LoadFromJsonFile(path);

        Assert.Equal("example", configuration["Cryptography:RSAPassword"]);
        Assert.Single(configuration.Providers);
        Assert.Throws<FileNotFoundException>(() => Configuration.LoadFromJsonFile(Path.Combine(_folder, "missing.json")));
    }
#pragma warning restore CS0618

    private static IConfigurationRoot Build(ConfigurationLoaderOptions options, Func<string, string?> environment)
    {
        options.EnvironmentVariablesPrefix ??= $"RPU_TEST_{Guid.NewGuid():N}_";
        return ConfigurationLoader.CreateBuilder(options, environment).Build();
    }

    private static Func<string, string?> Env(params string[] pairs)
    {
        var values = pairs.Chunk(2).ToDictionary(pair => pair[0], pair => (string?)pair[1]);
        return name => values.GetValueOrDefault(name);
    }

    private string WriteJson(string fileName, string content)
    {
        var path = Path.Combine(_folder, fileName);
        File.WriteAllText(path, content);
        return path;
    }
}

[Collection(ProcessStateTests.Name)]
public sealed class ConfigurationLoaderWorkingDirectoryTests
{
    [Fact]
    public void Relative_file_is_found_in_application_folder_when_working_directory_differs()
    {
        var fileName = $"appsettings.wd-{Guid.NewGuid():N}.json";
        var path = Path.Combine(AppContext.BaseDirectory, fileName);
        var workingDirectory = Directory.GetCurrentDirectory();
        File.WriteAllText(path, """{ "Key": "app-folder" }""");

        try
        {
            Directory.SetCurrentDirectory(Path.GetPathRoot(AppContext.BaseDirectory)!);

            var configuration = ConfigurationLoader.Load(new ConfigurationLoaderOptions
            {
                FileName = fileName,
                EnvironmentVariablesPrefix = $"RPU_TEST_{Guid.NewGuid():N}_",
            });

            Assert.Equal("app-folder", configuration["Key"]);
        }
        finally
        {
            Directory.SetCurrentDirectory(workingDirectory);
            File.Delete(path);
        }
    }
}
