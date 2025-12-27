using System.ComponentModel.DataAnnotations;

namespace BookLore.API.Validations
{
    public sealed class NullAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            return value is null
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage ?? "Value must be null.");
        }
    }
}
