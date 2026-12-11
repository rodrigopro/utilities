using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// PBKDF2-HMAC-SHA256 implementation of <see cref="IPasswordHasher"/>.
/// </summary>
/// <remarks>
/// Hashes use the format <c>$pbkdf2-sha256$v=1$i=&lt;iterations&gt;$&lt;salt&gt;$&lt;hash&gt;</c>, with a 16-byte random salt,
/// a 32-byte hash and both encoded as Base64 without padding. Instances are safe for concurrent use.
/// </remarks>
public sealed class PasswordHasher : IPasswordHasher
{
    private const string Prefix = "$pbkdf2-sha256$";
    private const int Version = 1;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int MaximumIterations = 100_000_000;

    private readonly int _iterations;

    /// <summary>
    /// Creates a hasher with the default options (<see cref="PasswordHashingOptions.DefaultIterations"/> iterations).
    /// </summary>
    public PasswordHasher()
        : this(new PasswordHashingOptions())
    {
    }

    /// <summary>
    /// Creates a hasher.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public PasswordHasher(PasswordHashingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var errors = options.Validate().ToList();

        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors), nameof(options));
        }

        _iterations = options.Iterations;
    }

    /// <summary>
    /// Creates a hasher from options provided by the options pattern.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <exception cref="ArgumentException">The options are invalid.</exception>
    public PasswordHasher(IOptions<PasswordHashingOptions> options)
        : this((options ?? throw new ArgumentNullException(nameof(options))).Value)
    {
    }

    /// <inheritdoc />
    public string HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, HashAlgorithmName.SHA256, HashSize);

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{Prefix}v={Version}$i={_iterations}${ToBase64(salt)}${ToBase64(hash)}");
    }

    /// <inheritdoc />
    public bool VerifyPassword(string password, string? passwordHash)
    {
        ArgumentNullException.ThrowIfNull(password);

        if (!TryParse(passwordHash, out var iterations, out var salt, out var expected))
        {
            return false;
        }

        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    /// <inheritdoc />
    public bool NeedsRehash(string? passwordHash) =>
        !TryParse(passwordHash, out var iterations, out _, out var hash)
        || iterations < _iterations
        || hash.Length < HashSize;

    private static bool TryParse(string? value, out int iterations, out byte[] salt, out byte[] hash)
    {
        iterations = 0;
        salt = [];
        hash = [];

        if (value is null || !value.StartsWith(Prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var parts = value[Prefix.Length..].Split('$');

        return parts.Length == 4
            && parts[0] == $"v={Version}"
            && parts[1].StartsWith("i=", StringComparison.Ordinal)
            && int.TryParse(parts[1].AsSpan(2), NumberStyles.None, CultureInfo.InvariantCulture, out iterations)
            && iterations is > 0 and <= MaximumIterations
            && TryFromBase64(parts[2], out salt)
            && salt.Length >= SaltSize
            && TryFromBase64(parts[3], out hash)
            && hash.Length >= 16;
    }

    private static string ToBase64(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=');

    private static bool TryFromBase64(string value, out byte[] bytes)
    {
        var padded = (value.Length % 4) switch
        {
            2 => value + "==",
            3 => value + "=",
            _ => value,
        };

        bytes = new byte[padded.Length];

        if (value.Length % 4 != 1 && Convert.TryFromBase64String(padded, bytes, out var written))
        {
            bytes = bytes[..written];
            return true;
        }

        bytes = [];
        return false;
    }
}
