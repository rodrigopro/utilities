namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Types of Pix keys, as defined by the Banco Central do Brasil directory (DICT).
/// </summary>
public enum PixKeyType
{
    /// <summary>The text is not a valid Pix key.</summary>
    Invalid = 0,

    /// <summary>CPF key.</summary>
    Cpf = 1,

    /// <summary>CNPJ key.</summary>
    Cnpj = 2,

    /// <summary>E-mail key.</summary>
    Email = 3,

    /// <summary>Phone key, in the <c>+55</c> format.</summary>
    Phone = 4,

    /// <summary>Random key (EVP), a UUID.</summary>
    Random = 5,
}
