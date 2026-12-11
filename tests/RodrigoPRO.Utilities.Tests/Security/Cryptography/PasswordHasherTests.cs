using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

public class PasswordHasherTests
{
    // Minimum iterations keep the tests fast; the default is covered separately.
    private static readonly PasswordHasher Hasher = new(new PasswordHashingOptions { Iterations = PasswordHashingOptions.MinimumIterations });

    [Fact]
    public void Same_password_produces_different_self_describing_hashes()
    {
        var first = Hasher.HashPassword("S3nh@Forte");
        var second = Hasher.HashPassword("S3nh@Forte");

        Assert.NotEqual(first, second);
        Assert.StartsWith("$pbkdf2-sha256$", first, StringComparison.Ordinal);
        Assert.Matches(@"^\$pbkdf2-sha256\$v=1\$i=210000\$[A-Za-z0-9+/]{22}\$[A-Za-z0-9+/]{43}$", first);
    }

    [Fact]
    public void Default_options_use_600000_iterations()
    {
        Assert.Contains("$i=600000$", new PasswordHasher().HashPassword("x"), StringComparison.Ordinal);
    }

    [Fact]
    public void Correct_password_is_verified()
    {
        var hash = Hasher.HashPassword("S3nh@Forte");

        Assert.True(Hasher.VerifyPassword("S3nh@Forte", hash));
    }

    [Fact]
    public void Wrong_password_is_rejected()
    {
        var hash = Hasher.HashPassword("S3nh@Forte");

        Assert.False(Hasher.VerifyPassword("s3nh@forte", hash));
        Assert.False(Hasher.VerifyPassword("", hash));
    }

    [Fact]
    public void Hash_made_with_other_iterations_is_still_verified()
    {
        var hash = new PasswordHasher(new PasswordHashingOptions { Iterations = 250_000 }).HashPassword("S3nh@Forte");

        Assert.True(Hasher.VerifyPassword("S3nh@Forte", hash));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("$pbkdf2-sha256$v=1$i=210000$c2FsdA$aGFzaA")]
    [InlineData("$pbkdf2-sha256$v=2$i=210000$AAAAAAAAAAAAAAAAAAAAAA$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("$pbkdf2-sha256$v=1$i=-5$AAAAAAAAAAAAAAAAAAAAAA$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("$pbkdf2-sha256$v=1$i=999999999$AAAAAAAAAAAAAAAAAAAAAA$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("$pbkdf2-sha256$v=1$i=210000$!!!$AAAA")]
    [InlineData("$pbkdf2-sha512$v=1$i=210000$AAAAAAAAAAAAAAAAAAAAAA$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    public void Malformed_hash_is_rejected_without_exception(string? hash)
    {
        Assert.False(Hasher.VerifyPassword("S3nh@Forte", hash));
        Assert.True(Hasher.NeedsRehash(hash));
    }

    [Fact]
    public void Null_password_throws()
    {
        Assert.Throws<ArgumentNullException>(() => Hasher.HashPassword(null!));
        Assert.Throws<ArgumentNullException>(() => Hasher.VerifyPassword(null!, "abc"));
    }

    [Fact]
    public void Hash_with_fewer_iterations_needs_rehash()
    {
        var oldHash = Hasher.HashPassword("S3nh@Forte");
        var current = new PasswordHasher(new PasswordHashingOptions { Iterations = 600_000 });

        Assert.True(current.NeedsRehash(oldHash));
        Assert.False(Hasher.NeedsRehash(oldHash));
        Assert.False(Hasher.NeedsRehash(current.HashPassword("S3nh@Forte")));
    }

    [Fact]
    public void Too_few_iterations_are_refused()
    {
        var options = new PasswordHashingOptions { Iterations = 10_000 };

        var exception = Assert.Throws<ArgumentException>(() => new PasswordHasher(options));
        var validation = new PasswordHashingOptionsValidator().Validate(null, options);

        Assert.Contains("210000", exception.Message, StringComparison.Ordinal);
        Assert.True(validation.Failed);
        Assert.Contains("210000", validation.FailureMessage, StringComparison.Ordinal);
    }
}
