namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// A PEM-encoded RSA key pair.
/// </summary>
/// <param name="PrivateKeyPem">The private key, as an <c>ENCRYPTED PRIVATE KEY</c> PEM protected by the password.</param>
/// <param name="PublicKeyPem">The public key, as a <c>PUBLIC KEY</c> PEM.</param>
public sealed record RsaKeyPair(string PrivateKeyPem, string PublicKeyPem);
