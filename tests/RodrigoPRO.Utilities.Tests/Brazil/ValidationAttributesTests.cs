using System.ComponentModel.DataAnnotations;
using RodrigoPRO.Utilities.Brazil;

namespace RodrigoPRO.Utilities.Tests.Brazil;

public class ValidationAttributesTests
{
    private sealed class Customer
    {
        [Cpf]
        public string? Cpf { get; set; }

        [Cnpj]
        public string? Cnpj { get; set; }

        [Cep]
        public string? Cep { get; set; }

        [BrazilianPhone]
        public string? Phone { get; set; }

        [Cpf]
        public Cpf? TypedCpf { get; set; }
    }

    [Fact]
    public void Invalid_cpf_fails_for_its_property()
    {
        var results = Validate(new Customer { Cpf = "111.111.111-11" });

        var result = Assert.Single(results);
        Assert.Equal([nameof(Customer.Cpf)], result.MemberNames);
        Assert.Equal("The field Cpf is not a valid CPF.", result.ErrorMessage);
    }

    [Fact]
    public void Null_and_empty_values_are_valid()
    {
        Assert.Empty(Validate(new Customer()));
        Assert.Empty(Validate(new Customer { Cpf = "", Cnpj = "", Cep = "", Phone = "" }));
    }

    [Fact]
    public void Valid_values_pass()
    {
        Assert.Empty(Validate(new Customer
        {
            Cpf = "529.982.247-25",
            Cnpj = "12.ABC.345/01DE-35",
            Cep = "01310-100",
            Phone = "+55 (11) 98765-4321",
            TypedCpf = RodrigoPRO.Utilities.Brazil.Cpf.Parse("52998224725"),
        }));
    }

    [Fact]
    public void Each_invalid_property_is_reported()
    {
        var results = Validate(new Customer { Cnpj = "00000000000000", Cep = "00000-000", Phone = "(20) 98765-4321", TypedCpf = default(Cpf) });

        Assert.Equal(
            ["Cep", "Cnpj", "Phone", "TypedCpf"],
            results.SelectMany(result => result.MemberNames).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Message_can_be_customized()
    {
        var attribute = new CpfAttribute { ErrorMessage = "CPF inválido em {0}." };

        Assert.Equal("CPF inválido em Documento.", attribute.FormatErrorMessage("Documento"));
        Assert.False(attribute.IsValid(12345678909L));
    }

    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
