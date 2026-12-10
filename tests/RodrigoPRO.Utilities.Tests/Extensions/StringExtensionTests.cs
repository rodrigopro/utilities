using System.Globalization;
using RodrigoPRO.Utilities.Extensions;
using static RodrigoPRO.Utilities.Extensions.StringExtension;

namespace RodrigoPRO.Utilities.Tests.Extensions;

public class StringExtensionTests
{
    // Requirement: Extração de dígitos

    [Theory]
    [InlineData("(11) 9876-5432", "1198765432")]
    [InlineData("529.982.247-25", "52998224725")]
    [InlineData("abc", "")]
    [InlineData("", "")]
    [InlineData("0123456789", "0123456789")]
    [InlineData("١٢٣ 4", "4")] // non-ASCII digits are discarded
    public void DigitsOnly_keeps_only_ascii_digits(string input, string expected)
        => Assert.Equal(expected, input.DigitsOnly());

    // Requirement: Extração de letras

    [Theory]
    [InlineData("São João, 123!", "SãoJoão")]
    [InlineData("Ação", "Ação")]
    [InlineData("123 !?", "")]
    public void LettersOnly_keeps_letters_including_accented(string input, string expected)
        => Assert.Equal(expected, input.LettersOnly());

    [Fact]
    public void LettersOnly_keeps_accented_letters_in_decomposed_form()
        => Assert.Equal("Ação", "Ação".Normalize(System.Text.NormalizationForm.FormD).LettersOnly());

    [Theory]
    [InlineData("Ação-2024!", "Ação2024")]
    [InlineData("  a b  c 1 ", "abc1")]
    public void LettersAndDigitsOnly_keeps_letters_and_digits(string input, string expected)
        => Assert.Equal(expected, input.LettersAndDigitsOnly());

    // Requirement: Remoção de diacríticos

    [Theory]
    [InlineData("Ação, Pão e Coração", "Acao, Pao e Coracao")]
    [InlineData("àáâãäçèéêëìíîïñòóôõöùúûü", "aaaaaceeeeiiiinooooouuuu")]
    [InlineData("Sem acento", "Sem acento")]
    public void RemoveDiacritics_replaces_accented_characters(string input, string expected)
        => Assert.Equal(expected, input.RemoveDiacritics());

    // Requirement: Geração de slug

    [Theory]
    [InlineData("Ação Rápida em São Paulo!", "acao-rapida-em-sao-paulo")]
    [InlineData("  --Olá___Mundo--  ", "ola-mundo")]
    [InlineData("Hello, World!", "hello-world")]
    [InlineData("Versão 2.0", "versao-2-0")]
    [InlineData("!!!", "")]
    public void ToSlug_produces_lowercase_ascii_words_separated_by_hyphens(string input, string expected)
        => Assert.Equal(expected, input.ToSlug());

    // Requirement: Normalização de espaços

    [Theory]
    [InlineData("  Maria \t da\n  Silva  ", "Maria da Silva")]
    [InlineData("Maria\r\nSilva", "Maria Silva")]
    [InlineData("   ", "")]
    public void RemoveDoubleSpacing_collapses_any_white_space(string input, string expected)
        => Assert.Equal(expected, input.RemoveDoubleSpacing());

    // Requirement: Formatação de nomes próprios

    [Theory]
    [InlineData("RODRIGO DA SILVA", "Rodrigo da Silva")]
    [InlineData("de oliveira", "De Oliveira")]
    [InlineData("josé dos santos e souza", "José dos Santos e Souza")]
    [InlineData("MARIA-CLARA D'ÁVILA", "Maria-Clara D'Ávila")]
    [InlineData("  ana   DAS  dores ", "Ana das Dores")]
    public void ToFullName_title_case_capitalizes_words_and_keeps_particles_lowercase(string input, string expected)
        => Assert.Equal(expected, input.ToFullName(FullNameFormat.TitleCase));

    [Theory]
    [InlineData(FullNameFormat.UpperCase, "MARIA SOUZA")]
    [InlineData(FullNameFormat.LowerCase, "maria souza")]
    [InlineData(FullNameFormat.AsItComes, "maria Souza")]
    public void ToFullName_applies_requested_casing(FullNameFormat format, string expected)
        => Assert.Equal(expected, " maria  Souza ".ToFullName(format));

