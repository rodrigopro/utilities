using Microsoft.Extensions.Options;

namespace RodrigoPRO.Utilities.Security.Cryptography;

/// <summary>
/// Validates <see cref="PasswordHashingOptions"/>: at least <see cref="PasswordHashingOptions.MinimumIterations"/> iterations.
/// </summary>
public sealed class PasswordHashingOptionsValidator : IValidateOptions<PasswordHashingOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PasswordHashingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var errors = options.Validate().ToList();
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
