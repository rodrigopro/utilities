using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RodrigoPRO.Utilities.Brazil;
using RodrigoPRO.Utilities.DependencyInjection;
using RodrigoPRO.Utilities.Extensions;
using RodrigoPRO.Utilities.Security;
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
    public void Brazilian_documents_toolkit_example()
    {
        Assert.Equal("529.982.247-25", "52998224725".FormatCpf());
        Assert.Equal("12.ABC.345/01DE-35", "12abc34501de35".FormatCnpj());
        Assert.Equal("01310-100", "01310100".FormatCep());
        Assert.Equal("120.56347.63-8", "12056347638".FormatPis());
        Assert.True("01310-100".IsCep());
        Assert.True("120.56347.63-8".IsPis());
        Assert.True("+55 (11) 98765-4321".IsBrazilianPhone());
        Assert.Equal("(11) 98765-4321", "11987654321".FormatBrazilianPhone());
        Assert.Equal(PixKeyType.Phone, "+5511987654321".GetPixKeyType());
        Assert.Equal(PixKeyType.Random, "123e4567-e89b-12d3-a456-426614174000".GetPixKeyType());

        Cpf cpf = Cpf.Parse("529.982.247-25");
        Assert.True(cpf == Cpf.Parse("52998224725"));
        Assert.Equal("529.982.247-25", cpf.ToString());
        Assert.Equal("52998224725", cpf.ToString("N"));
        Assert.True(Cnpj.TryParse("11.222.333/0001-81", out _));

        var generator = new BrazilianDocumentGenerator(seed: 42);
        Assert.True(generator.GenerateCpf(formatted: true).IsCpf());
        Assert.True(generator.GenerateCnpj(alphanumeric: true).IsCnpj());
        Assert.True(generator.GeneratePis().IsPis());
    }

    [Fact]
    public void Masking_example()
    {
        Assert.Equal("***.982.247-**", "52998224725".MaskCpf());
        Assert.Equal("11.222.333/****-**", "11.222.333/0001-81".MaskCnpj());
        Assert.Equal("f*****@exemplo.com", "fulano@exemplo.com".MaskEmail());
        Assert.Equal("(11) *****-4321", "11987654321".MaskBrazilianPhone());
        Assert.Equal("AB******IJ", "ABCDEFGHIJ".Mask(2, 2));
        Assert.Equal("***", "123".MaskCpf());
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

    [Fact]
    public void Data_protection_example()
    {
        RsaKeyPair keys = RsaKeyGenerator.Generate("key password", 2048);
        var largeJson = new string('x', 10_000);

        using var hybrid = new HybridEncryptor(new RsaCodecOptions { PublicKey = keys.PublicKeyPem });
        string envelope = hybrid.Encrypt(largeJson);
        using var hybridOwner = new HybridEncryptor(new RsaCodecOptions { PrivateKey = keys.PrivateKeyPem, PrivateKeyPassword = "key password" });
        Assert.Equal(largeJson, hybridOwner.Decrypt(envelope));

        string key = SymmetricEncryptor.GenerateKey();
        var options = new SymmetricEncryptionOptions { CurrentKeyId = "2026-12" };
        options.Keys["2026-12"] = key;
        using var encryptor = new SymmetricEncryptor(options);
        var id = 42;
        string stored = encryptor.Encrypt("52998224725", associatedData: $"customer:{id}");
        Assert.Equal("52998224725", encryptor.Decrypt(stored, associatedData: $"customer:{id}"));

        var hasher = new PasswordHasher();
        string hash = hasher.HashPassword("S3nh@Forte");
        Assert.StartsWith("$pbkdf2-sha256$v=1$i=600000$", hash, StringComparison.Ordinal);
        Assert.True(hasher.VerifyPassword("S3nh@Forte", hash));
        Assert.False(hasher.NeedsRehash(hash));

        Assert.Equal(43, SecureTokenGenerator.GenerateToken().Length);
        Assert.Equal(6, SecureTokenGenerator.GenerateNumericCode(6).Length);
    }

    [Fact]
    public void Per_service_registration_example()
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Cryptography:Symmetric:CurrentKeyId"] = "2026-12",
            ["Cryptography:Symmetric:Keys:2026-12"] = SymmetricEncryptor.GenerateKey(),
        });

        builder.Services.AddSymmetricEncryption(builder.Configuration);
        builder.Services.AddPasswordHasher(builder.Configuration);

        using var host = builder.Build();
        Assert.NotNull(host.Services.GetRequiredService<ISymmetricEncryptor>());
        Assert.NotNull(host.Services.GetRequiredService<IPasswordHasher>());
    }
}
