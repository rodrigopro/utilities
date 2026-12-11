namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Generates valid Brazilian documents for automated tests and sample data.
/// </summary>
/// <remarks>
/// Do not use generated values as real data: a generated document is mathematically valid and may belong to a real
/// person or company. Values come from <see cref="Random"/>, not from a cryptographic generator, because they are not
/// secrets. Instances are not thread-safe. With the same seed, the same sequence of documents is produced.
/// </remarks>
public sealed class BrazilianDocumentGenerator
{
    private const string Digits = "0123456789";
    private const string AlphanumericChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private readonly Random _random;

    /// <summary>
    /// Creates a generator with a random seed.
    /// </summary>
    public BrazilianDocumentGenerator()
    {
        _random = new Random();
    }

    /// <summary>
    /// Creates a generator that always produces the same sequence for the same <paramref name="seed"/>.
    /// </summary>
    /// <param name="seed">The seed.</param>
    public BrazilianDocumentGenerator(int seed)
    {
        _random = new Random(seed);
    }

    /// <summary>
    /// Generates a valid CPF.
    /// </summary>
    /// <param name="formatted">Whether to return the CPF with the <c>000.000.000-00</c> mask.</param>
    /// <returns>The CPF.</returns>
    public string GenerateCpf(bool formatted = false)
    {
        Span<char> document = stackalloc char[DocumentRules.CpfLength];

        do
        {
            Fill(document[..9], Digits);
            DocumentRules.CompleteCpf(document);
        }
        while (DocumentRules.IsRepeated(document));

        return formatted ? DocumentRules.ApplyPattern(document, DocumentRules.CpfPattern) : new string(document);
    }

    /// <summary>
    /// Generates a valid CNPJ.
    /// </summary>
    /// <param name="alphanumeric">Whether the first 12 positions may contain letters (alphanumeric CNPJ).</param>
    /// <param name="formatted">Whether to return the CNPJ with the <c>00.000.000/0000-00</c> mask.</param>
    /// <returns>The CNPJ.</returns>
    public string GenerateCnpj(bool alphanumeric = false, bool formatted = false)
    {
        Span<char> document = stackalloc char[DocumentRules.CnpjLength];

        do
        {
            Fill(document[..DocumentRules.CnpjBodyLength], alphanumeric ? AlphanumericChars : Digits);
            DocumentRules.CompleteCnpj(document);
        }
        while (DocumentRules.IsRepeated(document));

        return formatted ? DocumentRules.ApplyPattern(document, DocumentRules.CnpjPattern) : new string(document);
    }

    /// <summary>
    /// Generates a valid PIS/PASEP/NIS/NIT.
    /// </summary>
    /// <param name="formatted">Whether to return the number with the <c>000.00000.00-0</c> mask.</param>
    /// <returns>The number.</returns>
    public string GeneratePis(bool formatted = false)
    {
        Span<char> document = stackalloc char[DocumentRules.PisLength];

        do
        {
            Fill(document[..(DocumentRules.PisLength - 1)], Digits);
            DocumentRules.CompletePis(document);
        }
        while (DocumentRules.IsRepeated(document));

        return formatted ? DocumentRules.ApplyPattern(document, DocumentRules.PisPattern) : new string(document);
    }

    private void Fill(Span<char> destination, string alphabet)
    {
        for (var i = 0; i < destination.Length; i++)
        {
            destination[i] = alphabet[_random.Next(alphabet.Length)];
        }
    }
}
