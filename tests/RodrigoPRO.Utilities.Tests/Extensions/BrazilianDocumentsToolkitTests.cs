using RodrigoPRO.Utilities.Brazil;
using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests.Extensions;

public class BrazilianDocumentsToolkitTests
{
    // Formatting

    [Theory]
    [InlineData("52998224725", "529.982.247-25")]
    [InlineData("529.982.247-25", "529.982.247-25")]
    public void FormatCpf_applies_mask(string value, string expected) =>
        Assert.Equal(expected, value.FormatCpf());

    [Theory]
    [InlineData("12abc34501de35", "12.ABC.345/01DE-35")]
    [InlineData("11222333000181", "11.222.333/0001-81")]
    public void FormatCnpj_applies_mask_and_uppercases(string value, string expected) =>
        Assert.Equal(expected, value.FormatCnpj());

    [Fact]
    public void FormatCep_and_FormatPis_apply_masks()
    {
        Assert.Equal("01310-100", "01310100".FormatCep());
        Assert.Equal("120.56347.63-8", "12056347638".FormatPis());
    }

    [Fact]
    public void Formatting_invalid_documents_throws()
    {
        Assert.Throws<FormatException>(() => "12345678900".FormatCpf());
        Assert.Throws<FormatException>(() => "11222333000182".FormatCnpj());
        Assert.Throws<FormatException>(() => "0131010".FormatCep());
        Assert.Throws<FormatException>(() => "12056347639".FormatPis());
        Assert.Throws<FormatException>(() => "(20) 98765-4321".FormatBrazilianPhone());
        Assert.Throws<FormatException>(() => ((string?)null).FormatCpf());
    }

    // CEP

    [Theory]
    [InlineData("01310-100")]
    [InlineData("01310100")]
    public void IsCep_accepts_valid_cep(string value) => Assert.True(value.IsCep());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("00000-000")]
    [InlineData("11111111")]
    [InlineData("0131-0100")]
    [InlineData("01.310-100")]
    [InlineData("01310 100")]
    [InlineData("0131010")]
    [InlineData("013101000")]
    [InlineData("01310-10a")]
    public void IsCep_rejects_invalid_cep(string? value) => Assert.False(value.IsCep());

    [Fact]
    public void NormalizeCep_returns_digits() => Assert.Equal("01310100", "01310-100".NormalizeCep());

    // PIS/PASEP/NIS/NIT

    [Theory]
    [InlineData("120.56347.63-8")]
    [InlineData("12056347638")]
    public void IsPis_accepts_valid_number(string value) => Assert.True(value.IsPis());

    [Theory]
    [InlineData(null)]
    [InlineData("120.56347.63-9")]
    [InlineData("00000000000")]
    [InlineData("1205634763")]
    [InlineData("120.56347.63-8x")]
    public void IsPis_rejects_invalid_number(string? value) => Assert.False(value.IsPis());

    [Fact]
    public void NormalizePis_returns_digits() => Assert.Equal("12056347638", "120.56347.63-8".NormalizePis());

    // Phone

    [Theory]
    [InlineData("+55 (11) 98765-4321")]
    [InlineData("+5511987654321")]
    [InlineData("5511987654321")]
    [InlineData("(11) 98765-4321")]
    [InlineData("11987654321")]
    [InlineData("(21) 3456-7890")]
    [InlineData("2134567890")]
    [InlineData("552134567890")]
    [InlineData("55987654321")]
    public void IsBrazilianPhone_accepts_valid_numbers(string value) => Assert.True(value.IsBrazilianPhone());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("(20) 98765-4321")]
    [InlineData("(11) 88765-4321")]
    [InlineData("(11) 6456-7890")]
    [InlineData("(11) 1456-7890")]
    [InlineData("+54 11 98765-4321")]
    [InlineData("+11987654321")]
    [InlineData("0800 123 4567")]
    [InlineData("11 98765.4321")]
    [InlineData("1198765432")]
    [InlineData("119876543210")]
    public void IsBrazilianPhone_rejects_invalid_numbers(string? value) => Assert.False(value.IsBrazilianPhone());

    [Theory]
    [InlineData("11987654321", "(11) 98765-4321")]
    [InlineData("+55 21 3456-7890", "(21) 3456-7890")]
    public void FormatBrazilianPhone_applies_mask(string value, string expected) =>
        Assert.Equal(expected, value.FormatBrazilianPhone());

    [Fact]
    public void NormalizeBrazilianPhone_removes_country_code_and_mask() =>
        Assert.Equal("11987654321", "+55 (11) 98765-4321".NormalizeBrazilianPhone());

    [Fact]
    public void All_area_codes_in_use_are_accepted_and_others_rejected()
    {
        int[] inUse =
        [
            11, 12, 13, 14, 15, 16, 17, 18, 19, 21, 22, 24, 27, 28, 31, 32, 33, 34, 35, 37, 38,
            41, 42, 43, 44, 45, 46, 47, 48, 49, 51, 53, 54, 55, 61, 62, 63, 64, 65, 66, 67, 68, 69,
            71, 73, 74, 75, 77, 79, 81, 82, 83, 84, 85, 86, 87, 88, 89, 91, 92, 93, 94, 95, 96, 97, 98, 99,
        ];

        Assert.Equal(67, inUse.Length);

        for (var ddd = 10; ddd <= 99; ddd++)
        {
            Assert.Equal(inUse.Contains(ddd), $"{ddd}987654321".IsBrazilianPhone());
        }
    }

    // Pix

    [Theory]
    [InlineData("123e4567-e89b-12d3-a456-426614174000", PixKeyType.Random)]
    [InlineData("+5511987654321", PixKeyType.Phone)]
    [InlineData("52998224725", PixKeyType.Cpf)]
    [InlineData("11222333000181", PixKeyType.Cnpj)]
    [InlineData("12ABC34501DE35", PixKeyType.Cnpj)]
    [InlineData("fulano@exemplo.com", PixKeyType.Email)]
    [InlineData("não é uma chave", PixKeyType.Invalid)]
    [InlineData("11987654321", PixKeyType.Invalid)]
    [InlineData("+5520987654321", PixKeyType.Invalid)]
    [InlineData("", PixKeyType.Invalid)]
    [InlineData(null, PixKeyType.Invalid)]
    public void GetPixKeyType_identifies_key(string? value, PixKeyType expected) =>
        Assert.Equal(expected, value.GetPixKeyType());
}
