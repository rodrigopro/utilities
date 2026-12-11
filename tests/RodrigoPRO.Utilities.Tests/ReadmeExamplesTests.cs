using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RodrigoPRO.Utilities.DependencyInjection;
using RodrigoPRO.Utilities.Extensions;
using RodrigoPRO.Utilities.Security.Cryptography;
using RodrigoPRO.Utilities.Tests.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests;

/// <summary>
/// Keeps the examples published in README.md compiling and correct.
/// </summary>
public class ReadmeExamplesTests
{
    [Fact]
    public void Brazilian_documents_example()
    {
        Assert.True("529.982.247-25".IsCpf());
        Assert.True("12.ABC.345/01DE-35".IsCnpj());
        Assert.Equal("52998224725", "529.982.247-25".NormalizeCpf());
        Assert.Equal("12ABC34501DE35", "12.abc.345/01de-35".NormalizeCnpj());
    }

    [Fact]
    public void String_extensions_example()
    {
        Assert.True("contato@exemplo.com.br".IsEmail());
        Assert.Equal("fulano@exemplo.com", " Fulano@Exemplo.COM ".NormalizeEmail());
        Assert.Equal("Rodrigo da Silva", "RODRIGO DA SILVA".ToFullName(StringExtension.FullNameFormat.TitleCase));
        Assert.Equal("acao-rapida-em-sao-paulo", "Ação Rápida em São Paulo!".ToSlug());
        Assert.Equal("11987654321", "(11) 98765-4321".DigitsOnly());
        Assert.Equal("Coracao", "Coração".RemoveDiacritics());
    }

    [Fact]
    public void Configuration_example()
    {
        var folder = Directory.CreateTempSubdirectory().FullName;
        File.WriteAllText(Path.Combine(folder, "appsettings.json"), """{ "Cryptography": { "RSAPassword": "example" } }""");

        try
        {
            IConfigurationRoot configuration = ConfigurationLoader.Load(new ConfigurationLoaderOptions
            {
                BasePath = folder,
                Args = ["--Cryptography:RSAPassword=from-args"],
            });

            Assert.Equal("from-args", configuration["Cryptography:RSAPassword"]);

            // The README shortcut, which reads appsettings.json from the application folder.
            Func<string[], IConfigurationRoot> readmeShortcut = ConfigurationLoader.Load;
            Assert.NotNull(readmeShortcut);
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void Dependency_injection_example()
    {
        using var rsa = System.Security.Cryptography.RSA.Create(2048);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Cryptography:RSAPrivateKey"] = rsa.ExportPkcs8PrivateKeyPem() })
            .Build();

        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Configuration.AddConfiguration(configuration);
        builder.Services.AddRodrigoPROUtilities(builder.Configuration);

        using var host = builder.Build();
        var codec = host.Services.GetRequiredService<IAsymmetricCryptoCodec>();

        Assert.Equal("secret", codec.Decrypt(codec.Encrypt("secret")));
    }

    [Fact]
    public void Rsa_encryption_example()
    {
        RsaKeyPair keys = RsaKeyGenerator.Generate("key password", 2048);
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Cryptography:RSAPrivateKey"] = keys.PrivateKeyPem,
                ["Cryptography:RSAPassword"] = "key password",
            })
            .Build();

        using var codec = new RSACodec(configuration);

        string encrypted = codec.Encrypt("secret");
        Assert.Equal("secret", codec.Decrypt(encrypted));
        Assert.False(codec.TryDecrypt("not encrypted", out _));
    }

    [Fact]
    public void Rsa_migration_example()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Cryptography:RSAPrivateKey"] = LegacyRsaFixture.PrivateKeyBase64,
                ["Cryptography:RSAPassword"] = LegacyRsaFixture.Password,
                ["Cryptography:AllowLegacyPkcs1Decryption"] = "true",
            })
            .Build();
        using var codec = new RSACodec(configuration);
        var storedValue = LegacyRsaFixture.CipherText;

        string reEncrypted = codec.Encrypt(codec.Decrypt(storedValue));

        using var strictCodec = new RSACodec(new RsaCodecOptions
        {
            PrivateKey = LegacyRsaFixture.PrivateKeyBase64,
            PrivateKeyPassword = LegacyRsaFixture.Password,
        });
        Assert.Equal(LegacyRsaFixture.PlainText, strictCodec.Decrypt(reEncrypted));
    }
}
