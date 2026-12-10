using Microsoft.Extensions.Configuration;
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
        var path = Path.Combine(Path.GetTempPath(), $"appsettings-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, """{ "Cryptography": { "RSAPassword": "example" } }""");

        try
        {
            var configuration = Configuration.LoadFromJsonFile(path);

            Assert.Equal("example", configuration["Cryptography:RSAPassword"]);
        }
        finally
        {
            File.Delete(path);
        }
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
