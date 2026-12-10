using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Tests.Extensions;

public class BrazilianDocumentsExtensionTests
{
    private const string AlphanumericChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    // Check digit calculation

    [Theory]
    [InlineData("52998224725")]
    [InlineData("529.982.247-25")]
    [InlineData(" 529 982 247 25 ")]
    public void IsCpf_accepts_valid_cpf_with_or_without_mask(string value) =>
        Assert.True(value.IsCpf());

    [Theory]
    [InlineData("11222333000181")]
    [InlineData("11.222.333/0001-81")]
    [InlineData("12ABC34501DE35")]
    [InlineData("12.ABC.345/01DE-35")]
    [InlineData("12abc34501de35")]
    [InlineData("12.abc.345/01De-35")]
    public void IsCnpj_accepts_valid_numeric_and_alphanumeric_cnpj(string value) =>
        Assert.True(value.IsCnpj());

    [Theory]
    [InlineData("529.982.247-26")]
    [InlineData("529.982.247-15")]
    [InlineData("52998224752")]
    public void IsCpf_rejects_wrong_check_digits(string value) =>
        Assert.False(value.IsCpf());

    [Theory]
    [InlineData("11.222.333/0001-82")]
    [InlineData("11.222.333/0001-71")]
    [InlineData("12ABC34501DE36")]
    [InlineData("12ABC34501DF35")]
    public void IsCnpj_rejects_wrong_check_digits(string value) =>
        Assert.False(value.IsCnpj());

    [Fact]
    public void IsCnpj_rejects_letter_in_check_digit_position() =>
        Assert.False("12ABC34501DE3A".IsCnpj());

    // Malformed input

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc529982247xyz25")]
    [InlineData("5299822472")]
    [InlineData("529982247250")]
    [InlineData("529.982.247_25")]
    [InlineData("529,982,247-25")]
    [InlineData("529.982.247-25\t")]
    [InlineData("52998224A25")]
    [InlineData("５２９９８２２４７２５")]
    public void IsCpf_rejects_malformed_input(string? value) =>
        Assert.False(value.IsCpf());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1122233300018")]
    [InlineData("112223330001811")]
    [InlineData("11.222.333/0001-81x")]
    [InlineData("11.222.333\\0001-81")]
    [InlineData("12ÁBC34501DE35")]
    [InlineData("12AB#34501DE35")]
    public void IsCnpj_rejects_malformed_input(string? value) =>
        Assert.False(value.IsCnpj());

    // Repeated sequences

    [Theory]
    [InlineData("000.000.000-00")]
    [InlineData("111.111.111-11")]
    [InlineData("99999999999")]
    public void IsCpf_rejects_repeated_digits(string value) =>
        Assert.False(value.IsCpf());

    [Theory]
    [InlineData("00000000000000")]
    [InlineData("11.111.111/1111-11")]
    [InlineData("AAAAAAAAAAAAAA")]
    public void IsCnpj_rejects_repeated_characters(string value) =>
        Assert.False(value.IsCnpj());

    [Fact]
    public void IsCnpj_rejects_all_zeros_even_though_check_digits_match()
    {
        // 000000000000 has check digits 00; the repetition rule is what rejects it.
        Assert.Equal("00000000000000", "000000000000" + ComputeCnpjCheckDigits("000000000000"));
        Assert.False("00000000000000".IsCnpj());
    }

    // Normalization

    [Theory]
    [InlineData("529.982.247-25", "52998224725")]
    [InlineData("52998224725", "52998224725")]
    public void NormalizeCpf_removes_mask(string value, string expected) =>
        Assert.Equal(expected, value.NormalizeCpf());

    [Theory]
    [InlineData("12.abc.345/01de-35", "12ABC34501DE35")]
    [InlineData("11.222.333/0001-81", "11222333000181")]
    public void NormalizeCnpj_removes_mask_and_uppercases(string value, string expected) =>
        Assert.Equal(expected, value.NormalizeCnpj());

