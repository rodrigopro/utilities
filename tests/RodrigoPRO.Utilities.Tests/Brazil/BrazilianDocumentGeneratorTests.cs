using RodrigoPRO.Utilities.Brazil;
using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests.Brazil;

public class BrazilianDocumentGeneratorTests
{
    [Fact]
    public void Generated_documents_are_valid()
    {
        var generator = new BrazilianDocumentGenerator(2026);

        for (var i = 0; i < 1_000; i++)
        {
            var alphanumeric = generator.GenerateCnpj(alphanumeric: true);

            Assert.True(alphanumeric.IsCnpj(), alphanumeric);
            Assert.True(generator.GenerateCnpj().IsCnpj());
            Assert.True(generator.GenerateCpf().IsCpf());
            Assert.True(generator.GeneratePis().IsPis());
        }
    }

    [Fact]
    public void Numeric_cnpj_has_only_digits_and_alphanumeric_uses_letters()
    {
        var generator = new BrazilianDocumentGenerator(7);
        var alphanumeric = Enumerable.Range(0, 100).Select(_ => generator.GenerateCnpj(alphanumeric: true)).ToList();

        Assert.All(Enumerable.Range(0, 100).Select(_ => generator.GenerateCnpj()), cnpj => Assert.True(cnpj.All(char.IsAsciiDigit)));
        Assert.Contains(alphanumeric, cnpj => cnpj.Any(char.IsAsciiLetterUpper));
        Assert.All(alphanumeric, cnpj => Assert.True(cnpj[^2..].All(char.IsAsciiDigit)));
    }

    [Fact]
    public void Formatted_documents_use_masks()
    {
        var generator = new BrazilianDocumentGenerator(1);

        Assert.Matches(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", generator.GenerateCpf(formatted: true));
        Assert.Matches(@"^[0-9A-Z]{2}\.[0-9A-Z]{3}\.[0-9A-Z]{3}/[0-9A-Z]{4}-\d{2}$", generator.GenerateCnpj(alphanumeric: true, formatted: true));
        Assert.Matches(@"^\d{3}\.\d{5}\.\d{2}-\d$", generator.GeneratePis(formatted: true));
    }

    [Fact]
    public void Same_seed_produces_same_sequence()
    {
        var first = new BrazilianDocumentGenerator(42);
        var second = new BrazilianDocumentGenerator(42);

        Assert.Equal(first.GenerateCpf(), second.GenerateCpf());
        Assert.Equal(first.GenerateCnpj(alphanumeric: true), second.GenerateCnpj(alphanumeric: true));
        Assert.Equal(first.GeneratePis(), second.GeneratePis());
    }

    [Fact]
    public void Unseeded_generators_produce_different_documents()
    {
        var documents = Enumerable.Range(0, 20).Select(_ => new BrazilianDocumentGenerator().GenerateCpf()).Distinct();

        Assert.True(documents.Count() > 1);
    }
}