    [Fact]
    public void ToFullName_obsolete_camel_case_behaves_as_title_case()
    {
#pragma warning disable CS0618 // Verifies the obsolete alias
        Assert.Equal("Rodrigo da Silva", "RODRIGO DA SILVA".ToFullName(FullNameFormat.CamelCase));
#pragma warning restore CS0618
    }

    [Fact]
    public void ToFullName_is_culture_independent()
        => WithCulture("tr-TR", () => Assert.Equal("INFO", "info".ToFullName(FullNameFormat.UpperCase)));

    // Requirement: Validação de e-mail

    [Theory]
    [InlineData("contato@exemplo.com.br")]
    [InlineData("fulano.silva+tag@sub.exemplo.com")]
    [InlineData("a@b.co")]
    public void IsEmail_accepts_plain_addresses(string input)
        => Assert.True(input.IsEmail());

    [Theory]
    [InlineData("Fulano <fulano@exemplo.com>")]
    [InlineData("fulano@exemplo")]
    [InlineData("a@b")]
    [InlineData("fulano@exemplo..com")]
    [InlineData("fulano@-exemplo.com")]
    [InlineData("fulano@exemplo-.com")]
    [InlineData("fulano @exemplo.com")]
    [InlineData(" fulano@exemplo.com")]
    [InlineData("fulano")]
    [InlineData("@exemplo.com")]
    [InlineData("")]
    public void IsEmail_rejects_invalid_addresses(string input)
        => Assert.False(input.IsEmail());

    [Fact]
    public void IsEmail_rejects_addresses_longer_than_254_characters()
    {
        var domain = string.Join('.', Enumerable.Repeat(new string('d', 60), 4)) + ".com"; // 247 characters
        var atLimit = "abcdef@" + domain;   // 254 characters
        var overLimit = "abcdefg@" + domain; // 255 characters

        Assert.Equal(254, atLimit.Length);
        Assert.True(atLimit.IsEmail());
        Assert.False(overLimit.IsEmail());
    }

    [Fact]
    public void IsEmail_rejects_local_part_longer_than_64_characters()
        => Assert.False((new string('a', 65) + "@exemplo.com").IsEmail());

    // Requirement: Normalização de e-mail

    [Theory]
    [InlineData("  Fulano.Silva @Exemplo.COM ", "fulano.silva@exemplo.com")]
    [InlineData("A@B.COM\t", "a@b.com")]
    public void NormalizeEmail_removes_white_space_and_lowercases(string input, string expected)
        => Assert.Equal(expected, input.NormalizeEmail());

    [Fact]
    public void NormalizeEmail_is_culture_independent()
        => WithCulture("tr-TR", () => Assert.Equal("info@exemplo.com", "INFO@EXEMPLO.COM".NormalizeEmail()));

    [Fact]
    public void FormatEmail_obsolete_alias_matches_NormalizeEmail()
    {
#pragma warning disable CS0618 // Verifies the obsolete alias
        Assert.Equal("fulano@exemplo.com", " Fulano@Exemplo.com ".FormatEmail());
#pragma warning restore CS0618
    }

    // Requirement: Tratamento de nulos

    [Fact]
    public void Predicates_return_false_for_null()
        => Assert.False(((string?)null).IsEmail());

    public static TheoryData<Func<string, string>> Transformations => new()
    {
        s => s.DigitsOnly(),
        s => s.LettersOnly(),
        s => s.LettersAndDigitsOnly(),
        s => s.RemoveDiacritics(),
        s => s.RemoveDoubleSpacing(),
        s => s.ToSlug(),
        s => s.ToFullName(FullNameFormat.TitleCase),
        s => s.NormalizeEmail(),
    };

    [Theory]
    [MemberData(nameof(Transformations))]
    public void Transformations_throw_for_null(Func<string, string> transformation)
        => Assert.Throws<ArgumentNullException>(() => transformation(null!));

    private static void WithCulture(string name, Action action)
    {
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);

        try
        {
            action();
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
