using System.Security.Cryptography;
using System.Text;
using BenchmarkDotNet.Attributes;
using RodrigoPRO.Utilities.Security.Cryptography;

namespace RodrigoPRO.Utilities.Benchmarks;

/// <summary>
/// Compares the cost per operation of the 1.x approach, which decrypted the PKCS#8 key on every call,
/// with the current codec, which decrypts the key once on construction.
/// </summary>
[MemoryDiagnoser]
public class RsaCodecBenchmarks : IDisposable
{
    private const string Password = "benchmark";
    private const string PlainText = "token-1234567890";

    private byte[] _encryptedPkcs8 = [];
    private byte[] _legacyCipherText = [];
    private string _cipherText = "";
    private RSACodec _codec = null!;

    [GlobalSetup]
    public void Setup()
    {
        using var rsa = RSA.Create(4096);

        // Same protection used by version 1.x: AES-256-CBC with 100,000 PBKDF2-SHA256 iterations.
        _encryptedPkcs8 = rsa.ExportEncryptedPkcs8PrivateKey(
            Password,
            new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 100_000));

        _legacyCipherText = rsa.Encrypt(Encoding.UTF8.GetBytes(PlainText), RSAEncryptionPadding.Pkcs1);

        _codec = new RSACodec(new RsaCodecOptions
        {
            PrivateKey = Convert.ToBase64String(_encryptedPkcs8),
            PrivateKeyPassword = Password,
        });

        _cipherText = _codec.Encrypt(PlainText);
    }

    [Benchmark(Baseline = true)]
    public string LegacyEncrypt()
    {
        using var rsa = LoadLegacyKey();
        return Convert.ToBase64String(rsa.Encrypt(Encoding.UTF8.GetBytes(PlainText), RSAEncryptionPadding.Pkcs1));
    }

    [Benchmark]
    public string Encrypt() => _codec.Encrypt(PlainText);

    [Benchmark]
    public string LegacyDecrypt()
    {
        using var rsa = LoadLegacyKey();
        return Encoding.UTF8.GetString(rsa.Decrypt(_legacyCipherText, RSAEncryptionPadding.Pkcs1));
    }

    [Benchmark]
    public string Decrypt() => _codec.Decrypt(_cipherText);

    [GlobalCleanup]
    public void Dispose()
    {
        _codec?.Dispose();
        GC.SuppressFinalize(this);
    }

    private RSA LoadLegacyKey()
    {
        var rsa = RSA.Create();
        rsa.ImportEncryptedPkcs8PrivateKey(Password, _encryptedPkcs8, out _);
        return rsa;
    }
}
