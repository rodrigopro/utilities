using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests;

/// <summary>
/// Keeps the examples published in README.md compiling and correct.
/// </summary>
public class ReadmeExamplesTests
{
    [Fact]
    public void Brazilian_documents_example()
    {
        Assert.True("52998224725".IsCPF());
        Assert.True("11222333000181".IsCNPJ());
    }

    [Fact]
    public void String_extensions_example()
    {
        Assert.True("contato@exemplo.com.br".IsEmail());
        Assert.Equal("maria da silva", "  Maria   da Silva ".ToFullName(StringExtension.FullNameFormat.LowerCase));
        Assert.Equal("hello-world", "Hello, World!".ToSlug());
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
}
