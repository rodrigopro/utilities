namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Stores passwords as salted, slow, non-reversible hashes and verifies login attempts.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>
    /// Hashes a password with a new random salt.
    /// </summary>
    /// <param name="password">The password.</param>
    /// <returns>A self-describing hash, such as <c>$pbkdf2-sha256$v=1$i=600000$salt$hash</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="password"/> is <see langword="null"/>.</exception>
    string HashPassword(string password);

    /// <summary>
    /// Checks a password against a hash produced by <see cref="HashPassword(string)"/>, in constant time.
    /// </summary>
    /// <param name="password">The password to check.</param>
    /// <param name="passwordHash">The stored hash.</param>
    /// <returns>
    /// <see langword="true"/> when the password matches; <see langword="false"/> otherwise, including for malformed hashes.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="password"/> is <see langword="null"/>.</exception>
    bool VerifyPassword(string password, string? passwordHash);

    /// <summary>
    /// Checks whether a hash uses parameters weaker than the current configuration and should be recomputed,
    /// typically right after a successful login.
    /// </summary>
    /// <param name="passwordHash">The stored hash.</param>
    /// <returns><see langword="true"/> when the hash should be recomputed or is malformed; otherwise, <see langword="false"/>.</returns>
    bool NeedsRehash(string? passwordHash);
}
