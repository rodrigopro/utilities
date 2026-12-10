using System.Globalization;

namespace RodrigoPRO.Utilities.Extensions;

/// <summary>
/// Validation of Brazilian identification documents.
/// </summary>
public static class BrazilianDocumentsExtension
{
    /// <summary>
    /// Checks whether a text is a valid CPF.
    /// </summary>
    /// <param name="value">The CPF digits.</param>
    /// <returns><see langword="true"/> when the check digits are valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsCPF(this string value)
    {
        int[] m1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] m2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];

        value = value.DigitsOnly();

        if (value.Length != 11) return false;

        for (var i = 0; i < 10; i++)
        {
            if (i.ToString(CultureInfo.InvariantCulture).PadLeft(11, char.Parse(i.ToString(CultureInfo.InvariantCulture))) == value) return false;
        }

        var temp = value[..9];
        var soma = 0;

        for (var i = 0; i < 9; i++)
        {
            soma += int.Parse(temp[i].ToString(), CultureInfo.InvariantCulture) * m1[i];
        }

        var resto = soma % 11;

        if (resto < 2)
        {
            resto = 0;
        }
        else
        {
            resto = 11 - resto;
        }

        var digito = resto.ToString(CultureInfo.InvariantCulture);

        temp += digito;

        soma = 0;

        for (int i = 0; i < 10; i++)
        {
            soma += int.Parse(temp[i].ToString(), CultureInfo.InvariantCulture) * m2[i];
        }

        resto = soma % 11;

        if (resto < 2)
        {
            resto = 0;
        }
        else
        {
            resto = 11 - resto;
        }

        digito += resto.ToString(CultureInfo.InvariantCulture);

        return value.EndsWith(digito, StringComparison.Ordinal);
    }

    /// <summary>
    /// Checks whether a text is a valid CNPJ.
    /// </summary>
    /// <param name="value">The CNPJ digits.</param>
    /// <returns><see langword="true"/> when the check digits are valid; otherwise, <see langword="false"/>.</returns>
    public static bool IsCNPJ(this string value)
    {
        int[] m1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] m2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        value = value.DigitsOnly();

        if (value.Length != 14) return false;

        var temp = value[..12];
        int soma = 0;

        for (int i = 0; i < 12; i++)
        {
            soma += int.Parse(temp[i].ToString(), CultureInfo.InvariantCulture) * m1[i];
        }

        var resto = soma % 11;

        if (resto < 2)
        {
            resto = 0;
        }
        else
        {
            resto = 11 - resto;
        }

        var digito = resto.ToString(CultureInfo.InvariantCulture);

        temp += digito;

        soma = 0;

        for (int i = 0; i < 13; i++)
        {
            soma += int.Parse(temp[i].ToString(), CultureInfo.InvariantCulture) * m2[i];
        }

        resto = soma % 11;

        if (resto < 2)
        {
            resto = 0;
        }
        else
        {
            resto = 11 - resto;
        }

        digito += resto.ToString(CultureInfo.InvariantCulture);

        return value.EndsWith(digito, StringComparison.Ordinal);
    }
}
