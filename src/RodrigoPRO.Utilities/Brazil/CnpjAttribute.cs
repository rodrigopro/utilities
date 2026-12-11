using System.ComponentModel.DataAnnotations;
using RodrigoPRO.Utilities.Extensions;

namespace RodrigoPRO.Utilities.Brazil;

/// <summary>
/// Validates that a property, field or parameter contains a valid CNPJ (numeric or alphanumeric), with or without mask.
/// </summary>
/// <remarks>
/// <see langword="null"/> and empty values are considered valid: combine with <see cref="RequiredAttribute"/> when the
/// value is mandatory. The message can be customized or localized with the <see cref="ValidationAttribute.ErrorMessage"/>,
/// <see cref="ValidationAttribute.ErrorMessageResourceType"/> and <see cref="ValidationAttribute.ErrorMessageResourceName"/>
/// properties; <c>{0}</c> is replaced by the member name.
/// </remarks>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class CnpjAttribute : ValidationAttribute
{
    /// <summary>
    /// Creates the attribute with the default message.
    /// </summary>
    public CnpjAttribute()
        : base("The field {0} is not a valid CNPJ.")
    {
    }

    /// <inheritdoc />
    public override bool IsValid(object? value) => value switch
    {
        null => true,
        string text => text.Length == 0 || text.IsCnpj(),
        Cnpj cnpj => cnpj != default,
        _ => false,
    };
}
