using System.ComponentModel.DataAnnotations;

namespace QuanLyKhachSan.DataAccess.Utilities;

public sealed class EntityValidationException(IReadOnlyList<ValidationResult> errors)
    : ValidationException(string.Join(Environment.NewLine, errors.Select(x => x.ErrorMessage)))
{
    public IReadOnlyList<ValidationResult> Errors { get; } = errors;
}

public static class EntityValidator
{
    public static void ThrowIfInvalid(List<ValidationResult>? errors)
    {
        if (errors is { Count: > 0 })
            throw new EntityValidationException(errors);
    }
}