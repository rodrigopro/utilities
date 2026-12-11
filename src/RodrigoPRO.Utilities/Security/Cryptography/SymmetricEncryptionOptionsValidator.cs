using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Validates <see cref="SymmetricEncryptionOptions"/>: at least one 256-bit key and a current key among them.
/// </summary>
public sealed class SymmetricEncryptionOptionsValidator : IValidateOptions<SymmetricEncryptionOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, SymmetricEncryptionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var errors = options.Validate().ToList();
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
