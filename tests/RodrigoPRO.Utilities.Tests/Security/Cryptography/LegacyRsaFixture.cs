namespace RodrigoPRO.Utilities.Tests.Security.Cryptography;

/// <summary>
/// Data produced by version 1.x of the RSA codec: a 2048-bit key stored as Base64 of an encrypted PKCS#8 key,
/// and a text encrypted with PKCS#1 v1.5 padding.
/// </summary>
internal static class LegacyRsaFixture
{
    public const string Password = "legacy-fixture";

    public const string PlainText = "texto cifrado pela versão 1.x";

    public const string PrivateKeyBase64 =
        "MIIFNjBgBgkqhkiG9w0BBQ0wUzAyBgkqhkiG9w0BBQwwJQQQbLH8KdKIPFB96G7Z+HZSRQIDAYagMAwGCCqGSIb3DQIJBQAwHQYJ" +
        "YIZIAWUDBAEqBBDicvWhG5NEnTGiNWZzRpNDBIIE0IJzkQvVuPygw8aaZNKMlqgE4NRCXWy90gNaf/azw5imNjFmjlzvErYK75l+" +
        "WGp1mB4XkSUzYXICYbH2N8oE8JkYNe1qM1uhl5xMNEX+vgFci5UG6NlMxtziPSrBDyOd5K9qAjsxOrBjoV7FUELb9g4xfhf5UmGb" +
        "zga9h1ZdVWn4p+B68GZ8yUJYJ2UQirp1iovVCl7w3ZngCwtTVPx34cd+R+Q88zHKaODX2RsUgfS1yBiciZRSlzl7eeql5UehMT5g" +
        "HvSOd7SqWGorCbxILfxelJRvYtMOstHMbcybFlW4ZHd3sXj1lVqbm4oIz2UkYm9Fsrm2L17mH2bajIyaasZzvdUlk//951O+pF2L" +
        "OfiGuWQoksdGcGlJJ1opp5cHRFtN/GQIRIgzxiPSmi2UyFj8LVsJ4UAmO+bDq/32YBA5uTiRl2lQqQfX5KKFsgQMZ0RP72n0GkqW" +
        "hyegKhK5pzPxhA5UNvOPeWbvV7x8cj3Nbk3Du6fF7WMlwhNQBWt/6STaUXDeWJiZCrAHPzYs+Qk3nHVdbllyVVGXAhX8IRfC+2M8" +
        "K1p27Xa7IbxdmQdV12eISPI5bgVeDvegwX8w8Gu9tTaRrysv8pYUUc/1Gsn/hjBjmtgfWPolquaM4cmMEF4pRBWQS0r/mCRBskaz" +
        "HQ2oPVBvfOoR4BMA5cXDkiuHcnvqwGLvJ8HS1G76keFWUc4ufC/Wj+Rp5xjeVl6dibFWOVgLwPvm9pAm+zeqzcbfyNu3JIs1RXRW" +
        "ueL6j52j4fC86s3xgqatk2CDn19vQz1dyeQlAyXBexrdN+Uo9M2OdPM/6iXvvZQAJaZEcbiMM/AHxD1hvqXnfEOY4M1PqcbkJwsK" +
        "xY7b0aGlpNuhLV7uF9LX7CWtetJ/nlTjqiKJT/YKo0MvG+lLsR6jTaFEOHoyOCWM9y+cG8nghxdu4x4e0MAMzyviSaBV0xpkMhFn" +
        "FMQ5tZBGMjO+zv1TN3CVveT8CoTkmoc1inKg4ZF4mX0pQxQq/NezT0VAX/2oQGdBFJYBHdq8wF10wa6EBWg7nl7nvxs3ri4lBneK" +
        "6YykMETDQREM6bYmHi4vmI06014ig+mhARnr8eKxdJWhZfm7wL4tLifV0ihCk577deL6waLQx2t5vT2dxtV5XFZp5e6kGOABPgMv" +
        "1GQ517i1MQpkr1jj2noSIh5W1RjBTCURvwFpEOvZej9cqaBFSlM2v1TVaULQZrg8uACaBnkbElOmAqxNi72CGMwqxMOeVxhD93rc" +
        "A+41nqLRy6NL3PEKO+hb67H2nBDE6KTDepDGO4b9pFjTLmQpFxsUvB9/YqSuK5mh6ZCDaBBcAaCw5iiRJSxwsRHT/DfCUx4Fxk5e" +
        "rguk63FLb6QgUEjCU5ZtbFbgfN8JBPx7lzjZsk/uvG01qFYxdFXccZntuuVTmuZdZzhXQSr9bIerQ+NsX3ylADTo6z9y9mP/MpJX" +
        "Oy6Yk8A/AwhMGFwrjpYhjH1phuAIOIDQjRwUvjiGdMpyGbdna1HxOZ3H3XYoSTaP7ya1xlzwmsxVusH8TPqvEE5F/L3kU7Hur2dr" +
        "phoBIUvZIeZhDCOe/xkgmYuupbvLBWuKNkFXWE0eTxXg8MBUhCMR9K+Q3zDrSVpv1gAisrC3Y6iVCvIOo4aT";

    public const string CipherText =
        "md+7w5CH/vhiANlBlNdsXqTp5zIKgLrDKz1w1Sb8dLvcqYMtWjsVkZpfK+QBjeeA1vsV5mzPBPrvSSYCQ5k8tEzcCznRx1ODdQ/6" +
        "Of6u5vF+b8rC/t9Vu0CZHbzP7sXDX+aRf0WmFEPJQrAoMFbLCAenxhUNgh57POpLs/FZWaEWq6m/bimKmJs/YiGUrO+otIS81mbq" +
        "rbIw9eD4vH9vAXniZYlzexLJU31nCjrBDjcgPYOy8ikNo4ZATa4YyeR3o8NdvHc9iu3dnB5k6nPuHl7oX243DbrZq0hgal+pKZiD" +
        "K6nEGtcTvsw9MHN7JnLe9P7zFrZCeAHFalNfX54DZA==";
}
