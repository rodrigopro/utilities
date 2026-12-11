using System.Text.Json;
using RodrigoPRO.Utilities.Brazil;

namespace RodrigoPRO.Utilities.Tests.Brazil;

public class DocumentValueTypesTests
{
    private sealed record Person(Cpf Cpf, Cnpj? Company);

    [Fact]
    public void Equality_ignores_mask()
    {
        Assert.Equal(Cpf.Parse("529.982.247-25"), Cpf.Parse("52998224725"));
        Assert.Equal(Cnpj.Parse("12.abc.345/01de-35"), Cnpj.Parse("12ABC34501DE35"));
        Assert.Equal(Cpf.Parse("529.982.247-25").GetHashCode(), Cpf.Parse("52998224725").GetHashCode());
        Assert.True(Cpf.Parse("52998224725") == Cpf.Parse("529.982.247-25"));
    }

    [Fact]
    public void TryParse_rejects_invalid_documents()
    {
        Assert.False(Cnpj.TryParse("11.222.333/0001-82", out var cnpj));
        Assert.Equal(default, cnpj);
        Assert.False(Cpf.TryParse(null, out _));
        Assert.Throws<FormatException>(() => Cpf.Parse("111.111.111-11"));
        Assert.Throws<ArgumentNullException>(() => Cpf.Parse(null!));
    }

    [Fact]
    public void Span_parsing_is_supported()
    {
        Assert.True(Cpf.TryParse("x529.982.247-25".AsSpan(1), out var cpf));
        Assert.Equal("52998224725", cpf.Value);
        Assert.Equal("11222333000181", Cnpj.Parse("11.222.333/0001-81".AsSpan()).Value);
    }

    [Fact]
    public void Formats_with_and_without_mask()
    {
        var cpf = Cpf.Parse("52998224725");
        var cnpj = Cnpj.Parse("12abc34501de35");

        Assert.Equal("529.982.247-25", cpf.ToString());
        Assert.Equal("529.982.247-25", cpf.ToString("F"));
        Assert.Equal("52998224725", cpf.ToString("N"));
        Assert.Equal("CPF 529.982.247-25", $"CPF {cpf}");
        Assert.Equal("52998224725", $"{cpf:N}");
        Assert.Equal("12.ABC.345/01DE-35", cnpj.ToString());
        Assert.Equal("12ABC34501DE35", $"{cnpj:N}");
        Assert.Throws<FormatException>(() => cpf.ToString("X"));
    }

    [Fact]
    public void TryFormat_reports_small_buffers()
    {
        var cpf = Cpf.Parse("52998224725");
        Span<char> small = stackalloc char[5];
        Span<char> exact = stackalloc char[14];

        Assert.False(cpf.TryFormat(small, out var written, ""));
        Assert.Equal(0, written);
        Assert.False(cpf.TryFormat(small, out written, "N"));
        Assert.True(cpf.TryFormat(exact, out written, "F"));
        Assert.Equal("529.982.247-25", exact[..written].ToString());
    }

    [Fact]
    public void Default_instance_is_not_a_valid_document()
    {
        Assert.Throws<InvalidOperationException>(() => default(Cpf).Value);
        Assert.Throws<InvalidOperationException>(() => default(Cnpj).ToString());
    }

    [Fact]
    public void Json_writes_without_mask_and_reads_both_forms()
    {
        var person = new Person(Cpf.Parse("529.982.247-25"), Cnpj.Parse("12.ABC.345/01DE-35"));

        var json = JsonSerializer.Serialize(person);

        Assert.Equal("""{"Cpf":"52998224725","Company":"12ABC34501DE35"}""", json);
        Assert.Equal(person, JsonSerializer.Deserialize<Person>(json));
        Assert.Equal(person, JsonSerializer.Deserialize<Person>("""{"Cpf":"529.982.247-25","Company":"12.abc.345/01de-35"}"""));
        Assert.Null(JsonSerializer.Deserialize<Person>("""{"Cpf":"52998224725","Company":null}""")!.Company);
    }

    [Theory]
    [InlineData("""{"Cpf":"52998224726"}""")]
    [InlineData("""{"Cpf":52998224725}""")]
    [InlineData("""{"Cpf":null}""")]
    public void Json_rejects_invalid_values(string json) =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Person>(json));

    [Fact]
    public void Json_supports_dictionary_keys()
    {
        var values = new Dictionary<Cpf, int> { [Cpf.Parse("52998224725")] = 1 };

        var json = JsonSerializer.Serialize(values);

        Assert.Equal("""{"52998224725":1}""", json);
        Assert.Equal(1, JsonSerializer.Deserialize<Dictionary<Cpf, int>>("""{"529.982.247-25":1}""")![Cpf.Parse("52998224725")]);
    }
}
