using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests.Extensions;

public class SensitiveDataMaskingExtensionTests
{
    [Theory]
    [InlineData("52998224725", "***.982.247-**")]
    [InlineData("529.982.247-25", "***.982.247-**")]
    [InlineData("123", "***")]
    [InlineData("529.982.247-26", "**************")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void MaskCpf(string? value, string expected) => Assert.Equal(expected, value.MaskCpf());

    [Theory]
    [InlineData("11.222.333/0001-81", "11.222.333/****-**")]
    [InlineData("12abc34501de35", "12.ABC.345/****-**")]
    [InlineData("00000000000000", "**************")]
    public void MaskCnpj(string value, string expected) => Assert.Equal(expected, value.MaskCnpj());

    [Theory]
    [InlineData("fulano@exemplo.com", "f*****@exemplo.com")]
    [InlineData("a@exemplo.com", "*@exemplo.com")]
    [InlineData("ab@exemplo.com", "a*@exemplo.com")]
    [InlineData("não é e-mail", "************")]
    public void MaskEmail(string value, string expected) => Assert.Equal(expected, value.MaskEmail());

    [Theory]
    [InlineData("11987654321", "(11) *****-4321")]
    [InlineData("+55 (21) 3456-7890", "(21) ****-7890")]
    [InlineData("(20) 98765-4321", "***************")]
    public void MaskBrazilianPhone(string value, string expected) => Assert.Equal(expected, value.MaskBrazilianPhone());

    [Theory]
    [InlineData("ABCDEFGHIJ", 2, 2, "AB******IJ")]
    [InlineData("ABC", 2, 2, "***")]
    [InlineData("ABCD", 2, 2, "****")]
    [InlineData("ABCDE", 0, 1, "****E")]
    [InlineData("ABCDE", 1, 0, "A****")]
    [InlineData("", 1, 1, "")]
    [InlineData(null, 1, 1, "")]
    public void Mask_keeps_visible_characters(string? value, int start, int end, string expected) =>
        Assert.Equal(expected, value.Mask(start, end));

    [Fact]
    public void Mask_accepts_custom_character_and_rejects_negative_counts()
    {
        Assert.Equal("AB####IJ", "ABCDEFIJ".Mask(2, 2, '#'));
        Assert.Throws<ArgumentOutOfRangeException>(() => "ABC".Mask(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => "ABC".Mask(0, -1));
    }
}
