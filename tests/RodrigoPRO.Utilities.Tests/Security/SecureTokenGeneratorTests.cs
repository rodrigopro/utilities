using RodrigoPRO.Utilities.Security;

namespace RodrigoPRO.Utilities.Tests.Security;

public class SecureTokenGeneratorTests
{
    [Fact]
    public void Token_of_32_bytes_has_43_url_safe_characters()
    {
        var token = SecureTokenGenerator.GenerateToken(32);

        Assert.Equal(43, token.Length);
        Assert.Matches("^[A-Za-z0-9_-]+$", token);
        Assert.Equal(token.Length, SecureTokenGenerator.GenerateToken().Length);
    }

    [Fact]
    public void Tokens_are_unique()
    {
        var tokens = Enumerable.Range(0, 1_000).Select(_ => SecureTokenGenerator.GenerateToken(16)).ToHashSet();

        Assert.Equal(1_000, tokens.Count);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(15)]
    [InlineData(0)]
    public void Token_smaller_than_16_bytes_is_refused(int bytes) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SecureTokenGenerator.GenerateToken(bytes));

    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(10)]
    public void Numeric_code_has_requested_digits(int digits)
    {
        var code = SecureTokenGenerator.GenerateNumericCode(digits);

        Assert.Equal(digits, code.Length);
        Assert.True(code.All(char.IsAsciiDigit));
    }

    [Theory]
    [InlineData(3)]
    [InlineData(11)]
    public void Numeric_code_length_out_of_range_is_refused(int digits) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SecureTokenGenerator.GenerateNumericCode(digits));

    [Fact]
    public void Numeric_codes_keep_leading_zeros()
    {
        var codes = Enumerable.Range(0, 2_000).Select(_ => SecureTokenGenerator.GenerateNumericCode(4));

        Assert.Contains(codes, code => code[0] == '0');
    }

    [Fact]
    public void First_digit_is_uniformly_distributed()
    {
        // Chi-square test with 9 degrees of freedom at 1% significance (critical value 21.666).
        // A fair generator fails a single run 1% of the time, so the test fails only when three independent runs fail.
        const double criticalValue = 21.666;
        const int samples = 100_000;

        var statistics = new List<double>();

        for (var attempt = 0; attempt < 3; attempt++)
        {
            var counts = new int[10];

            for (var i = 0; i < samples; i++)
            {
                counts[SecureTokenGenerator.GenerateNumericCode(4)[0] - '0']++;
            }

            const double expected = samples / 10.0;
            var chiSquare = counts.Sum(count => (count - expected) * (count - expected) / expected);
            statistics.Add(chiSquare);

            if (chiSquare < criticalValue)
            {
                return;
            }
        }

        Assert.Fail($"First digit is not uniform: chi-square values {string.Join(", ", statistics)} exceed {criticalValue}.");
    }
}