    [Theory]
    [InlineData("123.456.789-00")]
    [InlineData("")]
    [InlineData(null)]
    public void NormalizeCpf_throws_for_invalid_document(string? value) =>
        Assert.Throws<FormatException>(() => value.NormalizeCpf());

    [Theory]
    [InlineData("11.222.333/0001-82")]
    [InlineData("00000000000000")]
    [InlineData(null)]
    public void NormalizeCnpj_throws_for_invalid_document(string? value) =>
        Assert.Throws<FormatException>(() => value.NormalizeCnpj());

    // Obsolete aliases

#pragma warning disable CS0618 // Testing the obsolete aliases on purpose.
    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("529.982.247-26")]
    [InlineData("abc529982247xyz25")]
    [InlineData("11.222.333/0001-81")]
    [InlineData("12.ABC.345/01DE-35")]
    [InlineData("00000000000000")]
    public void Obsolete_aliases_match_new_methods(string value)
    {
        Assert.Equal(value.IsCpf(), value.IsCPF());
        Assert.Equal(value.IsCnpj(), value.IsCNPJ());
    }
#pragma warning restore CS0618

    // Property-based checks, using an independent reference implementation of the check digits.

    [Fact]
    public void IsCpf_accepts_generated_documents_and_rejects_changed_check_digits()
    {
        var random = new Random(20240306);

        for (var i = 0; i < 10_000; i++)
        {
            var body = RandomString(random, "0123456789", 9);
            var digits = ComputeCpfCheckDigits(body);
            var cpf = body + digits;

            if (cpf.Distinct().Count() == 1)
            {
                continue;
            }

            Assert.True(cpf.IsCpf(), cpf);
            Assert.True($"{cpf[..3]}.{cpf[3..6]}.{cpf[6..9]}-{cpf[9..]}".IsCpf(), cpf);
            Assert.False((body + WrongDigits(digits)).IsCpf(), cpf);
        }
    }

    [Theory]
    [InlineData("0123456789")]
    [InlineData(AlphanumericChars)]
    public void IsCnpj_accepts_generated_documents_and_rejects_changed_check_digits(string alphabet)
    {
        var random = new Random(20260701);

        for (var i = 0; i < 10_000; i++)
        {
            var body = RandomString(random, alphabet, 12);
            var digits = ComputeCnpjCheckDigits(body);
            var cnpj = body + digits;

            if (cnpj.Distinct().Count() == 1)
            {
                continue;
            }

            Assert.True(cnpj.IsCnpj(), cnpj);
            Assert.True(cnpj.ToLowerInvariant().IsCnpj(), cnpj);
            Assert.True($"{cnpj[..2]}.{cnpj[2..5]}.{cnpj[5..8]}/{cnpj[8..12]}-{cnpj[12..]}".IsCnpj(), cnpj);
            Assert.Equal(cnpj, cnpj.ToLowerInvariant().NormalizeCnpj());
            Assert.False((body + WrongDigits(digits)).IsCnpj(), cnpj);
        }
    }

    private static string RandomString(Random random, string alphabet, int length) =>
        new([.. Enumerable.Range(0, length).Select(_ => alphabet[random.Next(alphabet.Length)])]);

    private static string WrongDigits(string digits) =>
        ((int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture) + 1) % 100)
            .ToString("00", System.Globalization.CultureInfo.InvariantCulture);

    private static string ComputeCpfCheckDigits(string body)
    {
        int[] first = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] second = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];
        var d1 = Mod11(body, first);
        var d2 = Mod11(body + d1, second);
        return $"{d1}{d2}";
    }

    private static string ComputeCnpjCheckDigits(string body)
    {
        int[] first = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] second = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        var d1 = Mod11(body, first);
        var d2 = Mod11(body + d1, second);
        return $"{d1}{d2}";
    }

    private static int Mod11(string body, int[] weights)
    {
        var sum = body.Select((c, i) => (c - 48) * weights[i]).Sum();
        var remainder = sum % 11;
        return remainder < 2 ? 0 : 11 - remainder;
    }
}
