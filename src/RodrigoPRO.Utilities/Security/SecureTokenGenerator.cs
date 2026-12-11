using System.Buffers.Text;
using System.Security.Cryptography;

namespace RodrigoPRO.Utilities.Security;

/// <summary>
/// Generates unpredictable values for access tokens, confirmation links and verification codes, using the
/// cryptographically secure random number generator of the platform.
/// </summary>
public static class SecureTokenGenerator
{
    /// <summary>
    /// The smallest number of random bytes accepted for a token (128 bits).
    /// </summary>
    public const int MinimumTokenBytes = 16;

    /// <summary>
    /// The smallest number of digits accepted for a numeric code.
    /// </summary>
    public const int MinimumCodeDigits = 4;

    /// <summary>
    /// The largest number of digits accepted for a numeric code.
    /// </summary>
    public const int MaximumCodeDigits = 10;

    /// <summary>
    /// Generates a URL-safe token: <paramref name="byteCount"/> random bytes encoded as Base64Url without padding.
    /// </summary>
    /// <param name="byteCount">The number of random bytes. At least <see cref="MinimumTokenBytes"/>; 32 bytes produce 43 characters.</param>
    /// <returns>The token, with characters from <c>A-Z</c>, <c>a-z</c>, <c>0-9</c>, <c>-</c> and <c>_</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="byteCount"/> is smaller than <see cref="MinimumTokenBytes"/>.</exception>
    public static string GenerateToken(int byteCount = 32)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(byteCount, MinimumTokenBytes);

        var bytes = RandomNumberGenerator.GetBytes(byteCount);

        try
        {
            return Base64Url.EncodeToString(bytes);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(bytes);
        }
    }

    /// <summary>
    /// Generates a numeric verification code (one-time code sent by e-mail or SMS), uniformly distributed and keeping
    /// leading zeros.
    /// </summary>
    /// <param name="digits">The number of digits, from <see cref="MinimumCodeDigits"/> to <see cref="MaximumCodeDigits"/>.</param>
    /// <returns>The code.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="digits"/> is out of range.</exception>
    /// <remarks>
    /// Codes are short and can be guessed: limit the number of attempts and their validity period.
    /// </remarks>
    public static string GenerateNumericCode(int digits = 6)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(digits, MinimumCodeDigits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(digits, MaximumCodeDigits);

        return RandomNumberGenerator.GetString("0123456789", digits);
    }
}
